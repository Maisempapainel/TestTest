using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A98 RID: 2712
	public class GameV11 : VersionedGamePersistedDataSet<GameV10>
	{
		// Token: 0x0600DDCA RID: 56778 RVA: 0x003AA544 File Offset: 0x003A8744
		// Note: this type is marked as 'beforefieldinit'.
		static GameV11()
		{
			Il2CppClassPointerStore<GameV11>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "GameV11");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameV11>.NativeClassPtr);
			GameV11.NativeFieldInfoPtr_GameName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "GameName");
			GameV11.NativeFieldInfoPtr_SaveSlotIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "SaveSlotIndex");
			GameV11.NativeFieldInfoPtr_DisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "DisplayName");
			GameV11.NativeFieldInfoPtr_Summary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "Summary");
			GameV11.NativeFieldInfoPtr_GameSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "GameSettings");
			GameV11.NativeFieldInfoPtr_World = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "World");
			GameV11.NativeFieldInfoPtr_Player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "Player");
			GameV11.NativeFieldInfoPtr_Ranch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "Ranch");
			GameV11.NativeFieldInfoPtr_Actors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "Actors");
			GameV11.NativeFieldInfoPtr_Pedia = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "Pedia");
			GameV11.NativeFieldInfoPtr_Appearances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "Appearances");
			GameV11.NativeFieldInfoPtr_SecretStyleDiscoveries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "SecretStyleDiscoveries");
			GameV11.NativeFieldInfoPtr_EventRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "EventRecord");
			GameV11.NativeFieldInfoPtr_Weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "Weather");
			GameV11.NativeFieldInfoPtr_Drone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "Drone");
			GameV11.NativeFieldInfoPtr_MetaGameDirectorData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "MetaGameDirectorData");
			GameV11.NativeFieldInfoPtr_RadiantSlimesData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "RadiantSlimesData");
			GameV11.NativeFieldInfoPtr_SummaryIndexTableLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "SummaryIndexTableLookup");
			GameV11.NativeFieldInfoPtr_MainIndexTableLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "MainIndexTableLookup");
			GameV11.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689814);
			GameV11.NativeMethodInfoPtr_get_IdentTypeIndex_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689815);
			GameV11.NativeMethodInfoPtr_set_IdentTypeIndex_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689816);
			GameV11.NativeMethodInfoPtr_get_ResourceGrowerIndex_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689817);
			GameV11.NativeMethodInfoPtr_set_ResourceGrowerIndex_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689818);
			GameV11.NativeMethodInfoPtr_get_GameIconIndex_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689819);
			GameV11.NativeMethodInfoPtr_set_GameIconIndex_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689820);
			GameV11.NativeMethodInfoPtr_get_ZoneIndex_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689821);
			GameV11.NativeMethodInfoPtr_set_ZoneIndex_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689822);
			GameV11.NativeMethodInfoPtr_get_SceneGroupIndex_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689823);
			GameV11.NativeMethodInfoPtr_set_SceneGroupIndex_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689824);
			GameV11.NativeMethodInfoPtr_get_WeatherPatternIndex_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689825);
			GameV11.NativeMethodInfoPtr_set_WeatherPatternIndex_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689826);
			GameV11.NativeMethodInfoPtr_get_WeatherStateIndex_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689827);
			GameV11.NativeMethodInfoPtr_set_WeatherStateIndex_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689828);
			GameV11.NativeMethodInfoPtr_get_ComponentIndex_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689829);
			GameV11.NativeMethodInfoPtr_set_ComponentIndex_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689830);
			GameV11.NativeMethodInfoPtr_get_StatusEffectIndex_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689831);
			GameV11.NativeMethodInfoPtr_set_StatusEffectIndex_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689832);
			GameV11.NativeMethodInfoPtr_get_DisruptionAreaIndex_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689833);
			GameV11.NativeMethodInfoPtr_set_DisruptionAreaIndex_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689834);
			GameV11.NativeMethodInfoPtr_get_ThemeIndex_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689835);
			GameV11.NativeMethodInfoPtr_set_ThemeIndex_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689836);
			GameV11.NativeMethodInfoPtr_get_PlayerMusicIndex_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689837);
			GameV11.NativeMethodInfoPtr_set_PlayerMusicIndex_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689838);
			GameV11.NativeMethodInfoPtr_get_PaletteIndex_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689839);
			GameV11.NativeMethodInfoPtr_set_PaletteIndex_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689840);
			GameV11.NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689841);
			GameV11.NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689842);
			GameV11.NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689843);
			GameV11.NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689844);
			GameV11.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV11_GameV11_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689845);
			GameV11.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV10_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689846);
			GameV11.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV10_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689847);
			GameV11.NativeMethodInfoPtr_ClaimActorIds_Public_Void_ActorIdProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689848);
			GameV11.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV11>.NativeClassPtr, 100689849);
		}

		// Token: 0x170046A2 RID: 18082
		// (get) Token: 0x0600DDCB RID: 56779 RVA: 0x003AA9C0 File Offset: 0x003A8BC0
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV11.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170046A3 RID: 18083
		// (get) Token: 0x0600DDCC RID: 56780 RVA: 0x003AAA08 File Offset: 0x003A8C08
		// (set) Token: 0x0600DDCD RID: 56781 RVA: 0x003AAA48 File Offset: 0x003A8C48
		public unsafe Il2CppStringArray IdentTypeIndex
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 267981, RefRangeEnd = 267983, XrefRangeStart = 267977, XrefRangeEnd = 267981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_get_IdentTypeIndex_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 267987, RefRangeEnd = 267988, XrefRangeStart = 267983, XrefRangeEnd = 267987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_set_IdentTypeIndex_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170046A4 RID: 18084
		// (get) Token: 0x0600DDCE RID: 56782 RVA: 0x003AAA8C File Offset: 0x003A8C8C
		// (set) Token: 0x0600DDCF RID: 56783 RVA: 0x003AAACC File Offset: 0x003A8CCC
		public unsafe Il2CppStringArray ResourceGrowerIndex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 267992, RefRangeEnd = 267993, XrefRangeStart = 267988, XrefRangeEnd = 267992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_get_ResourceGrowerIndex_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 267997, RefRangeEnd = 267998, XrefRangeStart = 267993, XrefRangeEnd = 267997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_set_ResourceGrowerIndex_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170046A5 RID: 18085
		// (get) Token: 0x0600DDD0 RID: 56784 RVA: 0x003AAB10 File Offset: 0x003A8D10
		// (set) Token: 0x0600DDD1 RID: 56785 RVA: 0x003AAB50 File Offset: 0x003A8D50
		public unsafe Il2CppStringArray GameIconIndex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268002, RefRangeEnd = 268003, XrefRangeStart = 267998, XrefRangeEnd = 268002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_get_GameIconIndex_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268007, RefRangeEnd = 268008, XrefRangeStart = 268003, XrefRangeEnd = 268007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_set_GameIconIndex_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170046A6 RID: 18086
		// (get) Token: 0x0600DDD2 RID: 56786 RVA: 0x003AAB94 File Offset: 0x003A8D94
		// (set) Token: 0x0600DDD3 RID: 56787 RVA: 0x003AABD4 File Offset: 0x003A8DD4
		public unsafe Il2CppStringArray ZoneIndex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268012, RefRangeEnd = 268013, XrefRangeStart = 268008, XrefRangeEnd = 268012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_get_ZoneIndex_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268017, RefRangeEnd = 268018, XrefRangeStart = 268013, XrefRangeEnd = 268017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_set_ZoneIndex_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170046A7 RID: 18087
		// (get) Token: 0x0600DDD4 RID: 56788 RVA: 0x003AAC18 File Offset: 0x003A8E18
		// (set) Token: 0x0600DDD5 RID: 56789 RVA: 0x003AAC58 File Offset: 0x003A8E58
		public unsafe Il2CppStringArray SceneGroupIndex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268022, RefRangeEnd = 268023, XrefRangeStart = 268018, XrefRangeEnd = 268022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_get_SceneGroupIndex_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268027, RefRangeEnd = 268028, XrefRangeStart = 268023, XrefRangeEnd = 268027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_set_SceneGroupIndex_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170046A8 RID: 18088
		// (get) Token: 0x0600DDD6 RID: 56790 RVA: 0x003AAC9C File Offset: 0x003A8E9C
		// (set) Token: 0x0600DDD7 RID: 56791 RVA: 0x003AACDC File Offset: 0x003A8EDC
		public unsafe Il2CppStringArray WeatherPatternIndex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268032, RefRangeEnd = 268033, XrefRangeStart = 268028, XrefRangeEnd = 268032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_get_WeatherPatternIndex_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268037, RefRangeEnd = 268038, XrefRangeStart = 268033, XrefRangeEnd = 268037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_set_WeatherPatternIndex_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170046A9 RID: 18089
		// (get) Token: 0x0600DDD8 RID: 56792 RVA: 0x003AAD20 File Offset: 0x003A8F20
		// (set) Token: 0x0600DDD9 RID: 56793 RVA: 0x003AAD60 File Offset: 0x003A8F60
		public unsafe Il2CppStringArray WeatherStateIndex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268042, RefRangeEnd = 268043, XrefRangeStart = 268038, XrefRangeEnd = 268042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_get_WeatherStateIndex_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268047, RefRangeEnd = 268048, XrefRangeStart = 268043, XrefRangeEnd = 268047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_set_WeatherStateIndex_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170046AA RID: 18090
		// (get) Token: 0x0600DDDA RID: 56794 RVA: 0x003AADA4 File Offset: 0x003A8FA4
		// (set) Token: 0x0600DDDB RID: 56795 RVA: 0x003AADE4 File Offset: 0x003A8FE4
		public unsafe Il2CppStringArray ComponentIndex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268052, RefRangeEnd = 268053, XrefRangeStart = 268048, XrefRangeEnd = 268052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_get_ComponentIndex_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268057, RefRangeEnd = 268058, XrefRangeStart = 268053, XrefRangeEnd = 268057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_set_ComponentIndex_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170046AB RID: 18091
		// (get) Token: 0x0600DDDC RID: 56796 RVA: 0x003AAE28 File Offset: 0x003A9028
		// (set) Token: 0x0600DDDD RID: 56797 RVA: 0x003AAE68 File Offset: 0x003A9068
		public unsafe Il2CppStringArray StatusEffectIndex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268062, RefRangeEnd = 268063, XrefRangeStart = 268058, XrefRangeEnd = 268062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_get_StatusEffectIndex_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268067, RefRangeEnd = 268068, XrefRangeStart = 268063, XrefRangeEnd = 268067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_set_StatusEffectIndex_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170046AC RID: 18092
		// (get) Token: 0x0600DDDE RID: 56798 RVA: 0x003AAEAC File Offset: 0x003A90AC
		// (set) Token: 0x0600DDDF RID: 56799 RVA: 0x003AAEEC File Offset: 0x003A90EC
		public unsafe Il2CppStringArray DisruptionAreaIndex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268072, RefRangeEnd = 268073, XrefRangeStart = 268068, XrefRangeEnd = 268072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_get_DisruptionAreaIndex_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268077, RefRangeEnd = 268078, XrefRangeStart = 268073, XrefRangeEnd = 268077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_set_DisruptionAreaIndex_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170046AD RID: 18093
		// (get) Token: 0x0600DDE0 RID: 56800 RVA: 0x003AAF30 File Offset: 0x003A9130
		// (set) Token: 0x0600DDE1 RID: 56801 RVA: 0x003AAF70 File Offset: 0x003A9170
		public unsafe Il2CppStringArray ThemeIndex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268082, RefRangeEnd = 268083, XrefRangeStart = 268078, XrefRangeEnd = 268082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_get_ThemeIndex_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268087, RefRangeEnd = 268088, XrefRangeStart = 268083, XrefRangeEnd = 268087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_set_ThemeIndex_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170046AE RID: 18094
		// (get) Token: 0x0600DDE2 RID: 56802 RVA: 0x003AAFB4 File Offset: 0x003A91B4
		// (set) Token: 0x0600DDE3 RID: 56803 RVA: 0x003AAFF4 File Offset: 0x003A91F4
		public unsafe Il2CppStringArray PlayerMusicIndex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268092, RefRangeEnd = 268093, XrefRangeStart = 268088, XrefRangeEnd = 268092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_get_PlayerMusicIndex_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268097, RefRangeEnd = 268098, XrefRangeStart = 268093, XrefRangeEnd = 268097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_set_PlayerMusicIndex_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170046AF RID: 18095
		// (get) Token: 0x0600DDE4 RID: 56804 RVA: 0x003AB038 File Offset: 0x003A9238
		// (set) Token: 0x0600DDE5 RID: 56805 RVA: 0x003AB078 File Offset: 0x003A9278
		public unsafe Il2CppStringArray PaletteIndex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268102, RefRangeEnd = 268103, XrefRangeStart = 268098, XrefRangeEnd = 268102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_get_PaletteIndex_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 268107, RefRangeEnd = 268108, XrefRangeStart = 268103, XrefRangeEnd = 268107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_set_PaletteIndex_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600DDE6 RID: 56806 RVA: 0x003AB0BC File Offset: 0x003A92BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268108, XrefRangeEnd = 268115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadSummaryData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV11.NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DDE7 RID: 56807 RVA: 0x003AB10C File Offset: 0x003A930C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268115, XrefRangeEnd = 268119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteSummaryData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV11.NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DDE8 RID: 56808 RVA: 0x003AB15C File Offset: 0x003A935C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268119, XrefRangeEnd = 268164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadGameData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV11.NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DDE9 RID: 56809 RVA: 0x003AB1AC File Offset: 0x003A93AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268164, XrefRangeEnd = 268180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteGameData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV11.NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DDEA RID: 56810 RVA: 0x003AB1FC File Offset: 0x003A93FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268180, XrefRangeEnd = 268206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(GameV11 expected, GameV11 actual, bool allowActorMovement = false)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowActorMovement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV11_GameV11_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DDEB RID: 56811 RVA: 0x003AB254 File Offset: 0x003A9454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268206, XrefRangeEnd = 268226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeSummaryFrom(GameV10 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV11.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV10_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DDEC RID: 56812 RVA: 0x003AB2A4 File Offset: 0x003A94A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268226, XrefRangeEnd = 268276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeMainDataFrom(GameV10 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV11.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV10_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DDED RID: 56813 RVA: 0x003AB2F4 File Offset: 0x003A94F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 268306, RefRangeEnd = 268308, XrefRangeStart = 268276, XrefRangeEnd = 268306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClaimActorIds(ActorIdProvider actorIdProvider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actorIdProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr_ClaimActorIds_Public_Void_ActorIdProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DDEE RID: 56814 RVA: 0x003AB338 File Offset: 0x003A9538
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 268400, RefRangeEnd = 268404, XrefRangeStart = 268308, XrefRangeEnd = 268400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameV11() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameV11>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV11.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DDEF RID: 56815 RVA: 0x00076D9A File Offset: 0x00074F9A
		public GameV11(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700468F RID: 18063
		// (get) Token: 0x0600DDF0 RID: 56816 RVA: 0x003AB374 File Offset: 0x003A9574
		// (set) Token: 0x0600DDF1 RID: 56817 RVA: 0x00076DA3 File Offset: 0x00074FA3
		public unsafe string GameName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_GameName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_GameName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004690 RID: 18064
		// (get) Token: 0x0600DDF2 RID: 56818 RVA: 0x003AB39C File Offset: 0x003A959C
		// (set) Token: 0x0600DDF3 RID: 56819 RVA: 0x00076DC2 File Offset: 0x00074FC2
		public unsafe int SaveSlotIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_SaveSlotIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_SaveSlotIndex)) = value;
			}
		}

		// Token: 0x17004691 RID: 18065
		// (get) Token: 0x0600DDF4 RID: 56820 RVA: 0x003AB3C4 File Offset: 0x003A95C4
		// (set) Token: 0x0600DDF5 RID: 56821 RVA: 0x00076DDD File Offset: 0x00074FDD
		public unsafe string DisplayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_DisplayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_DisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004692 RID: 18066
		// (get) Token: 0x0600DDF6 RID: 56822 RVA: 0x003AB3EC File Offset: 0x003A95EC
		// (set) Token: 0x0600DDF7 RID: 56823 RVA: 0x00076DFC File Offset: 0x00074FFC
		public unsafe GameSummaryV03 Summary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_Summary);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSummaryV03>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_Summary), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004693 RID: 18067
		// (get) Token: 0x0600DDF8 RID: 56824 RVA: 0x003AB41C File Offset: 0x003A961C
		// (set) Token: 0x0600DDF9 RID: 56825 RVA: 0x00076E1B File Offset: 0x0007501B
		public unsafe GameSettingsV01 GameSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_GameSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSettingsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_GameSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004694 RID: 18068
		// (get) Token: 0x0600DDFA RID: 56826 RVA: 0x003AB44C File Offset: 0x003A964C
		// (set) Token: 0x0600DDFB RID: 56827 RVA: 0x00076E3A File Offset: 0x0007503A
		public unsafe WorldV09 World
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_World);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV09>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_World), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004695 RID: 18069
		// (get) Token: 0x0600DDFC RID: 56828 RVA: 0x003AB47C File Offset: 0x003A967C
		// (set) Token: 0x0600DDFD RID: 56829 RVA: 0x00076E59 File Offset: 0x00075059
		public unsafe PlayerV12 Player
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_Player);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV12>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_Player), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004696 RID: 18070
		// (get) Token: 0x0600DDFE RID: 56830 RVA: 0x003AB4AC File Offset: 0x003A96AC
		// (set) Token: 0x0600DDFF RID: 56831 RVA: 0x00076E78 File Offset: 0x00075078
		public unsafe RanchV03 Ranch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_Ranch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchV03>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_Ranch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004697 RID: 18071
		// (get) Token: 0x0600DE00 RID: 56832 RVA: 0x003AB4DC File Offset: 0x003A96DC
		// (set) Token: 0x0600DE01 RID: 56833 RVA: 0x00076E97 File Offset: 0x00075097
		public unsafe List<ActorDataV04> Actors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_Actors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ActorDataV04>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_Actors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004698 RID: 18072
		// (get) Token: 0x0600DE02 RID: 56834 RVA: 0x003AB50C File Offset: 0x003A970C
		// (set) Token: 0x0600DE03 RID: 56835 RVA: 0x00076EB6 File Offset: 0x000750B6
		public unsafe PediaV01 Pedia
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_Pedia);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_Pedia), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004699 RID: 18073
		// (get) Token: 0x0600DE04 RID: 56836 RVA: 0x003AB53C File Offset: 0x003A973C
		// (set) Token: 0x0600DE05 RID: 56837 RVA: 0x00076ED5 File Offset: 0x000750D5
		public unsafe AppearancesV01 Appearances
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_Appearances);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AppearancesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_Appearances), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700469A RID: 18074
		// (get) Token: 0x0600DE06 RID: 56838 RVA: 0x003AB56C File Offset: 0x003A976C
		// (set) Token: 0x0600DE07 RID: 56839 RVA: 0x00076EF4 File Offset: 0x000750F4
		public unsafe SecretStyleDiscoveriesV01 SecretStyleDiscoveries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_SecretStyleDiscoveries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecretStyleDiscoveriesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_SecretStyleDiscoveries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700469B RID: 18075
		// (get) Token: 0x0600DE08 RID: 56840 RVA: 0x003AB59C File Offset: 0x003A979C
		// (set) Token: 0x0600DE09 RID: 56841 RVA: 0x00076F13 File Offset: 0x00075113
		public unsafe EventRecordV01 EventRecord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_EventRecord);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventRecordV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_EventRecord), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700469C RID: 18076
		// (get) Token: 0x0600DE0A RID: 56842 RVA: 0x003AB5CC File Offset: 0x003A97CC
		// (set) Token: 0x0600DE0B RID: 56843 RVA: 0x00076F32 File Offset: 0x00075132
		public unsafe WeatherV01 Weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_Weather);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_Weather), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700469D RID: 18077
		// (get) Token: 0x0600DE0C RID: 56844 RVA: 0x003AB5FC File Offset: 0x003A97FC
		// (set) Token: 0x0600DE0D RID: 56845 RVA: 0x00076F51 File Offset: 0x00075151
		public unsafe DroneV02 Drone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_Drone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_Drone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700469E RID: 18078
		// (get) Token: 0x0600DE0E RID: 56846 RVA: 0x003AB62C File Offset: 0x003A982C
		// (set) Token: 0x0600DE0F RID: 56847 RVA: 0x00076F70 File Offset: 0x00075170
		public unsafe MetaGameDirectorDataV02 MetaGameDirectorData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_MetaGameDirectorData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetaGameDirectorDataV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_MetaGameDirectorData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700469F RID: 18079
		// (get) Token: 0x0600DE10 RID: 56848 RVA: 0x003AB65C File Offset: 0x003A985C
		// (set) Token: 0x0600DE11 RID: 56849 RVA: 0x00076F8F File Offset: 0x0007518F
		public unsafe RadiantSlimesV03 RadiantSlimesData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_RadiantSlimesData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RadiantSlimesV03>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_RadiantSlimesData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170046A0 RID: 18080
		// (get) Token: 0x0600DE12 RID: 56850 RVA: 0x003AB68C File Offset: 0x003A988C
		// (set) Token: 0x0600DE13 RID: 56851 RVA: 0x00076FAE File Offset: 0x000751AE
		public unsafe IndexTableLookupV01 SummaryIndexTableLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_SummaryIndexTableLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IndexTableLookupV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_SummaryIndexTableLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170046A1 RID: 18081
		// (get) Token: 0x0600DE14 RID: 56852 RVA: 0x003AB6BC File Offset: 0x003A98BC
		// (set) Token: 0x0600DE15 RID: 56853 RVA: 0x00076FCD File Offset: 0x000751CD
		public unsafe IndexTableLookupV01 MainIndexTableLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_MainIndexTableLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IndexTableLookupV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.NativeFieldInfoPtr_MainIndexTableLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400905A RID: 36954
		private static readonly IntPtr NativeFieldInfoPtr_GameName;

		// Token: 0x0400905B RID: 36955
		private static readonly IntPtr NativeFieldInfoPtr_SaveSlotIndex;

		// Token: 0x0400905C RID: 36956
		private static readonly IntPtr NativeFieldInfoPtr_DisplayName;

		// Token: 0x0400905D RID: 36957
		private static readonly IntPtr NativeFieldInfoPtr_Summary;

		// Token: 0x0400905E RID: 36958
		private static readonly IntPtr NativeFieldInfoPtr_GameSettings;

		// Token: 0x0400905F RID: 36959
		private static readonly IntPtr NativeFieldInfoPtr_World;

		// Token: 0x04009060 RID: 36960
		private static readonly IntPtr NativeFieldInfoPtr_Player;

		// Token: 0x04009061 RID: 36961
		private static readonly IntPtr NativeFieldInfoPtr_Ranch;

		// Token: 0x04009062 RID: 36962
		private static readonly IntPtr NativeFieldInfoPtr_Actors;

		// Token: 0x04009063 RID: 36963
		private static readonly IntPtr NativeFieldInfoPtr_Pedia;

		// Token: 0x04009064 RID: 36964
		private static readonly IntPtr NativeFieldInfoPtr_Appearances;

		// Token: 0x04009065 RID: 36965
		private static readonly IntPtr NativeFieldInfoPtr_SecretStyleDiscoveries;

		// Token: 0x04009066 RID: 36966
		private static readonly IntPtr NativeFieldInfoPtr_EventRecord;

		// Token: 0x04009067 RID: 36967
		private static readonly IntPtr NativeFieldInfoPtr_Weather;

		// Token: 0x04009068 RID: 36968
		private static readonly IntPtr NativeFieldInfoPtr_Drone;

		// Token: 0x04009069 RID: 36969
		private static readonly IntPtr NativeFieldInfoPtr_MetaGameDirectorData;

		// Token: 0x0400906A RID: 36970
		private static readonly IntPtr NativeFieldInfoPtr_RadiantSlimesData;

		// Token: 0x0400906B RID: 36971
		private static readonly IntPtr NativeFieldInfoPtr_SummaryIndexTableLookup;

		// Token: 0x0400906C RID: 36972
		private static readonly IntPtr NativeFieldInfoPtr_MainIndexTableLookup;

		// Token: 0x0400906D RID: 36973
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400906E RID: 36974
		private static readonly IntPtr NativeMethodInfoPtr_get_IdentTypeIndex_Public_get_Il2CppStringArray_0;

		// Token: 0x0400906F RID: 36975
		private static readonly IntPtr NativeMethodInfoPtr_set_IdentTypeIndex_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x04009070 RID: 36976
		private static readonly IntPtr NativeMethodInfoPtr_get_ResourceGrowerIndex_Public_get_Il2CppStringArray_0;

		// Token: 0x04009071 RID: 36977
		private static readonly IntPtr NativeMethodInfoPtr_set_ResourceGrowerIndex_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x04009072 RID: 36978
		private static readonly IntPtr NativeMethodInfoPtr_get_GameIconIndex_Public_get_Il2CppStringArray_0;

		// Token: 0x04009073 RID: 36979
		private static readonly IntPtr NativeMethodInfoPtr_set_GameIconIndex_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x04009074 RID: 36980
		private static readonly IntPtr NativeMethodInfoPtr_get_ZoneIndex_Public_get_Il2CppStringArray_0;

		// Token: 0x04009075 RID: 36981
		private static readonly IntPtr NativeMethodInfoPtr_set_ZoneIndex_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x04009076 RID: 36982
		private static readonly IntPtr NativeMethodInfoPtr_get_SceneGroupIndex_Public_get_Il2CppStringArray_0;

		// Token: 0x04009077 RID: 36983
		private static readonly IntPtr NativeMethodInfoPtr_set_SceneGroupIndex_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x04009078 RID: 36984
		private static readonly IntPtr NativeMethodInfoPtr_get_WeatherPatternIndex_Public_get_Il2CppStringArray_0;

		// Token: 0x04009079 RID: 36985
		private static readonly IntPtr NativeMethodInfoPtr_set_WeatherPatternIndex_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x0400907A RID: 36986
		private static readonly IntPtr NativeMethodInfoPtr_get_WeatherStateIndex_Public_get_Il2CppStringArray_0;

		// Token: 0x0400907B RID: 36987
		private static readonly IntPtr NativeMethodInfoPtr_set_WeatherStateIndex_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x0400907C RID: 36988
		private static readonly IntPtr NativeMethodInfoPtr_get_ComponentIndex_Public_get_Il2CppStringArray_0;

		// Token: 0x0400907D RID: 36989
		private static readonly IntPtr NativeMethodInfoPtr_set_ComponentIndex_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x0400907E RID: 36990
		private static readonly IntPtr NativeMethodInfoPtr_get_StatusEffectIndex_Public_get_Il2CppStringArray_0;

		// Token: 0x0400907F RID: 36991
		private static readonly IntPtr NativeMethodInfoPtr_set_StatusEffectIndex_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x04009080 RID: 36992
		private static readonly IntPtr NativeMethodInfoPtr_get_DisruptionAreaIndex_Public_get_Il2CppStringArray_0;

		// Token: 0x04009081 RID: 36993
		private static readonly IntPtr NativeMethodInfoPtr_set_DisruptionAreaIndex_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x04009082 RID: 36994
		private static readonly IntPtr NativeMethodInfoPtr_get_ThemeIndex_Public_get_Il2CppStringArray_0;

		// Token: 0x04009083 RID: 36995
		private static readonly IntPtr NativeMethodInfoPtr_set_ThemeIndex_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x04009084 RID: 36996
		private static readonly IntPtr NativeMethodInfoPtr_get_PlayerMusicIndex_Public_get_Il2CppStringArray_0;

		// Token: 0x04009085 RID: 36997
		private static readonly IntPtr NativeMethodInfoPtr_set_PlayerMusicIndex_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x04009086 RID: 36998
		private static readonly IntPtr NativeMethodInfoPtr_get_PaletteIndex_Public_get_Il2CppStringArray_0;

		// Token: 0x04009087 RID: 36999
		private static readonly IntPtr NativeMethodInfoPtr_set_PaletteIndex_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x04009088 RID: 37000
		private static readonly IntPtr NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009089 RID: 37001
		private static readonly IntPtr NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400908A RID: 37002
		private static readonly IntPtr NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400908B RID: 37003
		private static readonly IntPtr NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400908C RID: 37004
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV11_GameV11_Boolean_0;

		// Token: 0x0400908D RID: 37005
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV10_0;

		// Token: 0x0400908E RID: 37006
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV10_0;

		// Token: 0x0400908F RID: 37007
		private static readonly IntPtr NativeMethodInfoPtr_ClaimActorIds_Public_Void_ActorIdProvider_0;

		// Token: 0x04009090 RID: 37008
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001699 RID: 5785
		public sealed class UpgradeMigrationData : ValueType
		{
			// Token: 0x06017FAA RID: 98218 RVA: 0x005A5340 File Offset: 0x005A3540
			// Note: this type is marked as 'beforefieldinit'.
			static UpgradeMigrationData()
			{
				Il2CppClassPointerStore<GameV11.UpgradeMigrationData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameV11>.NativeClassPtr, "UpgradeMigrationData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameV11.UpgradeMigrationData>.NativeClassPtr);
				GameV11.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11.UpgradeMigrationData>.NativeClassPtr, "UpgradeComponentReferenceID");
				GameV11.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11.UpgradeMigrationData>.NativeClassPtr, "UpgradeDefinitionID");
				GameV11.UpgradeMigrationData.NativeFieldInfoPtr_PediaEntryId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV11.UpgradeMigrationData>.NativeClassPtr, "PediaEntryId");
			}

			// Token: 0x06017FAB RID: 98219 RVA: 0x000CAD6C File Offset: 0x000C8F6C
			public UpgradeMigrationData(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06017FAC RID: 98220 RVA: 0x000CAD75 File Offset: 0x000C8F75
			public UpgradeMigrationData() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameV11.UpgradeMigrationData>.NativeClassPtr))
			{
			}

			// Token: 0x17007AF6 RID: 31478
			// (get) Token: 0x06017FAD RID: 98221 RVA: 0x005A53A8 File Offset: 0x005A35A8
			// (set) Token: 0x06017FAE RID: 98222 RVA: 0x000CAD87 File Offset: 0x000C8F87
			public unsafe string UpgradeComponentReferenceID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17007AF7 RID: 31479
			// (get) Token: 0x06017FAF RID: 98223 RVA: 0x005A53D0 File Offset: 0x005A35D0
			// (set) Token: 0x06017FB0 RID: 98224 RVA: 0x000CADA6 File Offset: 0x000C8FA6
			public unsafe int UpgradeDefinitionID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID)) = value;
				}
			}

			// Token: 0x17007AF8 RID: 31480
			// (get) Token: 0x06017FB1 RID: 98225 RVA: 0x005A53F8 File Offset: 0x005A35F8
			// (set) Token: 0x06017FB2 RID: 98226 RVA: 0x000CADC1 File Offset: 0x000C8FC1
			public unsafe string PediaEntryId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.UpgradeMigrationData.NativeFieldInfoPtr_PediaEntryId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV11.UpgradeMigrationData.NativeFieldInfoPtr_PediaEntryId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400F846 RID: 63558
			private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponentReferenceID;

			// Token: 0x0400F847 RID: 63559
			private static readonly IntPtr NativeFieldInfoPtr_UpgradeDefinitionID;

			// Token: 0x0400F848 RID: 63560
			private static readonly IntPtr NativeFieldInfoPtr_PediaEntryId;
		}
	}
}
