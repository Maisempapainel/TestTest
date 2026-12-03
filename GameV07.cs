using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A94 RID: 2708
	public class GameV07 : VersionedGamePersistedDataSet<GameV06>
	{
		// Token: 0x0600DCCC RID: 56524 RVA: 0x003A7990 File Offset: 0x003A5B90
		// Note: this type is marked as 'beforefieldinit'.
		static GameV07()
		{
			Il2CppClassPointerStore<GameV07>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "GameV07");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameV07>.NativeClassPtr);
			GameV07.NativeFieldInfoPtr_GameName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "GameName");
			GameV07.NativeFieldInfoPtr_SaveSlotIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "SaveSlotIndex");
			GameV07.NativeFieldInfoPtr_DisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "DisplayName");
			GameV07.NativeFieldInfoPtr_IdentTypeIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "IdentTypeIndex");
			GameV07.NativeFieldInfoPtr_ResourceGrowerIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "ResourceGrowerIndex");
			GameV07.NativeFieldInfoPtr_GameIconIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "GameIconIndex");
			GameV07.NativeFieldInfoPtr_ZoneIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "ZoneIndex");
			GameV07.NativeFieldInfoPtr_Summary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "Summary");
			GameV07.NativeFieldInfoPtr_GameSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "GameSettings");
			GameV07.NativeFieldInfoPtr_World = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "World");
			GameV07.NativeFieldInfoPtr_Player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "Player");
			GameV07.NativeFieldInfoPtr_Ranch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "Ranch");
			GameV07.NativeFieldInfoPtr_Actors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "Actors");
			GameV07.NativeFieldInfoPtr_Pedia = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "Pedia");
			GameV07.NativeFieldInfoPtr_Appearances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "Appearances");
			GameV07.NativeFieldInfoPtr_SecretStyleDiscoveries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "SecretStyleDiscoveries");
			GameV07.NativeFieldInfoPtr_SceneGroupIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "SceneGroupIndex");
			GameV07.NativeFieldInfoPtr_WeatherIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "WeatherIndex");
			GameV07.NativeFieldInfoPtr_EventRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "EventRecord");
			GameV07.NativeFieldInfoPtr_ComponentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "ComponentIndex");
			GameV07.NativeFieldInfoPtr_StatusEffectIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "StatusEffectIndex");
			GameV07.NativeFieldInfoPtr_DisruptionAreaIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "DisruptionAreaIndex");
			GameV07.NativeFieldInfoPtr_Weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "Weather");
			GameV07.NativeFieldInfoPtr_Drone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "Drone");
			GameV07.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV07>.NativeClassPtr, 100689764);
			GameV07.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV07>.NativeClassPtr, 100689765);
			GameV07.NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV07>.NativeClassPtr, 100689766);
			GameV07.NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV07>.NativeClassPtr, 100689767);
			GameV07.NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV07>.NativeClassPtr, 100689768);
			GameV07.NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV07>.NativeClassPtr, 100689769);
			GameV07.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV07_GameV07_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV07>.NativeClassPtr, 100689770);
			GameV07.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV06_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV07>.NativeClassPtr, 100689771);
			GameV07.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV06_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV07>.NativeClassPtr, 100689772);
			GameV07.NativeMethodInfoPtr_ClaimActorIds_Public_Void_ActorIdProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV07>.NativeClassPtr, 100689773);
			GameV07.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV07>.NativeClassPtr, 100689774);
		}

		// Token: 0x1700463A RID: 17978
		// (get) Token: 0x0600DCCD RID: 56525 RVA: 0x003A7C7C File Offset: 0x003A5E7C
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266699, XrefRangeEnd = 266701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV07.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700463B RID: 17979
		// (get) Token: 0x0600DCCE RID: 56526 RVA: 0x003A7CC0 File Offset: 0x003A5EC0
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV07.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DCCF RID: 56527 RVA: 0x003A7D08 File Offset: 0x003A5F08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266701, XrefRangeEnd = 266728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadSummaryData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV07.NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DCD0 RID: 56528 RVA: 0x003A7D58 File Offset: 0x003A5F58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteSummaryData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV07.NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DCD1 RID: 56529 RVA: 0x003A7DA8 File Offset: 0x003A5FA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266728, XrefRangeEnd = 266779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadGameData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV07.NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DCD2 RID: 56530 RVA: 0x003A7DF8 File Offset: 0x003A5FF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266779, XrefRangeEnd = 266799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteGameData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV07.NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DCD3 RID: 56531 RVA: 0x003A7E48 File Offset: 0x003A6048
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266799, XrefRangeEnd = 266845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(GameV07 expected, GameV07 actual, bool allowActorMovement = false)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowActorMovement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV07.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV07_GameV07_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DCD4 RID: 56532 RVA: 0x003A7EA0 File Offset: 0x003A60A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266845, XrefRangeEnd = 266878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeSummaryFrom(GameV06 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV07.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV06_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DCD5 RID: 56533 RVA: 0x003A7EF0 File Offset: 0x003A60F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266878, XrefRangeEnd = 266891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeMainDataFrom(GameV06 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV07.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV06_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DCD6 RID: 56534 RVA: 0x003A7F40 File Offset: 0x003A6140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266891, XrefRangeEnd = 266921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClaimActorIds(ActorIdProvider actorIdProvider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actorIdProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV07.NativeMethodInfoPtr_ClaimActorIds_Public_Void_ActorIdProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DCD7 RID: 56535 RVA: 0x003A7F84 File Offset: 0x003A6184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266921, XrefRangeEnd = 267031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameV07() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameV07>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV07.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DCD8 RID: 56536 RVA: 0x0007614B File Offset: 0x0007434B
		public GameV07(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004622 RID: 17954
		// (get) Token: 0x0600DCD9 RID: 56537 RVA: 0x003A7FC0 File Offset: 0x003A61C0
		// (set) Token: 0x0600DCDA RID: 56538 RVA: 0x00076154 File Offset: 0x00074354
		public unsafe string GameName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_GameName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_GameName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004623 RID: 17955
		// (get) Token: 0x0600DCDB RID: 56539 RVA: 0x003A7FE8 File Offset: 0x003A61E8
		// (set) Token: 0x0600DCDC RID: 56540 RVA: 0x00076173 File Offset: 0x00074373
		public unsafe int SaveSlotIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_SaveSlotIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_SaveSlotIndex)) = value;
			}
		}

		// Token: 0x17004624 RID: 17956
		// (get) Token: 0x0600DCDD RID: 56541 RVA: 0x003A8010 File Offset: 0x003A6210
		// (set) Token: 0x0600DCDE RID: 56542 RVA: 0x0007618E File Offset: 0x0007438E
		public unsafe string DisplayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_DisplayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_DisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004625 RID: 17957
		// (get) Token: 0x0600DCDF RID: 56543 RVA: 0x003A8038 File Offset: 0x003A6238
		// (set) Token: 0x0600DCE0 RID: 56544 RVA: 0x000761AD File Offset: 0x000743AD
		public unsafe IdentifiableTypeIndexTableV01 IdentTypeIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_IdentTypeIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_IdentTypeIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004626 RID: 17958
		// (get) Token: 0x0600DCE1 RID: 56545 RVA: 0x003A8068 File Offset: 0x003A6268
		// (set) Token: 0x0600DCE2 RID: 56546 RVA: 0x000761CC File Offset: 0x000743CC
		public unsafe ResourceGrowerIndexTableV01 ResourceGrowerIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_ResourceGrowerIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceGrowerIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_ResourceGrowerIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004627 RID: 17959
		// (get) Token: 0x0600DCE3 RID: 56547 RVA: 0x003A8098 File Offset: 0x003A6298
		// (set) Token: 0x0600DCE4 RID: 56548 RVA: 0x000761EB File Offset: 0x000743EB
		public unsafe GameIconIndexTableV01 GameIconIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_GameIconIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameIconIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_GameIconIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004628 RID: 17960
		// (get) Token: 0x0600DCE5 RID: 56549 RVA: 0x003A80C8 File Offset: 0x003A62C8
		// (set) Token: 0x0600DCE6 RID: 56550 RVA: 0x0007620A File Offset: 0x0007440A
		public unsafe ZoneIndexTableV01 ZoneIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_ZoneIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_ZoneIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004629 RID: 17961
		// (get) Token: 0x0600DCE7 RID: 56551 RVA: 0x003A80F8 File Offset: 0x003A62F8
		// (set) Token: 0x0600DCE8 RID: 56552 RVA: 0x00076229 File Offset: 0x00074429
		public unsafe GameSummaryV03 Summary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_Summary);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSummaryV03>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_Summary), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700462A RID: 17962
		// (get) Token: 0x0600DCE9 RID: 56553 RVA: 0x003A8128 File Offset: 0x003A6328
		// (set) Token: 0x0600DCEA RID: 56554 RVA: 0x00076248 File Offset: 0x00074448
		public unsafe GameSettingsV01 GameSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_GameSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSettingsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_GameSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700462B RID: 17963
		// (get) Token: 0x0600DCEB RID: 56555 RVA: 0x003A8158 File Offset: 0x003A6358
		// (set) Token: 0x0600DCEC RID: 56556 RVA: 0x00076267 File Offset: 0x00074467
		public unsafe WorldV05 World
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_World);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV05>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_World), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700462C RID: 17964
		// (get) Token: 0x0600DCED RID: 56557 RVA: 0x003A8188 File Offset: 0x003A6388
		// (set) Token: 0x0600DCEE RID: 56558 RVA: 0x00076286 File Offset: 0x00074486
		public unsafe PlayerV07 Player
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_Player);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV07>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_Player), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700462D RID: 17965
		// (get) Token: 0x0600DCEF RID: 56559 RVA: 0x003A81B8 File Offset: 0x003A63B8
		// (set) Token: 0x0600DCF0 RID: 56560 RVA: 0x000762A5 File Offset: 0x000744A5
		public unsafe RanchV02 Ranch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_Ranch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_Ranch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700462E RID: 17966
		// (get) Token: 0x0600DCF1 RID: 56561 RVA: 0x003A81E8 File Offset: 0x003A63E8
		// (set) Token: 0x0600DCF2 RID: 56562 RVA: 0x000762C4 File Offset: 0x000744C4
		public unsafe List<ActorDataV02> Actors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_Actors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ActorDataV02>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_Actors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700462F RID: 17967
		// (get) Token: 0x0600DCF3 RID: 56563 RVA: 0x003A8218 File Offset: 0x003A6418
		// (set) Token: 0x0600DCF4 RID: 56564 RVA: 0x000762E3 File Offset: 0x000744E3
		public unsafe PediaV01 Pedia
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_Pedia);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_Pedia), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004630 RID: 17968
		// (get) Token: 0x0600DCF5 RID: 56565 RVA: 0x003A8248 File Offset: 0x003A6448
		// (set) Token: 0x0600DCF6 RID: 56566 RVA: 0x00076302 File Offset: 0x00074502
		public unsafe AppearancesV01 Appearances
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_Appearances);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AppearancesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_Appearances), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004631 RID: 17969
		// (get) Token: 0x0600DCF7 RID: 56567 RVA: 0x003A8278 File Offset: 0x003A6478
		// (set) Token: 0x0600DCF8 RID: 56568 RVA: 0x00076321 File Offset: 0x00074521
		public unsafe SecretStyleDiscoveriesV01 SecretStyleDiscoveries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_SecretStyleDiscoveries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecretStyleDiscoveriesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_SecretStyleDiscoveries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004632 RID: 17970
		// (get) Token: 0x0600DCF9 RID: 56569 RVA: 0x003A82A8 File Offset: 0x003A64A8
		// (set) Token: 0x0600DCFA RID: 56570 RVA: 0x00076340 File Offset: 0x00074540
		public unsafe SceneGroupIndexTableV01 SceneGroupIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_SceneGroupIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroupIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_SceneGroupIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004633 RID: 17971
		// (get) Token: 0x0600DCFB RID: 56571 RVA: 0x003A82D8 File Offset: 0x003A64D8
		// (set) Token: 0x0600DCFC RID: 56572 RVA: 0x0007635F File Offset: 0x0007455F
		public unsafe WeatherIndexTableV01 WeatherIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_WeatherIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_WeatherIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004634 RID: 17972
		// (get) Token: 0x0600DCFD RID: 56573 RVA: 0x003A8308 File Offset: 0x003A6508
		// (set) Token: 0x0600DCFE RID: 56574 RVA: 0x0007637E File Offset: 0x0007457E
		public unsafe EventRecordV01 EventRecord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_EventRecord);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventRecordV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_EventRecord), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004635 RID: 17973
		// (get) Token: 0x0600DCFF RID: 56575 RVA: 0x003A8338 File Offset: 0x003A6538
		// (set) Token: 0x0600DD00 RID: 56576 RVA: 0x0007639D File Offset: 0x0007459D
		public unsafe UpgradeComponentIndexTableV01 ComponentIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_ComponentIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_ComponentIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004636 RID: 17974
		// (get) Token: 0x0600DD01 RID: 56577 RVA: 0x003A8368 File Offset: 0x003A6568
		// (set) Token: 0x0600DD02 RID: 56578 RVA: 0x000763BC File Offset: 0x000745BC
		public unsafe StatusEffectIndexTableV01 StatusEffectIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_StatusEffectIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StatusEffectIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_StatusEffectIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004637 RID: 17975
		// (get) Token: 0x0600DD03 RID: 56579 RVA: 0x003A8398 File Offset: 0x003A6598
		// (set) Token: 0x0600DD04 RID: 56580 RVA: 0x000763DB File Offset: 0x000745DB
		public unsafe DisruptionAreaIndexTableV01 DisruptionAreaIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_DisruptionAreaIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DisruptionAreaIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_DisruptionAreaIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004638 RID: 17976
		// (get) Token: 0x0600DD05 RID: 56581 RVA: 0x003A83C8 File Offset: 0x003A65C8
		// (set) Token: 0x0600DD06 RID: 56582 RVA: 0x000763FA File Offset: 0x000745FA
		public unsafe WeatherV01 Weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_Weather);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_Weather), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004639 RID: 17977
		// (get) Token: 0x0600DD07 RID: 56583 RVA: 0x003A83F8 File Offset: 0x003A65F8
		// (set) Token: 0x0600DD08 RID: 56584 RVA: 0x00076419 File Offset: 0x00074619
		public unsafe DroneV02 Drone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_Drone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.NativeFieldInfoPtr_Drone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008FC9 RID: 36809
		private static readonly IntPtr NativeFieldInfoPtr_GameName;

		// Token: 0x04008FCA RID: 36810
		private static readonly IntPtr NativeFieldInfoPtr_SaveSlotIndex;

		// Token: 0x04008FCB RID: 36811
		private static readonly IntPtr NativeFieldInfoPtr_DisplayName;

		// Token: 0x04008FCC RID: 36812
		private static readonly IntPtr NativeFieldInfoPtr_IdentTypeIndex;

		// Token: 0x04008FCD RID: 36813
		private static readonly IntPtr NativeFieldInfoPtr_ResourceGrowerIndex;

		// Token: 0x04008FCE RID: 36814
		private static readonly IntPtr NativeFieldInfoPtr_GameIconIndex;

		// Token: 0x04008FCF RID: 36815
		private static readonly IntPtr NativeFieldInfoPtr_ZoneIndex;

		// Token: 0x04008FD0 RID: 36816
		private static readonly IntPtr NativeFieldInfoPtr_Summary;

		// Token: 0x04008FD1 RID: 36817
		private static readonly IntPtr NativeFieldInfoPtr_GameSettings;

		// Token: 0x04008FD2 RID: 36818
		private static readonly IntPtr NativeFieldInfoPtr_World;

		// Token: 0x04008FD3 RID: 36819
		private static readonly IntPtr NativeFieldInfoPtr_Player;

		// Token: 0x04008FD4 RID: 36820
		private static readonly IntPtr NativeFieldInfoPtr_Ranch;

		// Token: 0x04008FD5 RID: 36821
		private static readonly IntPtr NativeFieldInfoPtr_Actors;

		// Token: 0x04008FD6 RID: 36822
		private static readonly IntPtr NativeFieldInfoPtr_Pedia;

		// Token: 0x04008FD7 RID: 36823
		private static readonly IntPtr NativeFieldInfoPtr_Appearances;

		// Token: 0x04008FD8 RID: 36824
		private static readonly IntPtr NativeFieldInfoPtr_SecretStyleDiscoveries;

		// Token: 0x04008FD9 RID: 36825
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroupIndex;

		// Token: 0x04008FDA RID: 36826
		private static readonly IntPtr NativeFieldInfoPtr_WeatherIndex;

		// Token: 0x04008FDB RID: 36827
		private static readonly IntPtr NativeFieldInfoPtr_EventRecord;

		// Token: 0x04008FDC RID: 36828
		private static readonly IntPtr NativeFieldInfoPtr_ComponentIndex;

		// Token: 0x04008FDD RID: 36829
		private static readonly IntPtr NativeFieldInfoPtr_StatusEffectIndex;

		// Token: 0x04008FDE RID: 36830
		private static readonly IntPtr NativeFieldInfoPtr_DisruptionAreaIndex;

		// Token: 0x04008FDF RID: 36831
		private static readonly IntPtr NativeFieldInfoPtr_Weather;

		// Token: 0x04008FE0 RID: 36832
		private static readonly IntPtr NativeFieldInfoPtr_Drone;

		// Token: 0x04008FE1 RID: 36833
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008FE2 RID: 36834
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008FE3 RID: 36835
		private static readonly IntPtr NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008FE4 RID: 36836
		private static readonly IntPtr NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008FE5 RID: 36837
		private static readonly IntPtr NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008FE6 RID: 36838
		private static readonly IntPtr NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008FE7 RID: 36839
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV07_GameV07_Boolean_0;

		// Token: 0x04008FE8 RID: 36840
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV06_0;

		// Token: 0x04008FE9 RID: 36841
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV06_0;

		// Token: 0x04008FEA RID: 36842
		private static readonly IntPtr NativeMethodInfoPtr_ClaimActorIds_Public_Void_ActorIdProvider_0;

		// Token: 0x04008FEB RID: 36843
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001693 RID: 5779
		public sealed class UpgradeMigrationData : ValueType
		{
			// Token: 0x06017F76 RID: 98166 RVA: 0x005A4D10 File Offset: 0x005A2F10
			// Note: this type is marked as 'beforefieldinit'.
			static UpgradeMigrationData()
			{
				Il2CppClassPointerStore<GameV07.UpgradeMigrationData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameV07>.NativeClassPtr, "UpgradeMigrationData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameV07.UpgradeMigrationData>.NativeClassPtr);
				GameV07.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07.UpgradeMigrationData>.NativeClassPtr, "UpgradeComponentReferenceID");
				GameV07.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07.UpgradeMigrationData>.NativeClassPtr, "UpgradeDefinitionID");
				GameV07.UpgradeMigrationData.NativeFieldInfoPtr_PediaEntryId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV07.UpgradeMigrationData>.NativeClassPtr, "PediaEntryId");
			}

			// Token: 0x06017F77 RID: 98167 RVA: 0x000CAB42 File Offset: 0x000C8D42
			public UpgradeMigrationData(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06017F78 RID: 98168 RVA: 0x000CAB4B File Offset: 0x000C8D4B
			public UpgradeMigrationData() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameV07.UpgradeMigrationData>.NativeClassPtr))
			{
			}

			// Token: 0x17007AE6 RID: 31462
			// (get) Token: 0x06017F79 RID: 98169 RVA: 0x005A4D78 File Offset: 0x005A2F78
			// (set) Token: 0x06017F7A RID: 98170 RVA: 0x000CAB5D File Offset: 0x000C8D5D
			public unsafe string UpgradeComponentReferenceID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17007AE7 RID: 31463
			// (get) Token: 0x06017F7B RID: 98171 RVA: 0x005A4DA0 File Offset: 0x005A2FA0
			// (set) Token: 0x06017F7C RID: 98172 RVA: 0x000CAB7C File Offset: 0x000C8D7C
			public unsafe int UpgradeDefinitionID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID)) = value;
				}
			}

			// Token: 0x17007AE8 RID: 31464
			// (get) Token: 0x06017F7D RID: 98173 RVA: 0x005A4DC8 File Offset: 0x005A2FC8
			// (set) Token: 0x06017F7E RID: 98174 RVA: 0x000CAB97 File Offset: 0x000C8D97
			public unsafe string PediaEntryId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.UpgradeMigrationData.NativeFieldInfoPtr_PediaEntryId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV07.UpgradeMigrationData.NativeFieldInfoPtr_PediaEntryId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400F832 RID: 63538
			private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponentReferenceID;

			// Token: 0x0400F833 RID: 63539
			private static readonly IntPtr NativeFieldInfoPtr_UpgradeDefinitionID;

			// Token: 0x0400F834 RID: 63540
			private static readonly IntPtr NativeFieldInfoPtr_PediaEntryId;
		}
	}
}
