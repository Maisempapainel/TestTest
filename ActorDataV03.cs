using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A6B RID: 2667
	public class ActorDataV03 : VersionedPersistedDataSet<ActorDataV02>
	{
		// Token: 0x0600D901 RID: 55553 RVA: 0x0039BC84 File Offset: 0x00399E84
		// Note: this type is marked as 'beforefieldinit'.
		static ActorDataV03()
		{
			Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ActorDataV03");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr);
			ActorDataV03.NativeFieldInfoPtr_ActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "ActorId");
			ActorDataV03.NativeFieldInfoPtr_Pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "Pos");
			ActorDataV03.NativeFieldInfoPtr_Rot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "Rot");
			ActorDataV03.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "TypeId");
			ActorDataV03.NativeFieldInfoPtr_Emotions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "Emotions");
			ActorDataV03.NativeFieldInfoPtr_TransformTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "TransformTime");
			ActorDataV03.NativeFieldInfoPtr_ReproduceTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "ReproduceTime");
			ActorDataV03.NativeFieldInfoPtr_DestroyTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "DestroyTime");
			ActorDataV03.NativeFieldInfoPtr_CycleData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "CycleData");
			ActorDataV03.NativeFieldInfoPtr_DisabledAtTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "DisabledAtTime");
			ActorDataV03.NativeFieldInfoPtr_IsFeral = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "IsFeral");
			ActorDataV03.NativeFieldInfoPtr_Fashions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "Fashions");
			ActorDataV03.NativeFieldInfoPtr_IsGlitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "IsGlitch");
			ActorDataV03.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "SceneGroup");
			ActorDataV03.NativeFieldInfoPtr_IsStatue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "IsStatue");
			ActorDataV03.NativeFieldInfoPtr_IsSleeping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "IsSleeping");
			ActorDataV03.NativeFieldInfoPtr_ReferencedActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "ReferencedActorId");
			ActorDataV03.NativeFieldInfoPtr_LastSlimeEmotionsUpdateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "LastSlimeEmotionsUpdateTime");
			ActorDataV03.NativeFieldInfoPtr_StatusEffects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "StatusEffects");
			ActorDataV03.NativeFieldInfoPtr_PrismaActorData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "PrismaActorData");
			ActorDataV03.NativeFieldInfoPtr_IsRadiant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "IsRadiant");
			ActorDataV03.NativeFieldInfoPtr_RadiantTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "RadiantTypeId");
			ActorDataV03.NativeFieldInfoPtr_ACTOR_MOVE_TOLERANCE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "ACTOR_MOVE_TOLERANCE");
			ActorDataV03.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, 100689398);
			ActorDataV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, 100689399);
			ActorDataV03.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, 100689400);
			ActorDataV03.NativeMethodInfoPtr__ctor_Public_Void_ActorDataV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, 100689401);
			ActorDataV03.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, 100689402);
			ActorDataV03.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, 100689403);
			ActorDataV03.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ActorDataV03_ActorDataV03_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, 100689404);
			ActorDataV03.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Final_Void_ActorDataV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, 100689405);
		}

		// Token: 0x170044CB RID: 17611
		// (get) Token: 0x0600D902 RID: 55554 RVA: 0x0039BF20 File Offset: 0x0039A120
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261400, XrefRangeEnd = 261402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorDataV03.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170044CC RID: 17612
		// (get) Token: 0x0600D903 RID: 55555 RVA: 0x0039BF64 File Offset: 0x0039A164
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorDataV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600D904 RID: 55556 RVA: 0x0039BFAC File Offset: 0x0039A1AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261402, XrefRangeEnd = 261424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorDataV03() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV03.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D905 RID: 55557 RVA: 0x0039BFE8 File Offset: 0x0039A1E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 261446, RefRangeEnd = 261447, XrefRangeStart = 261424, XrefRangeEnd = 261446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorDataV03(ActorDataV02 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV03.NativeMethodInfoPtr__ctor_Public_Void_ActorDataV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D906 RID: 55558 RVA: 0x0039C034 File Offset: 0x0039A234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261447, XrefRangeEnd = 261500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorDataV03.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D907 RID: 55559 RVA: 0x0039C084 File Offset: 0x0039A284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261500, XrefRangeEnd = 261528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorDataV03.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D908 RID: 55560 RVA: 0x0039C0D4 File Offset: 0x0039A2D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 261561, RefRangeEnd = 261562, XrefRangeStart = 261528, XrefRangeEnd = 261561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(ActorDataV03 expected, ActorDataV03 actual, bool allowActorMovement = false)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowActorMovement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV03.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ActorDataV03_ActorDataV03_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D909 RID: 55561 RVA: 0x0039C12C File Offset: 0x0039A32C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261562, XrefRangeEnd = 261568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(ActorDataV02 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV03.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Final_Void_ActorDataV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D90A RID: 55562 RVA: 0x00073D75 File Offset: 0x00071F75
		public ActorDataV03(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170044B4 RID: 17588
		// (get) Token: 0x0600D90B RID: 55563 RVA: 0x0039C170 File Offset: 0x0039A370
		// (set) Token: 0x0600D90C RID: 55564 RVA: 0x00073D7E File Offset: 0x00071F7E
		public unsafe long ActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_ActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_ActorId)) = value;
			}
		}

		// Token: 0x170044B5 RID: 17589
		// (get) Token: 0x0600D90D RID: 55565 RVA: 0x0039C198 File Offset: 0x0039A398
		// (set) Token: 0x0600D90E RID: 55566 RVA: 0x00073D99 File Offset: 0x00071F99
		public unsafe Vector3V01 Pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_Pos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_Pos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044B6 RID: 17590
		// (get) Token: 0x0600D90F RID: 55567 RVA: 0x0039C1C8 File Offset: 0x0039A3C8
		// (set) Token: 0x0600D910 RID: 55568 RVA: 0x00073DB8 File Offset: 0x00071FB8
		public unsafe Vector3V01 Rot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_Rot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_Rot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044B7 RID: 17591
		// (get) Token: 0x0600D911 RID: 55569 RVA: 0x0039C1F8 File Offset: 0x0039A3F8
		// (set) Token: 0x0600D912 RID: 55570 RVA: 0x00073DD7 File Offset: 0x00071FD7
		public unsafe int TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x170044B8 RID: 17592
		// (get) Token: 0x0600D913 RID: 55571 RVA: 0x0039C220 File Offset: 0x0039A420
		// (set) Token: 0x0600D914 RID: 55572 RVA: 0x00073DF2 File Offset: 0x00071FF2
		public unsafe SlimeEmotionDataV01 Emotions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_Emotions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimeEmotionDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_Emotions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044B9 RID: 17593
		// (get) Token: 0x0600D915 RID: 55573 RVA: 0x0039C250 File Offset: 0x0039A450
		// (set) Token: 0x0600D916 RID: 55574 RVA: 0x00073E11 File Offset: 0x00072011
		public unsafe double TransformTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_TransformTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_TransformTime)) = value;
			}
		}

		// Token: 0x170044BA RID: 17594
		// (get) Token: 0x0600D917 RID: 55575 RVA: 0x0039C278 File Offset: 0x0039A478
		// (set) Token: 0x0600D918 RID: 55576 RVA: 0x00073E2C File Offset: 0x0007202C
		public unsafe double ReproduceTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_ReproduceTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_ReproduceTime)) = value;
			}
		}

		// Token: 0x170044BB RID: 17595
		// (get) Token: 0x0600D919 RID: 55577 RVA: 0x0039C2A0 File Offset: 0x0039A4A0
		// (set) Token: 0x0600D91A RID: 55578 RVA: 0x00073E47 File Offset: 0x00072047
		public unsafe double DestroyTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_DestroyTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_DestroyTime)) = value;
			}
		}

		// Token: 0x170044BC RID: 17596
		// (get) Token: 0x0600D91B RID: 55579 RVA: 0x0039C2C8 File Offset: 0x0039A4C8
		// (set) Token: 0x0600D91C RID: 55580 RVA: 0x00073E62 File Offset: 0x00072062
		public unsafe ResourceCycleDataV01 CycleData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_CycleData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceCycleDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_CycleData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044BD RID: 17597
		// (get) Token: 0x0600D91D RID: 55581 RVA: 0x0039C2F8 File Offset: 0x0039A4F8
		// (set) Token: 0x0600D91E RID: 55582 RVA: 0x00073E81 File Offset: 0x00072081
		public Nullable<double> DisabledAtTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_DisabledAtTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_DisabledAtTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170044BE RID: 17598
		// (get) Token: 0x0600D91F RID: 55583 RVA: 0x0039C328 File Offset: 0x0039A528
		// (set) Token: 0x0600D920 RID: 55584 RVA: 0x00073EAF File Offset: 0x000720AF
		public unsafe bool IsFeral
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_IsFeral);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_IsFeral)) = value;
			}
		}

		// Token: 0x170044BF RID: 17599
		// (get) Token: 0x0600D921 RID: 55585 RVA: 0x0039C350 File Offset: 0x0039A550
		// (set) Token: 0x0600D922 RID: 55586 RVA: 0x00073ECA File Offset: 0x000720CA
		public unsafe List<int> Fashions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_Fashions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_Fashions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044C0 RID: 17600
		// (get) Token: 0x0600D923 RID: 55587 RVA: 0x0039C380 File Offset: 0x0039A580
		// (set) Token: 0x0600D924 RID: 55588 RVA: 0x00073EE9 File Offset: 0x000720E9
		public unsafe bool IsGlitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_IsGlitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_IsGlitch)) = value;
			}
		}

		// Token: 0x170044C1 RID: 17601
		// (get) Token: 0x0600D925 RID: 55589 RVA: 0x0039C3A8 File Offset: 0x0039A5A8
		// (set) Token: 0x0600D926 RID: 55590 RVA: 0x00073F04 File Offset: 0x00072104
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x170044C2 RID: 17602
		// (get) Token: 0x0600D927 RID: 55591 RVA: 0x0039C3D0 File Offset: 0x0039A5D0
		// (set) Token: 0x0600D928 RID: 55592 RVA: 0x00073F1F File Offset: 0x0007211F
		public unsafe bool IsStatue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_IsStatue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_IsStatue)) = value;
			}
		}

		// Token: 0x170044C3 RID: 17603
		// (get) Token: 0x0600D929 RID: 55593 RVA: 0x0039C3F8 File Offset: 0x0039A5F8
		// (set) Token: 0x0600D92A RID: 55594 RVA: 0x00073F3A File Offset: 0x0007213A
		public unsafe bool IsSleeping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_IsSleeping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_IsSleeping)) = value;
			}
		}

		// Token: 0x170044C4 RID: 17604
		// (get) Token: 0x0600D92B RID: 55595 RVA: 0x0039C420 File Offset: 0x0039A620
		// (set) Token: 0x0600D92C RID: 55596 RVA: 0x00073F55 File Offset: 0x00072155
		public unsafe long ReferencedActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_ReferencedActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_ReferencedActorId)) = value;
			}
		}

		// Token: 0x170044C5 RID: 17605
		// (get) Token: 0x0600D92D RID: 55597 RVA: 0x0039C448 File Offset: 0x0039A648
		// (set) Token: 0x0600D92E RID: 55598 RVA: 0x00073F70 File Offset: 0x00072170
		public unsafe double LastSlimeEmotionsUpdateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_LastSlimeEmotionsUpdateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_LastSlimeEmotionsUpdateTime)) = value;
			}
		}

		// Token: 0x170044C6 RID: 17606
		// (get) Token: 0x0600D92F RID: 55599 RVA: 0x0039C470 File Offset: 0x0039A670
		// (set) Token: 0x0600D930 RID: 55600 RVA: 0x00073F8B File Offset: 0x0007218B
		public unsafe List<StatusEffectV01> StatusEffects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_StatusEffects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StatusEffectV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_StatusEffects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044C7 RID: 17607
		// (get) Token: 0x0600D931 RID: 55601 RVA: 0x0039C4A0 File Offset: 0x0039A6A0
		// (set) Token: 0x0600D932 RID: 55602 RVA: 0x00073FAA File Offset: 0x000721AA
		public unsafe PrismaActorDataV01 PrismaActorData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_PrismaActorData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PrismaActorDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_PrismaActorData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044C8 RID: 17608
		// (get) Token: 0x0600D933 RID: 55603 RVA: 0x0039C4D0 File Offset: 0x0039A6D0
		// (set) Token: 0x0600D934 RID: 55604 RVA: 0x00073FC9 File Offset: 0x000721C9
		public unsafe bool IsRadiant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_IsRadiant);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_IsRadiant)) = value;
			}
		}

		// Token: 0x170044C9 RID: 17609
		// (get) Token: 0x0600D935 RID: 55605 RVA: 0x0039C4F8 File Offset: 0x0039A6F8
		// (set) Token: 0x0600D936 RID: 55606 RVA: 0x00073FE4 File Offset: 0x000721E4
		public unsafe int RadiantTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_RadiantTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV03.NativeFieldInfoPtr_RadiantTypeId)) = value;
			}
		}

		// Token: 0x170044CA RID: 17610
		// (get) Token: 0x0600D937 RID: 55607 RVA: 0x0039C520 File Offset: 0x0039A720
		// (set) Token: 0x0600D938 RID: 55608 RVA: 0x00073FFF File Offset: 0x000721FF
		public unsafe static float ACTOR_MOVE_TOLERANCE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(ActorDataV03.NativeFieldInfoPtr_ACTOR_MOVE_TOLERANCE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ActorDataV03.NativeFieldInfoPtr_ACTOR_MOVE_TOLERANCE, (void*)(&value));
			}
		}

		// Token: 0x04008D7B RID: 36219
		private static readonly IntPtr NativeFieldInfoPtr_ActorId;

		// Token: 0x04008D7C RID: 36220
		private static readonly IntPtr NativeFieldInfoPtr_Pos;

		// Token: 0x04008D7D RID: 36221
		private static readonly IntPtr NativeFieldInfoPtr_Rot;

		// Token: 0x04008D7E RID: 36222
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x04008D7F RID: 36223
		private static readonly IntPtr NativeFieldInfoPtr_Emotions;

		// Token: 0x04008D80 RID: 36224
		private static readonly IntPtr NativeFieldInfoPtr_TransformTime;

		// Token: 0x04008D81 RID: 36225
		private static readonly IntPtr NativeFieldInfoPtr_ReproduceTime;

		// Token: 0x04008D82 RID: 36226
		private static readonly IntPtr NativeFieldInfoPtr_DestroyTime;

		// Token: 0x04008D83 RID: 36227
		private static readonly IntPtr NativeFieldInfoPtr_CycleData;

		// Token: 0x04008D84 RID: 36228
		private static readonly IntPtr NativeFieldInfoPtr_DisabledAtTime;

		// Token: 0x04008D85 RID: 36229
		private static readonly IntPtr NativeFieldInfoPtr_IsFeral;

		// Token: 0x04008D86 RID: 36230
		private static readonly IntPtr NativeFieldInfoPtr_Fashions;

		// Token: 0x04008D87 RID: 36231
		private static readonly IntPtr NativeFieldInfoPtr_IsGlitch;

		// Token: 0x04008D88 RID: 36232
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x04008D89 RID: 36233
		private static readonly IntPtr NativeFieldInfoPtr_IsStatue;

		// Token: 0x04008D8A RID: 36234
		private static readonly IntPtr NativeFieldInfoPtr_IsSleeping;

		// Token: 0x04008D8B RID: 36235
		private static readonly IntPtr NativeFieldInfoPtr_ReferencedActorId;

		// Token: 0x04008D8C RID: 36236
		private static readonly IntPtr NativeFieldInfoPtr_LastSlimeEmotionsUpdateTime;

		// Token: 0x04008D8D RID: 36237
		private static readonly IntPtr NativeFieldInfoPtr_StatusEffects;

		// Token: 0x04008D8E RID: 36238
		private static readonly IntPtr NativeFieldInfoPtr_PrismaActorData;

		// Token: 0x04008D8F RID: 36239
		private static readonly IntPtr NativeFieldInfoPtr_IsRadiant;

		// Token: 0x04008D90 RID: 36240
		private static readonly IntPtr NativeFieldInfoPtr_RadiantTypeId;

		// Token: 0x04008D91 RID: 36241
		private static readonly IntPtr NativeFieldInfoPtr_ACTOR_MOVE_TOLERANCE;

		// Token: 0x04008D92 RID: 36242
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008D93 RID: 36243
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008D94 RID: 36244
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04008D95 RID: 36245
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorDataV02_0;

		// Token: 0x04008D96 RID: 36246
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008D97 RID: 36247
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008D98 RID: 36248
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ActorDataV03_ActorDataV03_Boolean_0;

		// Token: 0x04008D99 RID: 36249
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Final_Void_ActorDataV02_0;

		// Token: 0x02001680 RID: 5760
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.ActorDataV03+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017E9C RID: 97948 RVA: 0x005A23D8 File Offset: 0x005A05D8
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ActorDataV03.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ActorDataV03>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActorDataV03.__c>.NativeClassPtr);
				ActorDataV03.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03.__c>.NativeClassPtr, "<>9");
				ActorDataV03.__c.NativeFieldInfoPtr___9__29_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03.__c>.NativeClassPtr, "<>9__29_0");
				ActorDataV03.__c.NativeFieldInfoPtr___9__30_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03.__c>.NativeClassPtr, "<>9__30_0");
				ActorDataV03.__c.NativeFieldInfoPtr___9__31_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV03.__c>.NativeClassPtr, "<>9__31_0");
				ActorDataV03.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV03.__c>.NativeClassPtr, 100689407);
				ActorDataV03.__c.NativeMethodInfoPtr__LoadData_b__29_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV03.__c>.NativeClassPtr, 100689408);
				ActorDataV03.__c.NativeMethodInfoPtr__WriteData_b__30_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV03.__c>.NativeClassPtr, 100689409);
				ActorDataV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__31_0_Internal_Void_StatusEffectV01_StatusEffectV01_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV03.__c>.NativeClassPtr, 100689410);
			}

			// Token: 0x06017E9D RID: 97949 RVA: 0x005A24A4 File Offset: 0x005A06A4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActorDataV03.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV03.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017E9E RID: 97950 RVA: 0x005A24E0 File Offset: 0x005A06E0
			[CallerCount(0)]
			public unsafe int _LoadData_b__29_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV03.__c.NativeMethodInfoPtr__LoadData_b__29_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017E9F RID: 97951 RVA: 0x005A252C File Offset: 0x005A072C
			[CallerCount(0)]
			public unsafe int _WriteData_b__30_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV03.__c.NativeMethodInfoPtr__WriteData_b__30_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017EA0 RID: 97952 RVA: 0x005A2578 File Offset: 0x005A0778
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__31_0(StatusEffectV01 a, StatusEffectV01 b, string m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__31_0_Internal_Void_StatusEffectV01_StatusEffectV01_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017EA1 RID: 97953 RVA: 0x000CA603 File Offset: 0x000C8803
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AAB RID: 31403
			// (get) Token: 0x06017EA2 RID: 97954 RVA: 0x005A25E0 File Offset: 0x005A07E0
			// (set) Token: 0x06017EA3 RID: 97955 RVA: 0x000CA60C File Offset: 0x000C880C
			public unsafe static ActorDataV03.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorDataV03.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ActorDataV03.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorDataV03.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AAC RID: 31404
			// (get) Token: 0x06017EA4 RID: 97956 RVA: 0x005A2608 File Offset: 0x005A0808
			// (set) Token: 0x06017EA5 RID: 97957 RVA: 0x000CA61E File Offset: 0x000C881E
			public unsafe static Func<int, int> __9__29_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorDataV03.__c.NativeFieldInfoPtr___9__29_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorDataV03.__c.NativeFieldInfoPtr___9__29_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AAD RID: 31405
			// (get) Token: 0x06017EA6 RID: 97958 RVA: 0x005A2630 File Offset: 0x005A0830
			// (set) Token: 0x06017EA7 RID: 97959 RVA: 0x000CA630 File Offset: 0x000C8830
			public unsafe static Func<int, int> __9__30_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorDataV03.__c.NativeFieldInfoPtr___9__30_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorDataV03.__c.NativeFieldInfoPtr___9__30_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AAE RID: 31406
			// (get) Token: 0x06017EA8 RID: 97960 RVA: 0x005A2658 File Offset: 0x005A0858
			// (set) Token: 0x06017EA9 RID: 97961 RVA: 0x000CA642 File Offset: 0x000C8842
			public unsafe static Action<StatusEffectV01, StatusEffectV01, string> __9__31_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorDataV03.__c.NativeFieldInfoPtr___9__31_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<StatusEffectV01, StatusEffectV01, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorDataV03.__c.NativeFieldInfoPtr___9__31_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F79D RID: 63389
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F79E RID: 63390
			private static readonly IntPtr NativeFieldInfoPtr___9__29_0;

			// Token: 0x0400F79F RID: 63391
			private static readonly IntPtr NativeFieldInfoPtr___9__30_0;

			// Token: 0x0400F7A0 RID: 63392
			private static readonly IntPtr NativeFieldInfoPtr___9__31_0;

			// Token: 0x0400F7A1 RID: 63393
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F7A2 RID: 63394
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_0_Internal_Int32_Int32_0;

			// Token: 0x0400F7A3 RID: 63395
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_0_Internal_Int32_Int32_0;

			// Token: 0x0400F7A4 RID: 63396
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__31_0_Internal_Void_StatusEffectV01_StatusEffectV01_String_0;
		}
	}
}
