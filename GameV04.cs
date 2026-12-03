using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A91 RID: 2705
	public class GameV04 : VersionedGamePersistedDataSet<GameV03>
	{
		// Token: 0x0600DC1D RID: 56349 RVA: 0x003A5B44 File Offset: 0x003A3D44
		// Note: this type is marked as 'beforefieldinit'.
		static GameV04()
		{
			Il2CppClassPointerStore<GameV04>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "GameV04");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameV04>.NativeClassPtr);
			GameV04.NativeFieldInfoPtr_GameName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "GameName");
			GameV04.NativeFieldInfoPtr_SaveSlotIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "SaveSlotIndex");
			GameV04.NativeFieldInfoPtr_DisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "DisplayName");
			GameV04.NativeFieldInfoPtr_IdentTypeIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "IdentTypeIndex");
			GameV04.NativeFieldInfoPtr_ResourceGrowerIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "ResourceGrowerIndex");
			GameV04.NativeFieldInfoPtr_GameIconIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "GameIconIndex");
			GameV04.NativeFieldInfoPtr_ZoneIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "ZoneIndex");
			GameV04.NativeFieldInfoPtr_Summary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "Summary");
			GameV04.NativeFieldInfoPtr_GameSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "GameSettings");
			GameV04.NativeFieldInfoPtr_World = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "World");
			GameV04.NativeFieldInfoPtr_Player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "Player");
			GameV04.NativeFieldInfoPtr_Ranch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "Ranch");
			GameV04.NativeFieldInfoPtr_Actors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "Actors");
			GameV04.NativeFieldInfoPtr_Pedia = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "Pedia");
			GameV04.NativeFieldInfoPtr_Appearances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "Appearances");
			GameV04.NativeFieldInfoPtr_SecretStyleDiscoveries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "SecretStyleDiscoveries");
			GameV04.NativeFieldInfoPtr_SceneGroupIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "SceneGroupIndex");
			GameV04.NativeFieldInfoPtr_WeatherIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "WeatherIndex");
			GameV04.NativeFieldInfoPtr_EventRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "EventRecord");
			GameV04.NativeFieldInfoPtr_ComponentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "ComponentIndex");
			GameV04.NativeFieldInfoPtr_StatusEffectIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "StatusEffectIndex");
			GameV04.NativeFieldInfoPtr_Weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameV04>.NativeClassPtr, "Weather");
			GameV04.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV04>.NativeClassPtr, 100689730);
			GameV04.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV04>.NativeClassPtr, 100689731);
			GameV04.NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV04>.NativeClassPtr, 100689732);
			GameV04.NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV04>.NativeClassPtr, 100689733);
			GameV04.NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV04>.NativeClassPtr, 100689734);
			GameV04.NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV04>.NativeClassPtr, 100689735);
			GameV04.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV04_GameV04_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV04>.NativeClassPtr, 100689736);
			GameV04.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV04>.NativeClassPtr, 100689737);
			GameV04.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV04>.NativeClassPtr, 100689738);
			GameV04.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameV04>.NativeClassPtr, 100689739);
		}

		// Token: 0x170045ED RID: 17901
		// (get) Token: 0x0600DC1E RID: 56350 RVA: 0x003A5DF4 File Offset: 0x003A3FF4
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264487, XrefRangeEnd = 264489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV04.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170045EE RID: 17902
		// (get) Token: 0x0600DC1F RID: 56351 RVA: 0x003A5E38 File Offset: 0x003A4038
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV04.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DC20 RID: 56352 RVA: 0x003A5E80 File Offset: 0x003A4080
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadSummaryData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV04.NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC21 RID: 56353 RVA: 0x003A5ED0 File Offset: 0x003A40D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteSummaryData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV04.NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC22 RID: 56354 RVA: 0x003A5F20 File Offset: 0x003A4120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264489, XrefRangeEnd = 264528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadGameData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV04.NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC23 RID: 56355 RVA: 0x003A5F70 File Offset: 0x003A4170
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264528, XrefRangeEnd = 264546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteGameData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV04.NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC24 RID: 56356 RVA: 0x003A5FC0 File Offset: 0x003A41C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264546, XrefRangeEnd = 264577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(GameV04 expected, GameV04 actual, bool allowActorMovement = false)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowActorMovement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV04.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV04_GameV04_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC25 RID: 56357 RVA: 0x003A6018 File Offset: 0x003A4218
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeSummaryFrom(GameV03 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV04.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV03_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC26 RID: 56358 RVA: 0x003A6068 File Offset: 0x003A4268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264577, XrefRangeEnd = 264593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeMainDataFrom(GameV03 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameV04.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV03_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC27 RID: 56359 RVA: 0x003A60B8 File Offset: 0x003A42B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264593, XrefRangeEnd = 264693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameV04() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameV04>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameV04.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DC28 RID: 56360 RVA: 0x000758E1 File Offset: 0x00073AE1
		public GameV04(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170045D7 RID: 17879
		// (get) Token: 0x0600DC29 RID: 56361 RVA: 0x003A60F4 File Offset: 0x003A42F4
		// (set) Token: 0x0600DC2A RID: 56362 RVA: 0x000758EA File Offset: 0x00073AEA
		public unsafe string GameName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_GameName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_GameName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170045D8 RID: 17880
		// (get) Token: 0x0600DC2B RID: 56363 RVA: 0x003A611C File Offset: 0x003A431C
		// (set) Token: 0x0600DC2C RID: 56364 RVA: 0x00075909 File Offset: 0x00073B09
		public unsafe int SaveSlotIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_SaveSlotIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_SaveSlotIndex)) = value;
			}
		}

		// Token: 0x170045D9 RID: 17881
		// (get) Token: 0x0600DC2D RID: 56365 RVA: 0x003A6144 File Offset: 0x003A4344
		// (set) Token: 0x0600DC2E RID: 56366 RVA: 0x00075924 File Offset: 0x00073B24
		public unsafe string DisplayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_DisplayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_DisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170045DA RID: 17882
		// (get) Token: 0x0600DC2F RID: 56367 RVA: 0x003A616C File Offset: 0x003A436C
		// (set) Token: 0x0600DC30 RID: 56368 RVA: 0x00075943 File Offset: 0x00073B43
		public unsafe IdentifiableTypeIndexTableV01 IdentTypeIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_IdentTypeIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_IdentTypeIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045DB RID: 17883
		// (get) Token: 0x0600DC31 RID: 56369 RVA: 0x003A619C File Offset: 0x003A439C
		// (set) Token: 0x0600DC32 RID: 56370 RVA: 0x00075962 File Offset: 0x00073B62
		public unsafe ResourceGrowerIndexTableV01 ResourceGrowerIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_ResourceGrowerIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceGrowerIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_ResourceGrowerIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045DC RID: 17884
		// (get) Token: 0x0600DC33 RID: 56371 RVA: 0x003A61CC File Offset: 0x003A43CC
		// (set) Token: 0x0600DC34 RID: 56372 RVA: 0x00075981 File Offset: 0x00073B81
		public unsafe GameIconIndexTableV01 GameIconIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_GameIconIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameIconIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_GameIconIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045DD RID: 17885
		// (get) Token: 0x0600DC35 RID: 56373 RVA: 0x003A61FC File Offset: 0x003A43FC
		// (set) Token: 0x0600DC36 RID: 56374 RVA: 0x000759A0 File Offset: 0x00073BA0
		public unsafe ZoneIndexTableV01 ZoneIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_ZoneIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_ZoneIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045DE RID: 17886
		// (get) Token: 0x0600DC37 RID: 56375 RVA: 0x003A622C File Offset: 0x003A442C
		// (set) Token: 0x0600DC38 RID: 56376 RVA: 0x000759BF File Offset: 0x00073BBF
		public unsafe GameSummaryV01 Summary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_Summary);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSummaryV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_Summary), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045DF RID: 17887
		// (get) Token: 0x0600DC39 RID: 56377 RVA: 0x003A625C File Offset: 0x003A445C
		// (set) Token: 0x0600DC3A RID: 56378 RVA: 0x000759DE File Offset: 0x00073BDE
		public unsafe GameSettingsV01 GameSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_GameSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSettingsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_GameSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045E0 RID: 17888
		// (get) Token: 0x0600DC3B RID: 56379 RVA: 0x003A628C File Offset: 0x003A448C
		// (set) Token: 0x0600DC3C RID: 56380 RVA: 0x000759FD File Offset: 0x00073BFD
		public unsafe WorldV04 World
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_World);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV04>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_World), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045E1 RID: 17889
		// (get) Token: 0x0600DC3D RID: 56381 RVA: 0x003A62BC File Offset: 0x003A44BC
		// (set) Token: 0x0600DC3E RID: 56382 RVA: 0x00075A1C File Offset: 0x00073C1C
		public unsafe PlayerV01 Player
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_Player);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_Player), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045E2 RID: 17890
		// (get) Token: 0x0600DC3F RID: 56383 RVA: 0x003A62EC File Offset: 0x003A44EC
		// (set) Token: 0x0600DC40 RID: 56384 RVA: 0x00075A3B File Offset: 0x00073C3B
		public unsafe RanchV02 Ranch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_Ranch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_Ranch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045E3 RID: 17891
		// (get) Token: 0x0600DC41 RID: 56385 RVA: 0x003A631C File Offset: 0x003A451C
		// (set) Token: 0x0600DC42 RID: 56386 RVA: 0x00075A5A File Offset: 0x00073C5A
		public unsafe List<ActorDataV01> Actors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_Actors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ActorDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_Actors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045E4 RID: 17892
		// (get) Token: 0x0600DC43 RID: 56387 RVA: 0x003A634C File Offset: 0x003A454C
		// (set) Token: 0x0600DC44 RID: 56388 RVA: 0x00075A79 File Offset: 0x00073C79
		public unsafe PediaV01 Pedia
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_Pedia);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_Pedia), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045E5 RID: 17893
		// (get) Token: 0x0600DC45 RID: 56389 RVA: 0x003A637C File Offset: 0x003A457C
		// (set) Token: 0x0600DC46 RID: 56390 RVA: 0x00075A98 File Offset: 0x00073C98
		public unsafe AppearancesV01 Appearances
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_Appearances);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AppearancesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_Appearances), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045E6 RID: 17894
		// (get) Token: 0x0600DC47 RID: 56391 RVA: 0x003A63AC File Offset: 0x003A45AC
		// (set) Token: 0x0600DC48 RID: 56392 RVA: 0x00075AB7 File Offset: 0x00073CB7
		public unsafe SecretStyleDiscoveriesV01 SecretStyleDiscoveries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_SecretStyleDiscoveries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecretStyleDiscoveriesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_SecretStyleDiscoveries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045E7 RID: 17895
		// (get) Token: 0x0600DC49 RID: 56393 RVA: 0x003A63DC File Offset: 0x003A45DC
		// (set) Token: 0x0600DC4A RID: 56394 RVA: 0x00075AD6 File Offset: 0x00073CD6
		public unsafe SceneGroupIndexTableV01 SceneGroupIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_SceneGroupIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroupIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_SceneGroupIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045E8 RID: 17896
		// (get) Token: 0x0600DC4B RID: 56395 RVA: 0x003A640C File Offset: 0x003A460C
		// (set) Token: 0x0600DC4C RID: 56396 RVA: 0x00075AF5 File Offset: 0x00073CF5
		public unsafe WeatherIndexTableV01 WeatherIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_WeatherIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_WeatherIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045E9 RID: 17897
		// (get) Token: 0x0600DC4D RID: 56397 RVA: 0x003A643C File Offset: 0x003A463C
		// (set) Token: 0x0600DC4E RID: 56398 RVA: 0x00075B14 File Offset: 0x00073D14
		public unsafe EventRecordV01 EventRecord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_EventRecord);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventRecordV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_EventRecord), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045EA RID: 17898
		// (get) Token: 0x0600DC4F RID: 56399 RVA: 0x003A646C File Offset: 0x003A466C
		// (set) Token: 0x0600DC50 RID: 56400 RVA: 0x00075B33 File Offset: 0x00073D33
		public unsafe UpgradeComponentIndexTableV01 ComponentIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_ComponentIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_ComponentIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045EB RID: 17899
		// (get) Token: 0x0600DC51 RID: 56401 RVA: 0x003A649C File Offset: 0x003A469C
		// (set) Token: 0x0600DC52 RID: 56402 RVA: 0x00075B52 File Offset: 0x00073D52
		public unsafe StatusEffectIndexTableV01 StatusEffectIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_StatusEffectIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StatusEffectIndexTableV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_StatusEffectIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170045EC RID: 17900
		// (get) Token: 0x0600DC53 RID: 56403 RVA: 0x003A64CC File Offset: 0x003A46CC
		// (set) Token: 0x0600DC54 RID: 56404 RVA: 0x00075B71 File Offset: 0x00073D71
		public unsafe WeatherV01 Weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_Weather);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameV04.NativeFieldInfoPtr_Weather), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008F65 RID: 36709
		private static readonly IntPtr NativeFieldInfoPtr_GameName;

		// Token: 0x04008F66 RID: 36710
		private static readonly IntPtr NativeFieldInfoPtr_SaveSlotIndex;

		// Token: 0x04008F67 RID: 36711
		private static readonly IntPtr NativeFieldInfoPtr_DisplayName;

		// Token: 0x04008F68 RID: 36712
		private static readonly IntPtr NativeFieldInfoPtr_IdentTypeIndex;

		// Token: 0x04008F69 RID: 36713
		private static readonly IntPtr NativeFieldInfoPtr_ResourceGrowerIndex;

		// Token: 0x04008F6A RID: 36714
		private static readonly IntPtr NativeFieldInfoPtr_GameIconIndex;

		// Token: 0x04008F6B RID: 36715
		private static readonly IntPtr NativeFieldInfoPtr_ZoneIndex;

		// Token: 0x04008F6C RID: 36716
		private static readonly IntPtr NativeFieldInfoPtr_Summary;

		// Token: 0x04008F6D RID: 36717
		private static readonly IntPtr NativeFieldInfoPtr_GameSettings;

		// Token: 0x04008F6E RID: 36718
		private static readonly IntPtr NativeFieldInfoPtr_World;

		// Token: 0x04008F6F RID: 36719
		private static readonly IntPtr NativeFieldInfoPtr_Player;

		// Token: 0x04008F70 RID: 36720
		private static readonly IntPtr NativeFieldInfoPtr_Ranch;

		// Token: 0x04008F71 RID: 36721
		private static readonly IntPtr NativeFieldInfoPtr_Actors;

		// Token: 0x04008F72 RID: 36722
		private static readonly IntPtr NativeFieldInfoPtr_Pedia;

		// Token: 0x04008F73 RID: 36723
		private static readonly IntPtr NativeFieldInfoPtr_Appearances;

		// Token: 0x04008F74 RID: 36724
		private static readonly IntPtr NativeFieldInfoPtr_SecretStyleDiscoveries;

		// Token: 0x04008F75 RID: 36725
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroupIndex;

		// Token: 0x04008F76 RID: 36726
		private static readonly IntPtr NativeFieldInfoPtr_WeatherIndex;

		// Token: 0x04008F77 RID: 36727
		private static readonly IntPtr NativeFieldInfoPtr_EventRecord;

		// Token: 0x04008F78 RID: 36728
		private static readonly IntPtr NativeFieldInfoPtr_ComponentIndex;

		// Token: 0x04008F79 RID: 36729
		private static readonly IntPtr NativeFieldInfoPtr_StatusEffectIndex;

		// Token: 0x04008F7A RID: 36730
		private static readonly IntPtr NativeFieldInfoPtr_Weather;

		// Token: 0x04008F7B RID: 36731
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008F7C RID: 36732
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008F7D RID: 36733
		private static readonly IntPtr NativeMethodInfoPtr_LoadSummaryData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008F7E RID: 36734
		private static readonly IntPtr NativeMethodInfoPtr_WriteSummaryData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008F7F RID: 36735
		private static readonly IntPtr NativeMethodInfoPtr_LoadGameData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008F80 RID: 36736
		private static readonly IntPtr NativeMethodInfoPtr_WriteGameData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008F81 RID: 36737
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameV04_GameV04_Boolean_0;

		// Token: 0x04008F82 RID: 36738
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Virtual_Void_GameV03_0;

		// Token: 0x04008F83 RID: 36739
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Virtual_Void_GameV03_0;

		// Token: 0x04008F84 RID: 36740
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
