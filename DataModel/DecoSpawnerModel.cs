using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D0D RID: 3341
	public class DecoSpawnerModel : Object
	{
		// Token: 0x0601130A RID: 70410 RVA: 0x004579B0 File Offset: 0x00455BB0
		// Note: this type is marked as 'beforefieldinit'.
		static DecoSpawnerModel()
		{
			Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "DecoSpawnerModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr);
			DecoSpawnerModel.NativeFieldInfoPtr__participant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr, "_participant");
			DecoSpawnerModel.NativeFieldInfoPtr_NextDecoSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr, "NextDecoSpawnTime");
			DecoSpawnerModel.NativeFieldInfoPtr_CurrDecoSpawned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr, "CurrDecoSpawned");
			DecoSpawnerModel.NativeFieldInfoPtr_CurrDecoExpireTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr, "CurrDecoExpireTime");
			DecoSpawnerModel.NativeFieldInfoPtr_DecosSpawnedThisRound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr, "DecosSpawnedThisRound");
			DecoSpawnerModel.NativeFieldInfoPtr_IsFirstTimeSpawning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr, "IsFirstTimeSpawning");
			DecoSpawnerModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr, 100696929);
			DecoSpawnerModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr, 100696930);
			DecoSpawnerModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr, 100696931);
			DecoSpawnerModel.NativeMethodInfoPtr_ConfigureSpawnedDeco_Public_Void_GadgetDefinition_Double_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr, 100696932);
			DecoSpawnerModel.NativeMethodInfoPtr_Push_Public_Void_DecoSpawnerV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr, 100696933);
			DecoSpawnerModel.NativeMethodInfoPtr_Pull_Public_Void_DecoSpawnerV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr, 100696934);
			DecoSpawnerModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr, 100696935);
		}

		// Token: 0x0601130B RID: 70411 RVA: 0x00457AE4 File Offset: 0x00455CE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(DecoSpawnerModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecoSpawnerModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601130C RID: 70412 RVA: 0x00457B28 File Offset: 0x00455D28
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 343540, RefRangeEnd = 343542, XrefRangeStart = 343537, XrefRangeEnd = 343540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecoSpawnerModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601130D RID: 70413 RVA: 0x00457B5C File Offset: 0x00455D5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 343545, RefRangeEnd = 343547, XrefRangeStart = 343542, XrefRangeEnd = 343545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecoSpawnerModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601130E RID: 70414 RVA: 0x00457B90 File Offset: 0x00455D90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 343551, RefRangeEnd = 343552, XrefRangeStart = 343547, XrefRangeEnd = 343551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureSpawnedDeco(GadgetDefinition deco, double expireTime, bool countAsNewSpawn)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(deco);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expireTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countAsNewSpawn;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecoSpawnerModel.NativeMethodInfoPtr_ConfigureSpawnedDeco_Public_Void_GadgetDefinition_Double_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601130F RID: 70415 RVA: 0x00457BF0 File Offset: 0x00455DF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 343584, RefRangeEnd = 343586, XrefRangeStart = 343552, XrefRangeEnd = 343584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(DecoSpawnerV01 persistence, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecoSpawnerModel.NativeMethodInfoPtr_Push_Public_Void_DecoSpawnerV01_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011310 RID: 70416 RVA: 0x00457C44 File Offset: 0x00455E44
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 343611, RefRangeEnd = 343613, XrefRangeStart = 343586, XrefRangeEnd = 343611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(DecoSpawnerV01 persistence, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecoSpawnerModel.NativeMethodInfoPtr_Pull_Public_Void_DecoSpawnerV01_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011311 RID: 70417 RVA: 0x00457C98 File Offset: 0x00455E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343613, XrefRangeEnd = 343621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecoSpawnerModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecoSpawnerModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011312 RID: 70418 RVA: 0x00093B75 File Offset: 0x00091D75
		public DecoSpawnerModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005919 RID: 22809
		// (get) Token: 0x06011313 RID: 70419 RVA: 0x00457CD4 File Offset: 0x00455ED4
		// (set) Token: 0x06011314 RID: 70420 RVA: 0x00093B7E File Offset: 0x00091D7E
		public unsafe DecoSpawnerModel.Participant _participant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerModel.NativeFieldInfoPtr__participant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecoSpawnerModel.Participant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerModel.NativeFieldInfoPtr__participant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700591A RID: 22810
		// (get) Token: 0x06011315 RID: 70421 RVA: 0x00457D04 File Offset: 0x00455F04
		// (set) Token: 0x06011316 RID: 70422 RVA: 0x00093B9D File Offset: 0x00091D9D
		public unsafe double NextDecoSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerModel.NativeFieldInfoPtr_NextDecoSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerModel.NativeFieldInfoPtr_NextDecoSpawnTime)) = value;
			}
		}

		// Token: 0x1700591B RID: 22811
		// (get) Token: 0x06011317 RID: 70423 RVA: 0x00457D2C File Offset: 0x00455F2C
		// (set) Token: 0x06011318 RID: 70424 RVA: 0x00093BB8 File Offset: 0x00091DB8
		public unsafe GadgetDefinition CurrDecoSpawned
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerModel.NativeFieldInfoPtr_CurrDecoSpawned);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerModel.NativeFieldInfoPtr_CurrDecoSpawned), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700591C RID: 22812
		// (get) Token: 0x06011319 RID: 70425 RVA: 0x00457D5C File Offset: 0x00455F5C
		// (set) Token: 0x0601131A RID: 70426 RVA: 0x00093BD7 File Offset: 0x00091DD7
		public unsafe double CurrDecoExpireTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerModel.NativeFieldInfoPtr_CurrDecoExpireTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerModel.NativeFieldInfoPtr_CurrDecoExpireTime)) = value;
			}
		}

		// Token: 0x1700591D RID: 22813
		// (get) Token: 0x0601131B RID: 70427 RVA: 0x00457D84 File Offset: 0x00455F84
		// (set) Token: 0x0601131C RID: 70428 RVA: 0x00093BF2 File Offset: 0x00091DF2
		public unsafe List<GadgetDefinition> DecosSpawnedThisRound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerModel.NativeFieldInfoPtr_DecosSpawnedThisRound);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GadgetDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerModel.NativeFieldInfoPtr_DecosSpawnedThisRound), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700591E RID: 22814
		// (get) Token: 0x0601131D RID: 70429 RVA: 0x00457DB4 File Offset: 0x00455FB4
		// (set) Token: 0x0601131E RID: 70430 RVA: 0x00093C11 File Offset: 0x00091E11
		public unsafe bool IsFirstTimeSpawning
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerModel.NativeFieldInfoPtr_IsFirstTimeSpawning);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerModel.NativeFieldInfoPtr_IsFirstTimeSpawning)) = value;
			}
		}

		// Token: 0x0400B263 RID: 45667
		private static readonly IntPtr NativeFieldInfoPtr__participant;

		// Token: 0x0400B264 RID: 45668
		private static readonly IntPtr NativeFieldInfoPtr_NextDecoSpawnTime;

		// Token: 0x0400B265 RID: 45669
		private static readonly IntPtr NativeFieldInfoPtr_CurrDecoSpawned;

		// Token: 0x0400B266 RID: 45670
		private static readonly IntPtr NativeFieldInfoPtr_CurrDecoExpireTime;

		// Token: 0x0400B267 RID: 45671
		private static readonly IntPtr NativeFieldInfoPtr_DecosSpawnedThisRound;

		// Token: 0x0400B268 RID: 45672
		private static readonly IntPtr NativeFieldInfoPtr_IsFirstTimeSpawning;

		// Token: 0x0400B269 RID: 45673
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0;

		// Token: 0x0400B26A RID: 45674
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B26B RID: 45675
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B26C RID: 45676
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureSpawnedDeco_Public_Void_GadgetDefinition_Double_Boolean_0;

		// Token: 0x0400B26D RID: 45677
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_DecoSpawnerV01_ILoadReferenceTranslation_0;

		// Token: 0x0400B26E RID: 45678
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_DecoSpawnerV01_ISaveReferenceTranslation_0;

		// Token: 0x0400B26F RID: 45679
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001856 RID: 6230
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019A8D RID: 105101 RVA: 0x000D65DA File Offset: 0x000D47DA
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<DecoSpawnerModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecoSpawnerModel>.NativeClassPtr, "Participant");
				DecoSpawnerModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_DecoSpawnerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerModel.Participant>.NativeClassPtr, 100696936);
				DecoSpawnerModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_DecoSpawnerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerModel.Participant>.NativeClassPtr, 100696937);
			}

			// Token: 0x06019A8E RID: 105102 RVA: 0x005F8700 File Offset: 0x005F6900
			[CallerCount(0)]
			public unsafe virtual void InitModel(DecoSpawnerModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecoSpawnerModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_DecoSpawnerModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A8F RID: 105103 RVA: 0x005F8750 File Offset: 0x005F6950
			[CallerCount(0)]
			public unsafe virtual void SetModel(DecoSpawnerModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecoSpawnerModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_DecoSpawnerModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A90 RID: 105104 RVA: 0x000D6618 File Offset: 0x000D4818
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0401092B RID: 67883
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_DecoSpawnerModel_0;

			// Token: 0x0401092C RID: 67884
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_DecoSpawnerModel_0;
		}
	}
}
