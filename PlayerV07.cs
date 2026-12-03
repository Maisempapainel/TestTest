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
	// Token: 0x02000ABE RID: 2750
	public class PlayerV07 : VersionedPersistedDataSet<PlayerV06>
	{
		// Token: 0x0600E22E RID: 57902 RVA: 0x003B83A0 File Offset: 0x003B65A0
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerV07()
		{
			Il2CppClassPointerStore<PlayerV07>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlayerV07");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr);
			PlayerV07.NativeFieldInfoPtr_Health = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "Health");
			PlayerV07.NativeFieldInfoPtr_Energy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "Energy");
			PlayerV07.NativeFieldInfoPtr_Radiation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "Radiation");
			PlayerV07.NativeFieldInfoPtr_Keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "Keys");
			PlayerV07.NativeFieldInfoPtr_Currencies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "Currencies");
			PlayerV07.NativeFieldInfoPtr_GameVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "GameVersion");
			PlayerV07.NativeFieldInfoPtr_PlayerPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "PlayerPos");
			PlayerV07.NativeFieldInfoPtr_PlayerRotEuler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "PlayerRotEuler");
			PlayerV07.NativeFieldInfoPtr_Upgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "Upgrades");
			PlayerV07.NativeFieldInfoPtr_UpgradeComponents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "UpgradeComponents");
			PlayerV07.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "Ammo");
			PlayerV07.NativeFieldInfoPtr_Blueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "Blueprints");
			PlayerV07.NativeFieldInfoPtr_AvailBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "AvailBlueprints");
			PlayerV07.NativeFieldInfoPtr_FavoriteGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "FavoriteGadgets");
			PlayerV07.NativeFieldInfoPtr_ItemCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "ItemCounts");
			PlayerV07.NativeFieldInfoPtr_UnlockedZoneMaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "UnlockedZoneMaps");
			PlayerV07.NativeFieldInfoPtr_EndGameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "EndGameTime");
			PlayerV07.NativeFieldInfoPtr_Decorizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "Decorizer");
			PlayerV07.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "SceneGroup");
			PlayerV07.NativeFieldInfoPtr_ViewedItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "ViewedItems");
			PlayerV07.NativeFieldInfoPtr_ShopData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "ShopData");
			PlayerV07.NativeFieldInfoPtr_UnstableDrainData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "UnstableDrainData");
			PlayerV07.NativeFieldInfoPtr_EndGameRewardsData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "EndGameRewardsData");
			PlayerV07.NativeFieldInfoPtr_ObsoleteDoNotUse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "ObsoleteDoNotUse");
			PlayerV07.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, 100690386);
			PlayerV07.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, 100690387);
			PlayerV07.NativeMethodInfoPtr__ctor_Public_Void_PlayerV06_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, 100690388);
			PlayerV07.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, 100690389);
			PlayerV07.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, 100690390);
			PlayerV07.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV06_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, 100690391);
			PlayerV07.NativeMethodInfoPtr_Load_Public_Static_PlayerV07_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, 100690392);
			PlayerV07.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV07_PlayerV07_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, 100690393);
			PlayerV07.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, 100690394);
			PlayerV07.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, 100690395);
		}

		// Token: 0x17004850 RID: 18512
		// (get) Token: 0x0600E22F RID: 57903 RVA: 0x003B8678 File Offset: 0x003B6878
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV07.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E230 RID: 57904 RVA: 0x003B86C0 File Offset: 0x003B68C0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 281301, RefRangeEnd = 281305, XrefRangeStart = 281257, XrefRangeEnd = 281301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV07() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E231 RID: 57905 RVA: 0x003B86FC File Offset: 0x003B68FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 281349, RefRangeEnd = 281350, XrefRangeStart = 281305, XrefRangeEnd = 281349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV07(PlayerV06 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.NativeMethodInfoPtr__ctor_Public_Void_PlayerV06_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E232 RID: 57906 RVA: 0x003B8748 File Offset: 0x003B6948
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 281350, XrefRangeEnd = 281480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV07.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E233 RID: 57907 RVA: 0x003B8798 File Offset: 0x003B6998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 281480, XrefRangeEnd = 281592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV07.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E234 RID: 57908 RVA: 0x003B87E8 File Offset: 0x003B69E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 281592, XrefRangeEnd = 281612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlayerV06 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV07.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV06_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E235 RID: 57909 RVA: 0x003B8838 File Offset: 0x003B6A38
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 281617, RefRangeEnd = 281620, XrefRangeStart = 281612, XrefRangeEnd = 281617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayerV07 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.NativeMethodInfoPtr_Load_Public_Static_PlayerV07_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayerV07>(intPtr3) : null;
		}

		// Token: 0x0600E236 RID: 57910 RVA: 0x003B887C File Offset: 0x003B6A7C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 281680, RefRangeEnd = 281683, XrefRangeStart = 281620, XrefRangeEnd = 281680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlayerV07 expected, PlayerV07 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV07_PlayerV07_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E237 RID: 57911 RVA: 0x003B88C4 File Offset: 0x003B6AC4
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.MethodInfoStoreGeneric_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0<TListElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E238 RID: 57912 RVA: 0x003B8930 File Offset: 0x003B6B30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 281683, XrefRangeEnd = 281684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(List<int> expected, List<int> actual, string property)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E239 RID: 57913 RVA: 0x0007975D File Offset: 0x0007795D
		public PlayerV07(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004838 RID: 18488
		// (get) Token: 0x0600E23A RID: 57914 RVA: 0x003B898C File Offset: 0x003B6B8C
		// (set) Token: 0x0600E23B RID: 57915 RVA: 0x00079766 File Offset: 0x00077966
		public unsafe int Health
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Health);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Health)) = value;
			}
		}

		// Token: 0x17004839 RID: 18489
		// (get) Token: 0x0600E23C RID: 57916 RVA: 0x003B89B4 File Offset: 0x003B6BB4
		// (set) Token: 0x0600E23D RID: 57917 RVA: 0x00079781 File Offset: 0x00077981
		public unsafe int Energy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Energy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Energy)) = value;
			}
		}

		// Token: 0x1700483A RID: 18490
		// (get) Token: 0x0600E23E RID: 57918 RVA: 0x003B89DC File Offset: 0x003B6BDC
		// (set) Token: 0x0600E23F RID: 57919 RVA: 0x0007979C File Offset: 0x0007799C
		public unsafe int Radiation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Radiation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Radiation)) = value;
			}
		}

		// Token: 0x1700483B RID: 18491
		// (get) Token: 0x0600E240 RID: 57920 RVA: 0x003B8A04 File Offset: 0x003B6C04
		// (set) Token: 0x0600E241 RID: 57921 RVA: 0x000797B7 File Offset: 0x000779B7
		public unsafe int Keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Keys);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Keys)) = value;
			}
		}

		// Token: 0x1700483C RID: 18492
		// (get) Token: 0x0600E242 RID: 57922 RVA: 0x003B8A2C File Offset: 0x003B6C2C
		// (set) Token: 0x0600E243 RID: 57923 RVA: 0x000797D2 File Offset: 0x000779D2
		public unsafe List<CurrencyDataV01> Currencies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Currencies);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<CurrencyDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Currencies), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700483D RID: 18493
		// (get) Token: 0x0600E244 RID: 57924 RVA: 0x003B8A5C File Offset: 0x003B6C5C
		// (set) Token: 0x0600E245 RID: 57925 RVA: 0x000797F1 File Offset: 0x000779F1
		public unsafe string GameVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_GameVersion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_GameVersion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700483E RID: 18494
		// (get) Token: 0x0600E246 RID: 57926 RVA: 0x003B8A84 File Offset: 0x003B6C84
		// (set) Token: 0x0600E247 RID: 57927 RVA: 0x00079810 File Offset: 0x00077A10
		public unsafe Vector3V01 PlayerPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_PlayerPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_PlayerPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700483F RID: 18495
		// (get) Token: 0x0600E248 RID: 57928 RVA: 0x003B8AB4 File Offset: 0x003B6CB4
		// (set) Token: 0x0600E249 RID: 57929 RVA: 0x0007982F File Offset: 0x00077A2F
		public unsafe Vector3V01 PlayerRotEuler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_PlayerRotEuler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_PlayerRotEuler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004840 RID: 18496
		// (get) Token: 0x0600E24A RID: 57930 RVA: 0x003B8AE4 File Offset: 0x003B6CE4
		// (set) Token: 0x0600E24B RID: 57931 RVA: 0x0007984E File Offset: 0x00077A4E
		public unsafe UpgradesV01 Upgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Upgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Upgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004841 RID: 18497
		// (get) Token: 0x0600E24C RID: 57932 RVA: 0x003B8B14 File Offset: 0x003B6D14
		// (set) Token: 0x0600E24D RID: 57933 RVA: 0x0007986D File Offset: 0x00077A6D
		public unsafe UpgradeComponentsV02 UpgradeComponents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_UpgradeComponents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_UpgradeComponents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004842 RID: 18498
		// (get) Token: 0x0600E24E RID: 57934 RVA: 0x003B8B44 File Offset: 0x003B6D44
		// (set) Token: 0x0600E24F RID: 57935 RVA: 0x0007988C File Offset: 0x00077A8C
		public unsafe List<AmmoDataV01> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004843 RID: 18499
		// (get) Token: 0x0600E250 RID: 57936 RVA: 0x003B8B74 File Offset: 0x003B6D74
		// (set) Token: 0x0600E251 RID: 57937 RVA: 0x000798AB File Offset: 0x00077AAB
		public unsafe List<int> Blueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Blueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Blueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004844 RID: 18500
		// (get) Token: 0x0600E252 RID: 57938 RVA: 0x003B8BA4 File Offset: 0x003B6DA4
		// (set) Token: 0x0600E253 RID: 57939 RVA: 0x000798CA File Offset: 0x00077ACA
		public unsafe List<int> AvailBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_AvailBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_AvailBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004845 RID: 18501
		// (get) Token: 0x0600E254 RID: 57940 RVA: 0x003B8BD4 File Offset: 0x003B6DD4
		// (set) Token: 0x0600E255 RID: 57941 RVA: 0x000798E9 File Offset: 0x00077AE9
		public unsafe List<int> FavoriteGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_FavoriteGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_FavoriteGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004846 RID: 18502
		// (get) Token: 0x0600E256 RID: 57942 RVA: 0x003B8C04 File Offset: 0x003B6E04
		// (set) Token: 0x0600E257 RID: 57943 RVA: 0x00079908 File Offset: 0x00077B08
		public unsafe Dictionary<int, int> ItemCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_ItemCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_ItemCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004847 RID: 18503
		// (get) Token: 0x0600E258 RID: 57944 RVA: 0x003B8C34 File Offset: 0x003B6E34
		// (set) Token: 0x0600E259 RID: 57945 RVA: 0x00079927 File Offset: 0x00077B27
		public unsafe List<int> UnlockedZoneMaps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_UnlockedZoneMaps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_UnlockedZoneMaps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004848 RID: 18504
		// (get) Token: 0x0600E25A RID: 57946 RVA: 0x003B8C64 File Offset: 0x003B6E64
		// (set) Token: 0x0600E25B RID: 57947 RVA: 0x00079946 File Offset: 0x00077B46
		public Nullable<double> EndGameTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_EndGameTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_EndGameTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17004849 RID: 18505
		// (get) Token: 0x0600E25C RID: 57948 RVA: 0x003B8C94 File Offset: 0x003B6E94
		// (set) Token: 0x0600E25D RID: 57949 RVA: 0x00079974 File Offset: 0x00077B74
		public unsafe DecorizerV01 Decorizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Decorizer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecorizerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_Decorizer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700484A RID: 18506
		// (get) Token: 0x0600E25E RID: 57950 RVA: 0x003B8CC4 File Offset: 0x003B6EC4
		// (set) Token: 0x0600E25F RID: 57951 RVA: 0x00079993 File Offset: 0x00077B93
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x1700484B RID: 18507
		// (get) Token: 0x0600E260 RID: 57952 RVA: 0x003B8CEC File Offset: 0x003B6EEC
		// (set) Token: 0x0600E261 RID: 57953 RVA: 0x000799AE File Offset: 0x00077BAE
		public unsafe ViewedItemsV01 ViewedItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_ViewedItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItemsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_ViewedItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700484C RID: 18508
		// (get) Token: 0x0600E262 RID: 57954 RVA: 0x003B8D1C File Offset: 0x003B6F1C
		// (set) Token: 0x0600E263 RID: 57955 RVA: 0x000799CD File Offset: 0x00077BCD
		public unsafe ShopDataV02 ShopData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_ShopData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopDataV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_ShopData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700484D RID: 18509
		// (get) Token: 0x0600E264 RID: 57956 RVA: 0x003B8D4C File Offset: 0x003B6F4C
		// (set) Token: 0x0600E265 RID: 57957 RVA: 0x000799EC File Offset: 0x00077BEC
		public unsafe UnstableDrainDataV01 UnstableDrainData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_UnstableDrainData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnstableDrainDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_UnstableDrainData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700484E RID: 18510
		// (get) Token: 0x0600E266 RID: 57958 RVA: 0x003B8D7C File Offset: 0x003B6F7C
		// (set) Token: 0x0600E267 RID: 57959 RVA: 0x00079A0B File Offset: 0x00077C0B
		public unsafe EndGameRewardsDataV01 EndGameRewardsData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_EndGameRewardsData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndGameRewardsDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_EndGameRewardsData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700484F RID: 18511
		// (get) Token: 0x0600E268 RID: 57960 RVA: 0x003B8DAC File Offset: 0x003B6FAC
		// (set) Token: 0x0600E269 RID: 57961 RVA: 0x00079A2A File Offset: 0x00077C2A
		public unsafe int ObsoleteDoNotUse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_ObsoleteDoNotUse);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV07.NativeFieldInfoPtr_ObsoleteDoNotUse)) = value;
			}
		}

		// Token: 0x04009311 RID: 37649
		private static readonly IntPtr NativeFieldInfoPtr_Health;

		// Token: 0x04009312 RID: 37650
		private static readonly IntPtr NativeFieldInfoPtr_Energy;

		// Token: 0x04009313 RID: 37651
		private static readonly IntPtr NativeFieldInfoPtr_Radiation;

		// Token: 0x04009314 RID: 37652
		private static readonly IntPtr NativeFieldInfoPtr_Keys;

		// Token: 0x04009315 RID: 37653
		private static readonly IntPtr NativeFieldInfoPtr_Currencies;

		// Token: 0x04009316 RID: 37654
		private static readonly IntPtr NativeFieldInfoPtr_GameVersion;

		// Token: 0x04009317 RID: 37655
		private static readonly IntPtr NativeFieldInfoPtr_PlayerPos;

		// Token: 0x04009318 RID: 37656
		private static readonly IntPtr NativeFieldInfoPtr_PlayerRotEuler;

		// Token: 0x04009319 RID: 37657
		private static readonly IntPtr NativeFieldInfoPtr_Upgrades;

		// Token: 0x0400931A RID: 37658
		private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponents;

		// Token: 0x0400931B RID: 37659
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x0400931C RID: 37660
		private static readonly IntPtr NativeFieldInfoPtr_Blueprints;

		// Token: 0x0400931D RID: 37661
		private static readonly IntPtr NativeFieldInfoPtr_AvailBlueprints;

		// Token: 0x0400931E RID: 37662
		private static readonly IntPtr NativeFieldInfoPtr_FavoriteGadgets;

		// Token: 0x0400931F RID: 37663
		private static readonly IntPtr NativeFieldInfoPtr_ItemCounts;

		// Token: 0x04009320 RID: 37664
		private static readonly IntPtr NativeFieldInfoPtr_UnlockedZoneMaps;

		// Token: 0x04009321 RID: 37665
		private static readonly IntPtr NativeFieldInfoPtr_EndGameTime;

		// Token: 0x04009322 RID: 37666
		private static readonly IntPtr NativeFieldInfoPtr_Decorizer;

		// Token: 0x04009323 RID: 37667
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x04009324 RID: 37668
		private static readonly IntPtr NativeFieldInfoPtr_ViewedItems;

		// Token: 0x04009325 RID: 37669
		private static readonly IntPtr NativeFieldInfoPtr_ShopData;

		// Token: 0x04009326 RID: 37670
		private static readonly IntPtr NativeFieldInfoPtr_UnstableDrainData;

		// Token: 0x04009327 RID: 37671
		private static readonly IntPtr NativeFieldInfoPtr_EndGameRewardsData;

		// Token: 0x04009328 RID: 37672
		private static readonly IntPtr NativeFieldInfoPtr_ObsoleteDoNotUse;

		// Token: 0x04009329 RID: 37673
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400932A RID: 37674
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400932B RID: 37675
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlayerV06_0;

		// Token: 0x0400932C RID: 37676
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400932D RID: 37677
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400932E RID: 37678
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV06_0;

		// Token: 0x0400932F RID: 37679
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlayerV07_BinaryReader_0;

		// Token: 0x04009330 RID: 37680
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV07_PlayerV07_0;

		// Token: 0x04009331 RID: 37681
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0;

		// Token: 0x04009332 RID: 37682
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0;

		// Token: 0x020016D9 RID: 5849
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlayerV07+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601825B RID: 98907 RVA: 0x005ADED0 File Offset: 0x005AC0D0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerV07>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr);
				PlayerV07.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, "<>9");
				PlayerV07.__c.NativeFieldInfoPtr___9__28_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, "<>9__28_0");
				PlayerV07.__c.NativeFieldInfoPtr___9__28_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, "<>9__28_1");
				PlayerV07.__c.NativeFieldInfoPtr___9__28_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, "<>9__28_2");
				PlayerV07.__c.NativeFieldInfoPtr___9__28_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, "<>9__28_3");
				PlayerV07.__c.NativeFieldInfoPtr___9__28_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, "<>9__28_4");
				PlayerV07.__c.NativeFieldInfoPtr___9__28_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, "<>9__28_5");
				PlayerV07.__c.NativeFieldInfoPtr___9__29_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, "<>9__29_0");
				PlayerV07.__c.NativeFieldInfoPtr___9__29_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, "<>9__29_1");
				PlayerV07.__c.NativeFieldInfoPtr___9__29_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, "<>9__29_2");
				PlayerV07.__c.NativeFieldInfoPtr___9__29_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, "<>9__29_3");
				PlayerV07.__c.NativeFieldInfoPtr___9__29_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, "<>9__29_4");
				PlayerV07.__c.NativeFieldInfoPtr___9__29_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, "<>9__29_5");
				PlayerV07.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, 100690397);
				PlayerV07.__c.NativeMethodInfoPtr__LoadData_b__28_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, 100690398);
				PlayerV07.__c.NativeMethodInfoPtr__LoadData_b__28_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, 100690399);
				PlayerV07.__c.NativeMethodInfoPtr__LoadData_b__28_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, 100690400);
				PlayerV07.__c.NativeMethodInfoPtr__LoadData_b__28_3_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, 100690401);
				PlayerV07.__c.NativeMethodInfoPtr__LoadData_b__28_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, 100690402);
				PlayerV07.__c.NativeMethodInfoPtr__LoadData_b__28_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, 100690403);
				PlayerV07.__c.NativeMethodInfoPtr__WriteData_b__29_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, 100690404);
				PlayerV07.__c.NativeMethodInfoPtr__WriteData_b__29_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, 100690405);
				PlayerV07.__c.NativeMethodInfoPtr__WriteData_b__29_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, 100690406);
				PlayerV07.__c.NativeMethodInfoPtr__WriteData_b__29_3_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, 100690407);
				PlayerV07.__c.NativeMethodInfoPtr__WriteData_b__29_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, 100690408);
				PlayerV07.__c.NativeMethodInfoPtr__WriteData_b__29_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr, 100690409);
			}

			// Token: 0x0601825C RID: 98908 RVA: 0x005AE104 File Offset: 0x005AC304
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV07.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601825D RID: 98909 RVA: 0x005AE140 File Offset: 0x005AC340
			[CallerCount(0)]
			public unsafe int _LoadData_b__28_0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.__c.NativeMethodInfoPtr__LoadData_b__28_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601825E RID: 98910 RVA: 0x005AE18C File Offset: 0x005AC38C
			[CallerCount(0)]
			public unsafe int _LoadData_b__28_1(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.__c.NativeMethodInfoPtr__LoadData_b__28_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601825F RID: 98911 RVA: 0x005AE1D8 File Offset: 0x005AC3D8
			[CallerCount(0)]
			public unsafe int _LoadData_b__28_2(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.__c.NativeMethodInfoPtr__LoadData_b__28_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018260 RID: 98912 RVA: 0x005AE224 File Offset: 0x005AC424
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__28_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.__c.NativeMethodInfoPtr__LoadData_b__28_3_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018261 RID: 98913 RVA: 0x005AE274 File Offset: 0x005AC474
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__28_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.__c.NativeMethodInfoPtr__LoadData_b__28_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018262 RID: 98914 RVA: 0x005AE2C4 File Offset: 0x005AC4C4
			[CallerCount(0)]
			public unsafe int _LoadData_b__28_5(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.__c.NativeMethodInfoPtr__LoadData_b__28_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018263 RID: 98915 RVA: 0x005AE310 File Offset: 0x005AC510
			[CallerCount(0)]
			public unsafe int _WriteData_b__29_0(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.__c.NativeMethodInfoPtr__WriteData_b__29_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018264 RID: 98916 RVA: 0x005AE35C File Offset: 0x005AC55C
			[CallerCount(0)]
			public unsafe int _WriteData_b__29_1(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.__c.NativeMethodInfoPtr__WriteData_b__29_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018265 RID: 98917 RVA: 0x005AE3A8 File Offset: 0x005AC5A8
			[CallerCount(0)]
			public unsafe int _WriteData_b__29_2(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.__c.NativeMethodInfoPtr__WriteData_b__29_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018266 RID: 98918 RVA: 0x005AE3F4 File Offset: 0x005AC5F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__29_3(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.__c.NativeMethodInfoPtr__WriteData_b__29_3_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018267 RID: 98919 RVA: 0x005AE444 File Offset: 0x005AC644
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__29_4(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.__c.NativeMethodInfoPtr__WriteData_b__29_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018268 RID: 98920 RVA: 0x005AE494 File Offset: 0x005AC694
			[CallerCount(0)]
			public unsafe int _WriteData_b__29_5(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV07.__c.NativeMethodInfoPtr__WriteData_b__29_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018269 RID: 98921 RVA: 0x000CBDBA File Offset: 0x000C9FBA
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007BB4 RID: 31668
			// (get) Token: 0x0601826A RID: 98922 RVA: 0x005AE4E0 File Offset: 0x005AC6E0
			// (set) Token: 0x0601826B RID: 98923 RVA: 0x000CBDC3 File Offset: 0x000C9FC3
			public unsafe static PlayerV07.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV07.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV07.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV07.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BB5 RID: 31669
			// (get) Token: 0x0601826C RID: 98924 RVA: 0x005AE508 File Offset: 0x005AC708
			// (set) Token: 0x0601826D RID: 98925 RVA: 0x000CBDD5 File Offset: 0x000C9FD5
			public unsafe static Func<int, int> __9__28_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV07.__c.NativeFieldInfoPtr___9__28_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV07.__c.NativeFieldInfoPtr___9__28_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BB6 RID: 31670
			// (get) Token: 0x0601826E RID: 98926 RVA: 0x005AE530 File Offset: 0x005AC730
			// (set) Token: 0x0601826F RID: 98927 RVA: 0x000CBDE7 File Offset: 0x000C9FE7
			public unsafe static Func<int, int> __9__28_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV07.__c.NativeFieldInfoPtr___9__28_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV07.__c.NativeFieldInfoPtr___9__28_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BB7 RID: 31671
			// (get) Token: 0x06018270 RID: 98928 RVA: 0x005AE558 File Offset: 0x005AC758
			// (set) Token: 0x06018271 RID: 98929 RVA: 0x000CBDF9 File Offset: 0x000C9FF9
			public unsafe static Func<int, int> __9__28_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV07.__c.NativeFieldInfoPtr___9__28_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV07.__c.NativeFieldInfoPtr___9__28_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BB8 RID: 31672
			// (get) Token: 0x06018272 RID: 98930 RVA: 0x005AE580 File Offset: 0x005AC780
			// (set) Token: 0x06018273 RID: 98931 RVA: 0x000CBE0B File Offset: 0x000CA00B
			public unsafe static Func<BinaryReader, int> __9__28_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV07.__c.NativeFieldInfoPtr___9__28_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV07.__c.NativeFieldInfoPtr___9__28_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BB9 RID: 31673
			// (get) Token: 0x06018274 RID: 98932 RVA: 0x005AE5A8 File Offset: 0x005AC7A8
			// (set) Token: 0x06018275 RID: 98933 RVA: 0x000CBE1D File Offset: 0x000CA01D
			public unsafe static Func<BinaryReader, int> __9__28_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV07.__c.NativeFieldInfoPtr___9__28_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV07.__c.NativeFieldInfoPtr___9__28_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BBA RID: 31674
			// (get) Token: 0x06018276 RID: 98934 RVA: 0x005AE5D0 File Offset: 0x005AC7D0
			// (set) Token: 0x06018277 RID: 98935 RVA: 0x000CBE2F File Offset: 0x000CA02F
			public unsafe static Func<int, int> __9__28_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV07.__c.NativeFieldInfoPtr___9__28_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV07.__c.NativeFieldInfoPtr___9__28_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BBB RID: 31675
			// (get) Token: 0x06018278 RID: 98936 RVA: 0x005AE5F8 File Offset: 0x005AC7F8
			// (set) Token: 0x06018279 RID: 98937 RVA: 0x000CBE41 File Offset: 0x000CA041
			public unsafe static Func<int, int> __9__29_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV07.__c.NativeFieldInfoPtr___9__29_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV07.__c.NativeFieldInfoPtr___9__29_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BBC RID: 31676
			// (get) Token: 0x0601827A RID: 98938 RVA: 0x005AE620 File Offset: 0x005AC820
			// (set) Token: 0x0601827B RID: 98939 RVA: 0x000CBE53 File Offset: 0x000CA053
			public unsafe static Func<int, int> __9__29_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV07.__c.NativeFieldInfoPtr___9__29_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV07.__c.NativeFieldInfoPtr___9__29_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BBD RID: 31677
			// (get) Token: 0x0601827C RID: 98940 RVA: 0x005AE648 File Offset: 0x005AC848
			// (set) Token: 0x0601827D RID: 98941 RVA: 0x000CBE65 File Offset: 0x000CA065
			public unsafe static Func<int, int> __9__29_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV07.__c.NativeFieldInfoPtr___9__29_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV07.__c.NativeFieldInfoPtr___9__29_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BBE RID: 31678
			// (get) Token: 0x0601827E RID: 98942 RVA: 0x005AE670 File Offset: 0x005AC870
			// (set) Token: 0x0601827F RID: 98943 RVA: 0x000CBE77 File Offset: 0x000CA077
			public unsafe static Action<BinaryWriter, int> __9__29_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV07.__c.NativeFieldInfoPtr___9__29_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV07.__c.NativeFieldInfoPtr___9__29_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BBF RID: 31679
			// (get) Token: 0x06018280 RID: 98944 RVA: 0x005AE698 File Offset: 0x005AC898
			// (set) Token: 0x06018281 RID: 98945 RVA: 0x000CBE89 File Offset: 0x000CA089
			public unsafe static Action<BinaryWriter, int> __9__29_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV07.__c.NativeFieldInfoPtr___9__29_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV07.__c.NativeFieldInfoPtr___9__29_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BC0 RID: 31680
			// (get) Token: 0x06018282 RID: 98946 RVA: 0x005AE6C0 File Offset: 0x005AC8C0
			// (set) Token: 0x06018283 RID: 98947 RVA: 0x000CBE9B File Offset: 0x000CA09B
			public unsafe static Func<int, int> __9__29_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV07.__c.NativeFieldInfoPtr___9__29_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV07.__c.NativeFieldInfoPtr___9__29_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F9E7 RID: 63975
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F9E8 RID: 63976
			private static readonly IntPtr NativeFieldInfoPtr___9__28_0;

			// Token: 0x0400F9E9 RID: 63977
			private static readonly IntPtr NativeFieldInfoPtr___9__28_1;

			// Token: 0x0400F9EA RID: 63978
			private static readonly IntPtr NativeFieldInfoPtr___9__28_2;

			// Token: 0x0400F9EB RID: 63979
			private static readonly IntPtr NativeFieldInfoPtr___9__28_3;

			// Token: 0x0400F9EC RID: 63980
			private static readonly IntPtr NativeFieldInfoPtr___9__28_4;

			// Token: 0x0400F9ED RID: 63981
			private static readonly IntPtr NativeFieldInfoPtr___9__28_5;

			// Token: 0x0400F9EE RID: 63982
			private static readonly IntPtr NativeFieldInfoPtr___9__29_0;

			// Token: 0x0400F9EF RID: 63983
			private static readonly IntPtr NativeFieldInfoPtr___9__29_1;

			// Token: 0x0400F9F0 RID: 63984
			private static readonly IntPtr NativeFieldInfoPtr___9__29_2;

			// Token: 0x0400F9F1 RID: 63985
			private static readonly IntPtr NativeFieldInfoPtr___9__29_3;

			// Token: 0x0400F9F2 RID: 63986
			private static readonly IntPtr NativeFieldInfoPtr___9__29_4;

			// Token: 0x0400F9F3 RID: 63987
			private static readonly IntPtr NativeFieldInfoPtr___9__29_5;

			// Token: 0x0400F9F4 RID: 63988
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F9F5 RID: 63989
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_0_Internal_Int32_Int32_0;

			// Token: 0x0400F9F6 RID: 63990
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_1_Internal_Int32_Int32_0;

			// Token: 0x0400F9F7 RID: 63991
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_2_Internal_Int32_Int32_0;

			// Token: 0x0400F9F8 RID: 63992
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_3_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F9F9 RID: 63993
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F9FA RID: 63994
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_5_Internal_Int32_Int32_0;

			// Token: 0x0400F9FB RID: 63995
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_0_Internal_Int32_Int32_0;

			// Token: 0x0400F9FC RID: 63996
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_1_Internal_Int32_Int32_0;

			// Token: 0x0400F9FD RID: 63997
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_2_Internal_Int32_Int32_0;

			// Token: 0x0400F9FE RID: 63998
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_3_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F9FF RID: 63999
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FA00 RID: 64000
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_5_Internal_Int32_Int32_0;
		}

		// Token: 0x020016DA RID: 5850
		private sealed class MethodInfoStoreGeneric_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0<TListElement>
		{
			// Token: 0x0400FA01 RID: 64001
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayerV07.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0, Il2CppClassPointerStore<PlayerV07>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TListElement>.NativeClassPtr))
			}))));
		}
	}
}
