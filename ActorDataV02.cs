using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A6A RID: 2666
	public class ActorDataV02 : VersionedPersistedDataSet<ActorDataV01>
	{
		// Token: 0x0600D8CD RID: 55501 RVA: 0x0039B444 File Offset: 0x00399644
		// Note: this type is marked as 'beforefieldinit'.
		static ActorDataV02()
		{
			Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ActorDataV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr);
			ActorDataV02.NativeFieldInfoPtr_ActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "ActorId");
			ActorDataV02.NativeFieldInfoPtr_Pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "Pos");
			ActorDataV02.NativeFieldInfoPtr_Rot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "Rot");
			ActorDataV02.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "TypeId");
			ActorDataV02.NativeFieldInfoPtr_Emotions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "Emotions");
			ActorDataV02.NativeFieldInfoPtr_TransformTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "TransformTime");
			ActorDataV02.NativeFieldInfoPtr_ReproduceTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "ReproduceTime");
			ActorDataV02.NativeFieldInfoPtr_DestroyTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "DestroyTime");
			ActorDataV02.NativeFieldInfoPtr_CycleData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "CycleData");
			ActorDataV02.NativeFieldInfoPtr_DisabledAtTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "DisabledAtTime");
			ActorDataV02.NativeFieldInfoPtr_IsFeral = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "IsFeral");
			ActorDataV02.NativeFieldInfoPtr_Fashions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "Fashions");
			ActorDataV02.NativeFieldInfoPtr_IsGlitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "IsGlitch");
			ActorDataV02.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "SceneGroup");
			ActorDataV02.NativeFieldInfoPtr_IsStatue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "IsStatue");
			ActorDataV02.NativeFieldInfoPtr_IsSleeping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "IsSleeping");
			ActorDataV02.NativeFieldInfoPtr_ReferencedActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "ReferencedActorId");
			ActorDataV02.NativeFieldInfoPtr_LastSlimeEmotionsUpdateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "LastSlimeEmotionsUpdateTime");
			ActorDataV02.NativeFieldInfoPtr_StatusEffects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "StatusEffects");
			ActorDataV02.NativeFieldInfoPtr_PrismaActorData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "PrismaActorData");
			ActorDataV02.NativeFieldInfoPtr_ACTOR_MOVE_TOLERANCE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "ACTOR_MOVE_TOLERANCE");
			ActorDataV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, 100689385);
			ActorDataV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, 100689386);
			ActorDataV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, 100689387);
			ActorDataV02.NativeMethodInfoPtr__ctor_Public_Void_ActorDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, 100689388);
			ActorDataV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, 100689389);
			ActorDataV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, 100689390);
			ActorDataV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ActorDataV02_ActorDataV02_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, 100689391);
			ActorDataV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Final_Void_ActorDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, 100689392);
		}

		// Token: 0x170044B2 RID: 17586
		// (get) Token: 0x0600D8CE RID: 55502 RVA: 0x0039B6B8 File Offset: 0x003998B8
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261219, XrefRangeEnd = 261221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorDataV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170044B3 RID: 17587
		// (get) Token: 0x0600D8CF RID: 55503 RVA: 0x0039B6FC File Offset: 0x003998FC
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorDataV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600D8D0 RID: 55504 RVA: 0x0039B744 File Offset: 0x00399944
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261221, XrefRangeEnd = 261243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorDataV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D8D1 RID: 55505 RVA: 0x0039B780 File Offset: 0x00399980
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 261265, RefRangeEnd = 261266, XrefRangeStart = 261243, XrefRangeEnd = 261265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorDataV02(ActorDataV01 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV02.NativeMethodInfoPtr__ctor_Public_Void_ActorDataV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D8D2 RID: 55506 RVA: 0x0039B7CC File Offset: 0x003999CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261266, XrefRangeEnd = 261319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorDataV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D8D3 RID: 55507 RVA: 0x0039B81C File Offset: 0x00399A1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261319, XrefRangeEnd = 261347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorDataV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D8D4 RID: 55508 RVA: 0x0039B86C File Offset: 0x00399A6C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 261380, RefRangeEnd = 261384, XrefRangeStart = 261347, XrefRangeEnd = 261380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(ActorDataV02 expected, ActorDataV02 actual, bool allowActorMovement = false)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowActorMovement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ActorDataV02_ActorDataV02_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D8D5 RID: 55509 RVA: 0x0039B8C4 File Offset: 0x00399AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261384, XrefRangeEnd = 261400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(ActorDataV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Final_Void_ActorDataV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D8D6 RID: 55510 RVA: 0x00073B13 File Offset: 0x00071D13
		public ActorDataV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700449D RID: 17565
		// (get) Token: 0x0600D8D7 RID: 55511 RVA: 0x0039B908 File Offset: 0x00399B08
		// (set) Token: 0x0600D8D8 RID: 55512 RVA: 0x00073B1C File Offset: 0x00071D1C
		public unsafe long ActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_ActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_ActorId)) = value;
			}
		}

		// Token: 0x1700449E RID: 17566
		// (get) Token: 0x0600D8D9 RID: 55513 RVA: 0x0039B930 File Offset: 0x00399B30
		// (set) Token: 0x0600D8DA RID: 55514 RVA: 0x00073B37 File Offset: 0x00071D37
		public unsafe Vector3V01 Pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_Pos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_Pos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700449F RID: 17567
		// (get) Token: 0x0600D8DB RID: 55515 RVA: 0x0039B960 File Offset: 0x00399B60
		// (set) Token: 0x0600D8DC RID: 55516 RVA: 0x00073B56 File Offset: 0x00071D56
		public unsafe Vector3V01 Rot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_Rot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_Rot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044A0 RID: 17568
		// (get) Token: 0x0600D8DD RID: 55517 RVA: 0x0039B990 File Offset: 0x00399B90
		// (set) Token: 0x0600D8DE RID: 55518 RVA: 0x00073B75 File Offset: 0x00071D75
		public unsafe int TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x170044A1 RID: 17569
		// (get) Token: 0x0600D8DF RID: 55519 RVA: 0x0039B9B8 File Offset: 0x00399BB8
		// (set) Token: 0x0600D8E0 RID: 55520 RVA: 0x00073B90 File Offset: 0x00071D90
		public unsafe SlimeEmotionDataV01 Emotions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_Emotions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimeEmotionDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_Emotions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044A2 RID: 17570
		// (get) Token: 0x0600D8E1 RID: 55521 RVA: 0x0039B9E8 File Offset: 0x00399BE8
		// (set) Token: 0x0600D8E2 RID: 55522 RVA: 0x00073BAF File Offset: 0x00071DAF
		public unsafe double TransformTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_TransformTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_TransformTime)) = value;
			}
		}

		// Token: 0x170044A3 RID: 17571
		// (get) Token: 0x0600D8E3 RID: 55523 RVA: 0x0039BA10 File Offset: 0x00399C10
		// (set) Token: 0x0600D8E4 RID: 55524 RVA: 0x00073BCA File Offset: 0x00071DCA
		public unsafe double ReproduceTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_ReproduceTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_ReproduceTime)) = value;
			}
		}

		// Token: 0x170044A4 RID: 17572
		// (get) Token: 0x0600D8E5 RID: 55525 RVA: 0x0039BA38 File Offset: 0x00399C38
		// (set) Token: 0x0600D8E6 RID: 55526 RVA: 0x00073BE5 File Offset: 0x00071DE5
		public unsafe double DestroyTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_DestroyTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_DestroyTime)) = value;
			}
		}

		// Token: 0x170044A5 RID: 17573
		// (get) Token: 0x0600D8E7 RID: 55527 RVA: 0x0039BA60 File Offset: 0x00399C60
		// (set) Token: 0x0600D8E8 RID: 55528 RVA: 0x00073C00 File Offset: 0x00071E00
		public unsafe ResourceCycleDataV01 CycleData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_CycleData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceCycleDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_CycleData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044A6 RID: 17574
		// (get) Token: 0x0600D8E9 RID: 55529 RVA: 0x0039BA90 File Offset: 0x00399C90
		// (set) Token: 0x0600D8EA RID: 55530 RVA: 0x00073C1F File Offset: 0x00071E1F
		public Nullable<double> DisabledAtTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_DisabledAtTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_DisabledAtTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170044A7 RID: 17575
		// (get) Token: 0x0600D8EB RID: 55531 RVA: 0x0039BAC0 File Offset: 0x00399CC0
		// (set) Token: 0x0600D8EC RID: 55532 RVA: 0x00073C4D File Offset: 0x00071E4D
		public unsafe bool IsFeral
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_IsFeral);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_IsFeral)) = value;
			}
		}

		// Token: 0x170044A8 RID: 17576
		// (get) Token: 0x0600D8ED RID: 55533 RVA: 0x0039BAE8 File Offset: 0x00399CE8
		// (set) Token: 0x0600D8EE RID: 55534 RVA: 0x00073C68 File Offset: 0x00071E68
		public unsafe List<int> Fashions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_Fashions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_Fashions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044A9 RID: 17577
		// (get) Token: 0x0600D8EF RID: 55535 RVA: 0x0039BB18 File Offset: 0x00399D18
		// (set) Token: 0x0600D8F0 RID: 55536 RVA: 0x00073C87 File Offset: 0x00071E87
		public unsafe bool IsGlitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_IsGlitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_IsGlitch)) = value;
			}
		}

		// Token: 0x170044AA RID: 17578
		// (get) Token: 0x0600D8F1 RID: 55537 RVA: 0x0039BB40 File Offset: 0x00399D40
		// (set) Token: 0x0600D8F2 RID: 55538 RVA: 0x00073CA2 File Offset: 0x00071EA2
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x170044AB RID: 17579
		// (get) Token: 0x0600D8F3 RID: 55539 RVA: 0x0039BB68 File Offset: 0x00399D68
		// (set) Token: 0x0600D8F4 RID: 55540 RVA: 0x00073CBD File Offset: 0x00071EBD
		public unsafe bool IsStatue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_IsStatue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_IsStatue)) = value;
			}
		}

		// Token: 0x170044AC RID: 17580
		// (get) Token: 0x0600D8F5 RID: 55541 RVA: 0x0039BB90 File Offset: 0x00399D90
		// (set) Token: 0x0600D8F6 RID: 55542 RVA: 0x00073CD8 File Offset: 0x00071ED8
		public unsafe bool IsSleeping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_IsSleeping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_IsSleeping)) = value;
			}
		}

		// Token: 0x170044AD RID: 17581
		// (get) Token: 0x0600D8F7 RID: 55543 RVA: 0x0039BBB8 File Offset: 0x00399DB8
		// (set) Token: 0x0600D8F8 RID: 55544 RVA: 0x00073CF3 File Offset: 0x00071EF3
		public unsafe long ReferencedActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_ReferencedActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_ReferencedActorId)) = value;
			}
		}

		// Token: 0x170044AE RID: 17582
		// (get) Token: 0x0600D8F9 RID: 55545 RVA: 0x0039BBE0 File Offset: 0x00399DE0
		// (set) Token: 0x0600D8FA RID: 55546 RVA: 0x00073D0E File Offset: 0x00071F0E
		public unsafe double LastSlimeEmotionsUpdateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_LastSlimeEmotionsUpdateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_LastSlimeEmotionsUpdateTime)) = value;
			}
		}

		// Token: 0x170044AF RID: 17583
		// (get) Token: 0x0600D8FB RID: 55547 RVA: 0x0039BC08 File Offset: 0x00399E08
		// (set) Token: 0x0600D8FC RID: 55548 RVA: 0x00073D29 File Offset: 0x00071F29
		public unsafe List<StatusEffectV01> StatusEffects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_StatusEffects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StatusEffectV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_StatusEffects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044B0 RID: 17584
		// (get) Token: 0x0600D8FD RID: 55549 RVA: 0x0039BC38 File Offset: 0x00399E38
		// (set) Token: 0x0600D8FE RID: 55550 RVA: 0x00073D48 File Offset: 0x00071F48
		public unsafe PrismaActorDataV01 PrismaActorData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_PrismaActorData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PrismaActorDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV02.NativeFieldInfoPtr_PrismaActorData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044B1 RID: 17585
		// (get) Token: 0x0600D8FF RID: 55551 RVA: 0x0039BC68 File Offset: 0x00399E68
		// (set) Token: 0x0600D900 RID: 55552 RVA: 0x00073D67 File Offset: 0x00071F67
		public unsafe static float ACTOR_MOVE_TOLERANCE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(ActorDataV02.NativeFieldInfoPtr_ACTOR_MOVE_TOLERANCE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ActorDataV02.NativeFieldInfoPtr_ACTOR_MOVE_TOLERANCE, (void*)(&value));
			}
		}

		// Token: 0x04008D5E RID: 36190
		private static readonly IntPtr NativeFieldInfoPtr_ActorId;

		// Token: 0x04008D5F RID: 36191
		private static readonly IntPtr NativeFieldInfoPtr_Pos;

		// Token: 0x04008D60 RID: 36192
		private static readonly IntPtr NativeFieldInfoPtr_Rot;

		// Token: 0x04008D61 RID: 36193
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x04008D62 RID: 36194
		private static readonly IntPtr NativeFieldInfoPtr_Emotions;

		// Token: 0x04008D63 RID: 36195
		private static readonly IntPtr NativeFieldInfoPtr_TransformTime;

		// Token: 0x04008D64 RID: 36196
		private static readonly IntPtr NativeFieldInfoPtr_ReproduceTime;

		// Token: 0x04008D65 RID: 36197
		private static readonly IntPtr NativeFieldInfoPtr_DestroyTime;

		// Token: 0x04008D66 RID: 36198
		private static readonly IntPtr NativeFieldInfoPtr_CycleData;

		// Token: 0x04008D67 RID: 36199
		private static readonly IntPtr NativeFieldInfoPtr_DisabledAtTime;

		// Token: 0x04008D68 RID: 36200
		private static readonly IntPtr NativeFieldInfoPtr_IsFeral;

		// Token: 0x04008D69 RID: 36201
		private static readonly IntPtr NativeFieldInfoPtr_Fashions;

		// Token: 0x04008D6A RID: 36202
		private static readonly IntPtr NativeFieldInfoPtr_IsGlitch;

		// Token: 0x04008D6B RID: 36203
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x04008D6C RID: 36204
		private static readonly IntPtr NativeFieldInfoPtr_IsStatue;

		// Token: 0x04008D6D RID: 36205
		private static readonly IntPtr NativeFieldInfoPtr_IsSleeping;

		// Token: 0x04008D6E RID: 36206
		private static readonly IntPtr NativeFieldInfoPtr_ReferencedActorId;

		// Token: 0x04008D6F RID: 36207
		private static readonly IntPtr NativeFieldInfoPtr_LastSlimeEmotionsUpdateTime;

		// Token: 0x04008D70 RID: 36208
		private static readonly IntPtr NativeFieldInfoPtr_StatusEffects;

		// Token: 0x04008D71 RID: 36209
		private static readonly IntPtr NativeFieldInfoPtr_PrismaActorData;

		// Token: 0x04008D72 RID: 36210
		private static readonly IntPtr NativeFieldInfoPtr_ACTOR_MOVE_TOLERANCE;

		// Token: 0x04008D73 RID: 36211
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008D74 RID: 36212
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008D75 RID: 36213
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04008D76 RID: 36214
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorDataV01_0;

		// Token: 0x04008D77 RID: 36215
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008D78 RID: 36216
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008D79 RID: 36217
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ActorDataV02_ActorDataV02_Boolean_0;

		// Token: 0x04008D7A RID: 36218
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Final_Void_ActorDataV01_0;

		// Token: 0x0200167F RID: 5759
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.ActorDataV02+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017E8E RID: 97934 RVA: 0x005A2130 File Offset: 0x005A0330
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ActorDataV02.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ActorDataV02>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActorDataV02.__c>.NativeClassPtr);
				ActorDataV02.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02.__c>.NativeClassPtr, "<>9");
				ActorDataV02.__c.NativeFieldInfoPtr___9__27_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02.__c>.NativeClassPtr, "<>9__27_0");
				ActorDataV02.__c.NativeFieldInfoPtr___9__28_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02.__c>.NativeClassPtr, "<>9__28_0");
				ActorDataV02.__c.NativeFieldInfoPtr___9__29_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV02.__c>.NativeClassPtr, "<>9__29_0");
				ActorDataV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV02.__c>.NativeClassPtr, 100689394);
				ActorDataV02.__c.NativeMethodInfoPtr__LoadData_b__27_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV02.__c>.NativeClassPtr, 100689395);
				ActorDataV02.__c.NativeMethodInfoPtr__WriteData_b__28_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV02.__c>.NativeClassPtr, 100689396);
				ActorDataV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_0_Internal_Void_StatusEffectV01_StatusEffectV01_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV02.__c>.NativeClassPtr, 100689397);
			}

			// Token: 0x06017E8F RID: 97935 RVA: 0x005A21FC File Offset: 0x005A03FC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActorDataV02.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017E90 RID: 97936 RVA: 0x005A2238 File Offset: 0x005A0438
			[CallerCount(0)]
			public unsafe int _LoadData_b__27_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV02.__c.NativeMethodInfoPtr__LoadData_b__27_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017E91 RID: 97937 RVA: 0x005A2284 File Offset: 0x005A0484
			[CallerCount(0)]
			public unsafe int _WriteData_b__28_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV02.__c.NativeMethodInfoPtr__WriteData_b__28_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017E92 RID: 97938 RVA: 0x005A22D0 File Offset: 0x005A04D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__29_0(StatusEffectV01 a, StatusEffectV01 b, string m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_0_Internal_Void_StatusEffectV01_StatusEffectV01_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017E93 RID: 97939 RVA: 0x000CA5B2 File Offset: 0x000C87B2
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AA7 RID: 31399
			// (get) Token: 0x06017E94 RID: 97940 RVA: 0x005A2338 File Offset: 0x005A0538
			// (set) Token: 0x06017E95 RID: 97941 RVA: 0x000CA5BB File Offset: 0x000C87BB
			public unsafe static ActorDataV02.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorDataV02.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ActorDataV02.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorDataV02.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AA8 RID: 31400
			// (get) Token: 0x06017E96 RID: 97942 RVA: 0x005A2360 File Offset: 0x005A0560
			// (set) Token: 0x06017E97 RID: 97943 RVA: 0x000CA5CD File Offset: 0x000C87CD
			public unsafe static Func<int, int> __9__27_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorDataV02.__c.NativeFieldInfoPtr___9__27_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorDataV02.__c.NativeFieldInfoPtr___9__27_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AA9 RID: 31401
			// (get) Token: 0x06017E98 RID: 97944 RVA: 0x005A2388 File Offset: 0x005A0588
			// (set) Token: 0x06017E99 RID: 97945 RVA: 0x000CA5DF File Offset: 0x000C87DF
			public unsafe static Func<int, int> __9__28_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorDataV02.__c.NativeFieldInfoPtr___9__28_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorDataV02.__c.NativeFieldInfoPtr___9__28_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AAA RID: 31402
			// (get) Token: 0x06017E9A RID: 97946 RVA: 0x005A23B0 File Offset: 0x005A05B0
			// (set) Token: 0x06017E9B RID: 97947 RVA: 0x000CA5F1 File Offset: 0x000C87F1
			public unsafe static Action<StatusEffectV01, StatusEffectV01, string> __9__29_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorDataV02.__c.NativeFieldInfoPtr___9__29_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<StatusEffectV01, StatusEffectV01, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorDataV02.__c.NativeFieldInfoPtr___9__29_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F795 RID: 63381
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F796 RID: 63382
			private static readonly IntPtr NativeFieldInfoPtr___9__27_0;

			// Token: 0x0400F797 RID: 63383
			private static readonly IntPtr NativeFieldInfoPtr___9__28_0;

			// Token: 0x0400F798 RID: 63384
			private static readonly IntPtr NativeFieldInfoPtr___9__29_0;

			// Token: 0x0400F799 RID: 63385
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F79A RID: 63386
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_0_Internal_Int32_Int32_0;

			// Token: 0x0400F79B RID: 63387
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_0_Internal_Int32_Int32_0;

			// Token: 0x0400F79C RID: 63388
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__29_0_Internal_Void_StatusEffectV01_StatusEffectV01_String_0;
		}
	}
}
