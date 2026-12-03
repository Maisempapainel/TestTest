using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Reflection;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AC1 RID: 2753
	public class PlayerV10 : VersionedPersistedDataSet<PlayerV09>
	{
		// Token: 0x0600E2E4 RID: 58084 RVA: 0x003BA278 File Offset: 0x003B8478
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerV10()
		{
			Il2CppClassPointerStore<PlayerV10>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlayerV10");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr);
			PlayerV10.NativeFieldInfoPtr_Health = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "Health");
			PlayerV10.NativeFieldInfoPtr_Energy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "Energy");
			PlayerV10.NativeFieldInfoPtr_Radiation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "Radiation");
			PlayerV10.NativeFieldInfoPtr_Keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "Keys");
			PlayerV10.NativeFieldInfoPtr_Currencies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "Currencies");
			PlayerV10.NativeFieldInfoPtr_GameVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "GameVersion");
			PlayerV10.NativeFieldInfoPtr_PlayerPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "PlayerPos");
			PlayerV10.NativeFieldInfoPtr_PlayerRotEuler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "PlayerRotEuler");
			PlayerV10.NativeFieldInfoPtr_Upgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "Upgrades");
			PlayerV10.NativeFieldInfoPtr_UpgradeComponents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "UpgradeComponents");
			PlayerV10.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "Ammo");
			PlayerV10.NativeFieldInfoPtr_Blueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "Blueprints");
			PlayerV10.NativeFieldInfoPtr_AvailBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "AvailBlueprints");
			PlayerV10.NativeFieldInfoPtr_FavoriteGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "FavoriteGadgets");
			PlayerV10.NativeFieldInfoPtr_ItemCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "ItemCounts");
			PlayerV10.NativeFieldInfoPtr_UnlockedZoneMaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "UnlockedZoneMaps");
			PlayerV10.NativeFieldInfoPtr_EndGameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "EndGameTime");
			PlayerV10.NativeFieldInfoPtr_Decorizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "Decorizer");
			PlayerV10.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "SceneGroup");
			PlayerV10.NativeFieldInfoPtr_ViewedItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "ViewedItems");
			PlayerV10.NativeFieldInfoPtr_ShopData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "ShopData");
			PlayerV10.NativeFieldInfoPtr_UnstableDrainData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "UnstableDrainData");
			PlayerV10.NativeFieldInfoPtr_EndGameRewardsData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "EndGameRewardsData");
			PlayerV10.NativeFieldInfoPtr_PinnedRecipe = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "PinnedRecipe");
			PlayerV10.NativeFieldInfoPtr_SanctuaryThemeInventory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "SanctuaryThemeInventory");
			PlayerV10.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, 100690458);
			PlayerV10.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, 100690459);
			PlayerV10.NativeMethodInfoPtr__ctor_Public_Void_PlayerV09_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, 100690460);
			PlayerV10.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, 100690461);
			PlayerV10.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, 100690462);
			PlayerV10.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV09_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, 100690463);
			PlayerV10.NativeMethodInfoPtr_Load_Public_Static_PlayerV10_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, 100690464);
			PlayerV10.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV10_PlayerV10_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, 100690465);
			PlayerV10.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, 100690466);
			PlayerV10.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, 100690467);
		}

		// Token: 0x1700489D RID: 18589
		// (get) Token: 0x0600E2E5 RID: 58085 RVA: 0x003BA564 File Offset: 0x003B8764
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV10.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E2E6 RID: 58086 RVA: 0x003BA5AC File Offset: 0x003B87AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 282826, RefRangeEnd = 282827, XrefRangeStart = 282727, XrefRangeEnd = 282826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV10() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E2E7 RID: 58087 RVA: 0x003BA5E8 File Offset: 0x003B87E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 282926, RefRangeEnd = 282927, XrefRangeStart = 282827, XrefRangeEnd = 282926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV10(PlayerV09 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.NativeMethodInfoPtr__ctor_Public_Void_PlayerV09_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E2E8 RID: 58088 RVA: 0x003BA634 File Offset: 0x003B8834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 282927, XrefRangeEnd = 283060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV10.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E2E9 RID: 58089 RVA: 0x003BA684 File Offset: 0x003B8884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 283060, XrefRangeEnd = 283174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV10.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E2EA RID: 58090 RVA: 0x003BA6D4 File Offset: 0x003B88D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 283174, XrefRangeEnd = 283213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlayerV09 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV10.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV09_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E2EB RID: 58091 RVA: 0x003BA724 File Offset: 0x003B8924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 283213, XrefRangeEnd = 283218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayerV10 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.NativeMethodInfoPtr_Load_Public_Static_PlayerV10_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayerV10>(intPtr3) : null;
		}

		// Token: 0x0600E2EC RID: 58092 RVA: 0x003BA768 File Offset: 0x003B8968
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 283218, XrefRangeEnd = 283279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlayerV10 expected, PlayerV10 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV10_PlayerV10_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E2ED RID: 58093 RVA: 0x003BA7B0 File Offset: 0x003B89B0
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 281242, RefRangeEnd = 281256, XrefRangeStart = 281242, XrefRangeEnd = 281256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual<TListElement>(List<TListElement> expected, List<TListElement> actual, string property, Action<TListElement, TListElement> compareAssert)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(property);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(compareAssert);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.MethodInfoStoreGeneric_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0<TListElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E2EE RID: 58094 RVA: 0x003BA81C File Offset: 0x003B8A1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 283279, XrefRangeEnd = 283280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(List<int> expected, List<int> actual, string property)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E2EF RID: 58095 RVA: 0x0007A038 File Offset: 0x00078238
		public PlayerV10(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004884 RID: 18564
		// (get) Token: 0x0600E2F0 RID: 58096 RVA: 0x003BA878 File Offset: 0x003B8A78
		// (set) Token: 0x0600E2F1 RID: 58097 RVA: 0x0007A041 File Offset: 0x00078241
		public unsafe int Health
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Health);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Health)) = value;
			}
		}

		// Token: 0x17004885 RID: 18565
		// (get) Token: 0x0600E2F2 RID: 58098 RVA: 0x003BA8A0 File Offset: 0x003B8AA0
		// (set) Token: 0x0600E2F3 RID: 58099 RVA: 0x0007A05C File Offset: 0x0007825C
		public unsafe int Energy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Energy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Energy)) = value;
			}
		}

		// Token: 0x17004886 RID: 18566
		// (get) Token: 0x0600E2F4 RID: 58100 RVA: 0x003BA8C8 File Offset: 0x003B8AC8
		// (set) Token: 0x0600E2F5 RID: 58101 RVA: 0x0007A077 File Offset: 0x00078277
		public unsafe int Radiation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Radiation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Radiation)) = value;
			}
		}

		// Token: 0x17004887 RID: 18567
		// (get) Token: 0x0600E2F6 RID: 58102 RVA: 0x003BA8F0 File Offset: 0x003B8AF0
		// (set) Token: 0x0600E2F7 RID: 58103 RVA: 0x0007A092 File Offset: 0x00078292
		public unsafe int Keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Keys);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Keys)) = value;
			}
		}

		// Token: 0x17004888 RID: 18568
		// (get) Token: 0x0600E2F8 RID: 58104 RVA: 0x003BA918 File Offset: 0x003B8B18
		// (set) Token: 0x0600E2F9 RID: 58105 RVA: 0x0007A0AD File Offset: 0x000782AD
		public unsafe List<CurrencyDataV01> Currencies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Currencies);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<CurrencyDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Currencies), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004889 RID: 18569
		// (get) Token: 0x0600E2FA RID: 58106 RVA: 0x003BA948 File Offset: 0x003B8B48
		// (set) Token: 0x0600E2FB RID: 58107 RVA: 0x0007A0CC File Offset: 0x000782CC
		public unsafe string GameVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_GameVersion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_GameVersion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700488A RID: 18570
		// (get) Token: 0x0600E2FC RID: 58108 RVA: 0x003BA970 File Offset: 0x003B8B70
		// (set) Token: 0x0600E2FD RID: 58109 RVA: 0x0007A0EB File Offset: 0x000782EB
		public unsafe Vector3V01 PlayerPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_PlayerPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_PlayerPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700488B RID: 18571
		// (get) Token: 0x0600E2FE RID: 58110 RVA: 0x003BA9A0 File Offset: 0x003B8BA0
		// (set) Token: 0x0600E2FF RID: 58111 RVA: 0x0007A10A File Offset: 0x0007830A
		public unsafe Vector3V01 PlayerRotEuler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_PlayerRotEuler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_PlayerRotEuler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700488C RID: 18572
		// (get) Token: 0x0600E300 RID: 58112 RVA: 0x003BA9D0 File Offset: 0x003B8BD0
		// (set) Token: 0x0600E301 RID: 58113 RVA: 0x0007A129 File Offset: 0x00078329
		public unsafe UpgradesV01 Upgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Upgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Upgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700488D RID: 18573
		// (get) Token: 0x0600E302 RID: 58114 RVA: 0x003BAA00 File Offset: 0x003B8C00
		// (set) Token: 0x0600E303 RID: 58115 RVA: 0x0007A148 File Offset: 0x00078348
		public unsafe UpgradeComponentsV02 UpgradeComponents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_UpgradeComponents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_UpgradeComponents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700488E RID: 18574
		// (get) Token: 0x0600E304 RID: 58116 RVA: 0x003BAA30 File Offset: 0x003B8C30
		// (set) Token: 0x0600E305 RID: 58117 RVA: 0x0007A167 File Offset: 0x00078367
		public unsafe List<AmmoDataV02> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV02>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700488F RID: 18575
		// (get) Token: 0x0600E306 RID: 58118 RVA: 0x003BAA60 File Offset: 0x003B8C60
		// (set) Token: 0x0600E307 RID: 58119 RVA: 0x0007A186 File Offset: 0x00078386
		public unsafe List<int> Blueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Blueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Blueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004890 RID: 18576
		// (get) Token: 0x0600E308 RID: 58120 RVA: 0x003BAA90 File Offset: 0x003B8C90
		// (set) Token: 0x0600E309 RID: 58121 RVA: 0x0007A1A5 File Offset: 0x000783A5
		public unsafe List<int> AvailBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_AvailBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_AvailBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004891 RID: 18577
		// (get) Token: 0x0600E30A RID: 58122 RVA: 0x003BAAC0 File Offset: 0x003B8CC0
		// (set) Token: 0x0600E30B RID: 58123 RVA: 0x0007A1C4 File Offset: 0x000783C4
		public unsafe List<int> FavoriteGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_FavoriteGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_FavoriteGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004892 RID: 18578
		// (get) Token: 0x0600E30C RID: 58124 RVA: 0x003BAAF0 File Offset: 0x003B8CF0
		// (set) Token: 0x0600E30D RID: 58125 RVA: 0x0007A1E3 File Offset: 0x000783E3
		public unsafe Dictionary<int, int> ItemCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_ItemCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_ItemCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004893 RID: 18579
		// (get) Token: 0x0600E30E RID: 58126 RVA: 0x003BAB20 File Offset: 0x003B8D20
		// (set) Token: 0x0600E30F RID: 58127 RVA: 0x0007A202 File Offset: 0x00078402
		public unsafe List<int> UnlockedZoneMaps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_UnlockedZoneMaps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_UnlockedZoneMaps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004894 RID: 18580
		// (get) Token: 0x0600E310 RID: 58128 RVA: 0x003BAB50 File Offset: 0x003B8D50
		// (set) Token: 0x0600E311 RID: 58129 RVA: 0x0007A221 File Offset: 0x00078421
		public Nullable<double> EndGameTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_EndGameTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_EndGameTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17004895 RID: 18581
		// (get) Token: 0x0600E312 RID: 58130 RVA: 0x003BAB80 File Offset: 0x003B8D80
		// (set) Token: 0x0600E313 RID: 58131 RVA: 0x0007A24F File Offset: 0x0007844F
		public unsafe DecorizerV01 Decorizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Decorizer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecorizerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_Decorizer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004896 RID: 18582
		// (get) Token: 0x0600E314 RID: 58132 RVA: 0x003BABB0 File Offset: 0x003B8DB0
		// (set) Token: 0x0600E315 RID: 58133 RVA: 0x0007A26E File Offset: 0x0007846E
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x17004897 RID: 18583
		// (get) Token: 0x0600E316 RID: 58134 RVA: 0x003BABD8 File Offset: 0x003B8DD8
		// (set) Token: 0x0600E317 RID: 58135 RVA: 0x0007A289 File Offset: 0x00078489
		public unsafe ViewedItemsV01 ViewedItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_ViewedItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItemsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_ViewedItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004898 RID: 18584
		// (get) Token: 0x0600E318 RID: 58136 RVA: 0x003BAC08 File Offset: 0x003B8E08
		// (set) Token: 0x0600E319 RID: 58137 RVA: 0x0007A2A8 File Offset: 0x000784A8
		public unsafe ShopDataV02 ShopData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_ShopData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopDataV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_ShopData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004899 RID: 18585
		// (get) Token: 0x0600E31A RID: 58138 RVA: 0x003BAC38 File Offset: 0x003B8E38
		// (set) Token: 0x0600E31B RID: 58139 RVA: 0x0007A2C7 File Offset: 0x000784C7
		public unsafe UnstableDrainDataV01 UnstableDrainData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_UnstableDrainData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnstableDrainDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_UnstableDrainData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700489A RID: 18586
		// (get) Token: 0x0600E31C RID: 58140 RVA: 0x003BAC68 File Offset: 0x003B8E68
		// (set) Token: 0x0600E31D RID: 58141 RVA: 0x0007A2E6 File Offset: 0x000784E6
		public unsafe EndGameRewardsDataV01 EndGameRewardsData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_EndGameRewardsData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndGameRewardsDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_EndGameRewardsData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700489B RID: 18587
		// (get) Token: 0x0600E31E RID: 58142 RVA: 0x003BAC98 File Offset: 0x003B8E98
		// (set) Token: 0x0600E31F RID: 58143 RVA: 0x0007A305 File Offset: 0x00078505
		public unsafe string PinnedRecipe
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_PinnedRecipe);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_PinnedRecipe), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700489C RID: 18588
		// (get) Token: 0x0600E320 RID: 58144 RVA: 0x003BACC0 File Offset: 0x003B8EC0
		// (set) Token: 0x0600E321 RID: 58145 RVA: 0x0007A324 File Offset: 0x00078524
		public unsafe SanctuaryThemeInventoryV01 SanctuaryThemeInventory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_SanctuaryThemeInventory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SanctuaryThemeInventoryV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV10.NativeFieldInfoPtr_SanctuaryThemeInventory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009378 RID: 37752
		private static readonly IntPtr NativeFieldInfoPtr_Health;

		// Token: 0x04009379 RID: 37753
		private static readonly IntPtr NativeFieldInfoPtr_Energy;

		// Token: 0x0400937A RID: 37754
		private static readonly IntPtr NativeFieldInfoPtr_Radiation;

		// Token: 0x0400937B RID: 37755
		private static readonly IntPtr NativeFieldInfoPtr_Keys;

		// Token: 0x0400937C RID: 37756
		private static readonly IntPtr NativeFieldInfoPtr_Currencies;

		// Token: 0x0400937D RID: 37757
		private static readonly IntPtr NativeFieldInfoPtr_GameVersion;

		// Token: 0x0400937E RID: 37758
		private static readonly IntPtr NativeFieldInfoPtr_PlayerPos;

		// Token: 0x0400937F RID: 37759
		private static readonly IntPtr NativeFieldInfoPtr_PlayerRotEuler;

		// Token: 0x04009380 RID: 37760
		private static readonly IntPtr NativeFieldInfoPtr_Upgrades;

		// Token: 0x04009381 RID: 37761
		private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponents;

		// Token: 0x04009382 RID: 37762
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x04009383 RID: 37763
		private static readonly IntPtr NativeFieldInfoPtr_Blueprints;

		// Token: 0x04009384 RID: 37764
		private static readonly IntPtr NativeFieldInfoPtr_AvailBlueprints;

		// Token: 0x04009385 RID: 37765
		private static readonly IntPtr NativeFieldInfoPtr_FavoriteGadgets;

		// Token: 0x04009386 RID: 37766
		private static readonly IntPtr NativeFieldInfoPtr_ItemCounts;

		// Token: 0x04009387 RID: 37767
		private static readonly IntPtr NativeFieldInfoPtr_UnlockedZoneMaps;

		// Token: 0x04009388 RID: 37768
		private static readonly IntPtr NativeFieldInfoPtr_EndGameTime;

		// Token: 0x04009389 RID: 37769
		private static readonly IntPtr NativeFieldInfoPtr_Decorizer;

		// Token: 0x0400938A RID: 37770
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x0400938B RID: 37771
		private static readonly IntPtr NativeFieldInfoPtr_ViewedItems;

		// Token: 0x0400938C RID: 37772
		private static readonly IntPtr NativeFieldInfoPtr_ShopData;

		// Token: 0x0400938D RID: 37773
		private static readonly IntPtr NativeFieldInfoPtr_UnstableDrainData;

		// Token: 0x0400938E RID: 37774
		private static readonly IntPtr NativeFieldInfoPtr_EndGameRewardsData;

		// Token: 0x0400938F RID: 37775
		private static readonly IntPtr NativeFieldInfoPtr_PinnedRecipe;

		// Token: 0x04009390 RID: 37776
		private static readonly IntPtr NativeFieldInfoPtr_SanctuaryThemeInventory;

		// Token: 0x04009391 RID: 37777
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009392 RID: 37778
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009393 RID: 37779
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlayerV09_0;

		// Token: 0x04009394 RID: 37780
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009395 RID: 37781
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009396 RID: 37782
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV09_0;

		// Token: 0x04009397 RID: 37783
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlayerV10_BinaryReader_0;

		// Token: 0x04009398 RID: 37784
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV10_PlayerV10_0;

		// Token: 0x04009399 RID: 37785
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0;

		// Token: 0x0400939A RID: 37786
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0;

		// Token: 0x020016DF RID: 5855
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlayerV10+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060182D9 RID: 99033 RVA: 0x005AF814 File Offset: 0x005ADA14
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerV10>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr);
				PlayerV10.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, "<>9");
				PlayerV10.__c.NativeFieldInfoPtr___9__29_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, "<>9__29_0");
				PlayerV10.__c.NativeFieldInfoPtr___9__29_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, "<>9__29_1");
				PlayerV10.__c.NativeFieldInfoPtr___9__29_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, "<>9__29_2");
				PlayerV10.__c.NativeFieldInfoPtr___9__29_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, "<>9__29_3");
				PlayerV10.__c.NativeFieldInfoPtr___9__29_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, "<>9__29_4");
				PlayerV10.__c.NativeFieldInfoPtr___9__29_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, "<>9__29_5");
				PlayerV10.__c.NativeFieldInfoPtr___9__30_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, "<>9__30_0");
				PlayerV10.__c.NativeFieldInfoPtr___9__30_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, "<>9__30_1");
				PlayerV10.__c.NativeFieldInfoPtr___9__30_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, "<>9__30_2");
				PlayerV10.__c.NativeFieldInfoPtr___9__30_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, "<>9__30_3");
				PlayerV10.__c.NativeFieldInfoPtr___9__30_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, "<>9__30_4");
				PlayerV10.__c.NativeFieldInfoPtr___9__30_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, "<>9__30_5");
				PlayerV10.__c.NativeFieldInfoPtr___9__31_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, "<>9__31_0");
				PlayerV10.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, 100690469);
				PlayerV10.__c.NativeMethodInfoPtr__LoadData_b__29_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, 100690470);
				PlayerV10.__c.NativeMethodInfoPtr__LoadData_b__29_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, 100690471);
				PlayerV10.__c.NativeMethodInfoPtr__LoadData_b__29_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, 100690472);
				PlayerV10.__c.NativeMethodInfoPtr__LoadData_b__29_3_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, 100690473);
				PlayerV10.__c.NativeMethodInfoPtr__LoadData_b__29_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, 100690474);
				PlayerV10.__c.NativeMethodInfoPtr__LoadData_b__29_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, 100690475);
				PlayerV10.__c.NativeMethodInfoPtr__WriteData_b__30_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, 100690476);
				PlayerV10.__c.NativeMethodInfoPtr__WriteData_b__30_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, 100690477);
				PlayerV10.__c.NativeMethodInfoPtr__WriteData_b__30_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, 100690478);
				PlayerV10.__c.NativeMethodInfoPtr__WriteData_b__30_3_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, 100690479);
				PlayerV10.__c.NativeMethodInfoPtr__WriteData_b__30_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, 100690480);
				PlayerV10.__c.NativeMethodInfoPtr__WriteData_b__30_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, 100690481);
				PlayerV10.__c.NativeMethodInfoPtr__UpgradeFrom_b__31_0_Internal_AmmoDataV02_AmmoDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr, 100690482);
			}

			// Token: 0x060182DA RID: 99034 RVA: 0x005AFA70 File Offset: 0x005ADC70
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV10.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060182DB RID: 99035 RVA: 0x005AFAAC File Offset: 0x005ADCAC
			[CallerCount(0)]
			public unsafe int _LoadData_b__29_0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.__c.NativeMethodInfoPtr__LoadData_b__29_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182DC RID: 99036 RVA: 0x005AFAF8 File Offset: 0x005ADCF8
			[CallerCount(0)]
			public unsafe int _LoadData_b__29_1(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.__c.NativeMethodInfoPtr__LoadData_b__29_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182DD RID: 99037 RVA: 0x005AFB44 File Offset: 0x005ADD44
			[CallerCount(0)]
			public unsafe int _LoadData_b__29_2(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.__c.NativeMethodInfoPtr__LoadData_b__29_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182DE RID: 99038 RVA: 0x005AFB90 File Offset: 0x005ADD90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__29_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.__c.NativeMethodInfoPtr__LoadData_b__29_3_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182DF RID: 99039 RVA: 0x005AFBE0 File Offset: 0x005ADDE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__29_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.__c.NativeMethodInfoPtr__LoadData_b__29_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182E0 RID: 99040 RVA: 0x005AFC30 File Offset: 0x005ADE30
			[CallerCount(0)]
			public unsafe int _LoadData_b__29_5(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.__c.NativeMethodInfoPtr__LoadData_b__29_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182E1 RID: 99041 RVA: 0x005AFC7C File Offset: 0x005ADE7C
			[CallerCount(0)]
			public unsafe int _WriteData_b__30_0(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.__c.NativeMethodInfoPtr__WriteData_b__30_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182E2 RID: 99042 RVA: 0x005AFCC8 File Offset: 0x005ADEC8
			[CallerCount(0)]
			public unsafe int _WriteData_b__30_1(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.__c.NativeMethodInfoPtr__WriteData_b__30_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182E3 RID: 99043 RVA: 0x005AFD14 File Offset: 0x005ADF14
			[CallerCount(0)]
			public unsafe int _WriteData_b__30_2(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.__c.NativeMethodInfoPtr__WriteData_b__30_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182E4 RID: 99044 RVA: 0x005AFD60 File Offset: 0x005ADF60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_3(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.__c.NativeMethodInfoPtr__WriteData_b__30_3_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060182E5 RID: 99045 RVA: 0x005AFDB0 File Offset: 0x005ADFB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_4(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.__c.NativeMethodInfoPtr__WriteData_b__30_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060182E6 RID: 99046 RVA: 0x005AFE00 File Offset: 0x005AE000
			[CallerCount(0)]
			public unsafe int _WriteData_b__30_5(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.__c.NativeMethodInfoPtr__WriteData_b__30_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182E7 RID: 99047 RVA: 0x005AFE4C File Offset: 0x005AE04C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 282723, XrefRangeEnd = 282727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AmmoDataV02 _UpgradeFrom_b__31_0(AmmoDataV01 v01)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(v01);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV10.__c.NativeMethodInfoPtr__UpgradeFrom_b__31_0_Internal_AmmoDataV02_AmmoDataV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AmmoDataV02>(intPtr3) : null;
			}

			// Token: 0x060182E8 RID: 99048 RVA: 0x000CC093 File Offset: 0x000CA293
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007BDB RID: 31707
			// (get) Token: 0x060182E9 RID: 99049 RVA: 0x005AFE9C File Offset: 0x005AE09C
			// (set) Token: 0x060182EA RID: 99050 RVA: 0x000CC09C File Offset: 0x000CA29C
			public unsafe static PlayerV10.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV10.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV10.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV10.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BDC RID: 31708
			// (get) Token: 0x060182EB RID: 99051 RVA: 0x005AFEC4 File Offset: 0x005AE0C4
			// (set) Token: 0x060182EC RID: 99052 RVA: 0x000CC0AE File Offset: 0x000CA2AE
			public unsafe static Func<int, int> __9__29_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV10.__c.NativeFieldInfoPtr___9__29_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV10.__c.NativeFieldInfoPtr___9__29_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BDD RID: 31709
			// (get) Token: 0x060182ED RID: 99053 RVA: 0x005AFEEC File Offset: 0x005AE0EC
			// (set) Token: 0x060182EE RID: 99054 RVA: 0x000CC0C0 File Offset: 0x000CA2C0
			public unsafe static Func<int, int> __9__29_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV10.__c.NativeFieldInfoPtr___9__29_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV10.__c.NativeFieldInfoPtr___9__29_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BDE RID: 31710
			// (get) Token: 0x060182EF RID: 99055 RVA: 0x005AFF14 File Offset: 0x005AE114
			// (set) Token: 0x060182F0 RID: 99056 RVA: 0x000CC0D2 File Offset: 0x000CA2D2
			public unsafe static Func<int, int> __9__29_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV10.__c.NativeFieldInfoPtr___9__29_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV10.__c.NativeFieldInfoPtr___9__29_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BDF RID: 31711
			// (get) Token: 0x060182F1 RID: 99057 RVA: 0x005AFF3C File Offset: 0x005AE13C
			// (set) Token: 0x060182F2 RID: 99058 RVA: 0x000CC0E4 File Offset: 0x000CA2E4
			public unsafe static Func<BinaryReader, int> __9__29_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV10.__c.NativeFieldInfoPtr___9__29_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV10.__c.NativeFieldInfoPtr___9__29_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BE0 RID: 31712
			// (get) Token: 0x060182F3 RID: 99059 RVA: 0x005AFF64 File Offset: 0x005AE164
			// (set) Token: 0x060182F4 RID: 99060 RVA: 0x000CC0F6 File Offset: 0x000CA2F6
			public unsafe static Func<BinaryReader, int> __9__29_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV10.__c.NativeFieldInfoPtr___9__29_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV10.__c.NativeFieldInfoPtr___9__29_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BE1 RID: 31713
			// (get) Token: 0x060182F5 RID: 99061 RVA: 0x005AFF8C File Offset: 0x005AE18C
			// (set) Token: 0x060182F6 RID: 99062 RVA: 0x000CC108 File Offset: 0x000CA308
			public unsafe static Func<int, int> __9__29_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV10.__c.NativeFieldInfoPtr___9__29_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV10.__c.NativeFieldInfoPtr___9__29_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BE2 RID: 31714
			// (get) Token: 0x060182F7 RID: 99063 RVA: 0x005AFFB4 File Offset: 0x005AE1B4
			// (set) Token: 0x060182F8 RID: 99064 RVA: 0x000CC11A File Offset: 0x000CA31A
			public unsafe static Func<int, int> __9__30_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV10.__c.NativeFieldInfoPtr___9__30_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV10.__c.NativeFieldInfoPtr___9__30_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BE3 RID: 31715
			// (get) Token: 0x060182F9 RID: 99065 RVA: 0x005AFFDC File Offset: 0x005AE1DC
			// (set) Token: 0x060182FA RID: 99066 RVA: 0x000CC12C File Offset: 0x000CA32C
			public unsafe static Func<int, int> __9__30_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV10.__c.NativeFieldInfoPtr___9__30_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV10.__c.NativeFieldInfoPtr___9__30_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BE4 RID: 31716
			// (get) Token: 0x060182FB RID: 99067 RVA: 0x005B0004 File Offset: 0x005AE204
			// (set) Token: 0x060182FC RID: 99068 RVA: 0x000CC13E File Offset: 0x000CA33E
			public unsafe static Func<int, int> __9__30_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV10.__c.NativeFieldInfoPtr___9__30_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV10.__c.NativeFieldInfoPtr___9__30_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BE5 RID: 31717
			// (get) Token: 0x060182FD RID: 99069 RVA: 0x005B002C File Offset: 0x005AE22C
			// (set) Token: 0x060182FE RID: 99070 RVA: 0x000CC150 File Offset: 0x000CA350
			public unsafe static Action<BinaryWriter, int> __9__30_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV10.__c.NativeFieldInfoPtr___9__30_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV10.__c.NativeFieldInfoPtr___9__30_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BE6 RID: 31718
			// (get) Token: 0x060182FF RID: 99071 RVA: 0x005B0054 File Offset: 0x005AE254
			// (set) Token: 0x06018300 RID: 99072 RVA: 0x000CC162 File Offset: 0x000CA362
			public unsafe static Action<BinaryWriter, int> __9__30_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV10.__c.NativeFieldInfoPtr___9__30_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV10.__c.NativeFieldInfoPtr___9__30_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BE7 RID: 31719
			// (get) Token: 0x06018301 RID: 99073 RVA: 0x005B007C File Offset: 0x005AE27C
			// (set) Token: 0x06018302 RID: 99074 RVA: 0x000CC174 File Offset: 0x000CA374
			public unsafe static Func<int, int> __9__30_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV10.__c.NativeFieldInfoPtr___9__30_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV10.__c.NativeFieldInfoPtr___9__30_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BE8 RID: 31720
			// (get) Token: 0x06018303 RID: 99075 RVA: 0x005B00A4 File Offset: 0x005AE2A4
			// (set) Token: 0x06018304 RID: 99076 RVA: 0x000CC186 File Offset: 0x000CA386
			public unsafe static Func<AmmoDataV01, AmmoDataV02> __9__31_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV10.__c.NativeFieldInfoPtr___9__31_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<AmmoDataV01, AmmoDataV02>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV10.__c.NativeFieldInfoPtr___9__31_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FA38 RID: 64056
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FA39 RID: 64057
			private static readonly IntPtr NativeFieldInfoPtr___9__29_0;

			// Token: 0x0400FA3A RID: 64058
			private static readonly IntPtr NativeFieldInfoPtr___9__29_1;

			// Token: 0x0400FA3B RID: 64059
			private static readonly IntPtr NativeFieldInfoPtr___9__29_2;

			// Token: 0x0400FA3C RID: 64060
			private static readonly IntPtr NativeFieldInfoPtr___9__29_3;

			// Token: 0x0400FA3D RID: 64061
			private static readonly IntPtr NativeFieldInfoPtr___9__29_4;

			// Token: 0x0400FA3E RID: 64062
			private static readonly IntPtr NativeFieldInfoPtr___9__29_5;

			// Token: 0x0400FA3F RID: 64063
			private static readonly IntPtr NativeFieldInfoPtr___9__30_0;

			// Token: 0x0400FA40 RID: 64064
			private static readonly IntPtr NativeFieldInfoPtr___9__30_1;

			// Token: 0x0400FA41 RID: 64065
			private static readonly IntPtr NativeFieldInfoPtr___9__30_2;

			// Token: 0x0400FA42 RID: 64066
			private static readonly IntPtr NativeFieldInfoPtr___9__30_3;

			// Token: 0x0400FA43 RID: 64067
			private static readonly IntPtr NativeFieldInfoPtr___9__30_4;

			// Token: 0x0400FA44 RID: 64068
			private static readonly IntPtr NativeFieldInfoPtr___9__30_5;

			// Token: 0x0400FA45 RID: 64069
			private static readonly IntPtr NativeFieldInfoPtr___9__31_0;

			// Token: 0x0400FA46 RID: 64070
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FA47 RID: 64071
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_0_Internal_Int32_Int32_0;

			// Token: 0x0400FA48 RID: 64072
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_1_Internal_Int32_Int32_0;

			// Token: 0x0400FA49 RID: 64073
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_2_Internal_Int32_Int32_0;

			// Token: 0x0400FA4A RID: 64074
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_3_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FA4B RID: 64075
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FA4C RID: 64076
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_5_Internal_Int32_Int32_0;

			// Token: 0x0400FA4D RID: 64077
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_0_Internal_Int32_Int32_0;

			// Token: 0x0400FA4E RID: 64078
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_1_Internal_Int32_Int32_0;

			// Token: 0x0400FA4F RID: 64079
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_2_Internal_Int32_Int32_0;

			// Token: 0x0400FA50 RID: 64080
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_3_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FA51 RID: 64081
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FA52 RID: 64082
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_5_Internal_Int32_Int32_0;

			// Token: 0x0400FA53 RID: 64083
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeFrom_b__31_0_Internal_AmmoDataV02_AmmoDataV01_0;
		}

		// Token: 0x020016E0 RID: 5856
		private sealed class MethodInfoStoreGeneric_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0<TListElement>
		{
			// Token: 0x0400FA54 RID: 64084
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayerV10.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0, Il2CppClassPointerStore<PlayerV10>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TListElement>.NativeClassPtr))
			}))));
		}
	}
}
