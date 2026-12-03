using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A6C RID: 2668
	public class ActorDataV04 : VersionedPersistedDataSet<ActorDataV03>
	{
		// Token: 0x0600D939 RID: 55609 RVA: 0x0039C53C File Offset: 0x0039A73C
		// Note: this type is marked as 'beforefieldinit'.
		static ActorDataV04()
		{
			Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ActorDataV04");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr);
			ActorDataV04.NativeFieldInfoPtr_ActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "ActorId");
			ActorDataV04.NativeFieldInfoPtr_Pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "Pos");
			ActorDataV04.NativeFieldInfoPtr_Rot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "Rot");
			ActorDataV04.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "TypeId");
			ActorDataV04.NativeFieldInfoPtr_Emotions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "Emotions");
			ActorDataV04.NativeFieldInfoPtr_TransformTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "TransformTime");
			ActorDataV04.NativeFieldInfoPtr_ReproduceTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "ReproduceTime");
			ActorDataV04.NativeFieldInfoPtr_DestroyTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "DestroyTime");
			ActorDataV04.NativeFieldInfoPtr_CycleData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "CycleData");
			ActorDataV04.NativeFieldInfoPtr_DisabledAtTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "DisabledAtTime");
			ActorDataV04.NativeFieldInfoPtr_IsFeral = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "IsFeral");
			ActorDataV04.NativeFieldInfoPtr_Fashions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "Fashions");
			ActorDataV04.NativeFieldInfoPtr_IsGlitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "IsGlitch");
			ActorDataV04.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "SceneGroup");
			ActorDataV04.NativeFieldInfoPtr_IsStatue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "IsStatue");
			ActorDataV04.NativeFieldInfoPtr_IsSleeping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "IsSleeping");
			ActorDataV04.NativeFieldInfoPtr_ReferencedActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "ReferencedActorId");
			ActorDataV04.NativeFieldInfoPtr_LastSlimeEmotionsUpdateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "LastSlimeEmotionsUpdateTime");
			ActorDataV04.NativeFieldInfoPtr_StatusEffects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "StatusEffects");
			ActorDataV04.NativeFieldInfoPtr_PrismaActorData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "PrismaActorData");
			ActorDataV04.NativeFieldInfoPtr_IsRadiant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "IsRadiant");
			ActorDataV04.NativeFieldInfoPtr_RadiantTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "RadiantTypeId");
			ActorDataV04.NativeFieldInfoPtr_IsCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "IsCollected");
			ActorDataV04.NativeFieldInfoPtr_ACTOR_MOVE_TOLERANCE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "ACTOR_MOVE_TOLERANCE");
			ActorDataV04.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, 100689411);
			ActorDataV04.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, 100689412);
			ActorDataV04.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, 100689413);
			ActorDataV04.NativeMethodInfoPtr__ctor_Public_Void_ActorDataV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, 100689414);
			ActorDataV04.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, 100689415);
			ActorDataV04.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, 100689416);
			ActorDataV04.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ActorDataV04_ActorDataV04_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, 100689417);
			ActorDataV04.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Final_Void_ActorDataV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, 100689418);
		}

		// Token: 0x170044E5 RID: 17637
		// (get) Token: 0x0600D93A RID: 55610 RVA: 0x0039C7EC File Offset: 0x0039A9EC
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261568, XrefRangeEnd = 261570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorDataV04.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170044E6 RID: 17638
		// (get) Token: 0x0600D93B RID: 55611 RVA: 0x0039C830 File Offset: 0x0039AA30
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorDataV04.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600D93C RID: 55612 RVA: 0x0039C878 File Offset: 0x0039AA78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 261592, RefRangeEnd = 261593, XrefRangeStart = 261570, XrefRangeEnd = 261592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorDataV04() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV04.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D93D RID: 55613 RVA: 0x0039C8B4 File Offset: 0x0039AAB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 261615, RefRangeEnd = 261616, XrefRangeStart = 261593, XrefRangeEnd = 261615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorDataV04(ActorDataV03 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV04.NativeMethodInfoPtr__ctor_Public_Void_ActorDataV03_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D93E RID: 55614 RVA: 0x0039C900 File Offset: 0x0039AB00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261616, XrefRangeEnd = 261669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorDataV04.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D93F RID: 55615 RVA: 0x0039C950 File Offset: 0x0039AB50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261669, XrefRangeEnd = 261697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorDataV04.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D940 RID: 55616 RVA: 0x0039C9A0 File Offset: 0x0039ABA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 261730, RefRangeEnd = 261732, XrefRangeStart = 261697, XrefRangeEnd = 261730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(ActorDataV04 expected, ActorDataV04 actual, bool allowActorMovement = false)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowActorMovement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV04.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ActorDataV04_ActorDataV04_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D941 RID: 55617 RVA: 0x0039C9F8 File Offset: 0x0039ABF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261732, XrefRangeEnd = 261738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(ActorDataV03 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV04.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Final_Void_ActorDataV03_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D942 RID: 55618 RVA: 0x0007400D File Offset: 0x0007220D
		public ActorDataV04(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170044CD RID: 17613
		// (get) Token: 0x0600D943 RID: 55619 RVA: 0x0039CA3C File Offset: 0x0039AC3C
		// (set) Token: 0x0600D944 RID: 55620 RVA: 0x00074016 File Offset: 0x00072216
		public unsafe long ActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_ActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_ActorId)) = value;
			}
		}

		// Token: 0x170044CE RID: 17614
		// (get) Token: 0x0600D945 RID: 55621 RVA: 0x0039CA64 File Offset: 0x0039AC64
		// (set) Token: 0x0600D946 RID: 55622 RVA: 0x00074031 File Offset: 0x00072231
		public unsafe Vector3V01 Pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_Pos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_Pos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044CF RID: 17615
		// (get) Token: 0x0600D947 RID: 55623 RVA: 0x0039CA94 File Offset: 0x0039AC94
		// (set) Token: 0x0600D948 RID: 55624 RVA: 0x00074050 File Offset: 0x00072250
		public unsafe Vector3V01 Rot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_Rot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_Rot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044D0 RID: 17616
		// (get) Token: 0x0600D949 RID: 55625 RVA: 0x0039CAC4 File Offset: 0x0039ACC4
		// (set) Token: 0x0600D94A RID: 55626 RVA: 0x0007406F File Offset: 0x0007226F
		public unsafe int TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x170044D1 RID: 17617
		// (get) Token: 0x0600D94B RID: 55627 RVA: 0x0039CAEC File Offset: 0x0039ACEC
		// (set) Token: 0x0600D94C RID: 55628 RVA: 0x0007408A File Offset: 0x0007228A
		public unsafe SlimeEmotionDataV01 Emotions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_Emotions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimeEmotionDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_Emotions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044D2 RID: 17618
		// (get) Token: 0x0600D94D RID: 55629 RVA: 0x0039CB1C File Offset: 0x0039AD1C
		// (set) Token: 0x0600D94E RID: 55630 RVA: 0x000740A9 File Offset: 0x000722A9
		public unsafe double TransformTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_TransformTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_TransformTime)) = value;
			}
		}

		// Token: 0x170044D3 RID: 17619
		// (get) Token: 0x0600D94F RID: 55631 RVA: 0x0039CB44 File Offset: 0x0039AD44
		// (set) Token: 0x0600D950 RID: 55632 RVA: 0x000740C4 File Offset: 0x000722C4
		public unsafe double ReproduceTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_ReproduceTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_ReproduceTime)) = value;
			}
		}

		// Token: 0x170044D4 RID: 17620
		// (get) Token: 0x0600D951 RID: 55633 RVA: 0x0039CB6C File Offset: 0x0039AD6C
		// (set) Token: 0x0600D952 RID: 55634 RVA: 0x000740DF File Offset: 0x000722DF
		public unsafe double DestroyTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_DestroyTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_DestroyTime)) = value;
			}
		}

		// Token: 0x170044D5 RID: 17621
		// (get) Token: 0x0600D953 RID: 55635 RVA: 0x0039CB94 File Offset: 0x0039AD94
		// (set) Token: 0x0600D954 RID: 55636 RVA: 0x000740FA File Offset: 0x000722FA
		public unsafe ResourceCycleDataV01 CycleData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_CycleData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceCycleDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_CycleData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044D6 RID: 17622
		// (get) Token: 0x0600D955 RID: 55637 RVA: 0x0039CBC4 File Offset: 0x0039ADC4
		// (set) Token: 0x0600D956 RID: 55638 RVA: 0x00074119 File Offset: 0x00072319
		public Nullable<double> DisabledAtTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_DisabledAtTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_DisabledAtTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170044D7 RID: 17623
		// (get) Token: 0x0600D957 RID: 55639 RVA: 0x0039CBF4 File Offset: 0x0039ADF4
		// (set) Token: 0x0600D958 RID: 55640 RVA: 0x00074147 File Offset: 0x00072347
		public unsafe bool IsFeral
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_IsFeral);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_IsFeral)) = value;
			}
		}

		// Token: 0x170044D8 RID: 17624
		// (get) Token: 0x0600D959 RID: 55641 RVA: 0x0039CC1C File Offset: 0x0039AE1C
		// (set) Token: 0x0600D95A RID: 55642 RVA: 0x00074162 File Offset: 0x00072362
		public unsafe List<int> Fashions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_Fashions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_Fashions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044D9 RID: 17625
		// (get) Token: 0x0600D95B RID: 55643 RVA: 0x0039CC4C File Offset: 0x0039AE4C
		// (set) Token: 0x0600D95C RID: 55644 RVA: 0x00074181 File Offset: 0x00072381
		public unsafe bool IsGlitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_IsGlitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_IsGlitch)) = value;
			}
		}

		// Token: 0x170044DA RID: 17626
		// (get) Token: 0x0600D95D RID: 55645 RVA: 0x0039CC74 File Offset: 0x0039AE74
		// (set) Token: 0x0600D95E RID: 55646 RVA: 0x0007419C File Offset: 0x0007239C
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x170044DB RID: 17627
		// (get) Token: 0x0600D95F RID: 55647 RVA: 0x0039CC9C File Offset: 0x0039AE9C
		// (set) Token: 0x0600D960 RID: 55648 RVA: 0x000741B7 File Offset: 0x000723B7
		public unsafe bool IsStatue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_IsStatue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_IsStatue)) = value;
			}
		}

		// Token: 0x170044DC RID: 17628
		// (get) Token: 0x0600D961 RID: 55649 RVA: 0x0039CCC4 File Offset: 0x0039AEC4
		// (set) Token: 0x0600D962 RID: 55650 RVA: 0x000741D2 File Offset: 0x000723D2
		public unsafe bool IsSleeping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_IsSleeping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_IsSleeping)) = value;
			}
		}

		// Token: 0x170044DD RID: 17629
		// (get) Token: 0x0600D963 RID: 55651 RVA: 0x0039CCEC File Offset: 0x0039AEEC
		// (set) Token: 0x0600D964 RID: 55652 RVA: 0x000741ED File Offset: 0x000723ED
		public unsafe long ReferencedActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_ReferencedActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_ReferencedActorId)) = value;
			}
		}

		// Token: 0x170044DE RID: 17630
		// (get) Token: 0x0600D965 RID: 55653 RVA: 0x0039CD14 File Offset: 0x0039AF14
		// (set) Token: 0x0600D966 RID: 55654 RVA: 0x00074208 File Offset: 0x00072408
		public unsafe double LastSlimeEmotionsUpdateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_LastSlimeEmotionsUpdateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_LastSlimeEmotionsUpdateTime)) = value;
			}
		}

		// Token: 0x170044DF RID: 17631
		// (get) Token: 0x0600D967 RID: 55655 RVA: 0x0039CD3C File Offset: 0x0039AF3C
		// (set) Token: 0x0600D968 RID: 55656 RVA: 0x00074223 File Offset: 0x00072423
		public unsafe List<StatusEffectV01> StatusEffects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_StatusEffects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StatusEffectV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_StatusEffects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044E0 RID: 17632
		// (get) Token: 0x0600D969 RID: 55657 RVA: 0x0039CD6C File Offset: 0x0039AF6C
		// (set) Token: 0x0600D96A RID: 55658 RVA: 0x00074242 File Offset: 0x00072442
		public unsafe PrismaActorDataV01 PrismaActorData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_PrismaActorData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PrismaActorDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_PrismaActorData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044E1 RID: 17633
		// (get) Token: 0x0600D96B RID: 55659 RVA: 0x0039CD9C File Offset: 0x0039AF9C
		// (set) Token: 0x0600D96C RID: 55660 RVA: 0x00074261 File Offset: 0x00072461
		public unsafe bool IsRadiant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_IsRadiant);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_IsRadiant)) = value;
			}
		}

		// Token: 0x170044E2 RID: 17634
		// (get) Token: 0x0600D96D RID: 55661 RVA: 0x0039CDC4 File Offset: 0x0039AFC4
		// (set) Token: 0x0600D96E RID: 55662 RVA: 0x0007427C File Offset: 0x0007247C
		public unsafe int RadiantTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_RadiantTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_RadiantTypeId)) = value;
			}
		}

		// Token: 0x170044E3 RID: 17635
		// (get) Token: 0x0600D96F RID: 55663 RVA: 0x0039CDEC File Offset: 0x0039AFEC
		// (set) Token: 0x0600D970 RID: 55664 RVA: 0x00074297 File Offset: 0x00072497
		public unsafe bool IsCollected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_IsCollected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorDataV04.NativeFieldInfoPtr_IsCollected)) = value;
			}
		}

		// Token: 0x170044E4 RID: 17636
		// (get) Token: 0x0600D971 RID: 55665 RVA: 0x0039CE14 File Offset: 0x0039B014
		// (set) Token: 0x0600D972 RID: 55666 RVA: 0x000742B2 File Offset: 0x000724B2
		public unsafe static float ACTOR_MOVE_TOLERANCE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(ActorDataV04.NativeFieldInfoPtr_ACTOR_MOVE_TOLERANCE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ActorDataV04.NativeFieldInfoPtr_ACTOR_MOVE_TOLERANCE, (void*)(&value));
			}
		}

		// Token: 0x04008D9A RID: 36250
		private static readonly IntPtr NativeFieldInfoPtr_ActorId;

		// Token: 0x04008D9B RID: 36251
		private static readonly IntPtr NativeFieldInfoPtr_Pos;

		// Token: 0x04008D9C RID: 36252
		private static readonly IntPtr NativeFieldInfoPtr_Rot;

		// Token: 0x04008D9D RID: 36253
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x04008D9E RID: 36254
		private static readonly IntPtr NativeFieldInfoPtr_Emotions;

		// Token: 0x04008D9F RID: 36255
		private static readonly IntPtr NativeFieldInfoPtr_TransformTime;

		// Token: 0x04008DA0 RID: 36256
		private static readonly IntPtr NativeFieldInfoPtr_ReproduceTime;

		// Token: 0x04008DA1 RID: 36257
		private static readonly IntPtr NativeFieldInfoPtr_DestroyTime;

		// Token: 0x04008DA2 RID: 36258
		private static readonly IntPtr NativeFieldInfoPtr_CycleData;

		// Token: 0x04008DA3 RID: 36259
		private static readonly IntPtr NativeFieldInfoPtr_DisabledAtTime;

		// Token: 0x04008DA4 RID: 36260
		private static readonly IntPtr NativeFieldInfoPtr_IsFeral;

		// Token: 0x04008DA5 RID: 36261
		private static readonly IntPtr NativeFieldInfoPtr_Fashions;

		// Token: 0x04008DA6 RID: 36262
		private static readonly IntPtr NativeFieldInfoPtr_IsGlitch;

		// Token: 0x04008DA7 RID: 36263
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x04008DA8 RID: 36264
		private static readonly IntPtr NativeFieldInfoPtr_IsStatue;

		// Token: 0x04008DA9 RID: 36265
		private static readonly IntPtr NativeFieldInfoPtr_IsSleeping;

		// Token: 0x04008DAA RID: 36266
		private static readonly IntPtr NativeFieldInfoPtr_ReferencedActorId;

		// Token: 0x04008DAB RID: 36267
		private static readonly IntPtr NativeFieldInfoPtr_LastSlimeEmotionsUpdateTime;

		// Token: 0x04008DAC RID: 36268
		private static readonly IntPtr NativeFieldInfoPtr_StatusEffects;

		// Token: 0x04008DAD RID: 36269
		private static readonly IntPtr NativeFieldInfoPtr_PrismaActorData;

		// Token: 0x04008DAE RID: 36270
		private static readonly IntPtr NativeFieldInfoPtr_IsRadiant;

		// Token: 0x04008DAF RID: 36271
		private static readonly IntPtr NativeFieldInfoPtr_RadiantTypeId;

		// Token: 0x04008DB0 RID: 36272
		private static readonly IntPtr NativeFieldInfoPtr_IsCollected;

		// Token: 0x04008DB1 RID: 36273
		private static readonly IntPtr NativeFieldInfoPtr_ACTOR_MOVE_TOLERANCE;

		// Token: 0x04008DB2 RID: 36274
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008DB3 RID: 36275
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008DB4 RID: 36276
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04008DB5 RID: 36277
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorDataV03_0;

		// Token: 0x04008DB6 RID: 36278
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008DB7 RID: 36279
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008DB8 RID: 36280
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ActorDataV04_ActorDataV04_Boolean_0;

		// Token: 0x04008DB9 RID: 36281
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Final_Void_ActorDataV03_0;

		// Token: 0x02001681 RID: 5761
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.ActorDataV04+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017EAA RID: 97962 RVA: 0x005A2680 File Offset: 0x005A0880
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ActorDataV04.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ActorDataV04>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActorDataV04.__c>.NativeClassPtr);
				ActorDataV04.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04.__c>.NativeClassPtr, "<>9");
				ActorDataV04.__c.NativeFieldInfoPtr___9__30_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04.__c>.NativeClassPtr, "<>9__30_0");
				ActorDataV04.__c.NativeFieldInfoPtr___9__31_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04.__c>.NativeClassPtr, "<>9__31_0");
				ActorDataV04.__c.NativeFieldInfoPtr___9__32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorDataV04.__c>.NativeClassPtr, "<>9__32_0");
				ActorDataV04.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV04.__c>.NativeClassPtr, 100689420);
				ActorDataV04.__c.NativeMethodInfoPtr__LoadData_b__30_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV04.__c>.NativeClassPtr, 100689421);
				ActorDataV04.__c.NativeMethodInfoPtr__WriteData_b__31_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV04.__c>.NativeClassPtr, 100689422);
				ActorDataV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_0_Internal_Void_StatusEffectV01_StatusEffectV01_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorDataV04.__c>.NativeClassPtr, 100689423);
			}

			// Token: 0x06017EAB RID: 97963 RVA: 0x005A274C File Offset: 0x005A094C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActorDataV04.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV04.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017EAC RID: 97964 RVA: 0x005A2788 File Offset: 0x005A0988
			[CallerCount(0)]
			public unsafe int _LoadData_b__30_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV04.__c.NativeMethodInfoPtr__LoadData_b__30_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017EAD RID: 97965 RVA: 0x005A27D4 File Offset: 0x005A09D4
			[CallerCount(0)]
			public unsafe int _WriteData_b__31_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV04.__c.NativeMethodInfoPtr__WriteData_b__31_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017EAE RID: 97966 RVA: 0x005A2820 File Offset: 0x005A0A20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__32_0(StatusEffectV01 a, StatusEffectV01 b, string m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorDataV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_0_Internal_Void_StatusEffectV01_StatusEffectV01_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017EAF RID: 97967 RVA: 0x000CA654 File Offset: 0x000C8854
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AAF RID: 31407
			// (get) Token: 0x06017EB0 RID: 97968 RVA: 0x005A2888 File Offset: 0x005A0A88
			// (set) Token: 0x06017EB1 RID: 97969 RVA: 0x000CA65D File Offset: 0x000C885D
			public unsafe static ActorDataV04.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorDataV04.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ActorDataV04.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorDataV04.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AB0 RID: 31408
			// (get) Token: 0x06017EB2 RID: 97970 RVA: 0x005A28B0 File Offset: 0x005A0AB0
			// (set) Token: 0x06017EB3 RID: 97971 RVA: 0x000CA66F File Offset: 0x000C886F
			public unsafe static Func<int, int> __9__30_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorDataV04.__c.NativeFieldInfoPtr___9__30_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorDataV04.__c.NativeFieldInfoPtr___9__30_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AB1 RID: 31409
			// (get) Token: 0x06017EB4 RID: 97972 RVA: 0x005A28D8 File Offset: 0x005A0AD8
			// (set) Token: 0x06017EB5 RID: 97973 RVA: 0x000CA681 File Offset: 0x000C8881
			public unsafe static Func<int, int> __9__31_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorDataV04.__c.NativeFieldInfoPtr___9__31_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorDataV04.__c.NativeFieldInfoPtr___9__31_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AB2 RID: 31410
			// (get) Token: 0x06017EB6 RID: 97974 RVA: 0x005A2900 File Offset: 0x005A0B00
			// (set) Token: 0x06017EB7 RID: 97975 RVA: 0x000CA693 File Offset: 0x000C8893
			public unsafe static Action<StatusEffectV01, StatusEffectV01, string> __9__32_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorDataV04.__c.NativeFieldInfoPtr___9__32_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<StatusEffectV01, StatusEffectV01, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorDataV04.__c.NativeFieldInfoPtr___9__32_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F7A5 RID: 63397
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F7A6 RID: 63398
			private static readonly IntPtr NativeFieldInfoPtr___9__30_0;

			// Token: 0x0400F7A7 RID: 63399
			private static readonly IntPtr NativeFieldInfoPtr___9__31_0;

			// Token: 0x0400F7A8 RID: 63400
			private static readonly IntPtr NativeFieldInfoPtr___9__32_0;

			// Token: 0x0400F7A9 RID: 63401
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F7AA RID: 63402
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__30_0_Internal_Int32_Int32_0;

			// Token: 0x0400F7AB RID: 63403
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__31_0_Internal_Int32_Int32_0;

			// Token: 0x0400F7AC RID: 63404
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__32_0_Internal_Void_StatusEffectV01_StatusEffectV01_String_0;
		}
	}
}
