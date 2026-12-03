using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D44 RID: 3396
	public class SpawnResourceModel : PositionalModel
	{
		// Token: 0x06011899 RID: 71833 RVA: 0x0046DC54 File Offset: 0x0046BE54
		// Note: this type is marked as 'beforefieldinit'.
		static SpawnResourceModel()
		{
			Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "SpawnResourceModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr);
			SpawnResourceModel.NativeFieldInfoPtr_storedWater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, "storedWater");
			SpawnResourceModel.NativeFieldInfoPtr_nextSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, "nextSpawnTime");
			SpawnResourceModel.NativeFieldInfoPtr_wasPreviouslyPlanted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, "wasPreviouslyPlanted");
			SpawnResourceModel.NativeFieldInfoPtr_nextSpawnRipens = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, "nextSpawnRipens");
			SpawnResourceModel.NativeFieldInfoPtr_part = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, "part");
			SpawnResourceModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, 100697849);
			SpawnResourceModel.NativeMethodInfoPtr_RemoveParticipant_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, 100697850);
			SpawnResourceModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, 100697851);
			SpawnResourceModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, 100697852);
			SpawnResourceModel.NativeMethodInfoPtr_IsSpawnerActiveAndEnabled_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, 100697853);
			SpawnResourceModel.NativeMethodInfoPtr_TryReleaseRipeResource_Public_Void_Predicate_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, 100697854);
			SpawnResourceModel.NativeMethodInfoPtr_TryAddWater_Public_Void_LiquidDefinition_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, 100697855);
			SpawnResourceModel.NativeMethodInfoPtr_NearestJoint_Public_Joint_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, 100697856);
			SpawnResourceModel.NativeMethodInfoPtr_Push_Public_Void_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, 100697857);
			SpawnResourceModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Single_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, 100697858);
			SpawnResourceModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, 100697859);
		}

		// Token: 0x0601189A RID: 71834 RVA: 0x0046DDC4 File Offset: 0x0046BFC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(SpawnResourceModel.Participant part)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(part);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnResourceModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601189B RID: 71835 RVA: 0x0046DE08 File Offset: 0x0046C008
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 120451, RefRangeEnd = 120452, XrefRangeStart = 120451, XrefRangeEnd = 120452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveParticipant()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnResourceModel.NativeMethodInfoPtr_RemoveParticipant_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601189C RID: 71836 RVA: 0x0046DE3C File Offset: 0x0046C03C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352346, RefRangeEnd = 352347, XrefRangeStart = 352342, XrefRangeEnd = 352346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnResourceModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601189D RID: 71837 RVA: 0x0046DE70 File Offset: 0x0046C070
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352351, RefRangeEnd = 352352, XrefRangeStart = 352347, XrefRangeEnd = 352351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnResourceModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601189E RID: 71838 RVA: 0x0046DEA4 File Offset: 0x0046C0A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 352353, RefRangeEnd = 352355, XrefRangeStart = 352352, XrefRangeEnd = 352353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSpawnerActiveAndEnabled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnResourceModel.NativeMethodInfoPtr_IsSpawnerActiveAndEnabled_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601189F RID: 71839 RVA: 0x0046DEE0 File Offset: 0x0046C0E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352360, RefRangeEnd = 352361, XrefRangeStart = 352355, XrefRangeEnd = 352360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryReleaseRipeResource(Predicate<Vector3> locPredicate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(locPredicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnResourceModel.NativeMethodInfoPtr_TryReleaseRipeResource_Public_Void_Predicate_1_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118A0 RID: 71840 RVA: 0x0046DF24 File Offset: 0x0046C124
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352369, RefRangeEnd = 352370, XrefRangeStart = 352361, XrefRangeEnd = 352369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryAddWater(LiquidDefinition liquidId, float amount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(liquidId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref amount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnResourceModel.NativeMethodInfoPtr_TryAddWater_Public_Void_LiquidDefinition_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118A1 RID: 71841 RVA: 0x0046DF74 File Offset: 0x0046C174
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 352373, RefRangeEnd = 352375, XrefRangeStart = 352370, XrefRangeEnd = 352373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Joint NearestJoint(Vector3 position, float maxDist)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref position;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDist;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnResourceModel.NativeMethodInfoPtr_NearestJoint_Public_Joint_Vector3_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Joint>(intPtr3) : null;
		}

		// Token: 0x060118A2 RID: 71842 RVA: 0x0046DFD0 File Offset: 0x0046C1D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352375, RefRangeEnd = 352376, XrefRangeStart = 352375, XrefRangeEnd = 352375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(float storedWater, double nextSpawnTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref storedWater;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nextSpawnTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnResourceModel.NativeMethodInfoPtr_Push_Public_Void_Single_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118A3 RID: 71843 RVA: 0x0046E01C File Offset: 0x0046C21C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352376, RefRangeEnd = 352377, XrefRangeStart = 352376, XrefRangeEnd = 352376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out float storedWater, out double nextSpawnTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &storedWater;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nextSpawnTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnResourceModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Single_byref_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118A4 RID: 71844 RVA: 0x0046E068 File Offset: 0x0046C268
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SpawnResourceModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnResourceModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118A5 RID: 71845 RVA: 0x00096157 File Offset: 0x00094357
		public SpawnResourceModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A81 RID: 23169
		// (get) Token: 0x060118A6 RID: 71846 RVA: 0x0046E0A4 File Offset: 0x0046C2A4
		// (set) Token: 0x060118A7 RID: 71847 RVA: 0x00096160 File Offset: 0x00094360
		public unsafe float storedWater
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnResourceModel.NativeFieldInfoPtr_storedWater);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnResourceModel.NativeFieldInfoPtr_storedWater)) = value;
			}
		}

		// Token: 0x17005A82 RID: 23170
		// (get) Token: 0x060118A8 RID: 71848 RVA: 0x0046E0CC File Offset: 0x0046C2CC
		// (set) Token: 0x060118A9 RID: 71849 RVA: 0x0009617B File Offset: 0x0009437B
		public unsafe double nextSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnResourceModel.NativeFieldInfoPtr_nextSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnResourceModel.NativeFieldInfoPtr_nextSpawnTime)) = value;
			}
		}

		// Token: 0x17005A83 RID: 23171
		// (get) Token: 0x060118AA RID: 71850 RVA: 0x0046E0F4 File Offset: 0x0046C2F4
		// (set) Token: 0x060118AB RID: 71851 RVA: 0x00096196 File Offset: 0x00094396
		public unsafe bool wasPreviouslyPlanted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnResourceModel.NativeFieldInfoPtr_wasPreviouslyPlanted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnResourceModel.NativeFieldInfoPtr_wasPreviouslyPlanted)) = value;
			}
		}

		// Token: 0x17005A84 RID: 23172
		// (get) Token: 0x060118AC RID: 71852 RVA: 0x0046E11C File Offset: 0x0046C31C
		// (set) Token: 0x060118AD RID: 71853 RVA: 0x000961B1 File Offset: 0x000943B1
		public unsafe bool nextSpawnRipens
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnResourceModel.NativeFieldInfoPtr_nextSpawnRipens);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnResourceModel.NativeFieldInfoPtr_nextSpawnRipens)) = value;
			}
		}

		// Token: 0x17005A85 RID: 23173
		// (get) Token: 0x060118AE RID: 71854 RVA: 0x0046E144 File Offset: 0x0046C344
		// (set) Token: 0x060118AF RID: 71855 RVA: 0x000961CC File Offset: 0x000943CC
		public unsafe SpawnResourceModel.Participant part
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnResourceModel.NativeFieldInfoPtr_part);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpawnResourceModel.Participant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnResourceModel.NativeFieldInfoPtr_part), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B64C RID: 46668
		private static readonly IntPtr NativeFieldInfoPtr_storedWater;

		// Token: 0x0400B64D RID: 46669
		private static readonly IntPtr NativeFieldInfoPtr_nextSpawnTime;

		// Token: 0x0400B64E RID: 46670
		private static readonly IntPtr NativeFieldInfoPtr_wasPreviouslyPlanted;

		// Token: 0x0400B64F RID: 46671
		private static readonly IntPtr NativeFieldInfoPtr_nextSpawnRipens;

		// Token: 0x0400B650 RID: 46672
		private static readonly IntPtr NativeFieldInfoPtr_part;

		// Token: 0x0400B651 RID: 46673
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0;

		// Token: 0x0400B652 RID: 46674
		private static readonly IntPtr NativeMethodInfoPtr_RemoveParticipant_Public_Void_0;

		// Token: 0x0400B653 RID: 46675
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B654 RID: 46676
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B655 RID: 46677
		private static readonly IntPtr NativeMethodInfoPtr_IsSpawnerActiveAndEnabled_Public_Boolean_0;

		// Token: 0x0400B656 RID: 46678
		private static readonly IntPtr NativeMethodInfoPtr_TryReleaseRipeResource_Public_Void_Predicate_1_Vector3_0;

		// Token: 0x0400B657 RID: 46679
		private static readonly IntPtr NativeMethodInfoPtr_TryAddWater_Public_Void_LiquidDefinition_Single_0;

		// Token: 0x0400B658 RID: 46680
		private static readonly IntPtr NativeMethodInfoPtr_NearestJoint_Public_Joint_Vector3_Single_0;

		// Token: 0x0400B659 RID: 46681
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Single_Double_0;

		// Token: 0x0400B65A RID: 46682
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Single_byref_Double_0;

		// Token: 0x0400B65B RID: 46683
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020018A6 RID: 6310
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019CDC RID: 105692 RVA: 0x005FF6CC File Offset: 0x005FD8CC
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<SpawnResourceModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SpawnResourceModel>.NativeClassPtr, "Participant");
				SpawnResourceModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_SpawnResourceModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnResourceModel.Participant>.NativeClassPtr, 100697860);
				SpawnResourceModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_SpawnResourceModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnResourceModel.Participant>.NativeClassPtr, 100697861);
				SpawnResourceModel.Participant.NativeMethodInfoPtr_NearestJoint_Public_Abstract_Virtual_New_Joint_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnResourceModel.Participant>.NativeClassPtr, 100697862);
				SpawnResourceModel.Participant.NativeMethodInfoPtr_IsActiveAndEnabled_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnResourceModel.Participant>.NativeClassPtr, 100697863);
				SpawnResourceModel.Participant.NativeMethodInfoPtr_TryReleaseRipeResource_Public_Abstract_Virtual_New_Void_Predicate_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnResourceModel.Participant>.NativeClassPtr, 100697864);
			}

			// Token: 0x06019CDD RID: 105693 RVA: 0x005FF754 File Offset: 0x005FD954
			[CallerCount(0)]
			public unsafe virtual void InitModel(SpawnResourceModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SpawnResourceModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_SpawnResourceModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CDE RID: 105694 RVA: 0x005FF7A4 File Offset: 0x005FD9A4
			[CallerCount(0)]
			public unsafe virtual void SetModel(SpawnResourceModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SpawnResourceModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_SpawnResourceModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CDF RID: 105695 RVA: 0x005FF7F4 File Offset: 0x005FD9F4
			[CallerCount(0)]
			public unsafe virtual Joint NearestJoint(Vector3 pos, float maxDist)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref pos;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDist;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SpawnResourceModel.Participant.NativeMethodInfoPtr_NearestJoint_Public_Abstract_Virtual_New_Joint_Vector3_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Joint>(intPtr3) : null;
			}

			// Token: 0x06019CE0 RID: 105696 RVA: 0x005FF85C File Offset: 0x005FDA5C
			[CallerCount(0)]
			public unsafe virtual bool IsActiveAndEnabled()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SpawnResourceModel.Participant.NativeMethodInfoPtr_IsActiveAndEnabled_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019CE1 RID: 105697 RVA: 0x005FF8A4 File Offset: 0x005FDAA4
			[CallerCount(0)]
			public unsafe virtual void TryReleaseRipeResource(Predicate<Vector3> locPredicate)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(locPredicate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SpawnResourceModel.Participant.NativeMethodInfoPtr_TryReleaseRipeResource_Public_Abstract_Virtual_New_Void_Predicate_1_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CE2 RID: 105698 RVA: 0x000D77EC File Offset: 0x000D59EC
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A69 RID: 68201
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_SpawnResourceModel_0;

			// Token: 0x04010A6A RID: 68202
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_SpawnResourceModel_0;

			// Token: 0x04010A6B RID: 68203
			private static readonly IntPtr NativeMethodInfoPtr_NearestJoint_Public_Abstract_Virtual_New_Joint_Vector3_Single_0;

			// Token: 0x04010A6C RID: 68204
			private static readonly IntPtr NativeMethodInfoPtr_IsActiveAndEnabled_Public_Abstract_Virtual_New_Boolean_0;

			// Token: 0x04010A6D RID: 68205
			private static readonly IntPtr NativeMethodInfoPtr_TryReleaseRipeResource_Public_Abstract_Virtual_New_Void_Predicate_1_Vector3_0;
		}
	}
}
