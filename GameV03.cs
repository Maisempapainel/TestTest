using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A90 RID: 2704
	public class GameV03 : VersionedGamePersistedDataSet<GameV02>
	{
		// Token: 0x0600DBE9 RID: 56297 RVA: 0x003A5214 File Offset: 0x003A3414
		// Note: this type is marked as 'beforefieldinit'.
		static GameV03()
		{
			Il2CppClassPointerStore<GameV03>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "GameV03");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameV03>.NativeClassPtr);
			GameV03.NativeFieldInfoPtr_GameName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "GameName");
			GameV03.NativeFieldInfoPtr_SaveSlotIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "SaveSlotIndex");
			GameV03.NativeFieldInfoPtr_DisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "DisplayName");
			GameV03.NativeFieldInfoPtr_IdentTypeIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "IdentTypeIndex");
			GameV03.NativeFieldInfoPtr_ResourceGrowerIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "ResourceGrowerIndex");
			GameV03.NativeFieldInfoPtr_GameIconIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "GameIconIndex");
			GameV03.NativeFieldInfoPtr_ZoneIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "ZoneIndex");
			GameV03.NativeFieldInfoPtr_Summary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "Summary");
			GameV03.NativeFieldInfoPtr_GameSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "GameSettings");
			GameV03.NativeFieldInfoPtr_World = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "World");
			GameV03.NativeFieldInfoPtr_Player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "Player");
			GameV03.NativeFieldInfoPtr_Ranch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "Ranch");
			GameV03.NativeFieldInfoPtr_Actors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "Actors");
			GameV03.NativeFieldInfoPtr_Pedia = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "Pedia");
			GameV03.NativeFieldInfoPtr_Appearances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "Appearances");
			GameV03.NativeFieldInfoPtr_SecretStyleDiscoveries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "SecretStyleDiscoveries");
			GameV03.NativeFieldInfoPtr_SceneGroupIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "SceneGroupIndex");
			GameV03.NativeFieldInfoPtr_EventRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "EventRecord");
			GameV03.NativeFieldInfoPtr_ComponentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "ComponentIndex");
			GameV03.NativeFieldInfoPtr_StatusEffectIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV03>.NativeClassPtr, "StatusEffectIndex");
			GameV03.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV03>.NativeClassPtr, 100689720);
			GameV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV03>.NativeClassPtr, 100689721);
			GameV03.NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV03>.NativeClassPtr, 100689722);
			GameV03.NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV03>.NativeClassPtr, 100689723);
			GameV03.NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV03>.NativeClassPtr, 100689724);
			GameV03.NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV03>.NativeClassPtr, 100689725);
			GameV03.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV03_GameV03_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV03>.NativeClassPtr, 100689726);
			GameV03.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV03>.NativeClassPtr, 100689727);
			GameV03.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV03>.NativeClassPtr, 100689728);
			GameV03.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV03>.NativeClassPtr, 100689729);
		}

		// Token: 0x170045D5 RID: 17877
		// (get) Token: 0x0600DBEA RID: 56298 RVA: 0x003A549C File Offset: 0x003A369C
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264295, XrefRangeEnd = 264297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV03.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170045D6 RID: 17878
		// (get) Token: 0x0600DBEB RID: 56299 RVA: 0x003A54E0 File Offset: 0x003A36E0
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DBEC RID: 56300 RVA: 0x003A5528 File Offset: 0x003A3728
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadSummaryData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV03.NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DBED RID: 56301 RVA: 0x003A5578 File Offset: 0x003A3778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteSummaryData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV03.NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DBEE RID: 56302 RVA: 0x003A55C8 File Offset: 0x003A37C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264297, XrefRangeEnd = 264332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadGameData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV03.NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DBEF RID: 56303 RVA: 0x003A5618 File Offset: 0x003A3818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264332, XrefRangeEnd = 264348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteGameData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV03.NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DBF0 RID: 56304 RVA: 0x003A5668 File Offset: 0x003A3868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264348, XrefRangeEnd = 264377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(GameV03 expected, GameV03 actual, bool allowActorMovement = false)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowActorMovement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV03.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV03_GameV03_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DBF1 RID: 56305 RVA: 0x003A56C0 File Offset: 0x003A38C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeSummaryFrom(GameV02 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV03.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV02_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DBF2 RID: 56306 RVA: 0x003A5710 File Offset: 0x003A3910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264377, XrefRangeEnd = 264397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeMainDataFrom(GameV02 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV03.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV02_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DBF3 RID: 56307 RVA: 0x003A5760 File Offset: 0x003A3960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264397, XrefRangeEnd = 264487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameV03() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameV03>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV03.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DBF4 RID: 56308 RVA: 0x00075670 File Offset: 0x00073870
		public GameV03(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170045C1 RID: 17857
		// (get) Token: 0x0600DBF5 RID: 56309 RVA: 0x003A579C File Offset: 0x003A399C
		// (set) Token: 0x0600DBF6 RID: 56310 RVA: 0x00075679 File Offset: 0x00073879
		public unsafe string GameName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_GameName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_GameName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170045C2 RID: 17858
		// (get) Token: 0x0600DBF7 RID: 56311 RVA: 0x003A57C4 File Offset: 0x003A39C4
		// (set) Token: 0x0600DBF8 RID: 56312 RVA: 0x00075698 File Offset: 0x00073898
		public unsafe int SaveSlotIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_SaveSlotIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_SaveSlotIndex)) = value;
			}
		}

		// Token: 0x170045C3 RID: 17859
		// (get) Token: 0x0600DBF9 RID: 56313 RVA: 0x003A57EC File Offset: 0x003A39EC
		// (set) Token: 0x0600DBFA RID: 56314 RVA: 0x000756B3 File Offset: 0x000738B3
		public unsafe string DisplayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_DisplayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_DisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170045C4 RID: 17860
		// (get) Token: 0x0600DBFB RID: 56315 RVA: 0x003A5814 File Offset: 0x003A3A14
		// (set) Token: 0x0600DBFC RID: 56316 RVA: 0x000756D2 File Offset: 0x000738D2
		public unsafe IdentifiableTypeIndexTableV01 IdentTypeIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_IdentTypeIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_IdentTypeIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045C5 RID: 17861
		// (get) Token: 0x0600DBFD RID: 56317 RVA: 0x003A5844 File Offset: 0x003A3A44
		// (set) Token: 0x0600DBFE RID: 56318 RVA: 0x000756F1 File Offset: 0x000738F1
		public unsafe ResourceGrowerIndexTableV01 ResourceGrowerIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_ResourceGrowerIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceGrowerIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_ResourceGrowerIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045C6 RID: 17862
		// (get) Token: 0x0600DBFF RID: 56319 RVA: 0x003A5874 File Offset: 0x003A3A74
		// (set) Token: 0x0600DC00 RID: 56320 RVA: 0x00075710 File Offset: 0x00073910
		public unsafe GameIconIndexTableV01 GameIconIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_GameIconIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameIconIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_GameIconIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045C7 RID: 17863
		// (get) Token: 0x0600DC01 RID: 56321 RVA: 0x003A58A4 File Offset: 0x003A3AA4
		// (set) Token: 0x0600DC02 RID: 56322 RVA: 0x0007572F File Offset: 0x0007392F
		public unsafe ZoneIndexTableV01 ZoneIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_ZoneIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_ZoneIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045C8 RID: 17864
		// (get) Token: 0x0600DC03 RID: 56323 RVA: 0x003A58D4 File Offset: 0x003A3AD4
		// (set) Token: 0x0600DC04 RID: 56324 RVA: 0x0007574E File Offset: 0x0007394E
		public unsafe GameSummaryV01 Summary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_Summary);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSummaryV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_Summary), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045C9 RID: 17865
		// (get) Token: 0x0600DC05 RID: 56325 RVA: 0x003A5904 File Offset: 0x003A3B04
		// (set) Token: 0x0600DC06 RID: 56326 RVA: 0x0007576D File Offset: 0x0007396D
		public unsafe GameSettingsV01 GameSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_GameSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSettingsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_GameSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045CA RID: 17866
		// (get) Token: 0x0600DC07 RID: 56327 RVA: 0x003A5934 File Offset: 0x003A3B34
		// (set) Token: 0x0600DC08 RID: 56328 RVA: 0x0007578C File Offset: 0x0007398C
		public unsafe WorldV03 World
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_World);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV03>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_World), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045CB RID: 17867
		// (get) Token: 0x0600DC09 RID: 56329 RVA: 0x003A5964 File Offset: 0x003A3B64
		// (set) Token: 0x0600DC0A RID: 56330 RVA: 0x000757AB File Offset: 0x000739AB
		public unsafe PlayerV01 Player
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_Player);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_Player), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045CC RID: 17868
		// (get) Token: 0x0600DC0B RID: 56331 RVA: 0x003A5994 File Offset: 0x003A3B94
		// (set) Token: 0x0600DC0C RID: 56332 RVA: 0x000757CA File Offset: 0x000739CA
		public unsafe RanchV02 Ranch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_Ranch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_Ranch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045CD RID: 17869
		// (get) Token: 0x0600DC0D RID: 56333 RVA: 0x003A59C4 File Offset: 0x003A3BC4
		// (set) Token: 0x0600DC0E RID: 56334 RVA: 0x000757E9 File Offset: 0x000739E9
		public unsafe List<ActorDataV01> Actors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_Actors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ActorDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_Actors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045CE RID: 17870
		// (get) Token: 0x0600DC0F RID: 56335 RVA: 0x003A59F4 File Offset: 0x003A3BF4
		// (set) Token: 0x0600DC10 RID: 56336 RVA: 0x00075808 File Offset: 0x00073A08
		public unsafe PediaV01 Pedia
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_Pedia);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_Pedia), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045CF RID: 17871
		// (get) Token: 0x0600DC11 RID: 56337 RVA: 0x003A5A24 File Offset: 0x003A3C24
		// (set) Token: 0x0600DC12 RID: 56338 RVA: 0x00075827 File Offset: 0x00073A27
		public unsafe AppearancesV01 Appearances
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_Appearances);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AppearancesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_Appearances), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045D0 RID: 17872
		// (get) Token: 0x0600DC13 RID: 56339 RVA: 0x003A5A54 File Offset: 0x003A3C54
		// (set) Token: 0x0600DC14 RID: 56340 RVA: 0x00075846 File Offset: 0x00073A46
		public unsafe SecretStyleDiscoveriesV01 SecretStyleDiscoveries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_SecretStyleDiscoveries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecretStyleDiscoveriesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_SecretStyleDiscoveries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045D1 RID: 17873
		// (get) Token: 0x0600DC15 RID: 56341 RVA: 0x003A5A84 File Offset: 0x003A3C84
		// (set) Token: 0x0600DC16 RID: 56342 RVA: 0x00075865 File Offset: 0x00073A65
		public unsafe SceneGroupIndexTableV01 SceneGroupIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_SceneGroupIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroupIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_SceneGroupIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045D2 RID: 17874
		// (get) Token: 0x0600DC17 RID: 56343 RVA: 0x003A5AB4 File Offset: 0x003A3CB4
		// (set) Token: 0x0600DC18 RID: 56344 RVA: 0x00075884 File Offset: 0x00073A84
		public unsafe EventRecordV01 EventRecord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_EventRecord);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventRecordV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_EventRecord), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045D3 RID: 17875
		// (get) Token: 0x0600DC19 RID: 56345 RVA: 0x003A5AE4 File Offset: 0x003A3CE4
		// (set) Token: 0x0600DC1A RID: 56346 RVA: 0x000758A3 File Offset: 0x00073AA3
		public unsafe UpgradeComponentIndexTableV01 ComponentIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_ComponentIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_ComponentIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045D4 RID: 17876
		// (get) Token: 0x0600DC1B RID: 56347 RVA: 0x003A5B14 File Offset: 0x003A3D14
		// (set) Token: 0x0600DC1C RID: 56348 RVA: 0x000758C2 File Offset: 0x00073AC2
		public unsafe StatusEffectIndexTableV01 StatusEffectIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_StatusEffectIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StatusEffectIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV03.NativeFieldInfoPtr_StatusEffectIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008F47 RID: 36679
		private static readonly IntPtr NativeFieldInfoPtr_GameName;

		// Token: 0x04008F48 RID: 36680
		private static readonly IntPtr NativeFieldInfoPtr_SaveSlotIndex;

		// Token: 0x04008F49 RID: 36681
		private static readonly IntPtr NativeFieldInfoPtr_DisplayName;

		// Token: 0x04008F4A RID: 36682
		private static readonly IntPtr NativeFieldInfoPtr_IdentTypeIndex;

		// Token: 0x04008F4B RID: 36683
		private static readonly IntPtr NativeFieldInfoPtr_ResourceGrowerIndex;

		// Token: 0x04008F4C RID: 36684
		private static readonly IntPtr NativeFieldInfoPtr_GameIconIndex;

		// Token: 0x04008F4D RID: 36685
		private static readonly IntPtr NativeFieldInfoPtr_ZoneIndex;

		// Token: 0x04008F4E RID: 36686
		private static readonly IntPtr NativeFieldInfoPtr_Summary;

		// Token: 0x04008F4F RID: 36687
		private static readonly IntPtr NativeFieldInfoPtr_GameSettings;

		// Token: 0x04008F50 RID: 36688
		private static readonly IntPtr NativeFieldInfoPtr_World;

		// Token: 0x04008F51 RID: 36689
		private static readonly IntPtr NativeFieldInfoPtr_Player;

		// Token: 0x04008F52 RID: 36690
		private static readonly IntPtr NativeFieldInfoPtr_Ranch;

		// Token: 0x04008F53 RID: 36691
		private static readonly IntPtr NativeFieldInfoPtr_Actors;

		// Token: 0x04008F54 RID: 36692
		private static readonly IntPtr NativeFieldInfoPtr_Pedia;

		// Token: 0x04008F55 RID: 36693
		private static readonly IntPtr NativeFieldInfoPtr_Appearances;

		// Token: 0x04008F56 RID: 36694
		private static readonly IntPtr NativeFieldInfoPtr_SecretStyleDiscoveries;

		// Token: 0x04008F57 RID: 36695
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroupIndex;

		// Token: 0x04008F58 RID: 36696
		private static readonly IntPtr NativeFieldInfoPtr_EventRecord;

		// Token: 0x04008F59 RID: 36697
		private static readonly IntPtr NativeFieldInfoPtr_ComponentIndex;

		// Token: 0x04008F5A RID: 36698
		private static readonly IntPtr NativeFieldInfoPtr_StatusEffectIndex;

		// Token: 0x04008F5B RID: 36699
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008F5C RID: 36700
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008F5D RID: 36701
		private static readonly IntPtr NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008F5E RID: 36702
		private static readonly IntPtr NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008F5F RID: 36703
		private static readonly IntPtr NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008F60 RID: 36704
		private static readonly IntPtr NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008F61 RID: 36705
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV03_GameV03_Boolean_0;

		// Token: 0x04008F62 RID: 36706
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV02_0;

		// Token: 0x04008F63 RID: 36707
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV02_0;

		// Token: 0x04008F64 RID: 36708
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
