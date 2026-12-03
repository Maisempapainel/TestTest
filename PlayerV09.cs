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
	// Token: 0x02000AC0 RID: 2752
	public class PlayerV09 : VersionedPersistedDataSet<PlayerV08>
	{
		// Token: 0x0600E2A8 RID: 58024 RVA: 0x003B9844 File Offset: 0x003B7A44
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerV09()
		{
			Il2CppClassPointerStore<PlayerV09>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlayerV09");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr);
			PlayerV09.NativeFieldInfoPtr_Health = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "Health");
			PlayerV09.NativeFieldInfoPtr_Energy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "Energy");
			PlayerV09.NativeFieldInfoPtr_Radiation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "Radiation");
			PlayerV09.NativeFieldInfoPtr_Keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "Keys");
			PlayerV09.NativeFieldInfoPtr_Currencies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "Currencies");
			PlayerV09.NativeFieldInfoPtr_GameVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "GameVersion");
			PlayerV09.NativeFieldInfoPtr_PlayerPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "PlayerPos");
			PlayerV09.NativeFieldInfoPtr_PlayerRotEuler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "PlayerRotEuler");
			PlayerV09.NativeFieldInfoPtr_Upgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "Upgrades");
			PlayerV09.NativeFieldInfoPtr_UpgradeComponents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "UpgradeComponents");
			PlayerV09.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "Ammo");
			PlayerV09.NativeFieldInfoPtr_Blueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "Blueprints");
			PlayerV09.NativeFieldInfoPtr_AvailBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "AvailBlueprints");
			PlayerV09.NativeFieldInfoPtr_FavoriteGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "FavoriteGadgets");
			PlayerV09.NativeFieldInfoPtr_ItemCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "ItemCounts");
			PlayerV09.NativeFieldInfoPtr_UnlockedZoneMaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "UnlockedZoneMaps");
			PlayerV09.NativeFieldInfoPtr_EndGameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "EndGameTime");
			PlayerV09.NativeFieldInfoPtr_Decorizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "Decorizer");
			PlayerV09.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "SceneGroup");
			PlayerV09.NativeFieldInfoPtr_ViewedItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "ViewedItems");
			PlayerV09.NativeFieldInfoPtr_ShopData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "ShopData");
			PlayerV09.NativeFieldInfoPtr_UnstableDrainData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "UnstableDrainData");
			PlayerV09.NativeFieldInfoPtr_EndGameRewardsData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "EndGameRewardsData");
			PlayerV09.NativeFieldInfoPtr_PinnedRecipe = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "PinnedRecipe");
			PlayerV09.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, 100690434);
			PlayerV09.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, 100690435);
			PlayerV09.NativeMethodInfoPtr__ctor_Public_Void_PlayerV08_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, 100690436);
			PlayerV09.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, 100690437);
			PlayerV09.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, 100690438);
			PlayerV09.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV08_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, 100690439);
			PlayerV09.NativeMethodInfoPtr_Load_Public_Static_PlayerV09_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, 100690440);
			PlayerV09.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV09_PlayerV09_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, 100690441);
			PlayerV09.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, 100690442);
			PlayerV09.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, 100690443);
		}

		// Token: 0x17004883 RID: 18563
		// (get) Token: 0x0600E2A9 RID: 58025 RVA: 0x003B9B1C File Offset: 0x003B7D1C
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV09.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E2AA RID: 58026 RVA: 0x003B9B64 File Offset: 0x003B7D64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 282296, RefRangeEnd = 282298, XrefRangeStart = 282202, XrefRangeEnd = 282296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV09() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E2AB RID: 58027 RVA: 0x003B9BA0 File Offset: 0x003B7DA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 282392, RefRangeEnd = 282393, XrefRangeStart = 282298, XrefRangeEnd = 282392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV09(PlayerV08 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.NativeMethodInfoPtr__ctor_Public_Void_PlayerV08_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E2AC RID: 58028 RVA: 0x003B9BEC File Offset: 0x003B7DEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 282393, XrefRangeEnd = 282525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV09.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E2AD RID: 58029 RVA: 0x003B9C3C File Offset: 0x003B7E3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 282525, XrefRangeEnd = 282638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV09.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E2AE RID: 58030 RVA: 0x003B9C8C File Offset: 0x003B7E8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 282638, XrefRangeEnd = 282655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlayerV08 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV09.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV08_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E2AF RID: 58031 RVA: 0x003B9CDC File Offset: 0x003B7EDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 282660, RefRangeEnd = 282661, XrefRangeStart = 282655, XrefRangeEnd = 282660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayerV09 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.NativeMethodInfoPtr_Load_Public_Static_PlayerV09_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayerV09>(intPtr3) : null;
		}

		// Token: 0x0600E2B0 RID: 58032 RVA: 0x003B9D20 File Offset: 0x003B7F20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 282721, RefRangeEnd = 282722, XrefRangeStart = 282661, XrefRangeEnd = 282721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlayerV09 expected, PlayerV09 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV09_PlayerV09_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E2B1 RID: 58033 RVA: 0x003B9D68 File Offset: 0x003B7F68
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.MethodInfoStoreGeneric_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0<TListElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E2B2 RID: 58034 RVA: 0x003B9DD4 File Offset: 0x003B7FD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 282722, XrefRangeEnd = 282723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(List<int> expected, List<int> actual, string property)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E2B3 RID: 58035 RVA: 0x00079D4C File Offset: 0x00077F4C
		public PlayerV09(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700486B RID: 18539
		// (get) Token: 0x0600E2B4 RID: 58036 RVA: 0x003B9E30 File Offset: 0x003B8030
		// (set) Token: 0x0600E2B5 RID: 58037 RVA: 0x00079D55 File Offset: 0x00077F55
		public unsafe int Health
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Health);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Health)) = value;
			}
		}

		// Token: 0x1700486C RID: 18540
		// (get) Token: 0x0600E2B6 RID: 58038 RVA: 0x003B9E58 File Offset: 0x003B8058
		// (set) Token: 0x0600E2B7 RID: 58039 RVA: 0x00079D70 File Offset: 0x00077F70
		public unsafe int Energy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Energy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Energy)) = value;
			}
		}

		// Token: 0x1700486D RID: 18541
		// (get) Token: 0x0600E2B8 RID: 58040 RVA: 0x003B9E80 File Offset: 0x003B8080
		// (set) Token: 0x0600E2B9 RID: 58041 RVA: 0x00079D8B File Offset: 0x00077F8B
		public unsafe int Radiation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Radiation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Radiation)) = value;
			}
		}

		// Token: 0x1700486E RID: 18542
		// (get) Token: 0x0600E2BA RID: 58042 RVA: 0x003B9EA8 File Offset: 0x003B80A8
		// (set) Token: 0x0600E2BB RID: 58043 RVA: 0x00079DA6 File Offset: 0x00077FA6
		public unsafe int Keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Keys);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Keys)) = value;
			}
		}

		// Token: 0x1700486F RID: 18543
		// (get) Token: 0x0600E2BC RID: 58044 RVA: 0x003B9ED0 File Offset: 0x003B80D0
		// (set) Token: 0x0600E2BD RID: 58045 RVA: 0x00079DC1 File Offset: 0x00077FC1
		public unsafe List<CurrencyDataV01> Currencies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Currencies);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<CurrencyDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Currencies), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004870 RID: 18544
		// (get) Token: 0x0600E2BE RID: 58046 RVA: 0x003B9F00 File Offset: 0x003B8100
		// (set) Token: 0x0600E2BF RID: 58047 RVA: 0x00079DE0 File Offset: 0x00077FE0
		public unsafe string GameVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_GameVersion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_GameVersion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004871 RID: 18545
		// (get) Token: 0x0600E2C0 RID: 58048 RVA: 0x003B9F28 File Offset: 0x003B8128
		// (set) Token: 0x0600E2C1 RID: 58049 RVA: 0x00079DFF File Offset: 0x00077FFF
		public unsafe Vector3V01 PlayerPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_PlayerPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_PlayerPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004872 RID: 18546
		// (get) Token: 0x0600E2C2 RID: 58050 RVA: 0x003B9F58 File Offset: 0x003B8158
		// (set) Token: 0x0600E2C3 RID: 58051 RVA: 0x00079E1E File Offset: 0x0007801E
		public unsafe Vector3V01 PlayerRotEuler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_PlayerRotEuler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_PlayerRotEuler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004873 RID: 18547
		// (get) Token: 0x0600E2C4 RID: 58052 RVA: 0x003B9F88 File Offset: 0x003B8188
		// (set) Token: 0x0600E2C5 RID: 58053 RVA: 0x00079E3D File Offset: 0x0007803D
		public unsafe UpgradesV01 Upgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Upgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Upgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004874 RID: 18548
		// (get) Token: 0x0600E2C6 RID: 58054 RVA: 0x003B9FB8 File Offset: 0x003B81B8
		// (set) Token: 0x0600E2C7 RID: 58055 RVA: 0x00079E5C File Offset: 0x0007805C
		public unsafe UpgradeComponentsV02 UpgradeComponents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_UpgradeComponents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_UpgradeComponents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004875 RID: 18549
		// (get) Token: 0x0600E2C8 RID: 58056 RVA: 0x003B9FE8 File Offset: 0x003B81E8
		// (set) Token: 0x0600E2C9 RID: 58057 RVA: 0x00079E7B File Offset: 0x0007807B
		public unsafe List<AmmoDataV01> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004876 RID: 18550
		// (get) Token: 0x0600E2CA RID: 58058 RVA: 0x003BA018 File Offset: 0x003B8218
		// (set) Token: 0x0600E2CB RID: 58059 RVA: 0x00079E9A File Offset: 0x0007809A
		public unsafe List<int> Blueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Blueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Blueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004877 RID: 18551
		// (get) Token: 0x0600E2CC RID: 58060 RVA: 0x003BA048 File Offset: 0x003B8248
		// (set) Token: 0x0600E2CD RID: 58061 RVA: 0x00079EB9 File Offset: 0x000780B9
		public unsafe List<int> AvailBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_AvailBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_AvailBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004878 RID: 18552
		// (get) Token: 0x0600E2CE RID: 58062 RVA: 0x003BA078 File Offset: 0x003B8278
		// (set) Token: 0x0600E2CF RID: 58063 RVA: 0x00079ED8 File Offset: 0x000780D8
		public unsafe List<int> FavoriteGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_FavoriteGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_FavoriteGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004879 RID: 18553
		// (get) Token: 0x0600E2D0 RID: 58064 RVA: 0x003BA0A8 File Offset: 0x003B82A8
		// (set) Token: 0x0600E2D1 RID: 58065 RVA: 0x00079EF7 File Offset: 0x000780F7
		public unsafe Dictionary<int, int> ItemCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_ItemCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_ItemCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700487A RID: 18554
		// (get) Token: 0x0600E2D2 RID: 58066 RVA: 0x003BA0D8 File Offset: 0x003B82D8
		// (set) Token: 0x0600E2D3 RID: 58067 RVA: 0x00079F16 File Offset: 0x00078116
		public unsafe List<int> UnlockedZoneMaps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_UnlockedZoneMaps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_UnlockedZoneMaps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700487B RID: 18555
		// (get) Token: 0x0600E2D4 RID: 58068 RVA: 0x003BA108 File Offset: 0x003B8308
		// (set) Token: 0x0600E2D5 RID: 58069 RVA: 0x00079F35 File Offset: 0x00078135
		public Nullable<double> EndGameTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_EndGameTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_EndGameTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700487C RID: 18556
		// (get) Token: 0x0600E2D6 RID: 58070 RVA: 0x003BA138 File Offset: 0x003B8338
		// (set) Token: 0x0600E2D7 RID: 58071 RVA: 0x00079F63 File Offset: 0x00078163
		public unsafe DecorizerV01 Decorizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Decorizer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecorizerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_Decorizer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700487D RID: 18557
		// (get) Token: 0x0600E2D8 RID: 58072 RVA: 0x003BA168 File Offset: 0x003B8368
		// (set) Token: 0x0600E2D9 RID: 58073 RVA: 0x00079F82 File Offset: 0x00078182
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x1700487E RID: 18558
		// (get) Token: 0x0600E2DA RID: 58074 RVA: 0x003BA190 File Offset: 0x003B8390
		// (set) Token: 0x0600E2DB RID: 58075 RVA: 0x00079F9D File Offset: 0x0007819D
		public unsafe ViewedItemsV01 ViewedItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_ViewedItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItemsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_ViewedItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700487F RID: 18559
		// (get) Token: 0x0600E2DC RID: 58076 RVA: 0x003BA1C0 File Offset: 0x003B83C0
		// (set) Token: 0x0600E2DD RID: 58077 RVA: 0x00079FBC File Offset: 0x000781BC
		public unsafe ShopDataV02 ShopData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_ShopData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopDataV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_ShopData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004880 RID: 18560
		// (get) Token: 0x0600E2DE RID: 58078 RVA: 0x003BA1F0 File Offset: 0x003B83F0
		// (set) Token: 0x0600E2DF RID: 58079 RVA: 0x00079FDB File Offset: 0x000781DB
		public unsafe UnstableDrainDataV01 UnstableDrainData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_UnstableDrainData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnstableDrainDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_UnstableDrainData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004881 RID: 18561
		// (get) Token: 0x0600E2E0 RID: 58080 RVA: 0x003BA220 File Offset: 0x003B8420
		// (set) Token: 0x0600E2E1 RID: 58081 RVA: 0x00079FFA File Offset: 0x000781FA
		public unsafe EndGameRewardsDataV01 EndGameRewardsData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_EndGameRewardsData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndGameRewardsDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_EndGameRewardsData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004882 RID: 18562
		// (get) Token: 0x0600E2E2 RID: 58082 RVA: 0x003BA250 File Offset: 0x003B8450
		// (set) Token: 0x0600E2E3 RID: 58083 RVA: 0x0007A019 File Offset: 0x00078219
		public unsafe string PinnedRecipe
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_PinnedRecipe);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV09.NativeFieldInfoPtr_PinnedRecipe), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04009356 RID: 37718
		private static readonly IntPtr NativeFieldInfoPtr_Health;

		// Token: 0x04009357 RID: 37719
		private static readonly IntPtr NativeFieldInfoPtr_Energy;

		// Token: 0x04009358 RID: 37720
		private static readonly IntPtr NativeFieldInfoPtr_Radiation;

		// Token: 0x04009359 RID: 37721
		private static readonly IntPtr NativeFieldInfoPtr_Keys;

		// Token: 0x0400935A RID: 37722
		private static readonly IntPtr NativeFieldInfoPtr_Currencies;

		// Token: 0x0400935B RID: 37723
		private static readonly IntPtr NativeFieldInfoPtr_GameVersion;

		// Token: 0x0400935C RID: 37724
		private static readonly IntPtr NativeFieldInfoPtr_PlayerPos;

		// Token: 0x0400935D RID: 37725
		private static readonly IntPtr NativeFieldInfoPtr_PlayerRotEuler;

		// Token: 0x0400935E RID: 37726
		private static readonly IntPtr NativeFieldInfoPtr_Upgrades;

		// Token: 0x0400935F RID: 37727
		private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponents;

		// Token: 0x04009360 RID: 37728
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x04009361 RID: 37729
		private static readonly IntPtr NativeFieldInfoPtr_Blueprints;

		// Token: 0x04009362 RID: 37730
		private static readonly IntPtr NativeFieldInfoPtr_AvailBlueprints;

		// Token: 0x04009363 RID: 37731
		private static readonly IntPtr NativeFieldInfoPtr_FavoriteGadgets;

		// Token: 0x04009364 RID: 37732
		private static readonly IntPtr NativeFieldInfoPtr_ItemCounts;

		// Token: 0x04009365 RID: 37733
		private static readonly IntPtr NativeFieldInfoPtr_UnlockedZoneMaps;

		// Token: 0x04009366 RID: 37734
		private static readonly IntPtr NativeFieldInfoPtr_EndGameTime;

		// Token: 0x04009367 RID: 37735
		private static readonly IntPtr NativeFieldInfoPtr_Decorizer;

		// Token: 0x04009368 RID: 37736
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x04009369 RID: 37737
		private static readonly IntPtr NativeFieldInfoPtr_ViewedItems;

		// Token: 0x0400936A RID: 37738
		private static readonly IntPtr NativeFieldInfoPtr_ShopData;

		// Token: 0x0400936B RID: 37739
		private static readonly IntPtr NativeFieldInfoPtr_UnstableDrainData;

		// Token: 0x0400936C RID: 37740
		private static readonly IntPtr NativeFieldInfoPtr_EndGameRewardsData;

		// Token: 0x0400936D RID: 37741
		private static readonly IntPtr NativeFieldInfoPtr_PinnedRecipe;

		// Token: 0x0400936E RID: 37742
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400936F RID: 37743
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009370 RID: 37744
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlayerV08_0;

		// Token: 0x04009371 RID: 37745
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009372 RID: 37746
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009373 RID: 37747
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV08_0;

		// Token: 0x04009374 RID: 37748
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlayerV09_BinaryReader_0;

		// Token: 0x04009375 RID: 37749
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV09_PlayerV09_0;

		// Token: 0x04009376 RID: 37750
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0;

		// Token: 0x04009377 RID: 37751
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0;

		// Token: 0x020016DD RID: 5853
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlayerV09+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060182AF RID: 98991 RVA: 0x005AEFA8 File Offset: 0x005AD1A8
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerV09>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr);
				PlayerV09.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, "<>9");
				PlayerV09.__c.NativeFieldInfoPtr___9__28_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, "<>9__28_0");
				PlayerV09.__c.NativeFieldInfoPtr___9__28_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, "<>9__28_1");
				PlayerV09.__c.NativeFieldInfoPtr___9__28_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, "<>9__28_2");
				PlayerV09.__c.NativeFieldInfoPtr___9__28_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, "<>9__28_3");
				PlayerV09.__c.NativeFieldInfoPtr___9__28_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, "<>9__28_4");
				PlayerV09.__c.NativeFieldInfoPtr___9__28_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, "<>9__28_5");
				PlayerV09.__c.NativeFieldInfoPtr___9__29_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, "<>9__29_0");
				PlayerV09.__c.NativeFieldInfoPtr___9__29_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, "<>9__29_1");
				PlayerV09.__c.NativeFieldInfoPtr___9__29_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, "<>9__29_2");
				PlayerV09.__c.NativeFieldInfoPtr___9__29_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, "<>9__29_3");
				PlayerV09.__c.NativeFieldInfoPtr___9__29_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, "<>9__29_4");
				PlayerV09.__c.NativeFieldInfoPtr___9__29_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, "<>9__29_5");
				PlayerV09.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, 100690445);
				PlayerV09.__c.NativeMethodInfoPtr__LoadData_b__28_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, 100690446);
				PlayerV09.__c.NativeMethodInfoPtr__LoadData_b__28_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, 100690447);
				PlayerV09.__c.NativeMethodInfoPtr__LoadData_b__28_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, 100690448);
				PlayerV09.__c.NativeMethodInfoPtr__LoadData_b__28_3_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, 100690449);
				PlayerV09.__c.NativeMethodInfoPtr__LoadData_b__28_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, 100690450);
				PlayerV09.__c.NativeMethodInfoPtr__LoadData_b__28_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, 100690451);
				PlayerV09.__c.NativeMethodInfoPtr__WriteData_b__29_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, 100690452);
				PlayerV09.__c.NativeMethodInfoPtr__WriteData_b__29_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, 100690453);
				PlayerV09.__c.NativeMethodInfoPtr__WriteData_b__29_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, 100690454);
				PlayerV09.__c.NativeMethodInfoPtr__WriteData_b__29_3_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, 100690455);
				PlayerV09.__c.NativeMethodInfoPtr__WriteData_b__29_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, 100690456);
				PlayerV09.__c.NativeMethodInfoPtr__WriteData_b__29_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr, 100690457);
			}

			// Token: 0x060182B0 RID: 98992 RVA: 0x005AF1DC File Offset: 0x005AD3DC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV09.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060182B1 RID: 98993 RVA: 0x005AF218 File Offset: 0x005AD418
			[CallerCount(0)]
			public unsafe int _LoadData_b__28_0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.__c.NativeMethodInfoPtr__LoadData_b__28_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182B2 RID: 98994 RVA: 0x005AF264 File Offset: 0x005AD464
			[CallerCount(0)]
			public unsafe int _LoadData_b__28_1(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.__c.NativeMethodInfoPtr__LoadData_b__28_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182B3 RID: 98995 RVA: 0x005AF2B0 File Offset: 0x005AD4B0
			[CallerCount(0)]
			public unsafe int _LoadData_b__28_2(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.__c.NativeMethodInfoPtr__LoadData_b__28_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182B4 RID: 98996 RVA: 0x005AF2FC File Offset: 0x005AD4FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__28_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.__c.NativeMethodInfoPtr__LoadData_b__28_3_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182B5 RID: 98997 RVA: 0x005AF34C File Offset: 0x005AD54C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__28_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.__c.NativeMethodInfoPtr__LoadData_b__28_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182B6 RID: 98998 RVA: 0x005AF39C File Offset: 0x005AD59C
			[CallerCount(0)]
			public unsafe int _LoadData_b__28_5(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.__c.NativeMethodInfoPtr__LoadData_b__28_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182B7 RID: 98999 RVA: 0x005AF3E8 File Offset: 0x005AD5E8
			[CallerCount(0)]
			public unsafe int _WriteData_b__29_0(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.__c.NativeMethodInfoPtr__WriteData_b__29_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182B8 RID: 99000 RVA: 0x005AF434 File Offset: 0x005AD634
			[CallerCount(0)]
			public unsafe int _WriteData_b__29_1(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.__c.NativeMethodInfoPtr__WriteData_b__29_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182B9 RID: 99001 RVA: 0x005AF480 File Offset: 0x005AD680
			[CallerCount(0)]
			public unsafe int _WriteData_b__29_2(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.__c.NativeMethodInfoPtr__WriteData_b__29_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182BA RID: 99002 RVA: 0x005AF4CC File Offset: 0x005AD6CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__29_3(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.__c.NativeMethodInfoPtr__WriteData_b__29_3_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060182BB RID: 99003 RVA: 0x005AF51C File Offset: 0x005AD71C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__29_4(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.__c.NativeMethodInfoPtr__WriteData_b__29_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060182BC RID: 99004 RVA: 0x005AF56C File Offset: 0x005AD76C
			[CallerCount(0)]
			public unsafe int _WriteData_b__29_5(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV09.__c.NativeMethodInfoPtr__WriteData_b__29_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060182BD RID: 99005 RVA: 0x000CBFA0 File Offset: 0x000CA1A0
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007BCE RID: 31694
			// (get) Token: 0x060182BE RID: 99006 RVA: 0x005AF5B8 File Offset: 0x005AD7B8
			// (set) Token: 0x060182BF RID: 99007 RVA: 0x000CBFA9 File Offset: 0x000CA1A9
			public unsafe static PlayerV09.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV09.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV09.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV09.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BCF RID: 31695
			// (get) Token: 0x060182C0 RID: 99008 RVA: 0x005AF5E0 File Offset: 0x005AD7E0
			// (set) Token: 0x060182C1 RID: 99009 RVA: 0x000CBFBB File Offset: 0x000CA1BB
			public unsafe static Func<int, int> __9__28_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV09.__c.NativeFieldInfoPtr___9__28_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV09.__c.NativeFieldInfoPtr___9__28_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BD0 RID: 31696
			// (get) Token: 0x060182C2 RID: 99010 RVA: 0x005AF608 File Offset: 0x005AD808
			// (set) Token: 0x060182C3 RID: 99011 RVA: 0x000CBFCD File Offset: 0x000CA1CD
			public unsafe static Func<int, int> __9__28_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV09.__c.NativeFieldInfoPtr___9__28_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV09.__c.NativeFieldInfoPtr___9__28_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BD1 RID: 31697
			// (get) Token: 0x060182C4 RID: 99012 RVA: 0x005AF630 File Offset: 0x005AD830
			// (set) Token: 0x060182C5 RID: 99013 RVA: 0x000CBFDF File Offset: 0x000CA1DF
			public unsafe static Func<int, int> __9__28_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV09.__c.NativeFieldInfoPtr___9__28_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV09.__c.NativeFieldInfoPtr___9__28_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BD2 RID: 31698
			// (get) Token: 0x060182C6 RID: 99014 RVA: 0x005AF658 File Offset: 0x005AD858
			// (set) Token: 0x060182C7 RID: 99015 RVA: 0x000CBFF1 File Offset: 0x000CA1F1
			public unsafe static Func<BinaryReader, int> __9__28_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV09.__c.NativeFieldInfoPtr___9__28_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV09.__c.NativeFieldInfoPtr___9__28_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BD3 RID: 31699
			// (get) Token: 0x060182C8 RID: 99016 RVA: 0x005AF680 File Offset: 0x005AD880
			// (set) Token: 0x060182C9 RID: 99017 RVA: 0x000CC003 File Offset: 0x000CA203
			public unsafe static Func<BinaryReader, int> __9__28_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV09.__c.NativeFieldInfoPtr___9__28_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV09.__c.NativeFieldInfoPtr___9__28_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BD4 RID: 31700
			// (get) Token: 0x060182CA RID: 99018 RVA: 0x005AF6A8 File Offset: 0x005AD8A8
			// (set) Token: 0x060182CB RID: 99019 RVA: 0x000CC015 File Offset: 0x000CA215
			public unsafe static Func<int, int> __9__28_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV09.__c.NativeFieldInfoPtr___9__28_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV09.__c.NativeFieldInfoPtr___9__28_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BD5 RID: 31701
			// (get) Token: 0x060182CC RID: 99020 RVA: 0x005AF6D0 File Offset: 0x005AD8D0
			// (set) Token: 0x060182CD RID: 99021 RVA: 0x000CC027 File Offset: 0x000CA227
			public unsafe static Func<int, int> __9__29_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV09.__c.NativeFieldInfoPtr___9__29_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV09.__c.NativeFieldInfoPtr___9__29_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BD6 RID: 31702
			// (get) Token: 0x060182CE RID: 99022 RVA: 0x005AF6F8 File Offset: 0x005AD8F8
			// (set) Token: 0x060182CF RID: 99023 RVA: 0x000CC039 File Offset: 0x000CA239
			public unsafe static Func<int, int> __9__29_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV09.__c.NativeFieldInfoPtr___9__29_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV09.__c.NativeFieldInfoPtr___9__29_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BD7 RID: 31703
			// (get) Token: 0x060182D0 RID: 99024 RVA: 0x005AF720 File Offset: 0x005AD920
			// (set) Token: 0x060182D1 RID: 99025 RVA: 0x000CC04B File Offset: 0x000CA24B
			public unsafe static Func<int, int> __9__29_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV09.__c.NativeFieldInfoPtr___9__29_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV09.__c.NativeFieldInfoPtr___9__29_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BD8 RID: 31704
			// (get) Token: 0x060182D2 RID: 99026 RVA: 0x005AF748 File Offset: 0x005AD948
			// (set) Token: 0x060182D3 RID: 99027 RVA: 0x000CC05D File Offset: 0x000CA25D
			public unsafe static Action<BinaryWriter, int> __9__29_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV09.__c.NativeFieldInfoPtr___9__29_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV09.__c.NativeFieldInfoPtr___9__29_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BD9 RID: 31705
			// (get) Token: 0x060182D4 RID: 99028 RVA: 0x005AF770 File Offset: 0x005AD970
			// (set) Token: 0x060182D5 RID: 99029 RVA: 0x000CC06F File Offset: 0x000CA26F
			public unsafe static Action<BinaryWriter, int> __9__29_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV09.__c.NativeFieldInfoPtr___9__29_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV09.__c.NativeFieldInfoPtr___9__29_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BDA RID: 31706
			// (get) Token: 0x060182D6 RID: 99030 RVA: 0x005AF798 File Offset: 0x005AD998
			// (set) Token: 0x060182D7 RID: 99031 RVA: 0x000CC081 File Offset: 0x000CA281
			public unsafe static Func<int, int> __9__29_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV09.__c.NativeFieldInfoPtr___9__29_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV09.__c.NativeFieldInfoPtr___9__29_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FA1D RID: 64029
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FA1E RID: 64030
			private static readonly IntPtr NativeFieldInfoPtr___9__28_0;

			// Token: 0x0400FA1F RID: 64031
			private static readonly IntPtr NativeFieldInfoPtr___9__28_1;

			// Token: 0x0400FA20 RID: 64032
			private static readonly IntPtr NativeFieldInfoPtr___9__28_2;

			// Token: 0x0400FA21 RID: 64033
			private static readonly IntPtr NativeFieldInfoPtr___9__28_3;

			// Token: 0x0400FA22 RID: 64034
			private static readonly IntPtr NativeFieldInfoPtr___9__28_4;

			// Token: 0x0400FA23 RID: 64035
			private static readonly IntPtr NativeFieldInfoPtr___9__28_5;

			// Token: 0x0400FA24 RID: 64036
			private static readonly IntPtr NativeFieldInfoPtr___9__29_0;

			// Token: 0x0400FA25 RID: 64037
			private static readonly IntPtr NativeFieldInfoPtr___9__29_1;

			// Token: 0x0400FA26 RID: 64038
			private static readonly IntPtr NativeFieldInfoPtr___9__29_2;

			// Token: 0x0400FA27 RID: 64039
			private static readonly IntPtr NativeFieldInfoPtr___9__29_3;

			// Token: 0x0400FA28 RID: 64040
			private static readonly IntPtr NativeFieldInfoPtr___9__29_4;

			// Token: 0x0400FA29 RID: 64041
			private static readonly IntPtr NativeFieldInfoPtr___9__29_5;

			// Token: 0x0400FA2A RID: 64042
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FA2B RID: 64043
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_0_Internal_Int32_Int32_0;

			// Token: 0x0400FA2C RID: 64044
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_1_Internal_Int32_Int32_0;

			// Token: 0x0400FA2D RID: 64045
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_2_Internal_Int32_Int32_0;

			// Token: 0x0400FA2E RID: 64046
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_3_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FA2F RID: 64047
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FA30 RID: 64048
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_5_Internal_Int32_Int32_0;

			// Token: 0x0400FA31 RID: 64049
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_0_Internal_Int32_Int32_0;

			// Token: 0x0400FA32 RID: 64050
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_1_Internal_Int32_Int32_0;

			// Token: 0x0400FA33 RID: 64051
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_2_Internal_Int32_Int32_0;

			// Token: 0x0400FA34 RID: 64052
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_3_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FA35 RID: 64053
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FA36 RID: 64054
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_5_Internal_Int32_Int32_0;
		}

		// Token: 0x020016DE RID: 5854
		private sealed class MethodInfoStoreGeneric_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0<TListElement>
		{
			// Token: 0x0400FA37 RID: 64055
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayerV09.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0, Il2CppClassPointerStore<PlayerV09>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TListElement>.NativeClassPtr))
			}))));
		}
	}
}
