using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D0F RID: 3343
	public class DirectedAnimalSpawnerModel : PositionalModel
	{
		// Token: 0x06011335 RID: 70453 RVA: 0x00458384 File Offset: 0x00456584
		// Note: this type is marked as 'beforefieldinit'.
		static DirectedAnimalSpawnerModel()
		{
			Il2CppClassPointerStore<DirectedAnimalSpawnerModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "DirectedAnimalSpawnerModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DirectedAnimalSpawnerModel>.NativeClassPtr);
			DirectedAnimalSpawnerModel.NativeFieldInfoPtr_nextSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DirectedAnimalSpawnerModel>.NativeClassPtr, "nextSpawnTime");
			DirectedAnimalSpawnerModel.NativeFieldInfoPtr_part = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DirectedAnimalSpawnerModel>.NativeClassPtr, "part");
			DirectedAnimalSpawnerModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectedAnimalSpawnerModel>.NativeClassPtr, 100696967);
			DirectedAnimalSpawnerModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectedAnimalSpawnerModel>.NativeClassPtr, 100696968);
			DirectedAnimalSpawnerModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectedAnimalSpawnerModel>.NativeClassPtr, 100696969);
			DirectedAnimalSpawnerModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectedAnimalSpawnerModel>.NativeClassPtr, 100696970);
			DirectedAnimalSpawnerModel.NativeMethodInfoPtr_Push_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectedAnimalSpawnerModel>.NativeClassPtr, 100696971);
			DirectedAnimalSpawnerModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectedAnimalSpawnerModel>.NativeClassPtr, 100696972);
		}

		// Token: 0x06011336 RID: 70454 RVA: 0x00458454 File Offset: 0x00456654
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DirectedAnimalSpawnerModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DirectedAnimalSpawnerModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectedAnimalSpawnerModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011337 RID: 70455 RVA: 0x00458490 File Offset: 0x00456690
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(DirectedAnimalSpawnerModel.Participant part)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(part);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectedAnimalSpawnerModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011338 RID: 70456 RVA: 0x004584D4 File Offset: 0x004566D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343936, XrefRangeEnd = 343940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectedAnimalSpawnerModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011339 RID: 70457 RVA: 0x00458508 File Offset: 0x00456708
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343940, XrefRangeEnd = 343944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectedAnimalSpawnerModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601133A RID: 70458 RVA: 0x0045853C File Offset: 0x0045673C
		[CallerCount(0)]
		public unsafe void Push(double nextSpawnTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref nextSpawnTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectedAnimalSpawnerModel.NativeMethodInfoPtr_Push_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601133B RID: 70459 RVA: 0x0045857C File Offset: 0x0045677C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 343944, RefRangeEnd = 343946, XrefRangeStart = 343944, XrefRangeEnd = 343944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out double nextSpawnTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &nextSpawnTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectedAnimalSpawnerModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601133C RID: 70460 RVA: 0x00093CB1 File Offset: 0x00091EB1
		public DirectedAnimalSpawnerModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005923 RID: 22819
		// (get) Token: 0x0601133D RID: 70461 RVA: 0x004585BC File Offset: 0x004567BC
		// (set) Token: 0x0601133E RID: 70462 RVA: 0x00093CBA File Offset: 0x00091EBA
		public unsafe double nextSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DirectedAnimalSpawnerModel.NativeFieldInfoPtr_nextSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DirectedAnimalSpawnerModel.NativeFieldInfoPtr_nextSpawnTime)) = value;
			}
		}

		// Token: 0x17005924 RID: 22820
		// (get) Token: 0x0601133F RID: 70463 RVA: 0x004585E4 File Offset: 0x004567E4
		// (set) Token: 0x06011340 RID: 70464 RVA: 0x00093CD5 File Offset: 0x00091ED5
		public unsafe DirectedAnimalSpawnerModel.Participant part
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DirectedAnimalSpawnerModel.NativeFieldInfoPtr_part);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DirectedAnimalSpawnerModel.Participant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DirectedAnimalSpawnerModel.NativeFieldInfoPtr_part), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B280 RID: 45696
		private static readonly IntPtr NativeFieldInfoPtr_nextSpawnTime;

		// Token: 0x0400B281 RID: 45697
		private static readonly IntPtr NativeFieldInfoPtr_part;

		// Token: 0x0400B282 RID: 45698
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400B283 RID: 45699
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0;

		// Token: 0x0400B284 RID: 45700
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B285 RID: 45701
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B286 RID: 45702
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Double_0;

		// Token: 0x0400B287 RID: 45703
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Double_0;

		// Token: 0x0200185D RID: 6237
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019ABD RID: 105149 RVA: 0x000D671B File Offset: 0x000D491B
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<DirectedAnimalSpawnerModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DirectedAnimalSpawnerModel>.NativeClassPtr, "Participant");
				DirectedAnimalSpawnerModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_DirectedAnimalSpawnerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectedAnimalSpawnerModel.Participant>.NativeClassPtr, 100696973);
				DirectedAnimalSpawnerModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_DirectedAnimalSpawnerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectedAnimalSpawnerModel.Participant>.NativeClassPtr, 100696974);
			}

			// Token: 0x06019ABE RID: 105150 RVA: 0x005F9088 File Offset: 0x005F7288
			[CallerCount(0)]
			public unsafe virtual void InitModel(DirectedAnimalSpawnerModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DirectedAnimalSpawnerModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_DirectedAnimalSpawnerModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019ABF RID: 105151 RVA: 0x005F90D8 File Offset: 0x005F72D8
			[CallerCount(0)]
			public unsafe virtual void SetModel(DirectedAnimalSpawnerModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DirectedAnimalSpawnerModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_DirectedAnimalSpawnerModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AC0 RID: 105152 RVA: 0x000D6759 File Offset: 0x000D4959
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010945 RID: 67909
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_DirectedAnimalSpawnerModel_0;

			// Token: 0x04010946 RID: 67910
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_DirectedAnimalSpawnerModel_0;
		}
	}
}
