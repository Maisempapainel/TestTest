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
	// Token: 0x02000A93 RID: 2707
	public class GameV06 : VersionedGamePersistedDataSet<GameV05>
	{
		// Token: 0x0600DC91 RID: 56465 RVA: 0x003A6F3C File Offset: 0x003A513C
		// Note: this type is marked as 'beforefieldinit'.
		static GameV06()
		{
			Il2CppClassPointerStore<GameV06>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "GameV06");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameV06>.NativeClassPtr);
			GameV06.NativeFieldInfoPtr_GameName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "GameName");
			GameV06.NativeFieldInfoPtr_SaveSlotIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "SaveSlotIndex");
			GameV06.NativeFieldInfoPtr_DisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "DisplayName");
			GameV06.NativeFieldInfoPtr_IdentTypeIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "IdentTypeIndex");
			GameV06.NativeFieldInfoPtr_ResourceGrowerIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "ResourceGrowerIndex");
			GameV06.NativeFieldInfoPtr_GameIconIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "GameIconIndex");
			GameV06.NativeFieldInfoPtr_ZoneIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "ZoneIndex");
			GameV06.NativeFieldInfoPtr_Summary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "Summary");
			GameV06.NativeFieldInfoPtr_GameSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "GameSettings");
			GameV06.NativeFieldInfoPtr_World = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "World");
			GameV06.NativeFieldInfoPtr_Player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "Player");
			GameV06.NativeFieldInfoPtr_Ranch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "Ranch");
			GameV06.NativeFieldInfoPtr_Actors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "Actors");
			GameV06.NativeFieldInfoPtr_Pedia = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "Pedia");
			GameV06.NativeFieldInfoPtr_Appearances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "Appearances");
			GameV06.NativeFieldInfoPtr_SecretStyleDiscoveries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "SecretStyleDiscoveries");
			GameV06.NativeFieldInfoPtr_SceneGroupIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "SceneGroupIndex");
			GameV06.NativeFieldInfoPtr_WeatherIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "WeatherIndex");
			GameV06.NativeFieldInfoPtr_EventRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "EventRecord");
			GameV06.NativeFieldInfoPtr_ComponentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "ComponentIndex");
			GameV06.NativeFieldInfoPtr_StatusEffectIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "StatusEffectIndex");
			GameV06.NativeFieldInfoPtr_DisruptionAreaIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "DisruptionAreaIndex");
			GameV06.NativeFieldInfoPtr_Weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "Weather");
			GameV06.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV06>.NativeClassPtr, 100689753);
			GameV06.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV06>.NativeClassPtr, 100689754);
			GameV06.NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV06>.NativeClassPtr, 100689755);
			GameV06.NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV06>.NativeClassPtr, 100689756);
			GameV06.NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV06>.NativeClassPtr, 100689757);
			GameV06.NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV06>.NativeClassPtr, 100689758);
			GameV06.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV06_GameV06_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV06>.NativeClassPtr, 100689759);
			GameV06.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV05_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV06>.NativeClassPtr, 100689760);
			GameV06.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV05_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV06>.NativeClassPtr, 100689761);
			GameV06.NativeMethodInfoPtr_ClaimActorIds_Public_Void_ActorIdProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV06>.NativeClassPtr, 100689762);
			GameV06.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV06>.NativeClassPtr, 100689763);
		}

		// Token: 0x17004620 RID: 17952
		// (get) Token: 0x0600DC92 RID: 56466 RVA: 0x003A7214 File Offset: 0x003A5414
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266323, XrefRangeEnd = 266325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV06.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004621 RID: 17953
		// (get) Token: 0x0600DC93 RID: 56467 RVA: 0x003A7258 File Offset: 0x003A5458
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV06.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DC94 RID: 56468 RVA: 0x003A72A0 File Offset: 0x003A54A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266325, XrefRangeEnd = 266352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadSummaryData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV06.NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC95 RID: 56469 RVA: 0x003A72F0 File Offset: 0x003A54F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteSummaryData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV06.NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC96 RID: 56470 RVA: 0x003A7340 File Offset: 0x003A5540
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266352, XrefRangeEnd = 266397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadGameData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV06.NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC97 RID: 56471 RVA: 0x003A7390 File Offset: 0x003A5590
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266397, XrefRangeEnd = 266416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteGameData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV06.NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC98 RID: 56472 RVA: 0x003A73E0 File Offset: 0x003A55E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266416, XrefRangeEnd = 266454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(GameV06 expected, GameV06 actual, bool allowActorMovement = false)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowActorMovement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV06.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV06_GameV06_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC99 RID: 56473 RVA: 0x003A7438 File Offset: 0x003A5638
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266454, XrefRangeEnd = 266480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeSummaryFrom(GameV05 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV06.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV05_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC9A RID: 56474 RVA: 0x003A7488 File Offset: 0x003A5688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266480, XrefRangeEnd = 266564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeMainDataFrom(GameV05 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV06.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV05_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC9B RID: 56475 RVA: 0x003A74D8 File Offset: 0x003A56D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266564, XrefRangeEnd = 266594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClaimActorIds(ActorIdProvider actorIdProvider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actorIdProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV06.NativeMethodInfoPtr_ClaimActorIds_Public_Void_ActorIdProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC9C RID: 56476 RVA: 0x003A751C File Offset: 0x003A571C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266594, XrefRangeEnd = 266699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameV06() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameV06>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV06.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC9D RID: 56477 RVA: 0x00075E7D File Offset: 0x0007407D
		public GameV06(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004609 RID: 17929
		// (get) Token: 0x0600DC9E RID: 56478 RVA: 0x003A7558 File Offset: 0x003A5758
		// (set) Token: 0x0600DC9F RID: 56479 RVA: 0x00075E86 File Offset: 0x00074086
		public unsafe string GameName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_GameName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_GameName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700460A RID: 17930
		// (get) Token: 0x0600DCA0 RID: 56480 RVA: 0x003A7580 File Offset: 0x003A5780
		// (set) Token: 0x0600DCA1 RID: 56481 RVA: 0x00075EA5 File Offset: 0x000740A5
		public unsafe int SaveSlotIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_SaveSlotIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_SaveSlotIndex)) = value;
			}
		}

		// Token: 0x1700460B RID: 17931
		// (get) Token: 0x0600DCA2 RID: 56482 RVA: 0x003A75A8 File Offset: 0x003A57A8
		// (set) Token: 0x0600DCA3 RID: 56483 RVA: 0x00075EC0 File Offset: 0x000740C0
		public unsafe string DisplayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_DisplayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_DisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700460C RID: 17932
		// (get) Token: 0x0600DCA4 RID: 56484 RVA: 0x003A75D0 File Offset: 0x003A57D0
		// (set) Token: 0x0600DCA5 RID: 56485 RVA: 0x00075EDF File Offset: 0x000740DF
		public unsafe IdentifiableTypeIndexTableV01 IdentTypeIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_IdentTypeIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_IdentTypeIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700460D RID: 17933
		// (get) Token: 0x0600DCA6 RID: 56486 RVA: 0x003A7600 File Offset: 0x003A5800
		// (set) Token: 0x0600DCA7 RID: 56487 RVA: 0x00075EFE File Offset: 0x000740FE
		public unsafe ResourceGrowerIndexTableV01 ResourceGrowerIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_ResourceGrowerIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceGrowerIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_ResourceGrowerIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700460E RID: 17934
		// (get) Token: 0x0600DCA8 RID: 56488 RVA: 0x003A7630 File Offset: 0x003A5830
		// (set) Token: 0x0600DCA9 RID: 56489 RVA: 0x00075F1D File Offset: 0x0007411D
		public unsafe GameIconIndexTableV01 GameIconIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_GameIconIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameIconIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_GameIconIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700460F RID: 17935
		// (get) Token: 0x0600DCAA RID: 56490 RVA: 0x003A7660 File Offset: 0x003A5860
		// (set) Token: 0x0600DCAB RID: 56491 RVA: 0x00075F3C File Offset: 0x0007413C
		public unsafe ZoneIndexTableV01 ZoneIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_ZoneIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_ZoneIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004610 RID: 17936
		// (get) Token: 0x0600DCAC RID: 56492 RVA: 0x003A7690 File Offset: 0x003A5890
		// (set) Token: 0x0600DCAD RID: 56493 RVA: 0x00075F5B File Offset: 0x0007415B
		public unsafe GameSummaryV02 Summary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_Summary);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSummaryV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_Summary), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004611 RID: 17937
		// (get) Token: 0x0600DCAE RID: 56494 RVA: 0x003A76C0 File Offset: 0x003A58C0
		// (set) Token: 0x0600DCAF RID: 56495 RVA: 0x00075F7A File Offset: 0x0007417A
		public unsafe GameSettingsV01 GameSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_GameSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSettingsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_GameSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004612 RID: 17938
		// (get) Token: 0x0600DCB0 RID: 56496 RVA: 0x003A76F0 File Offset: 0x003A58F0
		// (set) Token: 0x0600DCB1 RID: 56497 RVA: 0x00075F99 File Offset: 0x00074199
		public unsafe WorldV05 World
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_World);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV05>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_World), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004613 RID: 17939
		// (get) Token: 0x0600DCB2 RID: 56498 RVA: 0x003A7720 File Offset: 0x003A5920
		// (set) Token: 0x0600DCB3 RID: 56499 RVA: 0x00075FB8 File Offset: 0x000741B8
		public unsafe PlayerV07 Player
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_Player);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV07>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_Player), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004614 RID: 17940
		// (get) Token: 0x0600DCB4 RID: 56500 RVA: 0x003A7750 File Offset: 0x003A5950
		// (set) Token: 0x0600DCB5 RID: 56501 RVA: 0x00075FD7 File Offset: 0x000741D7
		public unsafe RanchV02 Ranch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_Ranch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_Ranch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004615 RID: 17941
		// (get) Token: 0x0600DCB6 RID: 56502 RVA: 0x003A7780 File Offset: 0x003A5980
		// (set) Token: 0x0600DCB7 RID: 56503 RVA: 0x00075FF6 File Offset: 0x000741F6
		public unsafe List<ActorDataV02> Actors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_Actors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ActorDataV02>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_Actors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004616 RID: 17942
		// (get) Token: 0x0600DCB8 RID: 56504 RVA: 0x003A77B0 File Offset: 0x003A59B0
		// (set) Token: 0x0600DCB9 RID: 56505 RVA: 0x00076015 File Offset: 0x00074215
		public unsafe PediaV01 Pedia
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_Pedia);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_Pedia), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004617 RID: 17943
		// (get) Token: 0x0600DCBA RID: 56506 RVA: 0x003A77E0 File Offset: 0x003A59E0
		// (set) Token: 0x0600DCBB RID: 56507 RVA: 0x00076034 File Offset: 0x00074234
		public unsafe AppearancesV01 Appearances
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_Appearances);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AppearancesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_Appearances), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004618 RID: 17944
		// (get) Token: 0x0600DCBC RID: 56508 RVA: 0x003A7810 File Offset: 0x003A5A10
		// (set) Token: 0x0600DCBD RID: 56509 RVA: 0x00076053 File Offset: 0x00074253
		public unsafe SecretStyleDiscoveriesV01 SecretStyleDiscoveries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_SecretStyleDiscoveries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecretStyleDiscoveriesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_SecretStyleDiscoveries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004619 RID: 17945
		// (get) Token: 0x0600DCBE RID: 56510 RVA: 0x003A7840 File Offset: 0x003A5A40
		// (set) Token: 0x0600DCBF RID: 56511 RVA: 0x00076072 File Offset: 0x00074272
		public unsafe SceneGroupIndexTableV01 SceneGroupIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_SceneGroupIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroupIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_SceneGroupIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700461A RID: 17946
		// (get) Token: 0x0600DCC0 RID: 56512 RVA: 0x003A7870 File Offset: 0x003A5A70
		// (set) Token: 0x0600DCC1 RID: 56513 RVA: 0x00076091 File Offset: 0x00074291
		public unsafe WeatherIndexTableV01 WeatherIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_WeatherIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_WeatherIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700461B RID: 17947
		// (get) Token: 0x0600DCC2 RID: 56514 RVA: 0x003A78A0 File Offset: 0x003A5AA0
		// (set) Token: 0x0600DCC3 RID: 56515 RVA: 0x000760B0 File Offset: 0x000742B0
		public unsafe EventRecordV01 EventRecord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_EventRecord);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventRecordV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_EventRecord), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700461C RID: 17948
		// (get) Token: 0x0600DCC4 RID: 56516 RVA: 0x003A78D0 File Offset: 0x003A5AD0
		// (set) Token: 0x0600DCC5 RID: 56517 RVA: 0x000760CF File Offset: 0x000742CF
		public unsafe UpgradeComponentIndexTableV01 ComponentIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_ComponentIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_ComponentIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700461D RID: 17949
		// (get) Token: 0x0600DCC6 RID: 56518 RVA: 0x003A7900 File Offset: 0x003A5B00
		// (set) Token: 0x0600DCC7 RID: 56519 RVA: 0x000760EE File Offset: 0x000742EE
		public unsafe StatusEffectIndexTableV01 StatusEffectIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_StatusEffectIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StatusEffectIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_StatusEffectIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700461E RID: 17950
		// (get) Token: 0x0600DCC8 RID: 56520 RVA: 0x003A7930 File Offset: 0x003A5B30
		// (set) Token: 0x0600DCC9 RID: 56521 RVA: 0x0007610D File Offset: 0x0007430D
		public unsafe DisruptionAreaIndexTableV01 DisruptionAreaIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_DisruptionAreaIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DisruptionAreaIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_DisruptionAreaIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700461F RID: 17951
		// (get) Token: 0x0600DCCA RID: 56522 RVA: 0x003A7960 File Offset: 0x003A5B60
		// (set) Token: 0x0600DCCB RID: 56523 RVA: 0x0007612C File Offset: 0x0007432C
		public unsafe WeatherV01 Weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_Weather);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.NativeFieldInfoPtr_Weather), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008FA7 RID: 36775
		private static readonly IntPtr NativeFieldInfoPtr_GameName;

		// Token: 0x04008FA8 RID: 36776
		private static readonly IntPtr NativeFieldInfoPtr_SaveSlotIndex;

		// Token: 0x04008FA9 RID: 36777
		private static readonly IntPtr NativeFieldInfoPtr_DisplayName;

		// Token: 0x04008FAA RID: 36778
		private static readonly IntPtr NativeFieldInfoPtr_IdentTypeIndex;

		// Token: 0x04008FAB RID: 36779
		private static readonly IntPtr NativeFieldInfoPtr_ResourceGrowerIndex;

		// Token: 0x04008FAC RID: 36780
		private static readonly IntPtr NativeFieldInfoPtr_GameIconIndex;

		// Token: 0x04008FAD RID: 36781
		private static readonly IntPtr NativeFieldInfoPtr_ZoneIndex;

		// Token: 0x04008FAE RID: 36782
		private static readonly IntPtr NativeFieldInfoPtr_Summary;

		// Token: 0x04008FAF RID: 36783
		private static readonly IntPtr NativeFieldInfoPtr_GameSettings;

		// Token: 0x04008FB0 RID: 36784
		private static readonly IntPtr NativeFieldInfoPtr_World;

		// Token: 0x04008FB1 RID: 36785
		private static readonly IntPtr NativeFieldInfoPtr_Player;

		// Token: 0x04008FB2 RID: 36786
		private static readonly IntPtr NativeFieldInfoPtr_Ranch;

		// Token: 0x04008FB3 RID: 36787
		private static readonly IntPtr NativeFieldInfoPtr_Actors;

		// Token: 0x04008FB4 RID: 36788
		private static readonly IntPtr NativeFieldInfoPtr_Pedia;

		// Token: 0x04008FB5 RID: 36789
		private static readonly IntPtr NativeFieldInfoPtr_Appearances;

		// Token: 0x04008FB6 RID: 36790
		private static readonly IntPtr NativeFieldInfoPtr_SecretStyleDiscoveries;

		// Token: 0x04008FB7 RID: 36791
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroupIndex;

		// Token: 0x04008FB8 RID: 36792
		private static readonly IntPtr NativeFieldInfoPtr_WeatherIndex;

		// Token: 0x04008FB9 RID: 36793
		private static readonly IntPtr NativeFieldInfoPtr_EventRecord;

		// Token: 0x04008FBA RID: 36794
		private static readonly IntPtr NativeFieldInfoPtr_ComponentIndex;

		// Token: 0x04008FBB RID: 36795
		private static readonly IntPtr NativeFieldInfoPtr_StatusEffectIndex;

		// Token: 0x04008FBC RID: 36796
		private static readonly IntPtr NativeFieldInfoPtr_DisruptionAreaIndex;

		// Token: 0x04008FBD RID: 36797
		private static readonly IntPtr NativeFieldInfoPtr_Weather;

		// Token: 0x04008FBE RID: 36798
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008FBF RID: 36799
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008FC0 RID: 36800
		private static readonly IntPtr NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008FC1 RID: 36801
		private static readonly IntPtr NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008FC2 RID: 36802
		private static readonly IntPtr NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008FC3 RID: 36803
		private static readonly IntPtr NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008FC4 RID: 36804
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV06_GameV06_Boolean_0;

		// Token: 0x04008FC5 RID: 36805
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV05_0;

		// Token: 0x04008FC6 RID: 36806
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV05_0;

		// Token: 0x04008FC7 RID: 36807
		private static readonly IntPtr NativeMethodInfoPtr_ClaimActorIds_Public_Void_ActorIdProvider_0;

		// Token: 0x04008FC8 RID: 36808
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001692 RID: 5778
		public sealed class UpgradeMigrationData : ValueType
		{
			// Token: 0x06017F6D RID: 98157 RVA: 0x005A4C30 File Offset: 0x005A2E30
			// Note: this type is marked as 'beforefieldinit'.
			static UpgradeMigrationData()
			{
				Il2CppClassPointerStore<GameV06.UpgradeMigrationData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameV06>.NativeClassPtr, "UpgradeMigrationData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameV06.UpgradeMigrationData>.NativeClassPtr);
				GameV06.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06.UpgradeMigrationData>.NativeClassPtr, "UpgradeComponentReferenceID");
				GameV06.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06.UpgradeMigrationData>.NativeClassPtr, "UpgradeDefinitionID");
				GameV06.UpgradeMigrationData.NativeFieldInfoPtr_PediaEntryId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV06.UpgradeMigrationData>.NativeClassPtr, "PediaEntryId");
			}

			// Token: 0x06017F6E RID: 98158 RVA: 0x000CAACE File Offset: 0x000C8CCE
			public UpgradeMigrationData(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06017F6F RID: 98159 RVA: 0x000CAAD7 File Offset: 0x000C8CD7
			public UpgradeMigrationData() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameV06.UpgradeMigrationData>.NativeClassPtr))
			{
			}

			// Token: 0x17007AE3 RID: 31459
			// (get) Token: 0x06017F70 RID: 98160 RVA: 0x005A4C98 File Offset: 0x005A2E98
			// (set) Token: 0x06017F71 RID: 98161 RVA: 0x000CAAE9 File Offset: 0x000C8CE9
			public unsafe string UpgradeComponentReferenceID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17007AE4 RID: 31460
			// (get) Token: 0x06017F72 RID: 98162 RVA: 0x005A4CC0 File Offset: 0x005A2EC0
			// (set) Token: 0x06017F73 RID: 98163 RVA: 0x000CAB08 File Offset: 0x000C8D08
			public unsafe int UpgradeDefinitionID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID)) = value;
				}
			}

			// Token: 0x17007AE5 RID: 31461
			// (get) Token: 0x06017F74 RID: 98164 RVA: 0x005A4CE8 File Offset: 0x005A2EE8
			// (set) Token: 0x06017F75 RID: 98165 RVA: 0x000CAB23 File Offset: 0x000C8D23
			public unsafe string PediaEntryId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.UpgradeMigrationData.NativeFieldInfoPtr_PediaEntryId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV06.UpgradeMigrationData.NativeFieldInfoPtr_PediaEntryId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400F82F RID: 63535
			private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponentReferenceID;

			// Token: 0x0400F830 RID: 63536
			private static readonly IntPtr NativeFieldInfoPtr_UpgradeDefinitionID;

			// Token: 0x0400F831 RID: 63537
			private static readonly IntPtr NativeFieldInfoPtr_PediaEntryId;
		}
	}
}
