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
	// Token: 0x02000ABF RID: 2751
	public class PlayerV08 : VersionedPersistedDataSet<PlayerV07>
	{
		// Token: 0x0600E26A RID: 57962 RVA: 0x003B8DD4 File Offset: 0x003B6FD4
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerV08()
		{
			Il2CppClassPointerStore<PlayerV08>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlayerV08");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr);
			PlayerV08.NativeFieldInfoPtr_Health = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "Health");
			PlayerV08.NativeFieldInfoPtr_Energy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "Energy");
			PlayerV08.NativeFieldInfoPtr_Radiation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "Radiation");
			PlayerV08.NativeFieldInfoPtr_Keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "Keys");
			PlayerV08.NativeFieldInfoPtr_Currencies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "Currencies");
			PlayerV08.NativeFieldInfoPtr_GameVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "GameVersion");
			PlayerV08.NativeFieldInfoPtr_PlayerPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "PlayerPos");
			PlayerV08.NativeFieldInfoPtr_PlayerRotEuler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "PlayerRotEuler");
			PlayerV08.NativeFieldInfoPtr_Upgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "Upgrades");
			PlayerV08.NativeFieldInfoPtr_UpgradeComponents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "UpgradeComponents");
			PlayerV08.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "Ammo");
			PlayerV08.NativeFieldInfoPtr_Blueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "Blueprints");
			PlayerV08.NativeFieldInfoPtr_AvailBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "AvailBlueprints");
			PlayerV08.NativeFieldInfoPtr_FavoriteGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "FavoriteGadgets");
			PlayerV08.NativeFieldInfoPtr_ItemCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "ItemCounts");
			PlayerV08.NativeFieldInfoPtr_UnlockedZoneMaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "UnlockedZoneMaps");
			PlayerV08.NativeFieldInfoPtr_EndGameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "EndGameTime");
			PlayerV08.NativeFieldInfoPtr_Decorizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "Decorizer");
			PlayerV08.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "SceneGroup");
			PlayerV08.NativeFieldInfoPtr_ViewedItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "ViewedItems");
			PlayerV08.NativeFieldInfoPtr_ShopData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "ShopData");
			PlayerV08.NativeFieldInfoPtr_UnstableDrainData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "UnstableDrainData");
			PlayerV08.NativeFieldInfoPtr_EndGameRewardsData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "EndGameRewardsData");
			PlayerV08.NativeFieldInfoPtr_ObsoleteDoNotUse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "ObsoleteDoNotUse");
			PlayerV08.NativeFieldInfoPtr_PinnedRecipe = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "PinnedRecipe");
			PlayerV08.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, 100690410);
			PlayerV08.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, 100690411);
			PlayerV08.NativeMethodInfoPtr__ctor_Public_Void_PlayerV07_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, 100690412);
			PlayerV08.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, 100690413);
			PlayerV08.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, 100690414);
			PlayerV08.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV07_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, 100690415);
			PlayerV08.NativeMethodInfoPtr_Load_Public_Static_PlayerV08_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, 100690416);
			PlayerV08.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV08_PlayerV08_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, 100690417);
			PlayerV08.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, 100690418);
			PlayerV08.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, 100690419);
		}

		// Token: 0x1700486A RID: 18538
		// (get) Token: 0x0600E26B RID: 57963 RVA: 0x003B90C0 File Offset: 0x003B72C0
		public unsafe override uint Version
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 247037, RefRangeEnd = 247059, XrefRangeStart = 247037, XrefRangeEnd = 247059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV08.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E26C RID: 57964 RVA: 0x003B9108 File Offset: 0x003B7308
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 281778, RefRangeEnd = 281779, XrefRangeStart = 281684, XrefRangeEnd = 281778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV08() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E26D RID: 57965 RVA: 0x003B9144 File Offset: 0x003B7344
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 281873, RefRangeEnd = 281874, XrefRangeStart = 281779, XrefRangeEnd = 281873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV08(PlayerV07 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.NativeMethodInfoPtr__ctor_Public_Void_PlayerV07_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E26E RID: 57966 RVA: 0x003B9190 File Offset: 0x003B7390
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 281874, XrefRangeEnd = 282006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV08.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E26F RID: 57967 RVA: 0x003B91E0 File Offset: 0x003B73E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 282006, XrefRangeEnd = 282119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV08.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E270 RID: 57968 RVA: 0x003B9230 File Offset: 0x003B7430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 282119, XrefRangeEnd = 282136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlayerV07 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV08.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV07_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E271 RID: 57969 RVA: 0x003B9280 File Offset: 0x003B7480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 282136, XrefRangeEnd = 282141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayerV08 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.NativeMethodInfoPtr_Load_Public_Static_PlayerV08_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayerV08>(intPtr3) : null;
		}

		// Token: 0x0600E272 RID: 57970 RVA: 0x003B92C4 File Offset: 0x003B74C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 282141, XrefRangeEnd = 282201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlayerV08 expected, PlayerV08 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV08_PlayerV08_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E273 RID: 57971 RVA: 0x003B930C File Offset: 0x003B750C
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.MethodInfoStoreGeneric_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0<TListElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E274 RID: 57972 RVA: 0x003B9378 File Offset: 0x003B7578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 282201, XrefRangeEnd = 282202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(List<int> expected, List<int> actual, string property)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E275 RID: 57973 RVA: 0x00079A45 File Offset: 0x00077C45
		public PlayerV08(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004851 RID: 18513
		// (get) Token: 0x0600E276 RID: 57974 RVA: 0x003B93D4 File Offset: 0x003B75D4
		// (set) Token: 0x0600E277 RID: 57975 RVA: 0x00079A4E File Offset: 0x00077C4E
		public unsafe int Health
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Health);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Health)) = value;
			}
		}

		// Token: 0x17004852 RID: 18514
		// (get) Token: 0x0600E278 RID: 57976 RVA: 0x003B93FC File Offset: 0x003B75FC
		// (set) Token: 0x0600E279 RID: 57977 RVA: 0x00079A69 File Offset: 0x00077C69
		public unsafe int Energy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Energy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Energy)) = value;
			}
		}

		// Token: 0x17004853 RID: 18515
		// (get) Token: 0x0600E27A RID: 57978 RVA: 0x003B9424 File Offset: 0x003B7624
		// (set) Token: 0x0600E27B RID: 57979 RVA: 0x00079A84 File Offset: 0x00077C84
		public unsafe int Radiation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Radiation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Radiation)) = value;
			}
		}

		// Token: 0x17004854 RID: 18516
		// (get) Token: 0x0600E27C RID: 57980 RVA: 0x003B944C File Offset: 0x003B764C
		// (set) Token: 0x0600E27D RID: 57981 RVA: 0x00079A9F File Offset: 0x00077C9F
		public unsafe int Keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Keys);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Keys)) = value;
			}
		}

		// Token: 0x17004855 RID: 18517
		// (get) Token: 0x0600E27E RID: 57982 RVA: 0x003B9474 File Offset: 0x003B7674
		// (set) Token: 0x0600E27F RID: 57983 RVA: 0x00079ABA File Offset: 0x00077CBA
		public unsafe List<CurrencyDataV01> Currencies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Currencies);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<CurrencyDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Currencies), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004856 RID: 18518
		// (get) Token: 0x0600E280 RID: 57984 RVA: 0x003B94A4 File Offset: 0x003B76A4
		// (set) Token: 0x0600E281 RID: 57985 RVA: 0x00079AD9 File Offset: 0x00077CD9
		public unsafe string GameVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_GameVersion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_GameVersion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004857 RID: 18519
		// (get) Token: 0x0600E282 RID: 57986 RVA: 0x003B94CC File Offset: 0x003B76CC
		// (set) Token: 0x0600E283 RID: 57987 RVA: 0x00079AF8 File Offset: 0x00077CF8
		public unsafe Vector3V01 PlayerPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_PlayerPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_PlayerPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004858 RID: 18520
		// (get) Token: 0x0600E284 RID: 57988 RVA: 0x003B94FC File Offset: 0x003B76FC
		// (set) Token: 0x0600E285 RID: 57989 RVA: 0x00079B17 File Offset: 0x00077D17
		public unsafe Vector3V01 PlayerRotEuler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_PlayerRotEuler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_PlayerRotEuler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004859 RID: 18521
		// (get) Token: 0x0600E286 RID: 57990 RVA: 0x003B952C File Offset: 0x003B772C
		// (set) Token: 0x0600E287 RID: 57991 RVA: 0x00079B36 File Offset: 0x00077D36
		public unsafe UpgradesV01 Upgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Upgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Upgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700485A RID: 18522
		// (get) Token: 0x0600E288 RID: 57992 RVA: 0x003B955C File Offset: 0x003B775C
		// (set) Token: 0x0600E289 RID: 57993 RVA: 0x00079B55 File Offset: 0x00077D55
		public unsafe UpgradeComponentsV02 UpgradeComponents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_UpgradeComponents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_UpgradeComponents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700485B RID: 18523
		// (get) Token: 0x0600E28A RID: 57994 RVA: 0x003B958C File Offset: 0x003B778C
		// (set) Token: 0x0600E28B RID: 57995 RVA: 0x00079B74 File Offset: 0x00077D74
		public unsafe List<AmmoDataV01> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700485C RID: 18524
		// (get) Token: 0x0600E28C RID: 57996 RVA: 0x003B95BC File Offset: 0x003B77BC
		// (set) Token: 0x0600E28D RID: 57997 RVA: 0x00079B93 File Offset: 0x00077D93
		public unsafe List<int> Blueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Blueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Blueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700485D RID: 18525
		// (get) Token: 0x0600E28E RID: 57998 RVA: 0x003B95EC File Offset: 0x003B77EC
		// (set) Token: 0x0600E28F RID: 57999 RVA: 0x00079BB2 File Offset: 0x00077DB2
		public unsafe List<int> AvailBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_AvailBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_AvailBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700485E RID: 18526
		// (get) Token: 0x0600E290 RID: 58000 RVA: 0x003B961C File Offset: 0x003B781C
		// (set) Token: 0x0600E291 RID: 58001 RVA: 0x00079BD1 File Offset: 0x00077DD1
		public unsafe List<int> FavoriteGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_FavoriteGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_FavoriteGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700485F RID: 18527
		// (get) Token: 0x0600E292 RID: 58002 RVA: 0x003B964C File Offset: 0x003B784C
		// (set) Token: 0x0600E293 RID: 58003 RVA: 0x00079BF0 File Offset: 0x00077DF0
		public unsafe Dictionary<int, int> ItemCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_ItemCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_ItemCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004860 RID: 18528
		// (get) Token: 0x0600E294 RID: 58004 RVA: 0x003B967C File Offset: 0x003B787C
		// (set) Token: 0x0600E295 RID: 58005 RVA: 0x00079C0F File Offset: 0x00077E0F
		public unsafe List<int> UnlockedZoneMaps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_UnlockedZoneMaps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_UnlockedZoneMaps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004861 RID: 18529
		// (get) Token: 0x0600E296 RID: 58006 RVA: 0x003B96AC File Offset: 0x003B78AC
		// (set) Token: 0x0600E297 RID: 58007 RVA: 0x00079C2E File Offset: 0x00077E2E
		public Nullable<double> EndGameTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_EndGameTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_EndGameTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17004862 RID: 18530
		// (get) Token: 0x0600E298 RID: 58008 RVA: 0x003B96DC File Offset: 0x003B78DC
		// (set) Token: 0x0600E299 RID: 58009 RVA: 0x00079C5C File Offset: 0x00077E5C
		public unsafe DecorizerV01 Decorizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Decorizer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecorizerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_Decorizer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004863 RID: 18531
		// (get) Token: 0x0600E29A RID: 58010 RVA: 0x003B970C File Offset: 0x003B790C
		// (set) Token: 0x0600E29B RID: 58011 RVA: 0x00079C7B File Offset: 0x00077E7B
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x17004864 RID: 18532
		// (get) Token: 0x0600E29C RID: 58012 RVA: 0x003B9734 File Offset: 0x003B7934
		// (set) Token: 0x0600E29D RID: 58013 RVA: 0x00079C96 File Offset: 0x00077E96
		public unsafe ViewedItemsV01 ViewedItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_ViewedItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItemsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_ViewedItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004865 RID: 18533
		// (get) Token: 0x0600E29E RID: 58014 RVA: 0x003B9764 File Offset: 0x003B7964
		// (set) Token: 0x0600E29F RID: 58015 RVA: 0x00079CB5 File Offset: 0x00077EB5
		public unsafe ShopDataV02 ShopData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_ShopData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopDataV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_ShopData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004866 RID: 18534
		// (get) Token: 0x0600E2A0 RID: 58016 RVA: 0x003B9794 File Offset: 0x003B7994
		// (set) Token: 0x0600E2A1 RID: 58017 RVA: 0x00079CD4 File Offset: 0x00077ED4
		public unsafe UnstableDrainDataV01 UnstableDrainData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_UnstableDrainData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnstableDrainDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_UnstableDrainData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004867 RID: 18535
		// (get) Token: 0x0600E2A2 RID: 58018 RVA: 0x003B97C4 File Offset: 0x003B79C4
		// (set) Token: 0x0600E2A3 RID: 58019 RVA: 0x00079CF3 File Offset: 0x00077EF3
		public unsafe EndGameRewardsDataV01 EndGameRewardsData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_EndGameRewardsData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndGameRewardsDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_EndGameRewardsData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004868 RID: 18536
		// (get) Token: 0x0600E2A4 RID: 58020 RVA: 0x003B97F4 File Offset: 0x003B79F4
		// (set) Token: 0x0600E2A5 RID: 58021 RVA: 0x00079D12 File Offset: 0x00077F12
		public unsafe int ObsoleteDoNotUse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_ObsoleteDoNotUse);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_ObsoleteDoNotUse)) = value;
			}
		}

		// Token: 0x17004869 RID: 18537
		// (get) Token: 0x0600E2A6 RID: 58022 RVA: 0x003B981C File Offset: 0x003B7A1C
		// (set) Token: 0x0600E2A7 RID: 58023 RVA: 0x00079D2D File Offset: 0x00077F2D
		public unsafe string PinnedRecipe
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_PinnedRecipe);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV08.NativeFieldInfoPtr_PinnedRecipe), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04009333 RID: 37683
		private static readonly IntPtr NativeFieldInfoPtr_Health;

		// Token: 0x04009334 RID: 37684
		private static readonly IntPtr NativeFieldInfoPtr_Energy;

		// Token: 0x04009335 RID: 37685
		private static readonly IntPtr NativeFieldInfoPtr_Radiation;

		// Token: 0x04009336 RID: 37686
		private static readonly IntPtr NativeFieldInfoPtr_Keys;

		// Token: 0x04009337 RID: 37687
		private static readonly IntPtr NativeFieldInfoPtr_Currencies;

		// Token: 0x04009338 RID: 37688
		private static readonly IntPtr NativeFieldInfoPtr_GameVersion;

		// Token: 0x04009339 RID: 37689
		private static readonly IntPtr NativeFieldInfoPtr_PlayerPos;

		// Token: 0x0400933A RID: 37690
		private static readonly IntPtr NativeFieldInfoPtr_PlayerRotEuler;

		// Token: 0x0400933B RID: 37691
		private static readonly IntPtr NativeFieldInfoPtr_Upgrades;

		// Token: 0x0400933C RID: 37692
		private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponents;

		// Token: 0x0400933D RID: 37693
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x0400933E RID: 37694
		private static readonly IntPtr NativeFieldInfoPtr_Blueprints;

		// Token: 0x0400933F RID: 37695
		private static readonly IntPtr NativeFieldInfoPtr_AvailBlueprints;

		// Token: 0x04009340 RID: 37696
		private static readonly IntPtr NativeFieldInfoPtr_FavoriteGadgets;

		// Token: 0x04009341 RID: 37697
		private static readonly IntPtr NativeFieldInfoPtr_ItemCounts;

		// Token: 0x04009342 RID: 37698
		private static readonly IntPtr NativeFieldInfoPtr_UnlockedZoneMaps;

		// Token: 0x04009343 RID: 37699
		private static readonly IntPtr NativeFieldInfoPtr_EndGameTime;

		// Token: 0x04009344 RID: 37700
		private static readonly IntPtr NativeFieldInfoPtr_Decorizer;

		// Token: 0x04009345 RID: 37701
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x04009346 RID: 37702
		private static readonly IntPtr NativeFieldInfoPtr_ViewedItems;

		// Token: 0x04009347 RID: 37703
		private static readonly IntPtr NativeFieldInfoPtr_ShopData;

		// Token: 0x04009348 RID: 37704
		private static readonly IntPtr NativeFieldInfoPtr_UnstableDrainData;

		// Token: 0x04009349 RID: 37705
		private static readonly IntPtr NativeFieldInfoPtr_EndGameRewardsData;

		// Token: 0x0400934A RID: 37706
		private static readonly IntPtr NativeFieldInfoPtr_ObsoleteDoNotUse;

		// Token: 0x0400934B RID: 37707
		private static readonly IntPtr NativeFieldInfoPtr_PinnedRecipe;

		// Token: 0x0400934C RID: 37708
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400934D RID: 37709
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400934E RID: 37710
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlayerV07_0;

		// Token: 0x0400934F RID: 37711
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009350 RID: 37712
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009351 RID: 37713
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV07_0;

		// Token: 0x04009352 RID: 37714
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlayerV08_BinaryReader_0;

		// Token: 0x04009353 RID: 37715
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV08_PlayerV08_0;

		// Token: 0x04009354 RID: 37716
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0;

		// Token: 0x04009355 RID: 37717
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0;

		// Token: 0x020016DB RID: 5851
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlayerV08+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018285 RID: 98949 RVA: 0x005AE73C File Offset: 0x005AC93C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerV08>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr);
				PlayerV08.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, "<>9");
				PlayerV08.__c.NativeFieldInfoPtr___9__29_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, "<>9__29_0");
				PlayerV08.__c.NativeFieldInfoPtr___9__29_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, "<>9__29_1");
				PlayerV08.__c.NativeFieldInfoPtr___9__29_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, "<>9__29_2");
				PlayerV08.__c.NativeFieldInfoPtr___9__29_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, "<>9__29_3");
				PlayerV08.__c.NativeFieldInfoPtr___9__29_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, "<>9__29_4");
				PlayerV08.__c.NativeFieldInfoPtr___9__29_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, "<>9__29_5");
				PlayerV08.__c.NativeFieldInfoPtr___9__30_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, "<>9__30_0");
				PlayerV08.__c.NativeFieldInfoPtr___9__30_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, "<>9__30_1");
				PlayerV08.__c.NativeFieldInfoPtr___9__30_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, "<>9__30_2");
				PlayerV08.__c.NativeFieldInfoPtr___9__30_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, "<>9__30_3");
				PlayerV08.__c.NativeFieldInfoPtr___9__30_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, "<>9__30_4");
				PlayerV08.__c.NativeFieldInfoPtr___9__30_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, "<>9__30_5");
				PlayerV08.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, 100690421);
				PlayerV08.__c.NativeMethodInfoPtr__LoadData_b__29_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, 100690422);
				PlayerV08.__c.NativeMethodInfoPtr__LoadData_b__29_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, 100690423);
				PlayerV08.__c.NativeMethodInfoPtr__LoadData_b__29_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, 100690424);
				PlayerV08.__c.NativeMethodInfoPtr__LoadData_b__29_3_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, 100690425);
				PlayerV08.__c.NativeMethodInfoPtr__LoadData_b__29_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, 100690426);
				PlayerV08.__c.NativeMethodInfoPtr__LoadData_b__29_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, 100690427);
				PlayerV08.__c.NativeMethodInfoPtr__WriteData_b__30_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, 100690428);
				PlayerV08.__c.NativeMethodInfoPtr__WriteData_b__30_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, 100690429);
				PlayerV08.__c.NativeMethodInfoPtr__WriteData_b__30_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, 100690430);
				PlayerV08.__c.NativeMethodInfoPtr__WriteData_b__30_3_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, 100690431);
				PlayerV08.__c.NativeMethodInfoPtr__WriteData_b__30_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, 100690432);
				PlayerV08.__c.NativeMethodInfoPtr__WriteData_b__30_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr, 100690433);
			}

			// Token: 0x06018286 RID: 98950 RVA: 0x005AE970 File Offset: 0x005ACB70
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV08.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018287 RID: 98951 RVA: 0x005AE9AC File Offset: 0x005ACBAC
			[CallerCount(0)]
			public unsafe int _LoadData_b__29_0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.__c.NativeMethodInfoPtr__LoadData_b__29_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018288 RID: 98952 RVA: 0x005AE9F8 File Offset: 0x005ACBF8
			[CallerCount(0)]
			public unsafe int _LoadData_b__29_1(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.__c.NativeMethodInfoPtr__LoadData_b__29_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018289 RID: 98953 RVA: 0x005AEA44 File Offset: 0x005ACC44
			[CallerCount(0)]
			public unsafe int _LoadData_b__29_2(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.__c.NativeMethodInfoPtr__LoadData_b__29_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601828A RID: 98954 RVA: 0x005AEA90 File Offset: 0x005ACC90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__29_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.__c.NativeMethodInfoPtr__LoadData_b__29_3_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601828B RID: 98955 RVA: 0x005AEAE0 File Offset: 0x005ACCE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__29_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.__c.NativeMethodInfoPtr__LoadData_b__29_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601828C RID: 98956 RVA: 0x005AEB30 File Offset: 0x005ACD30
			[CallerCount(0)]
			public unsafe int _LoadData_b__29_5(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.__c.NativeMethodInfoPtr__LoadData_b__29_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601828D RID: 98957 RVA: 0x005AEB7C File Offset: 0x005ACD7C
			[CallerCount(0)]
			public unsafe int _WriteData_b__30_0(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.__c.NativeMethodInfoPtr__WriteData_b__30_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601828E RID: 98958 RVA: 0x005AEBC8 File Offset: 0x005ACDC8
			[CallerCount(0)]
			public unsafe int _WriteData_b__30_1(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.__c.NativeMethodInfoPtr__WriteData_b__30_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601828F RID: 98959 RVA: 0x005AEC14 File Offset: 0x005ACE14
			[CallerCount(0)]
			public unsafe int _WriteData_b__30_2(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.__c.NativeMethodInfoPtr__WriteData_b__30_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018290 RID: 98960 RVA: 0x005AEC60 File Offset: 0x005ACE60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_3(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.__c.NativeMethodInfoPtr__WriteData_b__30_3_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018291 RID: 98961 RVA: 0x005AECB0 File Offset: 0x005ACEB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_4(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.__c.NativeMethodInfoPtr__WriteData_b__30_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018292 RID: 98962 RVA: 0x005AED00 File Offset: 0x005ACF00
			[CallerCount(0)]
			public unsafe int _WriteData_b__30_5(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV08.__c.NativeMethodInfoPtr__WriteData_b__30_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018293 RID: 98963 RVA: 0x000CBEAD File Offset: 0x000CA0AD
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007BC1 RID: 31681
			// (get) Token: 0x06018294 RID: 98964 RVA: 0x005AED4C File Offset: 0x005ACF4C
			// (set) Token: 0x06018295 RID: 98965 RVA: 0x000CBEB6 File Offset: 0x000CA0B6
			public unsafe static PlayerV08.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV08.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV08.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV08.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BC2 RID: 31682
			// (get) Token: 0x06018296 RID: 98966 RVA: 0x005AED74 File Offset: 0x005ACF74
			// (set) Token: 0x06018297 RID: 98967 RVA: 0x000CBEC8 File Offset: 0x000CA0C8
			public unsafe static Func<int, int> __9__29_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV08.__c.NativeFieldInfoPtr___9__29_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV08.__c.NativeFieldInfoPtr___9__29_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BC3 RID: 31683
			// (get) Token: 0x06018298 RID: 98968 RVA: 0x005AED9C File Offset: 0x005ACF9C
			// (set) Token: 0x06018299 RID: 98969 RVA: 0x000CBEDA File Offset: 0x000CA0DA
			public unsafe static Func<int, int> __9__29_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV08.__c.NativeFieldInfoPtr___9__29_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV08.__c.NativeFieldInfoPtr___9__29_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BC4 RID: 31684
			// (get) Token: 0x0601829A RID: 98970 RVA: 0x005AEDC4 File Offset: 0x005ACFC4
			// (set) Token: 0x0601829B RID: 98971 RVA: 0x000CBEEC File Offset: 0x000CA0EC
			public unsafe static Func<int, int> __9__29_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV08.__c.NativeFieldInfoPtr___9__29_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV08.__c.NativeFieldInfoPtr___9__29_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BC5 RID: 31685
			// (get) Token: 0x0601829C RID: 98972 RVA: 0x005AEDEC File Offset: 0x005ACFEC
			// (set) Token: 0x0601829D RID: 98973 RVA: 0x000CBEFE File Offset: 0x000CA0FE
			public unsafe static Func<BinaryReader, int> __9__29_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV08.__c.NativeFieldInfoPtr___9__29_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV08.__c.NativeFieldInfoPtr___9__29_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BC6 RID: 31686
			// (get) Token: 0x0601829E RID: 98974 RVA: 0x005AEE14 File Offset: 0x005AD014
			// (set) Token: 0x0601829F RID: 98975 RVA: 0x000CBF10 File Offset: 0x000CA110
			public unsafe static Func<BinaryReader, int> __9__29_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV08.__c.NativeFieldInfoPtr___9__29_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV08.__c.NativeFieldInfoPtr___9__29_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BC7 RID: 31687
			// (get) Token: 0x060182A0 RID: 98976 RVA: 0x005AEE3C File Offset: 0x005AD03C
			// (set) Token: 0x060182A1 RID: 98977 RVA: 0x000CBF22 File Offset: 0x000CA122
			public unsafe static Func<int, int> __9__29_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV08.__c.NativeFieldInfoPtr___9__29_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV08.__c.NativeFieldInfoPtr___9__29_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BC8 RID: 31688
			// (get) Token: 0x060182A2 RID: 98978 RVA: 0x005AEE64 File Offset: 0x005AD064
			// (set) Token: 0x060182A3 RID: 98979 RVA: 0x000CBF34 File Offset: 0x000CA134
			public unsafe static Func<int, int> __9__30_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV08.__c.NativeFieldInfoPtr___9__30_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV08.__c.NativeFieldInfoPtr___9__30_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BC9 RID: 31689
			// (get) Token: 0x060182A4 RID: 98980 RVA: 0x005AEE8C File Offset: 0x005AD08C
			// (set) Token: 0x060182A5 RID: 98981 RVA: 0x000CBF46 File Offset: 0x000CA146
			public unsafe static Func<int, int> __9__30_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV08.__c.NativeFieldInfoPtr___9__30_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV08.__c.NativeFieldInfoPtr___9__30_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BCA RID: 31690
			// (get) Token: 0x060182A6 RID: 98982 RVA: 0x005AEEB4 File Offset: 0x005AD0B4
			// (set) Token: 0x060182A7 RID: 98983 RVA: 0x000CBF58 File Offset: 0x000CA158
			public unsafe static Func<int, int> __9__30_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV08.__c.NativeFieldInfoPtr___9__30_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV08.__c.NativeFieldInfoPtr___9__30_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BCB RID: 31691
			// (get) Token: 0x060182A8 RID: 98984 RVA: 0x005AEEDC File Offset: 0x005AD0DC
			// (set) Token: 0x060182A9 RID: 98985 RVA: 0x000CBF6A File Offset: 0x000CA16A
			public unsafe static Action<BinaryWriter, int> __9__30_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV08.__c.NativeFieldInfoPtr___9__30_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV08.__c.NativeFieldInfoPtr___9__30_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BCC RID: 31692
			// (get) Token: 0x060182AA RID: 98986 RVA: 0x005AEF04 File Offset: 0x005AD104
			// (set) Token: 0x060182AB RID: 98987 RVA: 0x000CBF7C File Offset: 0x000CA17C
			public unsafe static Action<BinaryWriter, int> __9__30_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV08.__c.NativeFieldInfoPtr___9__30_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV08.__c.NativeFieldInfoPtr___9__30_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BCD RID: 31693
			// (get) Token: 0x060182AC RID: 98988 RVA: 0x005AEF2C File Offset: 0x005AD12C
			// (set) Token: 0x060182AD RID: 98989 RVA: 0x000CBF8E File Offset: 0x000CA18E
			public unsafe static Func<int, int> __9__30_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV08.__c.NativeFieldInfoPtr___9__30_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV08.__c.NativeFieldInfoPtr___9__30_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FA02 RID: 64002
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FA03 RID: 64003
			private static readonly IntPtr NativeFieldInfoPtr___9__29_0;

			// Token: 0x0400FA04 RID: 64004
			private static readonly IntPtr NativeFieldInfoPtr___9__29_1;

			// Token: 0x0400FA05 RID: 64005
			private static readonly IntPtr NativeFieldInfoPtr___9__29_2;

			// Token: 0x0400FA06 RID: 64006
			private static readonly IntPtr NativeFieldInfoPtr___9__29_3;

			// Token: 0x0400FA07 RID: 64007
			private static readonly IntPtr NativeFieldInfoPtr___9__29_4;

			// Token: 0x0400FA08 RID: 64008
			private static readonly IntPtr NativeFieldInfoPtr___9__29_5;

			// Token: 0x0400FA09 RID: 64009
			private static readonly IntPtr NativeFieldInfoPtr___9__30_0;

			// Token: 0x0400FA0A RID: 64010
			private static readonly IntPtr NativeFieldInfoPtr___9__30_1;

			// Token: 0x0400FA0B RID: 64011
			private static readonly IntPtr NativeFieldInfoPtr___9__30_2;

			// Token: 0x0400FA0C RID: 64012
			private static readonly IntPtr NativeFieldInfoPtr___9__30_3;

			// Token: 0x0400FA0D RID: 64013
			private static readonly IntPtr NativeFieldInfoPtr___9__30_4;

			// Token: 0x0400FA0E RID: 64014
			private static readonly IntPtr NativeFieldInfoPtr___9__30_5;

			// Token: 0x0400FA0F RID: 64015
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FA10 RID: 64016
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_0_Internal_Int32_Int32_0;

			// Token: 0x0400FA11 RID: 64017
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_1_Internal_Int32_Int32_0;

			// Token: 0x0400FA12 RID: 64018
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_2_Internal_Int32_Int32_0;

			// Token: 0x0400FA13 RID: 64019
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_3_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FA14 RID: 64020
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FA15 RID: 64021
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_5_Internal_Int32_Int32_0;

			// Token: 0x0400FA16 RID: 64022
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_0_Internal_Int32_Int32_0;

			// Token: 0x0400FA17 RID: 64023
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_1_Internal_Int32_Int32_0;

			// Token: 0x0400FA18 RID: 64024
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_2_Internal_Int32_Int32_0;

			// Token: 0x0400FA19 RID: 64025
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_3_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FA1A RID: 64026
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FA1B RID: 64027
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_5_Internal_Int32_Int32_0;
		}

		// Token: 0x020016DC RID: 5852
		private sealed class MethodInfoStoreGeneric_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0<TListElement>
		{
			// Token: 0x0400FA1C RID: 64028
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayerV08.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0, Il2CppClassPointerStore<PlayerV08>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TListElement>.NativeClassPtr))
			}))));
		}
	}
}
