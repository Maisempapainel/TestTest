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
	// Token: 0x02000A96 RID: 2710
	public class GameV09 : VersionedGamePersistedDataSet<GameV08>
	{
		// Token: 0x0600DD48 RID: 56648 RVA: 0x003A8F04 File Offset: 0x003A7104
		// Note: this type is marked as 'beforefieldinit'.
		static GameV09()
		{
			Il2CppClassPointerStore<GameV09>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "GameV09");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameV09>.NativeClassPtr);
			GameV09.NativeFieldInfoPtr_GameName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "GameName");
			GameV09.NativeFieldInfoPtr_SaveSlotIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "SaveSlotIndex");
			GameV09.NativeFieldInfoPtr_DisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "DisplayName");
			GameV09.NativeFieldInfoPtr_IdentTypeIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "IdentTypeIndex");
			GameV09.NativeFieldInfoPtr_ResourceGrowerIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "ResourceGrowerIndex");
			GameV09.NativeFieldInfoPtr_GameIconIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "GameIconIndex");
			GameV09.NativeFieldInfoPtr_ZoneIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "ZoneIndex");
			GameV09.NativeFieldInfoPtr_Summary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "Summary");
			GameV09.NativeFieldInfoPtr_GameSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "GameSettings");
			GameV09.NativeFieldInfoPtr_World = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "World");
			GameV09.NativeFieldInfoPtr_Player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "Player");
			GameV09.NativeFieldInfoPtr_Ranch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "Ranch");
			GameV09.NativeFieldInfoPtr_Actors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "Actors");
			GameV09.NativeFieldInfoPtr_Pedia = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "Pedia");
			GameV09.NativeFieldInfoPtr_Appearances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "Appearances");
			GameV09.NativeFieldInfoPtr_SecretStyleDiscoveries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "SecretStyleDiscoveries");
			GameV09.NativeFieldInfoPtr_SceneGroupIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "SceneGroupIndex");
			GameV09.NativeFieldInfoPtr_WeatherIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "WeatherIndex");
			GameV09.NativeFieldInfoPtr_EventRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "EventRecord");
			GameV09.NativeFieldInfoPtr_ComponentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "ComponentIndex");
			GameV09.NativeFieldInfoPtr_StatusEffectIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "StatusEffectIndex");
			GameV09.NativeFieldInfoPtr_DisruptionAreaIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "DisruptionAreaIndex");
			GameV09.NativeFieldInfoPtr_Weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "Weather");
			GameV09.NativeFieldInfoPtr_Drone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "Drone");
			GameV09.NativeFieldInfoPtr_MetaGameDirectorData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "MetaGameDirectorData");
			GameV09.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV09>.NativeClassPtr, 100689786);
			GameV09.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV09>.NativeClassPtr, 100689787);
			GameV09.NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV09>.NativeClassPtr, 100689788);
			GameV09.NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV09>.NativeClassPtr, 100689789);
			GameV09.NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV09>.NativeClassPtr, 100689790);
			GameV09.NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV09>.NativeClassPtr, 100689791);
			GameV09.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV09_GameV09_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV09>.NativeClassPtr, 100689792);
			GameV09.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV08_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV09>.NativeClassPtr, 100689793);
			GameV09.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV08_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV09>.NativeClassPtr, 100689794);
			GameV09.NativeMethodInfoPtr_ClaimActorIds_Public_Void_ActorIdProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV09>.NativeClassPtr, 100689795);
			GameV09.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV09>.NativeClassPtr, 100689796);
		}

		// Token: 0x17004670 RID: 18032
		// (get) Token: 0x0600DD49 RID: 56649 RVA: 0x003A9204 File Offset: 0x003A7404
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267316, XrefRangeEnd = 267318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV09.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004671 RID: 18033
		// (get) Token: 0x0600DD4A RID: 56650 RVA: 0x003A9248 File Offset: 0x003A7448
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV09.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DD4B RID: 56651 RVA: 0x003A9290 File Offset: 0x003A7490
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadSummaryData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV09.NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD4C RID: 56652 RVA: 0x003A92E0 File Offset: 0x003A74E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteSummaryData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV09.NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD4D RID: 56653 RVA: 0x003A9330 File Offset: 0x003A7530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267318, XrefRangeEnd = 267371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadGameData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV09.NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD4E RID: 56654 RVA: 0x003A9380 File Offset: 0x003A7580
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267371, XrefRangeEnd = 267392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteGameData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV09.NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD4F RID: 56655 RVA: 0x003A93D0 File Offset: 0x003A75D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267392, XrefRangeEnd = 267439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(GameV09 expected, GameV09 actual, bool allowActorMovement = false)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowActorMovement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV09.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV09_GameV09_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD50 RID: 56656 RVA: 0x003A9428 File Offset: 0x003A7628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeSummaryFrom(GameV08 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV09.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV08_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD51 RID: 56657 RVA: 0x003A9478 File Offset: 0x003A7678
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267439, XrefRangeEnd = 267487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeMainDataFrom(GameV08 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV09.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV08_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD52 RID: 56658 RVA: 0x003A94C8 File Offset: 0x003A76C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267487, XrefRangeEnd = 267517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClaimActorIds(ActorIdProvider actorIdProvider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actorIdProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV09.NativeMethodInfoPtr_ClaimActorIds_Public_Void_ActorIdProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD53 RID: 56659 RVA: 0x003A950C File Offset: 0x003A770C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267517, XrefRangeEnd = 267632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameV09() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameV09>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV09.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DD54 RID: 56660 RVA: 0x00076744 File Offset: 0x00074944
		public GameV09(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004657 RID: 18007
		// (get) Token: 0x0600DD55 RID: 56661 RVA: 0x003A9548 File Offset: 0x003A7748
		// (set) Token: 0x0600DD56 RID: 56662 RVA: 0x0007674D File Offset: 0x0007494D
		public unsafe string GameName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_GameName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_GameName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004658 RID: 18008
		// (get) Token: 0x0600DD57 RID: 56663 RVA: 0x003A9570 File Offset: 0x003A7770
		// (set) Token: 0x0600DD58 RID: 56664 RVA: 0x0007676C File Offset: 0x0007496C
		public unsafe int SaveSlotIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_SaveSlotIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_SaveSlotIndex)) = value;
			}
		}

		// Token: 0x17004659 RID: 18009
		// (get) Token: 0x0600DD59 RID: 56665 RVA: 0x003A9598 File Offset: 0x003A7798
		// (set) Token: 0x0600DD5A RID: 56666 RVA: 0x00076787 File Offset: 0x00074987
		public unsafe string DisplayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_DisplayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_DisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700465A RID: 18010
		// (get) Token: 0x0600DD5B RID: 56667 RVA: 0x003A95C0 File Offset: 0x003A77C0
		// (set) Token: 0x0600DD5C RID: 56668 RVA: 0x000767A6 File Offset: 0x000749A6
		public unsafe IdentifiableTypeIndexTableV01 IdentTypeIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_IdentTypeIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_IdentTypeIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700465B RID: 18011
		// (get) Token: 0x0600DD5D RID: 56669 RVA: 0x003A95F0 File Offset: 0x003A77F0
		// (set) Token: 0x0600DD5E RID: 56670 RVA: 0x000767C5 File Offset: 0x000749C5
		public unsafe ResourceGrowerIndexTableV01 ResourceGrowerIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_ResourceGrowerIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceGrowerIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_ResourceGrowerIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700465C RID: 18012
		// (get) Token: 0x0600DD5F RID: 56671 RVA: 0x003A9620 File Offset: 0x003A7820
		// (set) Token: 0x0600DD60 RID: 56672 RVA: 0x000767E4 File Offset: 0x000749E4
		public unsafe GameIconIndexTableV01 GameIconIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_GameIconIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameIconIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_GameIconIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700465D RID: 18013
		// (get) Token: 0x0600DD61 RID: 56673 RVA: 0x003A9650 File Offset: 0x003A7850
		// (set) Token: 0x0600DD62 RID: 56674 RVA: 0x00076803 File Offset: 0x00074A03
		public unsafe ZoneIndexTableV01 ZoneIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_ZoneIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_ZoneIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700465E RID: 18014
		// (get) Token: 0x0600DD63 RID: 56675 RVA: 0x003A9680 File Offset: 0x003A7880
		// (set) Token: 0x0600DD64 RID: 56676 RVA: 0x00076822 File Offset: 0x00074A22
		public unsafe GameSummaryV03 Summary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_Summary);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSummaryV03>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_Summary), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700465F RID: 18015
		// (get) Token: 0x0600DD65 RID: 56677 RVA: 0x003A96B0 File Offset: 0x003A78B0
		// (set) Token: 0x0600DD66 RID: 56678 RVA: 0x00076841 File Offset: 0x00074A41
		public unsafe GameSettingsV01 GameSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_GameSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSettingsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_GameSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004660 RID: 18016
		// (get) Token: 0x0600DD67 RID: 56679 RVA: 0x003A96E0 File Offset: 0x003A78E0
		// (set) Token: 0x0600DD68 RID: 56680 RVA: 0x00076860 File Offset: 0x00074A60
		public unsafe WorldV06 World
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_World);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV06>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_World), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004661 RID: 18017
		// (get) Token: 0x0600DD69 RID: 56681 RVA: 0x003A9710 File Offset: 0x003A7910
		// (set) Token: 0x0600DD6A RID: 56682 RVA: 0x0007687F File Offset: 0x00074A7F
		public unsafe PlayerV09 Player
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_Player);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV09>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_Player), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004662 RID: 18018
		// (get) Token: 0x0600DD6B RID: 56683 RVA: 0x003A9740 File Offset: 0x003A7940
		// (set) Token: 0x0600DD6C RID: 56684 RVA: 0x0007689E File Offset: 0x00074A9E
		public unsafe RanchV02 Ranch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_Ranch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_Ranch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004663 RID: 18019
		// (get) Token: 0x0600DD6D RID: 56685 RVA: 0x003A9770 File Offset: 0x003A7970
		// (set) Token: 0x0600DD6E RID: 56686 RVA: 0x000768BD File Offset: 0x00074ABD
		public unsafe List<ActorDataV03> Actors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_Actors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ActorDataV03>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_Actors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004664 RID: 18020
		// (get) Token: 0x0600DD6F RID: 56687 RVA: 0x003A97A0 File Offset: 0x003A79A0
		// (set) Token: 0x0600DD70 RID: 56688 RVA: 0x000768DC File Offset: 0x00074ADC
		public unsafe PediaV01 Pedia
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_Pedia);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_Pedia), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004665 RID: 18021
		// (get) Token: 0x0600DD71 RID: 56689 RVA: 0x003A97D0 File Offset: 0x003A79D0
		// (set) Token: 0x0600DD72 RID: 56690 RVA: 0x000768FB File Offset: 0x00074AFB
		public unsafe AppearancesV01 Appearances
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_Appearances);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AppearancesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_Appearances), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004666 RID: 18022
		// (get) Token: 0x0600DD73 RID: 56691 RVA: 0x003A9800 File Offset: 0x003A7A00
		// (set) Token: 0x0600DD74 RID: 56692 RVA: 0x0007691A File Offset: 0x00074B1A
		public unsafe SecretStyleDiscoveriesV01 SecretStyleDiscoveries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_SecretStyleDiscoveries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecretStyleDiscoveriesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_SecretStyleDiscoveries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004667 RID: 18023
		// (get) Token: 0x0600DD75 RID: 56693 RVA: 0x003A9830 File Offset: 0x003A7A30
		// (set) Token: 0x0600DD76 RID: 56694 RVA: 0x00076939 File Offset: 0x00074B39
		public unsafe SceneGroupIndexTableV01 SceneGroupIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_SceneGroupIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroupIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_SceneGroupIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004668 RID: 18024
		// (get) Token: 0x0600DD77 RID: 56695 RVA: 0x003A9860 File Offset: 0x003A7A60
		// (set) Token: 0x0600DD78 RID: 56696 RVA: 0x00076958 File Offset: 0x00074B58
		public unsafe WeatherIndexTableV01 WeatherIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_WeatherIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_WeatherIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004669 RID: 18025
		// (get) Token: 0x0600DD79 RID: 56697 RVA: 0x003A9890 File Offset: 0x003A7A90
		// (set) Token: 0x0600DD7A RID: 56698 RVA: 0x00076977 File Offset: 0x00074B77
		public unsafe EventRecordV01 EventRecord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_EventRecord);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventRecordV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_EventRecord), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700466A RID: 18026
		// (get) Token: 0x0600DD7B RID: 56699 RVA: 0x003A98C0 File Offset: 0x003A7AC0
		// (set) Token: 0x0600DD7C RID: 56700 RVA: 0x00076996 File Offset: 0x00074B96
		public unsafe UpgradeComponentIndexTableV01 ComponentIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_ComponentIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_ComponentIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700466B RID: 18027
		// (get) Token: 0x0600DD7D RID: 56701 RVA: 0x003A98F0 File Offset: 0x003A7AF0
		// (set) Token: 0x0600DD7E RID: 56702 RVA: 0x000769B5 File Offset: 0x00074BB5
		public unsafe StatusEffectIndexTableV01 StatusEffectIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_StatusEffectIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StatusEffectIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_StatusEffectIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700466C RID: 18028
		// (get) Token: 0x0600DD7F RID: 56703 RVA: 0x003A9920 File Offset: 0x003A7B20
		// (set) Token: 0x0600DD80 RID: 56704 RVA: 0x000769D4 File Offset: 0x00074BD4
		public unsafe DisruptionAreaIndexTableV01 DisruptionAreaIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_DisruptionAreaIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DisruptionAreaIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_DisruptionAreaIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700466D RID: 18029
		// (get) Token: 0x0600DD81 RID: 56705 RVA: 0x003A9950 File Offset: 0x003A7B50
		// (set) Token: 0x0600DD82 RID: 56706 RVA: 0x000769F3 File Offset: 0x00074BF3
		public unsafe WeatherV01 Weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_Weather);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_Weather), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700466E RID: 18030
		// (get) Token: 0x0600DD83 RID: 56707 RVA: 0x003A9980 File Offset: 0x003A7B80
		// (set) Token: 0x0600DD84 RID: 56708 RVA: 0x00076A12 File Offset: 0x00074C12
		public unsafe DroneV02 Drone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_Drone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_Drone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700466F RID: 18031
		// (get) Token: 0x0600DD85 RID: 56709 RVA: 0x003A99B0 File Offset: 0x003A7BB0
		// (set) Token: 0x0600DD86 RID: 56710 RVA: 0x00076A31 File Offset: 0x00074C31
		public unsafe MetaGameDirectorDataV02 MetaGameDirectorData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_MetaGameDirectorData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetaGameDirectorDataV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.NativeFieldInfoPtr_MetaGameDirectorData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009010 RID: 36880
		private static readonly IntPtr NativeFieldInfoPtr_GameName;

		// Token: 0x04009011 RID: 36881
		private static readonly IntPtr NativeFieldInfoPtr_SaveSlotIndex;

		// Token: 0x04009012 RID: 36882
		private static readonly IntPtr NativeFieldInfoPtr_DisplayName;

		// Token: 0x04009013 RID: 36883
		private static readonly IntPtr NativeFieldInfoPtr_IdentTypeIndex;

		// Token: 0x04009014 RID: 36884
		private static readonly IntPtr NativeFieldInfoPtr_ResourceGrowerIndex;

		// Token: 0x04009015 RID: 36885
		private static readonly IntPtr NativeFieldInfoPtr_GameIconIndex;

		// Token: 0x04009016 RID: 36886
		private static readonly IntPtr NativeFieldInfoPtr_ZoneIndex;

		// Token: 0x04009017 RID: 36887
		private static readonly IntPtr NativeFieldInfoPtr_Summary;

		// Token: 0x04009018 RID: 36888
		private static readonly IntPtr NativeFieldInfoPtr_GameSettings;

		// Token: 0x04009019 RID: 36889
		private static readonly IntPtr NativeFieldInfoPtr_World;

		// Token: 0x0400901A RID: 36890
		private static readonly IntPtr NativeFieldInfoPtr_Player;

		// Token: 0x0400901B RID: 36891
		private static readonly IntPtr NativeFieldInfoPtr_Ranch;

		// Token: 0x0400901C RID: 36892
		private static readonly IntPtr NativeFieldInfoPtr_Actors;

		// Token: 0x0400901D RID: 36893
		private static readonly IntPtr NativeFieldInfoPtr_Pedia;

		// Token: 0x0400901E RID: 36894
		private static readonly IntPtr NativeFieldInfoPtr_Appearances;

		// Token: 0x0400901F RID: 36895
		private static readonly IntPtr NativeFieldInfoPtr_SecretStyleDiscoveries;

		// Token: 0x04009020 RID: 36896
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroupIndex;

		// Token: 0x04009021 RID: 36897
		private static readonly IntPtr NativeFieldInfoPtr_WeatherIndex;

		// Token: 0x04009022 RID: 36898
		private static readonly IntPtr NativeFieldInfoPtr_EventRecord;

		// Token: 0x04009023 RID: 36899
		private static readonly IntPtr NativeFieldInfoPtr_ComponentIndex;

		// Token: 0x04009024 RID: 36900
		private static readonly IntPtr NativeFieldInfoPtr_StatusEffectIndex;

		// Token: 0x04009025 RID: 36901
		private static readonly IntPtr NativeFieldInfoPtr_DisruptionAreaIndex;

		// Token: 0x04009026 RID: 36902
		private static readonly IntPtr NativeFieldInfoPtr_Weather;

		// Token: 0x04009027 RID: 36903
		private static readonly IntPtr NativeFieldInfoPtr_Drone;

		// Token: 0x04009028 RID: 36904
		private static readonly IntPtr NativeFieldInfoPtr_MetaGameDirectorData;

		// Token: 0x04009029 RID: 36905
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400902A RID: 36906
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400902B RID: 36907
		private static readonly IntPtr NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400902C RID: 36908
		private static readonly IntPtr NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400902D RID: 36909
		private static readonly IntPtr NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400902E RID: 36910
		private static readonly IntPtr NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400902F RID: 36911
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV09_GameV09_Boolean_0;

		// Token: 0x04009030 RID: 36912
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV08_0;

		// Token: 0x04009031 RID: 36913
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV08_0;

		// Token: 0x04009032 RID: 36914
		private static readonly IntPtr NativeMethodInfoPtr_ClaimActorIds_Public_Void_ActorIdProvider_0;

		// Token: 0x04009033 RID: 36915
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001695 RID: 5781
		public sealed class UpgradeMigrationData : ValueType
		{
			// Token: 0x06017F88 RID: 98184 RVA: 0x005A4ED0 File Offset: 0x005A30D0
			// Note: this type is marked as 'beforefieldinit'.
			static UpgradeMigrationData()
			{
				Il2CppClassPointerStore<GameV09.UpgradeMigrationData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "UpgradeMigrationData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameV09.UpgradeMigrationData>.NativeClassPtr);
				GameV09.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09.UpgradeMigrationData>.NativeClassPtr, "UpgradeComponentReferenceID");
				GameV09.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09.UpgradeMigrationData>.NativeClassPtr, "UpgradeDefinitionID");
				GameV09.UpgradeMigrationData.NativeFieldInfoPtr_PediaEntryId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09.UpgradeMigrationData>.NativeClassPtr, "PediaEntryId");
			}

			// Token: 0x06017F89 RID: 98185 RVA: 0x000CAC2A File Offset: 0x000C8E2A
			public UpgradeMigrationData(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06017F8A RID: 98186 RVA: 0x000CAC33 File Offset: 0x000C8E33
			public UpgradeMigrationData() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameV09.UpgradeMigrationData>.NativeClassPtr))
			{
			}

			// Token: 0x17007AEC RID: 31468
			// (get) Token: 0x06017F8B RID: 98187 RVA: 0x005A4F38 File Offset: 0x005A3138
			// (set) Token: 0x06017F8C RID: 98188 RVA: 0x000CAC45 File Offset: 0x000C8E45
			public unsafe string UpgradeComponentReferenceID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17007AED RID: 31469
			// (get) Token: 0x06017F8D RID: 98189 RVA: 0x005A4F60 File Offset: 0x005A3160
			// (set) Token: 0x06017F8E RID: 98190 RVA: 0x000CAC64 File Offset: 0x000C8E64
			public unsafe int UpgradeDefinitionID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID)) = value;
				}
			}

			// Token: 0x17007AEE RID: 31470
			// (get) Token: 0x06017F8F RID: 98191 RVA: 0x005A4F88 File Offset: 0x005A3188
			// (set) Token: 0x06017F90 RID: 98192 RVA: 0x000CAC7F File Offset: 0x000C8E7F
			public unsafe string PediaEntryId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.UpgradeMigrationData.NativeFieldInfoPtr_PediaEntryId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV09.UpgradeMigrationData.NativeFieldInfoPtr_PediaEntryId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400F838 RID: 63544
			private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponentReferenceID;

			// Token: 0x0400F839 RID: 63545
			private static readonly IntPtr NativeFieldInfoPtr_UpgradeDefinitionID;

			// Token: 0x0400F83A RID: 63546
			private static readonly IntPtr NativeFieldInfoPtr_PediaEntryId;
		}

		// Token: 0x02001696 RID: 5782
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.GameV09+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017F91 RID: 98193 RVA: 0x005A4FB0 File Offset: 0x005A31B0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<GameV09.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameV09>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameV09.__c>.NativeClassPtr);
				GameV09.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09.__c>.NativeClassPtr, "<>9");
				GameV09.__c.NativeFieldInfoPtr___9__36_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV09.__c>.NativeClassPtr, "<>9__36_0");
				GameV09.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV09.__c>.NativeClassPtr, 100689798);
				GameV09.__c.NativeMethodInfoPtr__UpgradeMainDataFrom_b__36_0_Internal_ActorDataV03_ActorDataV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV09.__c>.NativeClassPtr, 100689799);
			}

			// Token: 0x06017F92 RID: 98194 RVA: 0x005A502C File Offset: 0x005A322C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameV09.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV09.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F93 RID: 98195 RVA: 0x005A5068 File Offset: 0x005A3268
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 267312, XrefRangeEnd = 267316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ActorDataV03 _UpgradeMainDataFrom_b__36_0(ActorDataV02 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV09.__c.NativeMethodInfoPtr__UpgradeMainDataFrom_b__36_0_Internal_ActorDataV03_ActorDataV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ActorDataV03>(intPtr3) : null;
			}

			// Token: 0x06017F94 RID: 98196 RVA: 0x000CAC9E File Offset: 0x000C8E9E
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AEF RID: 31471
			// (get) Token: 0x06017F95 RID: 98197 RVA: 0x005A50B8 File Offset: 0x005A32B8
			// (set) Token: 0x06017F96 RID: 98198 RVA: 0x000CACA7 File Offset: 0x000C8EA7
			public unsafe static GameV09.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameV09.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameV09.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameV09.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AF0 RID: 31472
			// (get) Token: 0x06017F97 RID: 98199 RVA: 0x005A50E0 File Offset: 0x005A32E0
			// (set) Token: 0x06017F98 RID: 98200 RVA: 0x000CACB9 File Offset: 0x000C8EB9
			public unsafe static Func<ActorDataV02, ActorDataV03> __9__36_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameV09.__c.NativeFieldInfoPtr___9__36_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ActorDataV02, ActorDataV03>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameV09.__c.NativeFieldInfoPtr___9__36_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F83B RID: 63547
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F83C RID: 63548
			private static readonly IntPtr NativeFieldInfoPtr___9__36_0;

			// Token: 0x0400F83D RID: 63549
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F83E RID: 63550
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeMainDataFrom_b__36_0_Internal_ActorDataV03_ActorDataV02_0;
		}
	}
}
