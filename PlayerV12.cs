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
	// Token: 0x02000AC3 RID: 2755
	public class PlayerV12 : VersionedPersistedDataSet<PlayerV11>
	{
		// Token: 0x0600E362 RID: 58210 RVA: 0x003BB7AC File Offset: 0x003B99AC
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerV12()
		{
			Il2CppClassPointerStore<PlayerV12>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlayerV12");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr);
			PlayerV12.NativeFieldInfoPtr_Health = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "Health");
			PlayerV12.NativeFieldInfoPtr_Energy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "Energy");
			PlayerV12.NativeFieldInfoPtr_Radiation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "Radiation");
			PlayerV12.NativeFieldInfoPtr_Keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "Keys");
			PlayerV12.NativeFieldInfoPtr_Currencies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "Currencies");
			PlayerV12.NativeFieldInfoPtr_GameVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "GameVersion");
			PlayerV12.NativeFieldInfoPtr_PlayerPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "PlayerPos");
			PlayerV12.NativeFieldInfoPtr_PlayerRotEuler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "PlayerRotEuler");
			PlayerV12.NativeFieldInfoPtr_Upgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "Upgrades");
			PlayerV12.NativeFieldInfoPtr_UpgradeComponents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "UpgradeComponents");
			PlayerV12.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "Ammo");
			PlayerV12.NativeFieldInfoPtr_Blueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "Blueprints");
			PlayerV12.NativeFieldInfoPtr_AvailBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "AvailBlueprints");
			PlayerV12.NativeFieldInfoPtr_FavoriteGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "FavoriteGadgets");
			PlayerV12.NativeFieldInfoPtr_ItemCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "ItemCounts");
			PlayerV12.NativeFieldInfoPtr_UnlockedZoneMaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "UnlockedZoneMaps");
			PlayerV12.NativeFieldInfoPtr_EndGameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "EndGameTime");
			PlayerV12.NativeFieldInfoPtr_Decorizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "Decorizer");
			PlayerV12.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "SceneGroup");
			PlayerV12.NativeFieldInfoPtr_ViewedItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "ViewedItems");
			PlayerV12.NativeFieldInfoPtr_ShopData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "ShopData");
			PlayerV12.NativeFieldInfoPtr_UnstableDrainData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "UnstableDrainData");
			PlayerV12.NativeFieldInfoPtr_EndGameRewardsData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "EndGameRewardsData");
			PlayerV12.NativeFieldInfoPtr_PinnedRecipe = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "PinnedRecipe");
			PlayerV12.NativeFieldInfoPtr_SanctuaryThemeInventory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "SanctuaryThemeInventory");
			PlayerV12.NativeFieldInfoPtr_CaretakerShopData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "CaretakerShopData");
			PlayerV12.NativeFieldInfoPtr_SelectedMusic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "SelectedMusic");
			PlayerV12.NativeFieldInfoPtr_PaletteInventory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "PaletteInventory");
			PlayerV12.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, 100690507);
			PlayerV12.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, 100690508);
			PlayerV12.NativeMethodInfoPtr__ctor_Public_Void_PlayerV11_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, 100690509);
			PlayerV12.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, 100690510);
			PlayerV12.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, 100690511);
			PlayerV12.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV11_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, 100690512);
			PlayerV12.NativeMethodInfoPtr_Load_Public_Static_PlayerV12_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, 100690513);
			PlayerV12.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV12_PlayerV12_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, 100690514);
			PlayerV12.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, 100690515);
			PlayerV12.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, 100690516);
		}

		// Token: 0x170048D5 RID: 18645
		// (get) Token: 0x0600E363 RID: 58211 RVA: 0x003BBAD4 File Offset: 0x003B9CD4
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV12.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E364 RID: 58212 RVA: 0x003BBB1C File Offset: 0x003B9D1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 283948, RefRangeEnd = 283950, XrefRangeStart = 283834, XrefRangeEnd = 283948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV12() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E365 RID: 58213 RVA: 0x003BBB58 File Offset: 0x003B9D58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 284064, RefRangeEnd = 284065, XrefRangeStart = 283950, XrefRangeEnd = 284064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV12(PlayerV11 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.NativeMethodInfoPtr__ctor_Public_Void_PlayerV11_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E366 RID: 58214 RVA: 0x003BBBA4 File Offset: 0x003B9DA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284065, XrefRangeEnd = 284201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV12.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E367 RID: 58215 RVA: 0x003BBBF4 File Offset: 0x003B9DF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284201, XrefRangeEnd = 284318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV12.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E368 RID: 58216 RVA: 0x003BBC44 File Offset: 0x003B9E44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284318, XrefRangeEnd = 284349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlayerV11 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV12.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV11_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E369 RID: 58217 RVA: 0x003BBC94 File Offset: 0x003B9E94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 284354, RefRangeEnd = 284355, XrefRangeStart = 284349, XrefRangeEnd = 284354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayerV12 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.NativeMethodInfoPtr_Load_Public_Static_PlayerV12_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayerV12>(intPtr3) : null;
		}

		// Token: 0x0600E36A RID: 58218 RVA: 0x003BBCD8 File Offset: 0x003B9ED8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 284419, RefRangeEnd = 284420, XrefRangeStart = 284355, XrefRangeEnd = 284419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlayerV12 expected, PlayerV12 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV12_PlayerV12_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E36B RID: 58219 RVA: 0x003BBD20 File Offset: 0x003B9F20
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.MethodInfoStoreGeneric_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0<TListElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E36C RID: 58220 RVA: 0x003BBD8C File Offset: 0x003B9F8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284420, XrefRangeEnd = 284421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(List<int> expected, List<int> actual, string property)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E36D RID: 58221 RVA: 0x0007A66D File Offset: 0x0007886D
		public PlayerV12(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170048B9 RID: 18617
		// (get) Token: 0x0600E36E RID: 58222 RVA: 0x003BBDE8 File Offset: 0x003B9FE8
		// (set) Token: 0x0600E36F RID: 58223 RVA: 0x0007A676 File Offset: 0x00078876
		public unsafe int Health
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Health);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Health)) = value;
			}
		}

		// Token: 0x170048BA RID: 18618
		// (get) Token: 0x0600E370 RID: 58224 RVA: 0x003BBE10 File Offset: 0x003BA010
		// (set) Token: 0x0600E371 RID: 58225 RVA: 0x0007A691 File Offset: 0x00078891
		public unsafe int Energy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Energy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Energy)) = value;
			}
		}

		// Token: 0x170048BB RID: 18619
		// (get) Token: 0x0600E372 RID: 58226 RVA: 0x003BBE38 File Offset: 0x003BA038
		// (set) Token: 0x0600E373 RID: 58227 RVA: 0x0007A6AC File Offset: 0x000788AC
		public unsafe int Radiation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Radiation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Radiation)) = value;
			}
		}

		// Token: 0x170048BC RID: 18620
		// (get) Token: 0x0600E374 RID: 58228 RVA: 0x003BBE60 File Offset: 0x003BA060
		// (set) Token: 0x0600E375 RID: 58229 RVA: 0x0007A6C7 File Offset: 0x000788C7
		public unsafe int Keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Keys);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Keys)) = value;
			}
		}

		// Token: 0x170048BD RID: 18621
		// (get) Token: 0x0600E376 RID: 58230 RVA: 0x003BBE88 File Offset: 0x003BA088
		// (set) Token: 0x0600E377 RID: 58231 RVA: 0x0007A6E2 File Offset: 0x000788E2
		public unsafe List<CurrencyDataV01> Currencies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Currencies);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<CurrencyDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Currencies), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048BE RID: 18622
		// (get) Token: 0x0600E378 RID: 58232 RVA: 0x003BBEB8 File Offset: 0x003BA0B8
		// (set) Token: 0x0600E379 RID: 58233 RVA: 0x0007A701 File Offset: 0x00078901
		public unsafe string GameVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_GameVersion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_GameVersion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170048BF RID: 18623
		// (get) Token: 0x0600E37A RID: 58234 RVA: 0x003BBEE0 File Offset: 0x003BA0E0
		// (set) Token: 0x0600E37B RID: 58235 RVA: 0x0007A720 File Offset: 0x00078920
		public unsafe Vector3V01 PlayerPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_PlayerPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_PlayerPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048C0 RID: 18624
		// (get) Token: 0x0600E37C RID: 58236 RVA: 0x003BBF10 File Offset: 0x003BA110
		// (set) Token: 0x0600E37D RID: 58237 RVA: 0x0007A73F File Offset: 0x0007893F
		public unsafe Vector3V01 PlayerRotEuler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_PlayerRotEuler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_PlayerRotEuler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048C1 RID: 18625
		// (get) Token: 0x0600E37E RID: 58238 RVA: 0x003BBF40 File Offset: 0x003BA140
		// (set) Token: 0x0600E37F RID: 58239 RVA: 0x0007A75E File Offset: 0x0007895E
		public unsafe UpgradesV01 Upgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Upgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Upgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048C2 RID: 18626
		// (get) Token: 0x0600E380 RID: 58240 RVA: 0x003BBF70 File Offset: 0x003BA170
		// (set) Token: 0x0600E381 RID: 58241 RVA: 0x0007A77D File Offset: 0x0007897D
		public unsafe UpgradeComponentsV02 UpgradeComponents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_UpgradeComponents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_UpgradeComponents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048C3 RID: 18627
		// (get) Token: 0x0600E382 RID: 58242 RVA: 0x003BBFA0 File Offset: 0x003BA1A0
		// (set) Token: 0x0600E383 RID: 58243 RVA: 0x0007A79C File Offset: 0x0007899C
		public unsafe List<AmmoDataV02> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV02>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048C4 RID: 18628
		// (get) Token: 0x0600E384 RID: 58244 RVA: 0x003BBFD0 File Offset: 0x003BA1D0
		// (set) Token: 0x0600E385 RID: 58245 RVA: 0x0007A7BB File Offset: 0x000789BB
		public unsafe List<int> Blueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Blueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Blueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048C5 RID: 18629
		// (get) Token: 0x0600E386 RID: 58246 RVA: 0x003BC000 File Offset: 0x003BA200
		// (set) Token: 0x0600E387 RID: 58247 RVA: 0x0007A7DA File Offset: 0x000789DA
		public unsafe List<int> AvailBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_AvailBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_AvailBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048C6 RID: 18630
		// (get) Token: 0x0600E388 RID: 58248 RVA: 0x003BC030 File Offset: 0x003BA230
		// (set) Token: 0x0600E389 RID: 58249 RVA: 0x0007A7F9 File Offset: 0x000789F9
		public unsafe List<int> FavoriteGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_FavoriteGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_FavoriteGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048C7 RID: 18631
		// (get) Token: 0x0600E38A RID: 58250 RVA: 0x003BC060 File Offset: 0x003BA260
		// (set) Token: 0x0600E38B RID: 58251 RVA: 0x0007A818 File Offset: 0x00078A18
		public unsafe Dictionary<int, int> ItemCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_ItemCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_ItemCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048C8 RID: 18632
		// (get) Token: 0x0600E38C RID: 58252 RVA: 0x003BC090 File Offset: 0x003BA290
		// (set) Token: 0x0600E38D RID: 58253 RVA: 0x0007A837 File Offset: 0x00078A37
		public unsafe List<int> UnlockedZoneMaps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_UnlockedZoneMaps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_UnlockedZoneMaps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048C9 RID: 18633
		// (get) Token: 0x0600E38E RID: 58254 RVA: 0x003BC0C0 File Offset: 0x003BA2C0
		// (set) Token: 0x0600E38F RID: 58255 RVA: 0x0007A856 File Offset: 0x00078A56
		public Nullable<double> EndGameTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_EndGameTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_EndGameTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170048CA RID: 18634
		// (get) Token: 0x0600E390 RID: 58256 RVA: 0x003BC0F0 File Offset: 0x003BA2F0
		// (set) Token: 0x0600E391 RID: 58257 RVA: 0x0007A884 File Offset: 0x00078A84
		public unsafe DecorizerV01 Decorizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Decorizer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecorizerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_Decorizer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048CB RID: 18635
		// (get) Token: 0x0600E392 RID: 58258 RVA: 0x003BC120 File Offset: 0x003BA320
		// (set) Token: 0x0600E393 RID: 58259 RVA: 0x0007A8A3 File Offset: 0x00078AA3
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x170048CC RID: 18636
		// (get) Token: 0x0600E394 RID: 58260 RVA: 0x003BC148 File Offset: 0x003BA348
		// (set) Token: 0x0600E395 RID: 58261 RVA: 0x0007A8BE File Offset: 0x00078ABE
		public unsafe ViewedItemsV02 ViewedItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_ViewedItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItemsV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_ViewedItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048CD RID: 18637
		// (get) Token: 0x0600E396 RID: 58262 RVA: 0x003BC178 File Offset: 0x003BA378
		// (set) Token: 0x0600E397 RID: 58263 RVA: 0x0007A8DD File Offset: 0x00078ADD
		public unsafe ShopDataV02 ShopData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_ShopData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopDataV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_ShopData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048CE RID: 18638
		// (get) Token: 0x0600E398 RID: 58264 RVA: 0x003BC1A8 File Offset: 0x003BA3A8
		// (set) Token: 0x0600E399 RID: 58265 RVA: 0x0007A8FC File Offset: 0x00078AFC
		public unsafe UnstableDrainDataV01 UnstableDrainData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_UnstableDrainData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnstableDrainDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_UnstableDrainData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048CF RID: 18639
		// (get) Token: 0x0600E39A RID: 58266 RVA: 0x003BC1D8 File Offset: 0x003BA3D8
		// (set) Token: 0x0600E39B RID: 58267 RVA: 0x0007A91B File Offset: 0x00078B1B
		public unsafe EndGameRewardsDataV01 EndGameRewardsData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_EndGameRewardsData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndGameRewardsDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_EndGameRewardsData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048D0 RID: 18640
		// (get) Token: 0x0600E39C RID: 58268 RVA: 0x003BC208 File Offset: 0x003BA408
		// (set) Token: 0x0600E39D RID: 58269 RVA: 0x0007A93A File Offset: 0x00078B3A
		public unsafe string PinnedRecipe
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_PinnedRecipe);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_PinnedRecipe), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170048D1 RID: 18641
		// (get) Token: 0x0600E39E RID: 58270 RVA: 0x003BC230 File Offset: 0x003BA430
		// (set) Token: 0x0600E39F RID: 58271 RVA: 0x0007A959 File Offset: 0x00078B59
		public unsafe SanctuaryThemeInventoryV01 SanctuaryThemeInventory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_SanctuaryThemeInventory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SanctuaryThemeInventoryV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_SanctuaryThemeInventory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048D2 RID: 18642
		// (get) Token: 0x0600E3A0 RID: 58272 RVA: 0x003BC260 File Offset: 0x003BA460
		// (set) Token: 0x0600E3A1 RID: 58273 RVA: 0x0007A978 File Offset: 0x00078B78
		public unsafe CaretakerShopV01 CaretakerShopData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_CaretakerShopData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaretakerShopV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_CaretakerShopData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048D3 RID: 18643
		// (get) Token: 0x0600E3A2 RID: 58274 RVA: 0x003BC290 File Offset: 0x003BA490
		// (set) Token: 0x0600E3A3 RID: 58275 RVA: 0x0007A997 File Offset: 0x00078B97
		public unsafe PlayerSelectedMusicV01 SelectedMusic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_SelectedMusic);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerSelectedMusicV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_SelectedMusic), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048D4 RID: 18644
		// (get) Token: 0x0600E3A4 RID: 58276 RVA: 0x003BC2C0 File Offset: 0x003BA4C0
		// (set) Token: 0x0600E3A5 RID: 58277 RVA: 0x0007A9B6 File Offset: 0x00078BB6
		public unsafe PaletteInventoryV01 PaletteInventory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_PaletteInventory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PaletteInventoryV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV12.NativeFieldInfoPtr_PaletteInventory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040093BF RID: 37823
		private static readonly IntPtr NativeFieldInfoPtr_Health;

		// Token: 0x040093C0 RID: 37824
		private static readonly IntPtr NativeFieldInfoPtr_Energy;

		// Token: 0x040093C1 RID: 37825
		private static readonly IntPtr NativeFieldInfoPtr_Radiation;

		// Token: 0x040093C2 RID: 37826
		private static readonly IntPtr NativeFieldInfoPtr_Keys;

		// Token: 0x040093C3 RID: 37827
		private static readonly IntPtr NativeFieldInfoPtr_Currencies;

		// Token: 0x040093C4 RID: 37828
		private static readonly IntPtr NativeFieldInfoPtr_GameVersion;

		// Token: 0x040093C5 RID: 37829
		private static readonly IntPtr NativeFieldInfoPtr_PlayerPos;

		// Token: 0x040093C6 RID: 37830
		private static readonly IntPtr NativeFieldInfoPtr_PlayerRotEuler;

		// Token: 0x040093C7 RID: 37831
		private static readonly IntPtr NativeFieldInfoPtr_Upgrades;

		// Token: 0x040093C8 RID: 37832
		private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponents;

		// Token: 0x040093C9 RID: 37833
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x040093CA RID: 37834
		private static readonly IntPtr NativeFieldInfoPtr_Blueprints;

		// Token: 0x040093CB RID: 37835
		private static readonly IntPtr NativeFieldInfoPtr_AvailBlueprints;

		// Token: 0x040093CC RID: 37836
		private static readonly IntPtr NativeFieldInfoPtr_FavoriteGadgets;

		// Token: 0x040093CD RID: 37837
		private static readonly IntPtr NativeFieldInfoPtr_ItemCounts;

		// Token: 0x040093CE RID: 37838
		private static readonly IntPtr NativeFieldInfoPtr_UnlockedZoneMaps;

		// Token: 0x040093CF RID: 37839
		private static readonly IntPtr NativeFieldInfoPtr_EndGameTime;

		// Token: 0x040093D0 RID: 37840
		private static readonly IntPtr NativeFieldInfoPtr_Decorizer;

		// Token: 0x040093D1 RID: 37841
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x040093D2 RID: 37842
		private static readonly IntPtr NativeFieldInfoPtr_ViewedItems;

		// Token: 0x040093D3 RID: 37843
		private static readonly IntPtr NativeFieldInfoPtr_ShopData;

		// Token: 0x040093D4 RID: 37844
		private static readonly IntPtr NativeFieldInfoPtr_UnstableDrainData;

		// Token: 0x040093D5 RID: 37845
		private static readonly IntPtr NativeFieldInfoPtr_EndGameRewardsData;

		// Token: 0x040093D6 RID: 37846
		private static readonly IntPtr NativeFieldInfoPtr_PinnedRecipe;

		// Token: 0x040093D7 RID: 37847
		private static readonly IntPtr NativeFieldInfoPtr_SanctuaryThemeInventory;

		// Token: 0x040093D8 RID: 37848
		private static readonly IntPtr NativeFieldInfoPtr_CaretakerShopData;

		// Token: 0x040093D9 RID: 37849
		private static readonly IntPtr NativeFieldInfoPtr_SelectedMusic;

		// Token: 0x040093DA RID: 37850
		private static readonly IntPtr NativeFieldInfoPtr_PaletteInventory;

		// Token: 0x040093DB RID: 37851
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040093DC RID: 37852
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040093DD RID: 37853
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlayerV11_0;

		// Token: 0x040093DE RID: 37854
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040093DF RID: 37855
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040093E0 RID: 37856
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV11_0;

		// Token: 0x040093E1 RID: 37857
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlayerV12_BinaryReader_0;

		// Token: 0x040093E2 RID: 37858
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV12_PlayerV12_0;

		// Token: 0x040093E3 RID: 37859
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0;

		// Token: 0x040093E4 RID: 37860
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0;

		// Token: 0x020016E3 RID: 5859
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlayerV12+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018330 RID: 99120 RVA: 0x005B098C File Offset: 0x005AEB8C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerV12>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr);
				PlayerV12.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, "<>9");
				PlayerV12.__c.NativeFieldInfoPtr___9__32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, "<>9__32_0");
				PlayerV12.__c.NativeFieldInfoPtr___9__32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, "<>9__32_1");
				PlayerV12.__c.NativeFieldInfoPtr___9__32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, "<>9__32_2");
				PlayerV12.__c.NativeFieldInfoPtr___9__32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, "<>9__32_3");
				PlayerV12.__c.NativeFieldInfoPtr___9__32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, "<>9__32_4");
				PlayerV12.__c.NativeFieldInfoPtr___9__32_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, "<>9__32_5");
				PlayerV12.__c.NativeFieldInfoPtr___9__33_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, "<>9__33_0");
				PlayerV12.__c.NativeFieldInfoPtr___9__33_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, "<>9__33_1");
				PlayerV12.__c.NativeFieldInfoPtr___9__33_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, "<>9__33_2");
				PlayerV12.__c.NativeFieldInfoPtr___9__33_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, "<>9__33_3");
				PlayerV12.__c.NativeFieldInfoPtr___9__33_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, "<>9__33_4");
				PlayerV12.__c.NativeFieldInfoPtr___9__33_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, "<>9__33_5");
				PlayerV12.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, 100690518);
				PlayerV12.__c.NativeMethodInfoPtr__LoadData_b__32_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, 100690519);
				PlayerV12.__c.NativeMethodInfoPtr__LoadData_b__32_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, 100690520);
				PlayerV12.__c.NativeMethodInfoPtr__LoadData_b__32_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, 100690521);
				PlayerV12.__c.NativeMethodInfoPtr__LoadData_b__32_3_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, 100690522);
				PlayerV12.__c.NativeMethodInfoPtr__LoadData_b__32_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, 100690523);
				PlayerV12.__c.NativeMethodInfoPtr__LoadData_b__32_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, 100690524);
				PlayerV12.__c.NativeMethodInfoPtr__WriteData_b__33_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, 100690525);
				PlayerV12.__c.NativeMethodInfoPtr__WriteData_b__33_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, 100690526);
				PlayerV12.__c.NativeMethodInfoPtr__WriteData_b__33_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, 100690527);
				PlayerV12.__c.NativeMethodInfoPtr__WriteData_b__33_3_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, 100690528);
				PlayerV12.__c.NativeMethodInfoPtr__WriteData_b__33_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, 100690529);
				PlayerV12.__c.NativeMethodInfoPtr__WriteData_b__33_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr, 100690530);
			}

			// Token: 0x06018331 RID: 99121 RVA: 0x005B0BC0 File Offset: 0x005AEDC0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV12.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018332 RID: 99122 RVA: 0x005B0BFC File Offset: 0x005AEDFC
			[CallerCount(0)]
			public unsafe int _LoadData_b__32_0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.__c.NativeMethodInfoPtr__LoadData_b__32_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018333 RID: 99123 RVA: 0x005B0C48 File Offset: 0x005AEE48
			[CallerCount(0)]
			public unsafe int _LoadData_b__32_1(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.__c.NativeMethodInfoPtr__LoadData_b__32_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018334 RID: 99124 RVA: 0x005B0C94 File Offset: 0x005AEE94
			[CallerCount(0)]
			public unsafe int _LoadData_b__32_2(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.__c.NativeMethodInfoPtr__LoadData_b__32_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018335 RID: 99125 RVA: 0x005B0CE0 File Offset: 0x005AEEE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__32_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.__c.NativeMethodInfoPtr__LoadData_b__32_3_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018336 RID: 99126 RVA: 0x005B0D30 File Offset: 0x005AEF30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__32_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.__c.NativeMethodInfoPtr__LoadData_b__32_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018337 RID: 99127 RVA: 0x005B0D80 File Offset: 0x005AEF80
			[CallerCount(0)]
			public unsafe int _LoadData_b__32_5(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.__c.NativeMethodInfoPtr__LoadData_b__32_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018338 RID: 99128 RVA: 0x005B0DCC File Offset: 0x005AEFCC
			[CallerCount(0)]
			public unsafe int _WriteData_b__33_0(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.__c.NativeMethodInfoPtr__WriteData_b__33_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018339 RID: 99129 RVA: 0x005B0E18 File Offset: 0x005AF018
			[CallerCount(0)]
			public unsafe int _WriteData_b__33_1(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.__c.NativeMethodInfoPtr__WriteData_b__33_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601833A RID: 99130 RVA: 0x005B0E64 File Offset: 0x005AF064
			[CallerCount(0)]
			public unsafe int _WriteData_b__33_2(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.__c.NativeMethodInfoPtr__WriteData_b__33_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601833B RID: 99131 RVA: 0x005B0EB0 File Offset: 0x005AF0B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_3(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.__c.NativeMethodInfoPtr__WriteData_b__33_3_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601833C RID: 99132 RVA: 0x005B0F00 File Offset: 0x005AF100
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_4(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.__c.NativeMethodInfoPtr__WriteData_b__33_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601833D RID: 99133 RVA: 0x005B0F50 File Offset: 0x005AF150
			[CallerCount(0)]
			public unsafe int _WriteData_b__33_5(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV12.__c.NativeMethodInfoPtr__WriteData_b__33_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601833E RID: 99134 RVA: 0x000CC28B File Offset: 0x000CA48B
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007BF6 RID: 31734
			// (get) Token: 0x0601833F RID: 99135 RVA: 0x005B0F9C File Offset: 0x005AF19C
			// (set) Token: 0x06018340 RID: 99136 RVA: 0x000CC294 File Offset: 0x000CA494
			public unsafe static PlayerV12.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV12.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV12.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV12.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BF7 RID: 31735
			// (get) Token: 0x06018341 RID: 99137 RVA: 0x005B0FC4 File Offset: 0x005AF1C4
			// (set) Token: 0x06018342 RID: 99138 RVA: 0x000CC2A6 File Offset: 0x000CA4A6
			public unsafe static Func<int, int> __9__32_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV12.__c.NativeFieldInfoPtr___9__32_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV12.__c.NativeFieldInfoPtr___9__32_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BF8 RID: 31736
			// (get) Token: 0x06018343 RID: 99139 RVA: 0x005B0FEC File Offset: 0x005AF1EC
			// (set) Token: 0x06018344 RID: 99140 RVA: 0x000CC2B8 File Offset: 0x000CA4B8
			public unsafe static Func<int, int> __9__32_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV12.__c.NativeFieldInfoPtr___9__32_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV12.__c.NativeFieldInfoPtr___9__32_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BF9 RID: 31737
			// (get) Token: 0x06018345 RID: 99141 RVA: 0x005B1014 File Offset: 0x005AF214
			// (set) Token: 0x06018346 RID: 99142 RVA: 0x000CC2CA File Offset: 0x000CA4CA
			public unsafe static Func<int, int> __9__32_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV12.__c.NativeFieldInfoPtr___9__32_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV12.__c.NativeFieldInfoPtr___9__32_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BFA RID: 31738
			// (get) Token: 0x06018347 RID: 99143 RVA: 0x005B103C File Offset: 0x005AF23C
			// (set) Token: 0x06018348 RID: 99144 RVA: 0x000CC2DC File Offset: 0x000CA4DC
			public unsafe static Func<BinaryReader, int> __9__32_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV12.__c.NativeFieldInfoPtr___9__32_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV12.__c.NativeFieldInfoPtr___9__32_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BFB RID: 31739
			// (get) Token: 0x06018349 RID: 99145 RVA: 0x005B1064 File Offset: 0x005AF264
			// (set) Token: 0x0601834A RID: 99146 RVA: 0x000CC2EE File Offset: 0x000CA4EE
			public unsafe static Func<BinaryReader, int> __9__32_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV12.__c.NativeFieldInfoPtr___9__32_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV12.__c.NativeFieldInfoPtr___9__32_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BFC RID: 31740
			// (get) Token: 0x0601834B RID: 99147 RVA: 0x005B108C File Offset: 0x005AF28C
			// (set) Token: 0x0601834C RID: 99148 RVA: 0x000CC300 File Offset: 0x000CA500
			public unsafe static Func<int, int> __9__32_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV12.__c.NativeFieldInfoPtr___9__32_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV12.__c.NativeFieldInfoPtr___9__32_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BFD RID: 31741
			// (get) Token: 0x0601834D RID: 99149 RVA: 0x005B10B4 File Offset: 0x005AF2B4
			// (set) Token: 0x0601834E RID: 99150 RVA: 0x000CC312 File Offset: 0x000CA512
			public unsafe static Func<int, int> __9__33_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV12.__c.NativeFieldInfoPtr___9__33_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV12.__c.NativeFieldInfoPtr___9__33_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BFE RID: 31742
			// (get) Token: 0x0601834F RID: 99151 RVA: 0x005B10DC File Offset: 0x005AF2DC
			// (set) Token: 0x06018350 RID: 99152 RVA: 0x000CC324 File Offset: 0x000CA524
			public unsafe static Func<int, int> __9__33_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV12.__c.NativeFieldInfoPtr___9__33_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV12.__c.NativeFieldInfoPtr___9__33_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BFF RID: 31743
			// (get) Token: 0x06018351 RID: 99153 RVA: 0x005B1104 File Offset: 0x005AF304
			// (set) Token: 0x06018352 RID: 99154 RVA: 0x000CC336 File Offset: 0x000CA536
			public unsafe static Func<int, int> __9__33_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV12.__c.NativeFieldInfoPtr___9__33_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV12.__c.NativeFieldInfoPtr___9__33_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C00 RID: 31744
			// (get) Token: 0x06018353 RID: 99155 RVA: 0x005B112C File Offset: 0x005AF32C
			// (set) Token: 0x06018354 RID: 99156 RVA: 0x000CC348 File Offset: 0x000CA548
			public unsafe static Action<BinaryWriter, int> __9__33_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV12.__c.NativeFieldInfoPtr___9__33_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV12.__c.NativeFieldInfoPtr___9__33_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C01 RID: 31745
			// (get) Token: 0x06018355 RID: 99157 RVA: 0x005B1154 File Offset: 0x005AF354
			// (set) Token: 0x06018356 RID: 99158 RVA: 0x000CC35A File Offset: 0x000CA55A
			public unsafe static Action<BinaryWriter, int> __9__33_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV12.__c.NativeFieldInfoPtr___9__33_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV12.__c.NativeFieldInfoPtr___9__33_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C02 RID: 31746
			// (get) Token: 0x06018357 RID: 99159 RVA: 0x005B117C File Offset: 0x005AF37C
			// (set) Token: 0x06018358 RID: 99160 RVA: 0x000CC36C File Offset: 0x000CA56C
			public unsafe static Func<int, int> __9__33_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV12.__c.NativeFieldInfoPtr___9__33_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV12.__c.NativeFieldInfoPtr___9__33_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FA70 RID: 64112
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FA71 RID: 64113
			private static readonly IntPtr NativeFieldInfoPtr___9__32_0;

			// Token: 0x0400FA72 RID: 64114
			private static readonly IntPtr NativeFieldInfoPtr___9__32_1;

			// Token: 0x0400FA73 RID: 64115
			private static readonly IntPtr NativeFieldInfoPtr___9__32_2;

			// Token: 0x0400FA74 RID: 64116
			private static readonly IntPtr NativeFieldInfoPtr___9__32_3;

			// Token: 0x0400FA75 RID: 64117
			private static readonly IntPtr NativeFieldInfoPtr___9__32_4;

			// Token: 0x0400FA76 RID: 64118
			private static readonly IntPtr NativeFieldInfoPtr___9__32_5;

			// Token: 0x0400FA77 RID: 64119
			private static readonly IntPtr NativeFieldInfoPtr___9__33_0;

			// Token: 0x0400FA78 RID: 64120
			private static readonly IntPtr NativeFieldInfoPtr___9__33_1;

			// Token: 0x0400FA79 RID: 64121
			private static readonly IntPtr NativeFieldInfoPtr___9__33_2;

			// Token: 0x0400FA7A RID: 64122
			private static readonly IntPtr NativeFieldInfoPtr___9__33_3;

			// Token: 0x0400FA7B RID: 64123
			private static readonly IntPtr NativeFieldInfoPtr___9__33_4;

			// Token: 0x0400FA7C RID: 64124
			private static readonly IntPtr NativeFieldInfoPtr___9__33_5;

			// Token: 0x0400FA7D RID: 64125
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FA7E RID: 64126
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_0_Internal_Int32_Int32_0;

			// Token: 0x0400FA7F RID: 64127
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_1_Internal_Int32_Int32_0;

			// Token: 0x0400FA80 RID: 64128
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_2_Internal_Int32_Int32_0;

			// Token: 0x0400FA81 RID: 64129
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_3_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FA82 RID: 64130
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FA83 RID: 64131
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_5_Internal_Int32_Int32_0;

			// Token: 0x0400FA84 RID: 64132
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_0_Internal_Int32_Int32_0;

			// Token: 0x0400FA85 RID: 64133
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_1_Internal_Int32_Int32_0;

			// Token: 0x0400FA86 RID: 64134
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_2_Internal_Int32_Int32_0;

			// Token: 0x0400FA87 RID: 64135
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_3_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FA88 RID: 64136
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FA89 RID: 64137
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_5_Internal_Int32_Int32_0;
		}

		// Token: 0x020016E4 RID: 5860
		private sealed class MethodInfoStoreGeneric_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0<TListElement>
		{
			// Token: 0x0400FA8A RID: 64138
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayerV12.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0, Il2CppClassPointerStore<PlayerV12>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TListElement>.NativeClassPtr))
			}))));
		}
	}
}
