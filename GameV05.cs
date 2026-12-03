using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A92 RID: 2706
	public class GameV05 : VersionedGamePersistedDataSet<GameV04>
	{
		// Token: 0x0600DC55 RID: 56405 RVA: 0x003A64FC File Offset: 0x003A46FC
		// Note: this type is marked as 'beforefieldinit'.
		static GameV05()
		{
			Il2CppClassPointerStore<GameV05>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "GameV05");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameV05>.NativeClassPtr);
			GameV05.NativeFieldInfoPtr_GameName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "GameName");
			GameV05.NativeFieldInfoPtr_SaveSlotIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "SaveSlotIndex");
			GameV05.NativeFieldInfoPtr_DisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "DisplayName");
			GameV05.NativeFieldInfoPtr_IdentTypeIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "IdentTypeIndex");
			GameV05.NativeFieldInfoPtr_ResourceGrowerIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "ResourceGrowerIndex");
			GameV05.NativeFieldInfoPtr_GameIconIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "GameIconIndex");
			GameV05.NativeFieldInfoPtr_ZoneIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "ZoneIndex");
			GameV05.NativeFieldInfoPtr_Summary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "Summary");
			GameV05.NativeFieldInfoPtr_GameSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "GameSettings");
			GameV05.NativeFieldInfoPtr_World = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "World");
			GameV05.NativeFieldInfoPtr_Player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "Player");
			GameV05.NativeFieldInfoPtr_Ranch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "Ranch");
			GameV05.NativeFieldInfoPtr_Actors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "Actors");
			GameV05.NativeFieldInfoPtr_Pedia = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "Pedia");
			GameV05.NativeFieldInfoPtr_Appearances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "Appearances");
			GameV05.NativeFieldInfoPtr_SecretStyleDiscoveries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "SecretStyleDiscoveries");
			GameV05.NativeFieldInfoPtr_SceneGroupIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "SceneGroupIndex");
			GameV05.NativeFieldInfoPtr_WeatherIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "WeatherIndex");
			GameV05.NativeFieldInfoPtr_EventRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "EventRecord");
			GameV05.NativeFieldInfoPtr_ComponentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "ComponentIndex");
			GameV05.NativeFieldInfoPtr_StatusEffectIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "StatusEffectIndex");
			GameV05.NativeFieldInfoPtr_Weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "Weather");
			GameV05.NativeFieldInfoPtr__treasurePodUpgradeMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "_treasurePodUpgradeMap");
			GameV05.NativeFieldInfoPtr__gadgetDefinitionPediaEntryMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "_gadgetDefinitionPediaEntryMap");
			GameV05.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV05>.NativeClassPtr, 100689740);
			GameV05.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV05>.NativeClassPtr, 100689741);
			GameV05.NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV05>.NativeClassPtr, 100689742);
			GameV05.NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV05>.NativeClassPtr, 100689743);
			GameV05.NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV05>.NativeClassPtr, 100689744);
			GameV05.NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV05>.NativeClassPtr, 100689745);
			GameV05.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV05_GameV05_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV05>.NativeClassPtr, 100689746);
			GameV05.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV04_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV05>.NativeClassPtr, 100689747);
			GameV05.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV04_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV05>.NativeClassPtr, 100689748);
			GameV05.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV05>.NativeClassPtr, 100689749);
		}

		// Token: 0x17004607 RID: 17927
		// (get) Token: 0x0600DC56 RID: 56406 RVA: 0x003A67D4 File Offset: 0x003A49D4
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264697, XrefRangeEnd = 264699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV05.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004608 RID: 17928
		// (get) Token: 0x0600DC57 RID: 56407 RVA: 0x003A6818 File Offset: 0x003A4A18
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV05.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DC58 RID: 56408 RVA: 0x003A6860 File Offset: 0x003A4A60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadSummaryData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV05.NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC59 RID: 56409 RVA: 0x003A68B0 File Offset: 0x003A4AB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteSummaryData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV05.NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC5A RID: 56410 RVA: 0x003A6900 File Offset: 0x003A4B00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264699, XrefRangeEnd = 264738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadGameData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV05.NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC5B RID: 56411 RVA: 0x003A6950 File Offset: 0x003A4B50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264738, XrefRangeEnd = 264756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteGameData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV05.NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC5C RID: 56412 RVA: 0x003A69A0 File Offset: 0x003A4BA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264756, XrefRangeEnd = 264787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(GameV05 expected, GameV05 actual, bool allowActorMovement = false)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowActorMovement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV05.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV05_GameV05_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC5D RID: 56413 RVA: 0x003A69F8 File Offset: 0x003A4BF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeSummaryFrom(GameV04 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV05.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV04_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC5E RID: 56414 RVA: 0x003A6A48 File Offset: 0x003A4C48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264787, XrefRangeEnd = 264923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeMainDataFrom(GameV04 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV05.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV04_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC5F RID: 56415 RVA: 0x003A6A98 File Offset: 0x003A4C98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264923, XrefRangeEnd = 266323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameV05() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameV05>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV05.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC60 RID: 56416 RVA: 0x00075B90 File Offset: 0x00073D90
		public GameV05(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170045EF RID: 17903
		// (get) Token: 0x0600DC61 RID: 56417 RVA: 0x003A6AD4 File Offset: 0x003A4CD4
		// (set) Token: 0x0600DC62 RID: 56418 RVA: 0x00075B99 File Offset: 0x00073D99
		public unsafe string GameName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_GameName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_GameName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170045F0 RID: 17904
		// (get) Token: 0x0600DC63 RID: 56419 RVA: 0x003A6AFC File Offset: 0x003A4CFC
		// (set) Token: 0x0600DC64 RID: 56420 RVA: 0x00075BB8 File Offset: 0x00073DB8
		public unsafe int SaveSlotIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_SaveSlotIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_SaveSlotIndex)) = value;
			}
		}

		// Token: 0x170045F1 RID: 17905
		// (get) Token: 0x0600DC65 RID: 56421 RVA: 0x003A6B24 File Offset: 0x003A4D24
		// (set) Token: 0x0600DC66 RID: 56422 RVA: 0x00075BD3 File Offset: 0x00073DD3
		public unsafe string DisplayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_DisplayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_DisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170045F2 RID: 17906
		// (get) Token: 0x0600DC67 RID: 56423 RVA: 0x003A6B4C File Offset: 0x003A4D4C
		// (set) Token: 0x0600DC68 RID: 56424 RVA: 0x00075BF2 File Offset: 0x00073DF2
		public unsafe IdentifiableTypeIndexTableV01 IdentTypeIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_IdentTypeIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_IdentTypeIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045F3 RID: 17907
		// (get) Token: 0x0600DC69 RID: 56425 RVA: 0x003A6B7C File Offset: 0x003A4D7C
		// (set) Token: 0x0600DC6A RID: 56426 RVA: 0x00075C11 File Offset: 0x00073E11
		public unsafe ResourceGrowerIndexTableV01 ResourceGrowerIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_ResourceGrowerIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceGrowerIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_ResourceGrowerIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045F4 RID: 17908
		// (get) Token: 0x0600DC6B RID: 56427 RVA: 0x003A6BAC File Offset: 0x003A4DAC
		// (set) Token: 0x0600DC6C RID: 56428 RVA: 0x00075C30 File Offset: 0x00073E30
		public unsafe GameIconIndexTableV01 GameIconIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_GameIconIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameIconIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_GameIconIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045F5 RID: 17909
		// (get) Token: 0x0600DC6D RID: 56429 RVA: 0x003A6BDC File Offset: 0x003A4DDC
		// (set) Token: 0x0600DC6E RID: 56430 RVA: 0x00075C4F File Offset: 0x00073E4F
		public unsafe ZoneIndexTableV01 ZoneIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_ZoneIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_ZoneIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045F6 RID: 17910
		// (get) Token: 0x0600DC6F RID: 56431 RVA: 0x003A6C0C File Offset: 0x003A4E0C
		// (set) Token: 0x0600DC70 RID: 56432 RVA: 0x00075C6E File Offset: 0x00073E6E
		public unsafe GameSummaryV01 Summary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_Summary);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSummaryV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_Summary), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045F7 RID: 17911
		// (get) Token: 0x0600DC71 RID: 56433 RVA: 0x003A6C3C File Offset: 0x003A4E3C
		// (set) Token: 0x0600DC72 RID: 56434 RVA: 0x00075C8D File Offset: 0x00073E8D
		public unsafe GameSettingsV01 GameSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_GameSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSettingsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_GameSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045F8 RID: 17912
		// (get) Token: 0x0600DC73 RID: 56435 RVA: 0x003A6C6C File Offset: 0x003A4E6C
		// (set) Token: 0x0600DC74 RID: 56436 RVA: 0x00075CAC File Offset: 0x00073EAC
		public unsafe WorldV05 World
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_World);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV05>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_World), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045F9 RID: 17913
		// (get) Token: 0x0600DC75 RID: 56437 RVA: 0x003A6C9C File Offset: 0x003A4E9C
		// (set) Token: 0x0600DC76 RID: 56438 RVA: 0x00075CCB File Offset: 0x00073ECB
		public unsafe PlayerV05 Player
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_Player);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV05>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_Player), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045FA RID: 17914
		// (get) Token: 0x0600DC77 RID: 56439 RVA: 0x003A6CCC File Offset: 0x003A4ECC
		// (set) Token: 0x0600DC78 RID: 56440 RVA: 0x00075CEA File Offset: 0x00073EEA
		public unsafe RanchV02 Ranch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_Ranch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_Ranch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045FB RID: 17915
		// (get) Token: 0x0600DC79 RID: 56441 RVA: 0x003A6CFC File Offset: 0x003A4EFC
		// (set) Token: 0x0600DC7A RID: 56442 RVA: 0x00075D09 File Offset: 0x00073F09
		public unsafe List<ActorDataV02> Actors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_Actors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ActorDataV02>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_Actors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045FC RID: 17916
		// (get) Token: 0x0600DC7B RID: 56443 RVA: 0x003A6D2C File Offset: 0x003A4F2C
		// (set) Token: 0x0600DC7C RID: 56444 RVA: 0x00075D28 File Offset: 0x00073F28
		public unsafe PediaV01 Pedia
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_Pedia);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_Pedia), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045FD RID: 17917
		// (get) Token: 0x0600DC7D RID: 56445 RVA: 0x003A6D5C File Offset: 0x003A4F5C
		// (set) Token: 0x0600DC7E RID: 56446 RVA: 0x00075D47 File Offset: 0x00073F47
		public unsafe AppearancesV01 Appearances
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_Appearances);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AppearancesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_Appearances), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045FE RID: 17918
		// (get) Token: 0x0600DC7F RID: 56447 RVA: 0x003A6D8C File Offset: 0x003A4F8C
		// (set) Token: 0x0600DC80 RID: 56448 RVA: 0x00075D66 File Offset: 0x00073F66
		public unsafe SecretStyleDiscoveriesV01 SecretStyleDiscoveries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_SecretStyleDiscoveries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecretStyleDiscoveriesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_SecretStyleDiscoveries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045FF RID: 17919
		// (get) Token: 0x0600DC81 RID: 56449 RVA: 0x003A6DBC File Offset: 0x003A4FBC
		// (set) Token: 0x0600DC82 RID: 56450 RVA: 0x00075D85 File Offset: 0x00073F85
		public unsafe SceneGroupIndexTableV01 SceneGroupIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_SceneGroupIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroupIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_SceneGroupIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004600 RID: 17920
		// (get) Token: 0x0600DC83 RID: 56451 RVA: 0x003A6DEC File Offset: 0x003A4FEC
		// (set) Token: 0x0600DC84 RID: 56452 RVA: 0x00075DA4 File Offset: 0x00073FA4
		public unsafe WeatherIndexTableV01 WeatherIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_WeatherIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_WeatherIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004601 RID: 17921
		// (get) Token: 0x0600DC85 RID: 56453 RVA: 0x003A6E1C File Offset: 0x003A501C
		// (set) Token: 0x0600DC86 RID: 56454 RVA: 0x00075DC3 File Offset: 0x00073FC3
		public unsafe EventRecordV01 EventRecord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_EventRecord);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventRecordV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_EventRecord), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004602 RID: 17922
		// (get) Token: 0x0600DC87 RID: 56455 RVA: 0x003A6E4C File Offset: 0x003A504C
		// (set) Token: 0x0600DC88 RID: 56456 RVA: 0x00075DE2 File Offset: 0x00073FE2
		public unsafe UpgradeComponentIndexTableV01 ComponentIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_ComponentIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_ComponentIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004603 RID: 17923
		// (get) Token: 0x0600DC89 RID: 56457 RVA: 0x003A6E7C File Offset: 0x003A507C
		// (set) Token: 0x0600DC8A RID: 56458 RVA: 0x00075E01 File Offset: 0x00074001
		public unsafe StatusEffectIndexTableV01 StatusEffectIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_StatusEffectIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StatusEffectIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_StatusEffectIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004604 RID: 17924
		// (get) Token: 0x0600DC8B RID: 56459 RVA: 0x003A6EAC File Offset: 0x003A50AC
		// (set) Token: 0x0600DC8C RID: 56460 RVA: 0x00075E20 File Offset: 0x00074020
		public unsafe WeatherV01 Weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_Weather);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr_Weather), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004605 RID: 17925
		// (get) Token: 0x0600DC8D RID: 56461 RVA: 0x003A6EDC File Offset: 0x003A50DC
		// (set) Token: 0x0600DC8E RID: 56462 RVA: 0x00075E3F File Offset: 0x0007403F
		public unsafe Dictionary<string, string> _treasurePodUpgradeMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr__treasurePodUpgradeMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr__treasurePodUpgradeMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004606 RID: 17926
		// (get) Token: 0x0600DC8F RID: 56463 RVA: 0x003A6F0C File Offset: 0x003A510C
		// (set) Token: 0x0600DC90 RID: 56464 RVA: 0x00075E5E File Offset: 0x0007405E
		public unsafe Dictionary<string, string> _gadgetDefinitionPediaEntryMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr__gadgetDefinitionPediaEntryMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV05.NativeFieldInfoPtr__gadgetDefinitionPediaEntryMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008F85 RID: 36741
		private static readonly IntPtr NativeFieldInfoPtr_GameName;

		// Token: 0x04008F86 RID: 36742
		private static readonly IntPtr NativeFieldInfoPtr_SaveSlotIndex;

		// Token: 0x04008F87 RID: 36743
		private static readonly IntPtr NativeFieldInfoPtr_DisplayName;

		// Token: 0x04008F88 RID: 36744
		private static readonly IntPtr NativeFieldInfoPtr_IdentTypeIndex;

		// Token: 0x04008F89 RID: 36745
		private static readonly IntPtr NativeFieldInfoPtr_ResourceGrowerIndex;

		// Token: 0x04008F8A RID: 36746
		private static readonly IntPtr NativeFieldInfoPtr_GameIconIndex;

		// Token: 0x04008F8B RID: 36747
		private static readonly IntPtr NativeFieldInfoPtr_ZoneIndex;

		// Token: 0x04008F8C RID: 36748
		private static readonly IntPtr NativeFieldInfoPtr_Summary;

		// Token: 0x04008F8D RID: 36749
		private static readonly IntPtr NativeFieldInfoPtr_GameSettings;

		// Token: 0x04008F8E RID: 36750
		private static readonly IntPtr NativeFieldInfoPtr_World;

		// Token: 0x04008F8F RID: 36751
		private static readonly IntPtr NativeFieldInfoPtr_Player;

		// Token: 0x04008F90 RID: 36752
		private static readonly IntPtr NativeFieldInfoPtr_Ranch;

		// Token: 0x04008F91 RID: 36753
		private static readonly IntPtr NativeFieldInfoPtr_Actors;

		// Token: 0x04008F92 RID: 36754
		private static readonly IntPtr NativeFieldInfoPtr_Pedia;

		// Token: 0x04008F93 RID: 36755
		private static readonly IntPtr NativeFieldInfoPtr_Appearances;

		// Token: 0x04008F94 RID: 36756
		private static readonly IntPtr NativeFieldInfoPtr_SecretStyleDiscoveries;

		// Token: 0x04008F95 RID: 36757
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroupIndex;

		// Token: 0x04008F96 RID: 36758
		private static readonly IntPtr NativeFieldInfoPtr_WeatherIndex;

		// Token: 0x04008F97 RID: 36759
		private static readonly IntPtr NativeFieldInfoPtr_EventRecord;

		// Token: 0x04008F98 RID: 36760
		private static readonly IntPtr NativeFieldInfoPtr_ComponentIndex;

		// Token: 0x04008F99 RID: 36761
		private static readonly IntPtr NativeFieldInfoPtr_StatusEffectIndex;

		// Token: 0x04008F9A RID: 36762
		private static readonly IntPtr NativeFieldInfoPtr_Weather;

		// Token: 0x04008F9B RID: 36763
		private static readonly IntPtr NativeFieldInfoPtr__treasurePodUpgradeMap;

		// Token: 0x04008F9C RID: 36764
		private static readonly IntPtr NativeFieldInfoPtr__gadgetDefinitionPediaEntryMap;

		// Token: 0x04008F9D RID: 36765
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008F9E RID: 36766
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008F9F RID: 36767
		private static readonly IntPtr NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008FA0 RID: 36768
		private static readonly IntPtr NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008FA1 RID: 36769
		private static readonly IntPtr NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008FA2 RID: 36770
		private static readonly IntPtr NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008FA3 RID: 36771
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV05_GameV05_Boolean_0;

		// Token: 0x04008FA4 RID: 36772
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV04_0;

		// Token: 0x04008FA5 RID: 36773
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV04_0;

		// Token: 0x04008FA6 RID: 36774
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001691 RID: 5777
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.GameV05+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017F65 RID: 98149 RVA: 0x005A4AD8 File Offset: 0x005A2CD8
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<GameV05.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameV05>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameV05.__c>.NativeClassPtr);
				GameV05.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05.__c>.NativeClassPtr, "<>9");
				GameV05.__c.NativeFieldInfoPtr___9__32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV05.__c>.NativeClassPtr, "<>9__32_0");
				GameV05.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV05.__c>.NativeClassPtr, 100689751);
				GameV05.__c.NativeMethodInfoPtr__UpgradeMainDataFrom_b__32_0_Internal_ActorDataV02_ActorDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV05.__c>.NativeClassPtr, 100689752);
			}

			// Token: 0x06017F66 RID: 98150 RVA: 0x005A4B54 File Offset: 0x005A2D54
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameV05.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV05.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F67 RID: 98151 RVA: 0x005A4B90 File Offset: 0x005A2D90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264693, XrefRangeEnd = 264697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ActorDataV02 _UpgradeMainDataFrom_b__32_0(ActorDataV01 v01)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(v01);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV05.__c.NativeMethodInfoPtr__UpgradeMainDataFrom_b__32_0_Internal_ActorDataV02_ActorDataV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ActorDataV02>(intPtr3) : null;
			}

			// Token: 0x06017F68 RID: 98152 RVA: 0x000CAAA1 File Offset: 0x000C8CA1
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AE1 RID: 31457
			// (get) Token: 0x06017F69 RID: 98153 RVA: 0x005A4BE0 File Offset: 0x005A2DE0
			// (set) Token: 0x06017F6A RID: 98154 RVA: 0x000CAAAA File Offset: 0x000C8CAA
			public unsafe static GameV05.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameV05.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameV05.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameV05.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AE2 RID: 31458
			// (get) Token: 0x06017F6B RID: 98155 RVA: 0x005A4C08 File Offset: 0x005A2E08
			// (set) Token: 0x06017F6C RID: 98156 RVA: 0x000CAABC File Offset: 0x000C8CBC
			public unsafe static Func<ActorDataV01, ActorDataV02> __9__32_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameV05.__c.NativeFieldInfoPtr___9__32_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ActorDataV01, ActorDataV02>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameV05.__c.NativeFieldInfoPtr___9__32_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F82B RID: 63531
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F82C RID: 63532
			private static readonly IntPtr NativeFieldInfoPtr___9__32_0;

			// Token: 0x0400F82D RID: 63533
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F82E RID: 63534
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeMainDataFrom_b__32_0_Internal_ActorDataV02_ActorDataV01_0;
		}
	}
}
