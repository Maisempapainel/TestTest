using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A69 RID: 2665
	public class ActorDataV01 : PersistedDataSet
	{
		// Token: 0x0600D89F RID: 55455 RVA: 0x0039AD3C File Offset: 0x00398F3C
		// Note: this type is marked as 'beforefieldinit'.
		static ActorDataV01()
		{
			Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ActorDataV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr);
			ActorDataV01.NativeFieldInfoPtr_ActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "ActorId");
			ActorDataV01.NativeFieldInfoPtr_Pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "Pos");
			ActorDataV01.NativeFieldInfoPtr_Rot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "Rot");
			ActorDataV01.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "TypeId");
			ActorDataV01.NativeFieldInfoPtr_Emotions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "Emotions");
			ActorDataV01.NativeFieldInfoPtr_TransformTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "TransformTime");
			ActorDataV01.NativeFieldInfoPtr_ReproduceTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "ReproduceTime");
			ActorDataV01.NativeFieldInfoPtr_DestroyTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "DestroyTime");
			ActorDataV01.NativeFieldInfoPtr_CycleData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "CycleData");
			ActorDataV01.NativeFieldInfoPtr_DisabledAtTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "DisabledAtTime");
			ActorDataV01.NativeFieldInfoPtr_IsFeral = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "IsFeral");
			ActorDataV01.NativeFieldInfoPtr_Fashions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "Fashions");
			ActorDataV01.NativeFieldInfoPtr_IsGlitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "IsGlitch");
			ActorDataV01.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "SceneGroup");
			ActorDataV01.NativeFieldInfoPtr_IsStatue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "IsStatue");
			ActorDataV01.NativeFieldInfoPtr_ReferencedActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "ReferencedActorId");
			ActorDataV01.NativeFieldInfoPtr_LastUpdateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "LastUpdateTime");
			ActorDataV01.NativeFieldInfoPtr_StatusEffects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "StatusEffects");
			ActorDataV01.NativeFieldInfoPtr_ACTOR_MOVE_TOLERANCE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "ACTOR_MOVE_TOLERANCE");
			ActorDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, 100689374);
			ActorDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, 100689375);
			ActorDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, 100689376);
			ActorDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, 100689377);
			ActorDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ActorDataV01_ActorDataV01_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, 100689378);
			ActorDataV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, 100689379);
		}

		// Token: 0x1700449B RID: 17563
		// (get) Token: 0x0600D8A0 RID: 55456 RVA: 0x0039AF60 File Offset: 0x00399160
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261092, XrefRangeEnd = 261094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700449C RID: 17564
		// (get) Token: 0x0600D8A1 RID: 55457 RVA: 0x0039AFA4 File Offset: 0x003991A4
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600D8A2 RID: 55458 RVA: 0x0039AFEC File Offset: 0x003991EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261094, XrefRangeEnd = 261142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D8A3 RID: 55459 RVA: 0x0039B03C File Offset: 0x0039923C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261142, XrefRangeEnd = 261169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D8A4 RID: 55460 RVA: 0x0039B08C File Offset: 0x0039928C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 261200, RefRangeEnd = 261204, XrefRangeStart = 261169, XrefRangeEnd = 261200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(ActorDataV01 expected, ActorDataV01 actual, bool allowActorMovement = false)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowActorMovement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ActorDataV01_ActorDataV01_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D8A5 RID: 55461 RVA: 0x0039B0E4 File Offset: 0x003992E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261204, XrefRangeEnd = 261219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorDataV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D8A6 RID: 55462 RVA: 0x000738EB File Offset: 0x00071AEB
		public ActorDataV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004488 RID: 17544
		// (get) Token: 0x0600D8A7 RID: 55463 RVA: 0x0039B120 File Offset: 0x00399320
		// (set) Token: 0x0600D8A8 RID: 55464 RVA: 0x000738F4 File Offset: 0x00071AF4
		public unsafe long ActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_ActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_ActorId)) = value;
			}
		}

		// Token: 0x17004489 RID: 17545
		// (get) Token: 0x0600D8A9 RID: 55465 RVA: 0x0039B148 File Offset: 0x00399348
		// (set) Token: 0x0600D8AA RID: 55466 RVA: 0x0007390F File Offset: 0x00071B0F
		public unsafe Vector3V01 Pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_Pos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_Pos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700448A RID: 17546
		// (get) Token: 0x0600D8AB RID: 55467 RVA: 0x0039B178 File Offset: 0x00399378
		// (set) Token: 0x0600D8AC RID: 55468 RVA: 0x0007392E File Offset: 0x00071B2E
		public unsafe Vector3V01 Rot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_Rot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_Rot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700448B RID: 17547
		// (get) Token: 0x0600D8AD RID: 55469 RVA: 0x0039B1A8 File Offset: 0x003993A8
		// (set) Token: 0x0600D8AE RID: 55470 RVA: 0x0007394D File Offset: 0x00071B4D
		public unsafe int TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x1700448C RID: 17548
		// (get) Token: 0x0600D8AF RID: 55471 RVA: 0x0039B1D0 File Offset: 0x003993D0
		// (set) Token: 0x0600D8B0 RID: 55472 RVA: 0x00073968 File Offset: 0x00071B68
		public unsafe SlimeEmotionDataV01 Emotions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_Emotions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimeEmotionDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_Emotions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700448D RID: 17549
		// (get) Token: 0x0600D8B1 RID: 55473 RVA: 0x0039B200 File Offset: 0x00399400
		// (set) Token: 0x0600D8B2 RID: 55474 RVA: 0x00073987 File Offset: 0x00071B87
		public unsafe double TransformTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_TransformTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_TransformTime)) = value;
			}
		}

		// Token: 0x1700448E RID: 17550
		// (get) Token: 0x0600D8B3 RID: 55475 RVA: 0x0039B228 File Offset: 0x00399428
		// (set) Token: 0x0600D8B4 RID: 55476 RVA: 0x000739A2 File Offset: 0x00071BA2
		public unsafe double ReproduceTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_ReproduceTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_ReproduceTime)) = value;
			}
		}

		// Token: 0x1700448F RID: 17551
		// (get) Token: 0x0600D8B5 RID: 55477 RVA: 0x0039B250 File Offset: 0x00399450
		// (set) Token: 0x0600D8B6 RID: 55478 RVA: 0x000739BD File Offset: 0x00071BBD
		public unsafe double DestroyTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_DestroyTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_DestroyTime)) = value;
			}
		}

		// Token: 0x17004490 RID: 17552
		// (get) Token: 0x0600D8B7 RID: 55479 RVA: 0x0039B278 File Offset: 0x00399478
		// (set) Token: 0x0600D8B8 RID: 55480 RVA: 0x000739D8 File Offset: 0x00071BD8
		public unsafe ResourceCycleDataV01 CycleData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_CycleData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceCycleDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_CycleData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004491 RID: 17553
		// (get) Token: 0x0600D8B9 RID: 55481 RVA: 0x0039B2A8 File Offset: 0x003994A8
		// (set) Token: 0x0600D8BA RID: 55482 RVA: 0x000739F7 File Offset: 0x00071BF7
		public Nullable<double> DisabledAtTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_DisabledAtTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_DisabledAtTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17004492 RID: 17554
		// (get) Token: 0x0600D8BB RID: 55483 RVA: 0x0039B2D8 File Offset: 0x003994D8
		// (set) Token: 0x0600D8BC RID: 55484 RVA: 0x00073A25 File Offset: 0x00071C25
		public unsafe bool IsFeral
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_IsFeral);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_IsFeral)) = value;
			}
		}

		// Token: 0x17004493 RID: 17555
		// (get) Token: 0x0600D8BD RID: 55485 RVA: 0x0039B300 File Offset: 0x00399500
		// (set) Token: 0x0600D8BE RID: 55486 RVA: 0x00073A40 File Offset: 0x00071C40
		public unsafe List<int> Fashions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_Fashions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_Fashions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004494 RID: 17556
		// (get) Token: 0x0600D8BF RID: 55487 RVA: 0x0039B330 File Offset: 0x00399530
		// (set) Token: 0x0600D8C0 RID: 55488 RVA: 0x00073A5F File Offset: 0x00071C5F
		public unsafe bool IsGlitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_IsGlitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_IsGlitch)) = value;
			}
		}

		// Token: 0x17004495 RID: 17557
		// (get) Token: 0x0600D8C1 RID: 55489 RVA: 0x0039B358 File Offset: 0x00399558
		// (set) Token: 0x0600D8C2 RID: 55490 RVA: 0x00073A7A File Offset: 0x00071C7A
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x17004496 RID: 17558
		// (get) Token: 0x0600D8C3 RID: 55491 RVA: 0x0039B380 File Offset: 0x00399580
		// (set) Token: 0x0600D8C4 RID: 55492 RVA: 0x00073A95 File Offset: 0x00071C95
		public unsafe bool IsStatue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_IsStatue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_IsStatue)) = value;
			}
		}

		// Token: 0x17004497 RID: 17559
		// (get) Token: 0x0600D8C5 RID: 55493 RVA: 0x0039B3A8 File Offset: 0x003995A8
		// (set) Token: 0x0600D8C6 RID: 55494 RVA: 0x00073AB0 File Offset: 0x00071CB0
		public unsafe long ReferencedActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_ReferencedActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_ReferencedActorId)) = value;
			}
		}

		// Token: 0x17004498 RID: 17560
		// (get) Token: 0x0600D8C7 RID: 55495 RVA: 0x0039B3D0 File Offset: 0x003995D0
		// (set) Token: 0x0600D8C8 RID: 55496 RVA: 0x00073ACB File Offset: 0x00071CCB
		public unsafe double LastUpdateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_LastUpdateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_LastUpdateTime)) = value;
			}
		}

		// Token: 0x17004499 RID: 17561
		// (get) Token: 0x0600D8C9 RID: 55497 RVA: 0x0039B3F8 File Offset: 0x003995F8
		// (set) Token: 0x0600D8CA RID: 55498 RVA: 0x00073AE6 File Offset: 0x00071CE6
		public unsafe List<StatusEffectV01> StatusEffects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_StatusEffects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StatusEffectV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV01.NativeFieldInfoPtr_StatusEffects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700449A RID: 17562
		// (get) Token: 0x0600D8CB RID: 55499 RVA: 0x0039B428 File Offset: 0x00399628
		// (set) Token: 0x0600D8CC RID: 55500 RVA: 0x00073B05 File Offset: 0x00071D05
		public unsafe static float ACTOR_MOVE_TOLERANCE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(ActorDataV01.NativeFieldInfoPtr_ACTOR_MOVE_TOLERANCE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ActorDataV01.NativeFieldInfoPtr_ACTOR_MOVE_TOLERANCE, (void*)(&value));
			}
		}

		// Token: 0x04008D45 RID: 36165
		private static readonly IntPtr NativeFieldInfoPtr_ActorId;

		// Token: 0x04008D46 RID: 36166
		private static readonly IntPtr NativeFieldInfoPtr_Pos;

		// Token: 0x04008D47 RID: 36167
		private static readonly IntPtr NativeFieldInfoPtr_Rot;

		// Token: 0x04008D48 RID: 36168
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x04008D49 RID: 36169
		private static readonly IntPtr NativeFieldInfoPtr_Emotions;

		// Token: 0x04008D4A RID: 36170
		private static readonly IntPtr NativeFieldInfoPtr_TransformTime;

		// Token: 0x04008D4B RID: 36171
		private static readonly IntPtr NativeFieldInfoPtr_ReproduceTime;

		// Token: 0x04008D4C RID: 36172
		private static readonly IntPtr NativeFieldInfoPtr_DestroyTime;

		// Token: 0x04008D4D RID: 36173
		private static readonly IntPtr NativeFieldInfoPtr_CycleData;

		// Token: 0x04008D4E RID: 36174
		private static readonly IntPtr NativeFieldInfoPtr_DisabledAtTime;

		// Token: 0x04008D4F RID: 36175
		private static readonly IntPtr NativeFieldInfoPtr_IsFeral;

		// Token: 0x04008D50 RID: 36176
		private static readonly IntPtr NativeFieldInfoPtr_Fashions;

		// Token: 0x04008D51 RID: 36177
		private static readonly IntPtr NativeFieldInfoPtr_IsGlitch;

		// Token: 0x04008D52 RID: 36178
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x04008D53 RID: 36179
		private static readonly IntPtr NativeFieldInfoPtr_IsStatue;

		// Token: 0x04008D54 RID: 36180
		private static readonly IntPtr NativeFieldInfoPtr_ReferencedActorId;

		// Token: 0x04008D55 RID: 36181
		private static readonly IntPtr NativeFieldInfoPtr_LastUpdateTime;

		// Token: 0x04008D56 RID: 36182
		private static readonly IntPtr NativeFieldInfoPtr_StatusEffects;

		// Token: 0x04008D57 RID: 36183
		private static readonly IntPtr NativeFieldInfoPtr_ACTOR_MOVE_TOLERANCE;

		// Token: 0x04008D58 RID: 36184
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008D59 RID: 36185
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008D5A RID: 36186
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008D5B RID: 36187
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008D5C RID: 36188
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ActorDataV01_ActorDataV01_Boolean_0;

		// Token: 0x04008D5D RID: 36189
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200167E RID: 5758
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.ActorDataV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017E80 RID: 97920 RVA: 0x005A1E88 File Offset: 0x005A0088
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ActorDataV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ActorDataV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActorDataV01.__c>.NativeClassPtr);
				ActorDataV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01.__c>.NativeClassPtr, "<>9");
				ActorDataV01.__c.NativeFieldInfoPtr___9__23_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01.__c>.NativeClassPtr, "<>9__23_0");
				ActorDataV01.__c.NativeFieldInfoPtr___9__24_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01.__c>.NativeClassPtr, "<>9__24_0");
				ActorDataV01.__c.NativeFieldInfoPtr___9__25_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV01.__c>.NativeClassPtr, "<>9__25_0");
				ActorDataV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV01.__c>.NativeClassPtr, 100689381);
				ActorDataV01.__c.NativeMethodInfoPtr__LoadData_b__23_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV01.__c>.NativeClassPtr, 100689382);
				ActorDataV01.__c.NativeMethodInfoPtr__WriteData_b__24_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV01.__c>.NativeClassPtr, 100689383);
				ActorDataV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__25_0_Internal_Void_StatusEffectV01_StatusEffectV01_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV01.__c>.NativeClassPtr, 100689384);
			}

			// Token: 0x06017E81 RID: 97921 RVA: 0x005A1F54 File Offset: 0x005A0154
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActorDataV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017E82 RID: 97922 RVA: 0x005A1F90 File Offset: 0x005A0190
			[CallerCount(0)]
			public unsafe int _LoadData_b__23_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV01.__c.NativeMethodInfoPtr__LoadData_b__23_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017E83 RID: 97923 RVA: 0x005A1FDC File Offset: 0x005A01DC
			[CallerCount(0)]
			public unsafe int _WriteData_b__24_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV01.__c.NativeMethodInfoPtr__WriteData_b__24_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017E84 RID: 97924 RVA: 0x005A2028 File Offset: 0x005A0228
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261091, XrefRangeEnd = 261092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__25_0(StatusEffectV01 a, StatusEffectV01 b, string m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__25_0_Internal_Void_StatusEffectV01_StatusEffectV01_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017E85 RID: 97925 RVA: 0x000CA561 File Offset: 0x000C8761
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AA3 RID: 31395
			// (get) Token: 0x06017E86 RID: 97926 RVA: 0x005A2090 File Offset: 0x005A0290
			// (set) Token: 0x06017E87 RID: 97927 RVA: 0x000CA56A File Offset: 0x000C876A
			public unsafe static ActorDataV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorDataV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ActorDataV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorDataV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AA4 RID: 31396
			// (get) Token: 0x06017E88 RID: 97928 RVA: 0x005A20B8 File Offset: 0x005A02B8
			// (set) Token: 0x06017E89 RID: 97929 RVA: 0x000CA57C File Offset: 0x000C877C
			public unsafe static Func<int, int> __9__23_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorDataV01.__c.NativeFieldInfoPtr___9__23_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorDataV01.__c.NativeFieldInfoPtr___9__23_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AA5 RID: 31397
			// (get) Token: 0x06017E8A RID: 97930 RVA: 0x005A20E0 File Offset: 0x005A02E0
			// (set) Token: 0x06017E8B RID: 97931 RVA: 0x000CA58E File Offset: 0x000C878E
			public unsafe static Func<int, int> __9__24_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorDataV01.__c.NativeFieldInfoPtr___9__24_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorDataV01.__c.NativeFieldInfoPtr___9__24_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AA6 RID: 31398
			// (get) Token: 0x06017E8C RID: 97932 RVA: 0x005A2108 File Offset: 0x005A0308
			// (set) Token: 0x06017E8D RID: 97933 RVA: 0x000CA5A0 File Offset: 0x000C87A0
			public unsafe static Action<StatusEffectV01, StatusEffectV01, string> __9__25_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorDataV01.__c.NativeFieldInfoPtr___9__25_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<StatusEffectV01, StatusEffectV01, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorDataV01.__c.NativeFieldInfoPtr___9__25_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F78D RID: 63373
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F78E RID: 63374
			private static readonly IntPtr NativeFieldInfoPtr___9__23_0;

			// Token: 0x0400F78F RID: 63375
			private static readonly IntPtr NativeFieldInfoPtr___9__24_0;

			// Token: 0x0400F790 RID: 63376
			private static readonly IntPtr NativeFieldInfoPtr___9__25_0;

			// Token: 0x0400F791 RID: 63377
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F792 RID: 63378
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__23_0_Internal_Int32_Int32_0;

			// Token: 0x0400F793 RID: 63379
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__24_0_Internal_Int32_Int32_0;

			// Token: 0x0400F794 RID: 63380
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__25_0_Internal_Void_StatusEffectV01_StatusEffectV01_String_0;
		}
	}
}
