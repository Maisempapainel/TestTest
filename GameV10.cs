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
	// Token: 0x02000A97 RID: 2711
	public class GameV10 : VersionedGamePersistedDataSet<GameV09>
	{
		// Token: 0x0600DD87 RID: 56711 RVA: 0x003A99E0 File Offset: 0x003A7BE0
		// Note: this type is marked as 'beforefieldinit'.
		static GameV10()
		{
			Il2CppClassPointerStore<GameV10>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "GameV10");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameV10>.NativeClassPtr);
			GameV10.NativeFieldInfoPtr_GameName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "GameName");
			GameV10.NativeFieldInfoPtr_SaveSlotIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "SaveSlotIndex");
			GameV10.NativeFieldInfoPtr_DisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "DisplayName");
			GameV10.NativeFieldInfoPtr_IdentTypeIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "IdentTypeIndex");
			GameV10.NativeFieldInfoPtr_ResourceGrowerIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "ResourceGrowerIndex");
			GameV10.NativeFieldInfoPtr_GameIconIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "GameIconIndex");
			GameV10.NativeFieldInfoPtr_ZoneIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "ZoneIndex");
			GameV10.NativeFieldInfoPtr_Summary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "Summary");
			GameV10.NativeFieldInfoPtr_GameSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "GameSettings");
			GameV10.NativeFieldInfoPtr_World = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "World");
			GameV10.NativeFieldInfoPtr_Player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "Player");
			GameV10.NativeFieldInfoPtr_Ranch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "Ranch");
			GameV10.NativeFieldInfoPtr_Actors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "Actors");
			GameV10.NativeFieldInfoPtr_Pedia = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "Pedia");
			GameV10.NativeFieldInfoPtr_Appearances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "Appearances");
			GameV10.NativeFieldInfoPtr_SecretStyleDiscoveries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "SecretStyleDiscoveries");
			GameV10.NativeFieldInfoPtr_SceneGroupIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "SceneGroupIndex");
			GameV10.NativeFieldInfoPtr_WeatherIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "WeatherIndex");
			GameV10.NativeFieldInfoPtr_EventRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "EventRecord");
			GameV10.NativeFieldInfoPtr_ComponentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "ComponentIndex");
			GameV10.NativeFieldInfoPtr_StatusEffectIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "StatusEffectIndex");
			GameV10.NativeFieldInfoPtr_DisruptionAreaIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "DisruptionAreaIndex");
			GameV10.NativeFieldInfoPtr_ThemeIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "ThemeIndex");
			GameV10.NativeFieldInfoPtr_Weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "Weather");
			GameV10.NativeFieldInfoPtr_Drone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "Drone");
			GameV10.NativeFieldInfoPtr_MetaGameDirectorData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "MetaGameDirectorData");
			GameV10.NativeFieldInfoPtr_RadiantSlimesData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "RadiantSlimesData");
			GameV10.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV10>.NativeClassPtr, 100689800);
			GameV10.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV10>.NativeClassPtr, 100689801);
			GameV10.NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV10>.NativeClassPtr, 100689802);
			GameV10.NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV10>.NativeClassPtr, 100689803);
			GameV10.NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV10>.NativeClassPtr, 100689804);
			GameV10.NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV10>.NativeClassPtr, 100689805);
			GameV10.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV10_GameV10_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV10>.NativeClassPtr, 100689806);
			GameV10.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV09_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV10>.NativeClassPtr, 100689807);
			GameV10.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV09_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV10>.NativeClassPtr, 100689808);
			GameV10.NativeMethodInfoPtr_ClaimActorIds_Public_Void_ActorIdProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV10>.NativeClassPtr, 100689809);
			GameV10.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV10>.NativeClassPtr, 100689810);
		}

		// Token: 0x1700468D RID: 18061
		// (get) Token: 0x0600DD88 RID: 56712 RVA: 0x003A9D08 File Offset: 0x003A7F08
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267636, XrefRangeEnd = 267638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV10.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700468E RID: 18062
		// (get) Token: 0x0600DD89 RID: 56713 RVA: 0x003A9D4C File Offset: 0x003A7F4C
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV10.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DD8A RID: 56714 RVA: 0x003A9D94 File Offset: 0x003A7F94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267638, XrefRangeEnd = 267656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadSummaryData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV10.NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD8B RID: 56715 RVA: 0x003A9DE4 File Offset: 0x003A7FE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteSummaryData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV10.NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD8C RID: 56716 RVA: 0x003A9E34 File Offset: 0x003A8034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267656, XrefRangeEnd = 267713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadGameData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV10.NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD8D RID: 56717 RVA: 0x003A9E84 File Offset: 0x003A8084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267713, XrefRangeEnd = 267734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteGameData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV10.NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD8E RID: 56718 RVA: 0x003A9ED4 File Offset: 0x003A80D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267734, XrefRangeEnd = 267760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(GameV10 expected, GameV10 actual, bool allowActorMovement = false)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowActorMovement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV10.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV10_GameV10_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD8F RID: 56719 RVA: 0x003A9F2C File Offset: 0x003A812C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeSummaryFrom(GameV09 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV10.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV09_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD90 RID: 56720 RVA: 0x003A9F7C File Offset: 0x003A817C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267760, XrefRangeEnd = 267822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeMainDataFrom(GameV09 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV10.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV09_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD91 RID: 56721 RVA: 0x003A9FCC File Offset: 0x003A81CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267822, XrefRangeEnd = 267852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClaimActorIds(ActorIdProvider actorIdProvider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actorIdProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV10.NativeMethodInfoPtr_ClaimActorIds_Public_Void_ActorIdProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD92 RID: 56722 RVA: 0x003AA010 File Offset: 0x003A8210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267852, XrefRangeEnd = 267977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameV10() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameV10>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV10.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD93 RID: 56723 RVA: 0x00076A50 File Offset: 0x00074C50
		public GameV10(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004672 RID: 18034
		// (get) Token: 0x0600DD94 RID: 56724 RVA: 0x003AA04C File Offset: 0x003A824C
		// (set) Token: 0x0600DD95 RID: 56725 RVA: 0x00076A59 File Offset: 0x00074C59
		public unsafe string GameName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_GameName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_GameName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004673 RID: 18035
		// (get) Token: 0x0600DD96 RID: 56726 RVA: 0x003AA074 File Offset: 0x003A8274
		// (set) Token: 0x0600DD97 RID: 56727 RVA: 0x00076A78 File Offset: 0x00074C78
		public unsafe int SaveSlotIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_SaveSlotIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_SaveSlotIndex)) = value;
			}
		}

		// Token: 0x17004674 RID: 18036
		// (get) Token: 0x0600DD98 RID: 56728 RVA: 0x003AA09C File Offset: 0x003A829C
		// (set) Token: 0x0600DD99 RID: 56729 RVA: 0x00076A93 File Offset: 0x00074C93
		public unsafe string DisplayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_DisplayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_DisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004675 RID: 18037
		// (get) Token: 0x0600DD9A RID: 56730 RVA: 0x003AA0C4 File Offset: 0x003A82C4
		// (set) Token: 0x0600DD9B RID: 56731 RVA: 0x00076AB2 File Offset: 0x00074CB2
		public unsafe IdentifiableTypeIndexTableV01 IdentTypeIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_IdentTypeIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_IdentTypeIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004676 RID: 18038
		// (get) Token: 0x0600DD9C RID: 56732 RVA: 0x003AA0F4 File Offset: 0x003A82F4
		// (set) Token: 0x0600DD9D RID: 56733 RVA: 0x00076AD1 File Offset: 0x00074CD1
		public unsafe ResourceGrowerIndexTableV01 ResourceGrowerIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_ResourceGrowerIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceGrowerIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_ResourceGrowerIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004677 RID: 18039
		// (get) Token: 0x0600DD9E RID: 56734 RVA: 0x003AA124 File Offset: 0x003A8324
		// (set) Token: 0x0600DD9F RID: 56735 RVA: 0x00076AF0 File Offset: 0x00074CF0
		public unsafe GameIconIndexTableV01 GameIconIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_GameIconIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameIconIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_GameIconIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004678 RID: 18040
		// (get) Token: 0x0600DDA0 RID: 56736 RVA: 0x003AA154 File Offset: 0x003A8354
		// (set) Token: 0x0600DDA1 RID: 56737 RVA: 0x00076B0F File Offset: 0x00074D0F
		public unsafe ZoneIndexTableV01 ZoneIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_ZoneIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_ZoneIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004679 RID: 18041
		// (get) Token: 0x0600DDA2 RID: 56738 RVA: 0x003AA184 File Offset: 0x003A8384
		// (set) Token: 0x0600DDA3 RID: 56739 RVA: 0x00076B2E File Offset: 0x00074D2E
		public unsafe GameSummaryV03 Summary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_Summary);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSummaryV03>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_Summary), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700467A RID: 18042
		// (get) Token: 0x0600DDA4 RID: 56740 RVA: 0x003AA1B4 File Offset: 0x003A83B4
		// (set) Token: 0x0600DDA5 RID: 56741 RVA: 0x00076B4D File Offset: 0x00074D4D
		public unsafe GameSettingsV01 GameSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_GameSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSettingsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_GameSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700467B RID: 18043
		// (get) Token: 0x0600DDA6 RID: 56742 RVA: 0x003AA1E4 File Offset: 0x003A83E4
		// (set) Token: 0x0600DDA7 RID: 56743 RVA: 0x00076B6C File Offset: 0x00074D6C
		public unsafe WorldV09 World
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_World);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV09>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_World), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700467C RID: 18044
		// (get) Token: 0x0600DDA8 RID: 56744 RVA: 0x003AA214 File Offset: 0x003A8414
		// (set) Token: 0x0600DDA9 RID: 56745 RVA: 0x00076B8B File Offset: 0x00074D8B
		public unsafe PlayerV11 Player
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_Player);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV11>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_Player), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700467D RID: 18045
		// (get) Token: 0x0600DDAA RID: 56746 RVA: 0x003AA244 File Offset: 0x003A8444
		// (set) Token: 0x0600DDAB RID: 56747 RVA: 0x00076BAA File Offset: 0x00074DAA
		public unsafe RanchV03 Ranch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_Ranch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchV03>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_Ranch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700467E RID: 18046
		// (get) Token: 0x0600DDAC RID: 56748 RVA: 0x003AA274 File Offset: 0x003A8474
		// (set) Token: 0x0600DDAD RID: 56749 RVA: 0x00076BC9 File Offset: 0x00074DC9
		public unsafe List<ActorDataV04> Actors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_Actors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ActorDataV04>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_Actors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700467F RID: 18047
		// (get) Token: 0x0600DDAE RID: 56750 RVA: 0x003AA2A4 File Offset: 0x003A84A4
		// (set) Token: 0x0600DDAF RID: 56751 RVA: 0x00076BE8 File Offset: 0x00074DE8
		public unsafe PediaV01 Pedia
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_Pedia);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_Pedia), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004680 RID: 18048
		// (get) Token: 0x0600DDB0 RID: 56752 RVA: 0x003AA2D4 File Offset: 0x003A84D4
		// (set) Token: 0x0600DDB1 RID: 56753 RVA: 0x00076C07 File Offset: 0x00074E07
		public unsafe AppearancesV01 Appearances
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_Appearances);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AppearancesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_Appearances), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004681 RID: 18049
		// (get) Token: 0x0600DDB2 RID: 56754 RVA: 0x003AA304 File Offset: 0x003A8504
		// (set) Token: 0x0600DDB3 RID: 56755 RVA: 0x00076C26 File Offset: 0x00074E26
		public unsafe SecretStyleDiscoveriesV01 SecretStyleDiscoveries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_SecretStyleDiscoveries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecretStyleDiscoveriesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_SecretStyleDiscoveries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004682 RID: 18050
		// (get) Token: 0x0600DDB4 RID: 56756 RVA: 0x003AA334 File Offset: 0x003A8534
		// (set) Token: 0x0600DDB5 RID: 56757 RVA: 0x00076C45 File Offset: 0x00074E45
		public unsafe SceneGroupIndexTableV01 SceneGroupIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_SceneGroupIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroupIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_SceneGroupIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004683 RID: 18051
		// (get) Token: 0x0600DDB6 RID: 56758 RVA: 0x003AA364 File Offset: 0x003A8564
		// (set) Token: 0x0600DDB7 RID: 56759 RVA: 0x00076C64 File Offset: 0x00074E64
		public unsafe WeatherIndexTableV01 WeatherIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_WeatherIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_WeatherIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004684 RID: 18052
		// (get) Token: 0x0600DDB8 RID: 56760 RVA: 0x003AA394 File Offset: 0x003A8594
		// (set) Token: 0x0600DDB9 RID: 56761 RVA: 0x00076C83 File Offset: 0x00074E83
		public unsafe EventRecordV01 EventRecord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_EventRecord);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventRecordV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_EventRecord), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004685 RID: 18053
		// (get) Token: 0x0600DDBA RID: 56762 RVA: 0x003AA3C4 File Offset: 0x003A85C4
		// (set) Token: 0x0600DDBB RID: 56763 RVA: 0x00076CA2 File Offset: 0x00074EA2
		public unsafe UpgradeComponentIndexTableV01 ComponentIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_ComponentIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_ComponentIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004686 RID: 18054
		// (get) Token: 0x0600DDBC RID: 56764 RVA: 0x003AA3F4 File Offset: 0x003A85F4
		// (set) Token: 0x0600DDBD RID: 56765 RVA: 0x00076CC1 File Offset: 0x00074EC1
		public unsafe StatusEffectIndexTableV01 StatusEffectIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_StatusEffectIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StatusEffectIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_StatusEffectIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004687 RID: 18055
		// (get) Token: 0x0600DDBE RID: 56766 RVA: 0x003AA424 File Offset: 0x003A8624
		// (set) Token: 0x0600DDBF RID: 56767 RVA: 0x00076CE0 File Offset: 0x00074EE0
		public unsafe DisruptionAreaIndexTableV01 DisruptionAreaIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_DisruptionAreaIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DisruptionAreaIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_DisruptionAreaIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004688 RID: 18056
		// (get) Token: 0x0600DDC0 RID: 56768 RVA: 0x003AA454 File Offset: 0x003A8654
		// (set) Token: 0x0600DDC1 RID: 56769 RVA: 0x00076CFF File Offset: 0x00074EFF
		public unsafe ThemeIndexTableV01 ThemeIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_ThemeIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThemeIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_ThemeIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004689 RID: 18057
		// (get) Token: 0x0600DDC2 RID: 56770 RVA: 0x003AA484 File Offset: 0x003A8684
		// (set) Token: 0x0600DDC3 RID: 56771 RVA: 0x00076D1E File Offset: 0x00074F1E
		public unsafe WeatherV01 Weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_Weather);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_Weather), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700468A RID: 18058
		// (get) Token: 0x0600DDC4 RID: 56772 RVA: 0x003AA4B4 File Offset: 0x003A86B4
		// (set) Token: 0x0600DDC5 RID: 56773 RVA: 0x00076D3D File Offset: 0x00074F3D
		public unsafe DroneV02 Drone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_Drone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_Drone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700468B RID: 18059
		// (get) Token: 0x0600DDC6 RID: 56774 RVA: 0x003AA4E4 File Offset: 0x003A86E4
		// (set) Token: 0x0600DDC7 RID: 56775 RVA: 0x00076D5C File Offset: 0x00074F5C
		public unsafe MetaGameDirectorDataV02 MetaGameDirectorData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_MetaGameDirectorData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetaGameDirectorDataV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_MetaGameDirectorData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700468C RID: 18060
		// (get) Token: 0x0600DDC8 RID: 56776 RVA: 0x003AA514 File Offset: 0x003A8714
		// (set) Token: 0x0600DDC9 RID: 56777 RVA: 0x00076D7B File Offset: 0x00074F7B
		public unsafe RadiantSlimesV02 RadiantSlimesData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_RadiantSlimesData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RadiantSlimesV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.NativeFieldInfoPtr_RadiantSlimesData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009034 RID: 36916
		private static readonly IntPtr NativeFieldInfoPtr_GameName;

		// Token: 0x04009035 RID: 36917
		private static readonly IntPtr NativeFieldInfoPtr_SaveSlotIndex;

		// Token: 0x04009036 RID: 36918
		private static readonly IntPtr NativeFieldInfoPtr_DisplayName;

		// Token: 0x04009037 RID: 36919
		private static readonly IntPtr NativeFieldInfoPtr_IdentTypeIndex;

		// Token: 0x04009038 RID: 36920
		private static readonly IntPtr NativeFieldInfoPtr_ResourceGrowerIndex;

		// Token: 0x04009039 RID: 36921
		private static readonly IntPtr NativeFieldInfoPtr_GameIconIndex;

		// Token: 0x0400903A RID: 36922
		private static readonly IntPtr NativeFieldInfoPtr_ZoneIndex;

		// Token: 0x0400903B RID: 36923
		private static readonly IntPtr NativeFieldInfoPtr_Summary;

		// Token: 0x0400903C RID: 36924
		private static readonly IntPtr NativeFieldInfoPtr_GameSettings;

		// Token: 0x0400903D RID: 36925
		private static readonly IntPtr NativeFieldInfoPtr_World;

		// Token: 0x0400903E RID: 36926
		private static readonly IntPtr NativeFieldInfoPtr_Player;

		// Token: 0x0400903F RID: 36927
		private static readonly IntPtr NativeFieldInfoPtr_Ranch;

		// Token: 0x04009040 RID: 36928
		private static readonly IntPtr NativeFieldInfoPtr_Actors;

		// Token: 0x04009041 RID: 36929
		private static readonly IntPtr NativeFieldInfoPtr_Pedia;

		// Token: 0x04009042 RID: 36930
		private static readonly IntPtr NativeFieldInfoPtr_Appearances;

		// Token: 0x04009043 RID: 36931
		private static readonly IntPtr NativeFieldInfoPtr_SecretStyleDiscoveries;

		// Token: 0x04009044 RID: 36932
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroupIndex;

		// Token: 0x04009045 RID: 36933
		private static readonly IntPtr NativeFieldInfoPtr_WeatherIndex;

		// Token: 0x04009046 RID: 36934
		private static readonly IntPtr NativeFieldInfoPtr_EventRecord;

		// Token: 0x04009047 RID: 36935
		private static readonly IntPtr NativeFieldInfoPtr_ComponentIndex;

		// Token: 0x04009048 RID: 36936
		private static readonly IntPtr NativeFieldInfoPtr_StatusEffectIndex;

		// Token: 0x04009049 RID: 36937
		private static readonly IntPtr NativeFieldInfoPtr_DisruptionAreaIndex;

		// Token: 0x0400904A RID: 36938
		private static readonly IntPtr NativeFieldInfoPtr_ThemeIndex;

		// Token: 0x0400904B RID: 36939
		private static readonly IntPtr NativeFieldInfoPtr_Weather;

		// Token: 0x0400904C RID: 36940
		private static readonly IntPtr NativeFieldInfoPtr_Drone;

		// Token: 0x0400904D RID: 36941
		private static readonly IntPtr NativeFieldInfoPtr_MetaGameDirectorData;

		// Token: 0x0400904E RID: 36942
		private static readonly IntPtr NativeFieldInfoPtr_RadiantSlimesData;

		// Token: 0x0400904F RID: 36943
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009050 RID: 36944
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009051 RID: 36945
		private static readonly IntPtr NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009052 RID: 36946
		private static readonly IntPtr NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009053 RID: 36947
		private static readonly IntPtr NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009054 RID: 36948
		private static readonly IntPtr NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009055 RID: 36949
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV10_GameV10_Boolean_0;

		// Token: 0x04009056 RID: 36950
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV09_0;

		// Token: 0x04009057 RID: 36951
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV09_0;

		// Token: 0x04009058 RID: 36952
		private static readonly IntPtr NativeMethodInfoPtr_ClaimActorIds_Public_Void_ActorIdProvider_0;

		// Token: 0x04009059 RID: 36953
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001697 RID: 5783
		public sealed class UpgradeMigrationData : ValueType
		{
			// Token: 0x06017F99 RID: 98201 RVA: 0x005A5108 File Offset: 0x005A3308
			// Note: this type is marked as 'beforefieldinit'.
			static UpgradeMigrationData()
			{
				Il2CppClassPointerStore<GameV10.UpgradeMigrationData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "UpgradeMigrationData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameV10.UpgradeMigrationData>.NativeClassPtr);
				GameV10.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10.UpgradeMigrationData>.NativeClassPtr, "UpgradeComponentReferenceID");
				GameV10.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10.UpgradeMigrationData>.NativeClassPtr, "UpgradeDefinitionID");
				GameV10.UpgradeMigrationData.NativeFieldInfoPtr_PediaEntryId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10.UpgradeMigrationData>.NativeClassPtr, "PediaEntryId");
			}

			// Token: 0x06017F9A RID: 98202 RVA: 0x000CACCB File Offset: 0x000C8ECB
			public UpgradeMigrationData(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06017F9B RID: 98203 RVA: 0x000CACD4 File Offset: 0x000C8ED4
			public UpgradeMigrationData() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameV10.UpgradeMigrationData>.NativeClassPtr))
			{
			}

			// Token: 0x17007AF1 RID: 31473
			// (get) Token: 0x06017F9C RID: 98204 RVA: 0x005A5170 File Offset: 0x005A3370
			// (set) Token: 0x06017F9D RID: 98205 RVA: 0x000CACE6 File Offset: 0x000C8EE6
			public unsafe string UpgradeComponentReferenceID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17007AF2 RID: 31474
			// (get) Token: 0x06017F9E RID: 98206 RVA: 0x005A5198 File Offset: 0x005A3398
			// (set) Token: 0x06017F9F RID: 98207 RVA: 0x000CAD05 File Offset: 0x000C8F05
			public unsafe int UpgradeDefinitionID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID)) = value;
				}
			}

			// Token: 0x17007AF3 RID: 31475
			// (get) Token: 0x06017FA0 RID: 98208 RVA: 0x005A51C0 File Offset: 0x005A33C0
			// (set) Token: 0x06017FA1 RID: 98209 RVA: 0x000CAD20 File Offset: 0x000C8F20
			public unsafe string PediaEntryId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.UpgradeMigrationData.NativeFieldInfoPtr_PediaEntryId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV10.UpgradeMigrationData.NativeFieldInfoPtr_PediaEntryId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400F83F RID: 63551
			private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponentReferenceID;

			// Token: 0x0400F840 RID: 63552
			private static readonly IntPtr NativeFieldInfoPtr_UpgradeDefinitionID;

			// Token: 0x0400F841 RID: 63553
			private static readonly IntPtr NativeFieldInfoPtr_PediaEntryId;
		}

		// Token: 0x02001698 RID: 5784
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.GameV10+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017FA2 RID: 98210 RVA: 0x005A51E8 File Offset: 0x005A33E8
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<GameV10.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameV10>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameV10.__c>.NativeClassPtr);
				GameV10.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10.__c>.NativeClassPtr, "<>9");
				GameV10.__c.NativeFieldInfoPtr___9__38_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV10.__c>.NativeClassPtr, "<>9__38_0");
				GameV10.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV10.__c>.NativeClassPtr, 100689812);
				GameV10.__c.NativeMethodInfoPtr__UpgradeMainDataFrom_b__38_0_Internal_ActorDataV04_ActorDataV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV10.__c>.NativeClassPtr, 100689813);
			}

			// Token: 0x06017FA3 RID: 98211 RVA: 0x005A5264 File Offset: 0x005A3464
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameV10.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV10.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017FA4 RID: 98212 RVA: 0x005A52A0 File Offset: 0x005A34A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267632, XrefRangeEnd = 267636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ActorDataV04 _UpgradeMainDataFrom_b__38_0(ActorDataV03 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV10.__c.NativeMethodInfoPtr__UpgradeMainDataFrom_b__38_0_Internal_ActorDataV04_ActorDataV03_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ActorDataV04>(intPtr3) : null;
			}

			// Token: 0x06017FA5 RID: 98213 RVA: 0x000CAD3F File Offset: 0x000C8F3F
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AF4 RID: 31476
			// (get) Token: 0x06017FA6 RID: 98214 RVA: 0x005A52F0 File Offset: 0x005A34F0
			// (set) Token: 0x06017FA7 RID: 98215 RVA: 0x000CAD48 File Offset: 0x000C8F48
			public unsafe static GameV10.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameV10.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameV10.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameV10.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AF5 RID: 31477
			// (get) Token: 0x06017FA8 RID: 98216 RVA: 0x005A5318 File Offset: 0x005A3518
			// (set) Token: 0x06017FA9 RID: 98217 RVA: 0x000CAD5A File Offset: 0x000C8F5A
			public unsafe static Func<ActorDataV03, ActorDataV04> __9__38_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameV10.__c.NativeFieldInfoPtr___9__38_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ActorDataV03, ActorDataV04>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameV10.__c.NativeFieldInfoPtr___9__38_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F842 RID: 63554
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F843 RID: 63555
			private static readonly IntPtr NativeFieldInfoPtr___9__38_0;

			// Token: 0x0400F844 RID: 63556
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F845 RID: 63557
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeMainDataFrom_b__38_0_Internal_ActorDataV04_ActorDataV03_0;
		}
	}
}
