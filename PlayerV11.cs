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
	// Token: 0x02000AC2 RID: 2754
	public class PlayerV11 : VersionedPersistedDataSet<PlayerV10>
	{
		// Token: 0x0600E322 RID: 58146 RVA: 0x003BACF0 File Offset: 0x003B8EF0
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerV11()
		{
			Il2CppClassPointerStore<PlayerV11>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlayerV11");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr);
			PlayerV11.NativeFieldInfoPtr_Health = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "Health");
			PlayerV11.NativeFieldInfoPtr_Energy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "Energy");
			PlayerV11.NativeFieldInfoPtr_Radiation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "Radiation");
			PlayerV11.NativeFieldInfoPtr_Keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "Keys");
			PlayerV11.NativeFieldInfoPtr_Currencies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "Currencies");
			PlayerV11.NativeFieldInfoPtr_GameVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "GameVersion");
			PlayerV11.NativeFieldInfoPtr_PlayerPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "PlayerPos");
			PlayerV11.NativeFieldInfoPtr_PlayerRotEuler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "PlayerRotEuler");
			PlayerV11.NativeFieldInfoPtr_Upgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "Upgrades");
			PlayerV11.NativeFieldInfoPtr_UpgradeComponents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "UpgradeComponents");
			PlayerV11.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "Ammo");
			PlayerV11.NativeFieldInfoPtr_Blueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "Blueprints");
			PlayerV11.NativeFieldInfoPtr_AvailBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "AvailBlueprints");
			PlayerV11.NativeFieldInfoPtr_FavoriteGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "FavoriteGadgets");
			PlayerV11.NativeFieldInfoPtr_ItemCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "ItemCounts");
			PlayerV11.NativeFieldInfoPtr_UnlockedZoneMaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "UnlockedZoneMaps");
			PlayerV11.NativeFieldInfoPtr_EndGameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "EndGameTime");
			PlayerV11.NativeFieldInfoPtr_Decorizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "Decorizer");
			PlayerV11.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "SceneGroup");
			PlayerV11.NativeFieldInfoPtr_ViewedItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "ViewedItems");
			PlayerV11.NativeFieldInfoPtr_ShopData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "ShopData");
			PlayerV11.NativeFieldInfoPtr_UnstableDrainData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "UnstableDrainData");
			PlayerV11.NativeFieldInfoPtr_EndGameRewardsData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "EndGameRewardsData");
			PlayerV11.NativeFieldInfoPtr_PinnedRecipe = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "PinnedRecipe");
			PlayerV11.NativeFieldInfoPtr_SanctuaryThemeInventory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "SanctuaryThemeInventory");
			PlayerV11.NativeFieldInfoPtr_CaretakerShopData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "CaretakerShopData");
			PlayerV11.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, 100690483);
			PlayerV11.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, 100690484);
			PlayerV11.NativeMethodInfoPtr__ctor_Public_Void_PlayerV10_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, 100690485);
			PlayerV11.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, 100690486);
			PlayerV11.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, 100690487);
			PlayerV11.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV10_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, 100690488);
			PlayerV11.NativeMethodInfoPtr_Load_Public_Static_PlayerV11_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, 100690489);
			PlayerV11.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV11_PlayerV11_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, 100690490);
			PlayerV11.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, 100690491);
			PlayerV11.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, 100690492);
		}

		// Token: 0x170048B8 RID: 18616
		// (get) Token: 0x0600E323 RID: 58147 RVA: 0x003BAFF0 File Offset: 0x003B91F0
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV11.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E324 RID: 58148 RVA: 0x003BB038 File Offset: 0x003B9238
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 283384, RefRangeEnd = 283386, XrefRangeStart = 283280, XrefRangeEnd = 283384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV11() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E325 RID: 58149 RVA: 0x003BB074 File Offset: 0x003B9274
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 283490, RefRangeEnd = 283491, XrefRangeStart = 283386, XrefRangeEnd = 283490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV11(PlayerV10 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.NativeMethodInfoPtr__ctor_Public_Void_PlayerV10_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E326 RID: 58150 RVA: 0x003BB0C0 File Offset: 0x003B92C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 283491, XrefRangeEnd = 283625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV11.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E327 RID: 58151 RVA: 0x003BB110 File Offset: 0x003B9310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 283625, XrefRangeEnd = 283740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV11.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E328 RID: 58152 RVA: 0x003BB160 File Offset: 0x003B9360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 283740, XrefRangeEnd = 283764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlayerV10 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV11.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV10_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E329 RID: 58153 RVA: 0x003BB1B0 File Offset: 0x003B93B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 283769, RefRangeEnd = 283770, XrefRangeStart = 283764, XrefRangeEnd = 283769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayerV11 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.NativeMethodInfoPtr_Load_Public_Static_PlayerV11_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayerV11>(intPtr3) : null;
		}

		// Token: 0x0600E32A RID: 58154 RVA: 0x003BB1F4 File Offset: 0x003B93F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 283832, RefRangeEnd = 283833, XrefRangeStart = 283770, XrefRangeEnd = 283832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlayerV11 expected, PlayerV11 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV11_PlayerV11_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E32B RID: 58155 RVA: 0x003BB23C File Offset: 0x003B943C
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.MethodInfoStoreGeneric_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0<TListElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E32C RID: 58156 RVA: 0x003BB2A8 File Offset: 0x003B94A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 283833, XrefRangeEnd = 283834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(List<int> expected, List<int> actual, string property)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E32D RID: 58157 RVA: 0x0007A343 File Offset: 0x00078543
		public PlayerV11(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700489E RID: 18590
		// (get) Token: 0x0600E32E RID: 58158 RVA: 0x003BB304 File Offset: 0x003B9504
		// (set) Token: 0x0600E32F RID: 58159 RVA: 0x0007A34C File Offset: 0x0007854C
		public unsafe int Health
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Health);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Health)) = value;
			}
		}

		// Token: 0x1700489F RID: 18591
		// (get) Token: 0x0600E330 RID: 58160 RVA: 0x003BB32C File Offset: 0x003B952C
		// (set) Token: 0x0600E331 RID: 58161 RVA: 0x0007A367 File Offset: 0x00078567
		public unsafe int Energy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Energy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Energy)) = value;
			}
		}

		// Token: 0x170048A0 RID: 18592
		// (get) Token: 0x0600E332 RID: 58162 RVA: 0x003BB354 File Offset: 0x003B9554
		// (set) Token: 0x0600E333 RID: 58163 RVA: 0x0007A382 File Offset: 0x00078582
		public unsafe int Radiation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Radiation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Radiation)) = value;
			}
		}

		// Token: 0x170048A1 RID: 18593
		// (get) Token: 0x0600E334 RID: 58164 RVA: 0x003BB37C File Offset: 0x003B957C
		// (set) Token: 0x0600E335 RID: 58165 RVA: 0x0007A39D File Offset: 0x0007859D
		public unsafe int Keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Keys);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Keys)) = value;
			}
		}

		// Token: 0x170048A2 RID: 18594
		// (get) Token: 0x0600E336 RID: 58166 RVA: 0x003BB3A4 File Offset: 0x003B95A4
		// (set) Token: 0x0600E337 RID: 58167 RVA: 0x0007A3B8 File Offset: 0x000785B8
		public unsafe List<CurrencyDataV01> Currencies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Currencies);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<CurrencyDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Currencies), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048A3 RID: 18595
		// (get) Token: 0x0600E338 RID: 58168 RVA: 0x003BB3D4 File Offset: 0x003B95D4
		// (set) Token: 0x0600E339 RID: 58169 RVA: 0x0007A3D7 File Offset: 0x000785D7
		public unsafe string GameVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_GameVersion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_GameVersion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170048A4 RID: 18596
		// (get) Token: 0x0600E33A RID: 58170 RVA: 0x003BB3FC File Offset: 0x003B95FC
		// (set) Token: 0x0600E33B RID: 58171 RVA: 0x0007A3F6 File Offset: 0x000785F6
		public unsafe Vector3V01 PlayerPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_PlayerPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_PlayerPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048A5 RID: 18597
		// (get) Token: 0x0600E33C RID: 58172 RVA: 0x003BB42C File Offset: 0x003B962C
		// (set) Token: 0x0600E33D RID: 58173 RVA: 0x0007A415 File Offset: 0x00078615
		public unsafe Vector3V01 PlayerRotEuler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_PlayerRotEuler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_PlayerRotEuler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048A6 RID: 18598
		// (get) Token: 0x0600E33E RID: 58174 RVA: 0x003BB45C File Offset: 0x003B965C
		// (set) Token: 0x0600E33F RID: 58175 RVA: 0x0007A434 File Offset: 0x00078634
		public unsafe UpgradesV01 Upgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Upgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Upgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048A7 RID: 18599
		// (get) Token: 0x0600E340 RID: 58176 RVA: 0x003BB48C File Offset: 0x003B968C
		// (set) Token: 0x0600E341 RID: 58177 RVA: 0x0007A453 File Offset: 0x00078653
		public unsafe UpgradeComponentsV02 UpgradeComponents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_UpgradeComponents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_UpgradeComponents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048A8 RID: 18600
		// (get) Token: 0x0600E342 RID: 58178 RVA: 0x003BB4BC File Offset: 0x003B96BC
		// (set) Token: 0x0600E343 RID: 58179 RVA: 0x0007A472 File Offset: 0x00078672
		public unsafe List<AmmoDataV02> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV02>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048A9 RID: 18601
		// (get) Token: 0x0600E344 RID: 58180 RVA: 0x003BB4EC File Offset: 0x003B96EC
		// (set) Token: 0x0600E345 RID: 58181 RVA: 0x0007A491 File Offset: 0x00078691
		public unsafe List<int> Blueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Blueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Blueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048AA RID: 18602
		// (get) Token: 0x0600E346 RID: 58182 RVA: 0x003BB51C File Offset: 0x003B971C
		// (set) Token: 0x0600E347 RID: 58183 RVA: 0x0007A4B0 File Offset: 0x000786B0
		public unsafe List<int> AvailBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_AvailBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_AvailBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048AB RID: 18603
		// (get) Token: 0x0600E348 RID: 58184 RVA: 0x003BB54C File Offset: 0x003B974C
		// (set) Token: 0x0600E349 RID: 58185 RVA: 0x0007A4CF File Offset: 0x000786CF
		public unsafe List<int> FavoriteGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_FavoriteGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_FavoriteGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048AC RID: 18604
		// (get) Token: 0x0600E34A RID: 58186 RVA: 0x003BB57C File Offset: 0x003B977C
		// (set) Token: 0x0600E34B RID: 58187 RVA: 0x0007A4EE File Offset: 0x000786EE
		public unsafe Dictionary<int, int> ItemCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_ItemCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_ItemCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048AD RID: 18605
		// (get) Token: 0x0600E34C RID: 58188 RVA: 0x003BB5AC File Offset: 0x003B97AC
		// (set) Token: 0x0600E34D RID: 58189 RVA: 0x0007A50D File Offset: 0x0007870D
		public unsafe List<int> UnlockedZoneMaps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_UnlockedZoneMaps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_UnlockedZoneMaps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048AE RID: 18606
		// (get) Token: 0x0600E34E RID: 58190 RVA: 0x003BB5DC File Offset: 0x003B97DC
		// (set) Token: 0x0600E34F RID: 58191 RVA: 0x0007A52C File Offset: 0x0007872C
		public Nullable<double> EndGameTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_EndGameTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_EndGameTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170048AF RID: 18607
		// (get) Token: 0x0600E350 RID: 58192 RVA: 0x003BB60C File Offset: 0x003B980C
		// (set) Token: 0x0600E351 RID: 58193 RVA: 0x0007A55A File Offset: 0x0007875A
		public unsafe DecorizerV01 Decorizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Decorizer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecorizerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_Decorizer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048B0 RID: 18608
		// (get) Token: 0x0600E352 RID: 58194 RVA: 0x003BB63C File Offset: 0x003B983C
		// (set) Token: 0x0600E353 RID: 58195 RVA: 0x0007A579 File Offset: 0x00078779
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x170048B1 RID: 18609
		// (get) Token: 0x0600E354 RID: 58196 RVA: 0x003BB664 File Offset: 0x003B9864
		// (set) Token: 0x0600E355 RID: 58197 RVA: 0x0007A594 File Offset: 0x00078794
		public unsafe ViewedItemsV01 ViewedItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_ViewedItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItemsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_ViewedItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048B2 RID: 18610
		// (get) Token: 0x0600E356 RID: 58198 RVA: 0x003BB694 File Offset: 0x003B9894
		// (set) Token: 0x0600E357 RID: 58199 RVA: 0x0007A5B3 File Offset: 0x000787B3
		public unsafe ShopDataV02 ShopData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_ShopData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopDataV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_ShopData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048B3 RID: 18611
		// (get) Token: 0x0600E358 RID: 58200 RVA: 0x003BB6C4 File Offset: 0x003B98C4
		// (set) Token: 0x0600E359 RID: 58201 RVA: 0x0007A5D2 File Offset: 0x000787D2
		public unsafe UnstableDrainDataV01 UnstableDrainData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_UnstableDrainData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnstableDrainDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_UnstableDrainData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048B4 RID: 18612
		// (get) Token: 0x0600E35A RID: 58202 RVA: 0x003BB6F4 File Offset: 0x003B98F4
		// (set) Token: 0x0600E35B RID: 58203 RVA: 0x0007A5F1 File Offset: 0x000787F1
		public unsafe EndGameRewardsDataV01 EndGameRewardsData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_EndGameRewardsData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndGameRewardsDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_EndGameRewardsData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048B5 RID: 18613
		// (get) Token: 0x0600E35C RID: 58204 RVA: 0x003BB724 File Offset: 0x003B9924
		// (set) Token: 0x0600E35D RID: 58205 RVA: 0x0007A610 File Offset: 0x00078810
		public unsafe string PinnedRecipe
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_PinnedRecipe);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_PinnedRecipe), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170048B6 RID: 18614
		// (get) Token: 0x0600E35E RID: 58206 RVA: 0x003BB74C File Offset: 0x003B994C
		// (set) Token: 0x0600E35F RID: 58207 RVA: 0x0007A62F File Offset: 0x0007882F
		public unsafe SanctuaryThemeInventoryV01 SanctuaryThemeInventory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_SanctuaryThemeInventory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SanctuaryThemeInventoryV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_SanctuaryThemeInventory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048B7 RID: 18615
		// (get) Token: 0x0600E360 RID: 58208 RVA: 0x003BB77C File Offset: 0x003B997C
		// (set) Token: 0x0600E361 RID: 58209 RVA: 0x0007A64E File Offset: 0x0007884E
		public unsafe CaretakerShopV01 CaretakerShopData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_CaretakerShopData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaretakerShopV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV11.NativeFieldInfoPtr_CaretakerShopData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400939B RID: 37787
		private static readonly IntPtr NativeFieldInfoPtr_Health;

		// Token: 0x0400939C RID: 37788
		private static readonly IntPtr NativeFieldInfoPtr_Energy;

		// Token: 0x0400939D RID: 37789
		private static readonly IntPtr NativeFieldInfoPtr_Radiation;

		// Token: 0x0400939E RID: 37790
		private static readonly IntPtr NativeFieldInfoPtr_Keys;

		// Token: 0x0400939F RID: 37791
		private static readonly IntPtr NativeFieldInfoPtr_Currencies;

		// Token: 0x040093A0 RID: 37792
		private static readonly IntPtr NativeFieldInfoPtr_GameVersion;

		// Token: 0x040093A1 RID: 37793
		private static readonly IntPtr NativeFieldInfoPtr_PlayerPos;

		// Token: 0x040093A2 RID: 37794
		private static readonly IntPtr NativeFieldInfoPtr_PlayerRotEuler;

		// Token: 0x040093A3 RID: 37795
		private static readonly IntPtr NativeFieldInfoPtr_Upgrades;

		// Token: 0x040093A4 RID: 37796
		private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponents;

		// Token: 0x040093A5 RID: 37797
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x040093A6 RID: 37798
		private static readonly IntPtr NativeFieldInfoPtr_Blueprints;

		// Token: 0x040093A7 RID: 37799
		private static readonly IntPtr NativeFieldInfoPtr_AvailBlueprints;

		// Token: 0x040093A8 RID: 37800
		private static readonly IntPtr NativeFieldInfoPtr_FavoriteGadgets;

		// Token: 0x040093A9 RID: 37801
		private static readonly IntPtr NativeFieldInfoPtr_ItemCounts;

		// Token: 0x040093AA RID: 37802
		private static readonly IntPtr NativeFieldInfoPtr_UnlockedZoneMaps;

		// Token: 0x040093AB RID: 37803
		private static readonly IntPtr NativeFieldInfoPtr_EndGameTime;

		// Token: 0x040093AC RID: 37804
		private static readonly IntPtr NativeFieldInfoPtr_Decorizer;

		// Token: 0x040093AD RID: 37805
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x040093AE RID: 37806
		private static readonly IntPtr NativeFieldInfoPtr_ViewedItems;

		// Token: 0x040093AF RID: 37807
		private static readonly IntPtr NativeFieldInfoPtr_ShopData;

		// Token: 0x040093B0 RID: 37808
		private static readonly IntPtr NativeFieldInfoPtr_UnstableDrainData;

		// Token: 0x040093B1 RID: 37809
		private static readonly IntPtr NativeFieldInfoPtr_EndGameRewardsData;

		// Token: 0x040093B2 RID: 37810
		private static readonly IntPtr NativeFieldInfoPtr_PinnedRecipe;

		// Token: 0x040093B3 RID: 37811
		private static readonly IntPtr NativeFieldInfoPtr_SanctuaryThemeInventory;

		// Token: 0x040093B4 RID: 37812
		private static readonly IntPtr NativeFieldInfoPtr_CaretakerShopData;

		// Token: 0x040093B5 RID: 37813
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040093B6 RID: 37814
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040093B7 RID: 37815
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlayerV10_0;

		// Token: 0x040093B8 RID: 37816
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040093B9 RID: 37817
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040093BA RID: 37818
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV10_0;

		// Token: 0x040093BB RID: 37819
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlayerV11_BinaryReader_0;

		// Token: 0x040093BC RID: 37820
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV11_PlayerV11_0;

		// Token: 0x040093BD RID: 37821
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0;

		// Token: 0x040093BE RID: 37822
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0;

		// Token: 0x020016E1 RID: 5857
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlayerV11+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018306 RID: 99078 RVA: 0x005B0120 File Offset: 0x005AE320
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerV11>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr);
				PlayerV11.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, "<>9");
				PlayerV11.__c.NativeFieldInfoPtr___9__30_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, "<>9__30_0");
				PlayerV11.__c.NativeFieldInfoPtr___9__30_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, "<>9__30_1");
				PlayerV11.__c.NativeFieldInfoPtr___9__30_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, "<>9__30_2");
				PlayerV11.__c.NativeFieldInfoPtr___9__30_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, "<>9__30_3");
				PlayerV11.__c.NativeFieldInfoPtr___9__30_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, "<>9__30_4");
				PlayerV11.__c.NativeFieldInfoPtr___9__30_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, "<>9__30_5");
				PlayerV11.__c.NativeFieldInfoPtr___9__31_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, "<>9__31_0");
				PlayerV11.__c.NativeFieldInfoPtr___9__31_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, "<>9__31_1");
				PlayerV11.__c.NativeFieldInfoPtr___9__31_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, "<>9__31_2");
				PlayerV11.__c.NativeFieldInfoPtr___9__31_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, "<>9__31_3");
				PlayerV11.__c.NativeFieldInfoPtr___9__31_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, "<>9__31_4");
				PlayerV11.__c.NativeFieldInfoPtr___9__31_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, "<>9__31_5");
				PlayerV11.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, 100690494);
				PlayerV11.__c.NativeMethodInfoPtr__LoadData_b__30_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, 100690495);
				PlayerV11.__c.NativeMethodInfoPtr__LoadData_b__30_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, 100690496);
				PlayerV11.__c.NativeMethodInfoPtr__LoadData_b__30_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, 100690497);
				PlayerV11.__c.NativeMethodInfoPtr__LoadData_b__30_3_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, 100690498);
				PlayerV11.__c.NativeMethodInfoPtr__LoadData_b__30_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, 100690499);
				PlayerV11.__c.NativeMethodInfoPtr__LoadData_b__30_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, 100690500);
				PlayerV11.__c.NativeMethodInfoPtr__WriteData_b__31_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, 100690501);
				PlayerV11.__c.NativeMethodInfoPtr__WriteData_b__31_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, 100690502);
				PlayerV11.__c.NativeMethodInfoPtr__WriteData_b__31_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, 100690503);
				PlayerV11.__c.NativeMethodInfoPtr__WriteData_b__31_3_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, 100690504);
				PlayerV11.__c.NativeMethodInfoPtr__WriteData_b__31_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, 100690505);
				PlayerV11.__c.NativeMethodInfoPtr__WriteData_b__31_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr, 100690506);
			}

			// Token: 0x06018307 RID: 99079 RVA: 0x005B0354 File Offset: 0x005AE554
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV11.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018308 RID: 99080 RVA: 0x005B0390 File Offset: 0x005AE590
			[CallerCount(0)]
			public unsafe int _LoadData_b__30_0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.__c.NativeMethodInfoPtr__LoadData_b__30_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018309 RID: 99081 RVA: 0x005B03DC File Offset: 0x005AE5DC
			[CallerCount(0)]
			public unsafe int _LoadData_b__30_1(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.__c.NativeMethodInfoPtr__LoadData_b__30_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601830A RID: 99082 RVA: 0x005B0428 File Offset: 0x005AE628
			[CallerCount(0)]
			public unsafe int _LoadData_b__30_2(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.__c.NativeMethodInfoPtr__LoadData_b__30_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601830B RID: 99083 RVA: 0x005B0474 File Offset: 0x005AE674
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__30_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.__c.NativeMethodInfoPtr__LoadData_b__30_3_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601830C RID: 99084 RVA: 0x005B04C4 File Offset: 0x005AE6C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__30_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.__c.NativeMethodInfoPtr__LoadData_b__30_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601830D RID: 99085 RVA: 0x005B0514 File Offset: 0x005AE714
			[CallerCount(0)]
			public unsafe int _LoadData_b__30_5(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.__c.NativeMethodInfoPtr__LoadData_b__30_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601830E RID: 99086 RVA: 0x005B0560 File Offset: 0x005AE760
			[CallerCount(0)]
			public unsafe int _WriteData_b__31_0(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.__c.NativeMethodInfoPtr__WriteData_b__31_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601830F RID: 99087 RVA: 0x005B05AC File Offset: 0x005AE7AC
			[CallerCount(0)]
			public unsafe int _WriteData_b__31_1(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.__c.NativeMethodInfoPtr__WriteData_b__31_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018310 RID: 99088 RVA: 0x005B05F8 File Offset: 0x005AE7F8
			[CallerCount(0)]
			public unsafe int _WriteData_b__31_2(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.__c.NativeMethodInfoPtr__WriteData_b__31_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018311 RID: 99089 RVA: 0x005B0644 File Offset: 0x005AE844
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__31_3(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.__c.NativeMethodInfoPtr__WriteData_b__31_3_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018312 RID: 99090 RVA: 0x005B0694 File Offset: 0x005AE894
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__31_4(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.__c.NativeMethodInfoPtr__WriteData_b__31_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018313 RID: 99091 RVA: 0x005B06E4 File Offset: 0x005AE8E4
			[CallerCount(0)]
			public unsafe int _WriteData_b__31_5(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV11.__c.NativeMethodInfoPtr__WriteData_b__31_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018314 RID: 99092 RVA: 0x000CC198 File Offset: 0x000CA398
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007BE9 RID: 31721
			// (get) Token: 0x06018315 RID: 99093 RVA: 0x005B0730 File Offset: 0x005AE930
			// (set) Token: 0x06018316 RID: 99094 RVA: 0x000CC1A1 File Offset: 0x000CA3A1
			public unsafe static PlayerV11.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV11.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV11.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV11.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BEA RID: 31722
			// (get) Token: 0x06018317 RID: 99095 RVA: 0x005B0758 File Offset: 0x005AE958
			// (set) Token: 0x06018318 RID: 99096 RVA: 0x000CC1B3 File Offset: 0x000CA3B3
			public unsafe static Func<int, int> __9__30_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV11.__c.NativeFieldInfoPtr___9__30_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV11.__c.NativeFieldInfoPtr___9__30_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BEB RID: 31723
			// (get) Token: 0x06018319 RID: 99097 RVA: 0x005B0780 File Offset: 0x005AE980
			// (set) Token: 0x0601831A RID: 99098 RVA: 0x000CC1C5 File Offset: 0x000CA3C5
			public unsafe static Func<int, int> __9__30_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV11.__c.NativeFieldInfoPtr___9__30_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV11.__c.NativeFieldInfoPtr___9__30_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BEC RID: 31724
			// (get) Token: 0x0601831B RID: 99099 RVA: 0x005B07A8 File Offset: 0x005AE9A8
			// (set) Token: 0x0601831C RID: 99100 RVA: 0x000CC1D7 File Offset: 0x000CA3D7
			public unsafe static Func<int, int> __9__30_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV11.__c.NativeFieldInfoPtr___9__30_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV11.__c.NativeFieldInfoPtr___9__30_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BED RID: 31725
			// (get) Token: 0x0601831D RID: 99101 RVA: 0x005B07D0 File Offset: 0x005AE9D0
			// (set) Token: 0x0601831E RID: 99102 RVA: 0x000CC1E9 File Offset: 0x000CA3E9
			public unsafe static Func<BinaryReader, int> __9__30_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV11.__c.NativeFieldInfoPtr___9__30_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV11.__c.NativeFieldInfoPtr___9__30_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BEE RID: 31726
			// (get) Token: 0x0601831F RID: 99103 RVA: 0x005B07F8 File Offset: 0x005AE9F8
			// (set) Token: 0x06018320 RID: 99104 RVA: 0x000CC1FB File Offset: 0x000CA3FB
			public unsafe static Func<BinaryReader, int> __9__30_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV11.__c.NativeFieldInfoPtr___9__30_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV11.__c.NativeFieldInfoPtr___9__30_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BEF RID: 31727
			// (get) Token: 0x06018321 RID: 99105 RVA: 0x005B0820 File Offset: 0x005AEA20
			// (set) Token: 0x06018322 RID: 99106 RVA: 0x000CC20D File Offset: 0x000CA40D
			public unsafe static Func<int, int> __9__30_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV11.__c.NativeFieldInfoPtr___9__30_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV11.__c.NativeFieldInfoPtr___9__30_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BF0 RID: 31728
			// (get) Token: 0x06018323 RID: 99107 RVA: 0x005B0848 File Offset: 0x005AEA48
			// (set) Token: 0x06018324 RID: 99108 RVA: 0x000CC21F File Offset: 0x000CA41F
			public unsafe static Func<int, int> __9__31_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV11.__c.NativeFieldInfoPtr___9__31_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV11.__c.NativeFieldInfoPtr___9__31_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BF1 RID: 31729
			// (get) Token: 0x06018325 RID: 99109 RVA: 0x005B0870 File Offset: 0x005AEA70
			// (set) Token: 0x06018326 RID: 99110 RVA: 0x000CC231 File Offset: 0x000CA431
			public unsafe static Func<int, int> __9__31_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV11.__c.NativeFieldInfoPtr___9__31_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV11.__c.NativeFieldInfoPtr___9__31_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BF2 RID: 31730
			// (get) Token: 0x06018327 RID: 99111 RVA: 0x005B0898 File Offset: 0x005AEA98
			// (set) Token: 0x06018328 RID: 99112 RVA: 0x000CC243 File Offset: 0x000CA443
			public unsafe static Func<int, int> __9__31_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV11.__c.NativeFieldInfoPtr___9__31_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV11.__c.NativeFieldInfoPtr___9__31_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BF3 RID: 31731
			// (get) Token: 0x06018329 RID: 99113 RVA: 0x005B08C0 File Offset: 0x005AEAC0
			// (set) Token: 0x0601832A RID: 99114 RVA: 0x000CC255 File Offset: 0x000CA455
			public unsafe static Action<BinaryWriter, int> __9__31_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV11.__c.NativeFieldInfoPtr___9__31_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV11.__c.NativeFieldInfoPtr___9__31_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BF4 RID: 31732
			// (get) Token: 0x0601832B RID: 99115 RVA: 0x005B08E8 File Offset: 0x005AEAE8
			// (set) Token: 0x0601832C RID: 99116 RVA: 0x000CC267 File Offset: 0x000CA467
			public unsafe static Action<BinaryWriter, int> __9__31_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV11.__c.NativeFieldInfoPtr___9__31_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV11.__c.NativeFieldInfoPtr___9__31_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BF5 RID: 31733
			// (get) Token: 0x0601832D RID: 99117 RVA: 0x005B0910 File Offset: 0x005AEB10
			// (set) Token: 0x0601832E RID: 99118 RVA: 0x000CC279 File Offset: 0x000CA479
			public unsafe static Func<int, int> __9__31_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV11.__c.NativeFieldInfoPtr___9__31_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV11.__c.NativeFieldInfoPtr___9__31_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FA55 RID: 64085
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FA56 RID: 64086
			private static readonly IntPtr NativeFieldInfoPtr___9__30_0;

			// Token: 0x0400FA57 RID: 64087
			private static readonly IntPtr NativeFieldInfoPtr___9__30_1;

			// Token: 0x0400FA58 RID: 64088
			private static readonly IntPtr NativeFieldInfoPtr___9__30_2;

			// Token: 0x0400FA59 RID: 64089
			private static readonly IntPtr NativeFieldInfoPtr___9__30_3;

			// Token: 0x0400FA5A RID: 64090
			private static readonly IntPtr NativeFieldInfoPtr___9__30_4;

			// Token: 0x0400FA5B RID: 64091
			private static readonly IntPtr NativeFieldInfoPtr___9__30_5;

			// Token: 0x0400FA5C RID: 64092
			private static readonly IntPtr NativeFieldInfoPtr___9__31_0;

			// Token: 0x0400FA5D RID: 64093
			private static readonly IntPtr NativeFieldInfoPtr___9__31_1;

			// Token: 0x0400FA5E RID: 64094
			private static readonly IntPtr NativeFieldInfoPtr___9__31_2;

			// Token: 0x0400FA5F RID: 64095
			private static readonly IntPtr NativeFieldInfoPtr___9__31_3;

			// Token: 0x0400FA60 RID: 64096
			private static readonly IntPtr NativeFieldInfoPtr___9__31_4;

			// Token: 0x0400FA61 RID: 64097
			private static readonly IntPtr NativeFieldInfoPtr___9__31_5;

			// Token: 0x0400FA62 RID: 64098
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FA63 RID: 64099
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__30_0_Internal_Int32_Int32_0;

			// Token: 0x0400FA64 RID: 64100
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__30_1_Internal_Int32_Int32_0;

			// Token: 0x0400FA65 RID: 64101
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__30_2_Internal_Int32_Int32_0;

			// Token: 0x0400FA66 RID: 64102
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__30_3_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FA67 RID: 64103
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__30_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FA68 RID: 64104
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__30_5_Internal_Int32_Int32_0;

			// Token: 0x0400FA69 RID: 64105
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__31_0_Internal_Int32_Int32_0;

			// Token: 0x0400FA6A RID: 64106
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__31_1_Internal_Int32_Int32_0;

			// Token: 0x0400FA6B RID: 64107
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__31_2_Internal_Int32_Int32_0;

			// Token: 0x0400FA6C RID: 64108
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__31_3_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FA6D RID: 64109
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__31_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FA6E RID: 64110
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__31_5_Internal_Int32_Int32_0;
		}

		// Token: 0x020016E2 RID: 5858
		private sealed class MethodInfoStoreGeneric_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0<TListElement>
		{
			// Token: 0x0400FA6F RID: 64111
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayerV11.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0, Il2CppClassPointerStore<PlayerV11>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TListElement>.NativeClassPtr))
			}))));
		}
	}
}
