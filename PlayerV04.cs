using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000ABB RID: 2747
	public class PlayerV04 : VersionedPersistedDataSet<PlayerV03>
	{
		// Token: 0x0600E182 RID: 57730 RVA: 0x003B666C File Offset: 0x003B486C
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerV04()
		{
			Il2CppClassPointerStore<PlayerV04>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlayerV04");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr);
			PlayerV04.NativeFieldInfoPtr_Health = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "Health");
			PlayerV04.NativeFieldInfoPtr_Energy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "Energy");
			PlayerV04.NativeFieldInfoPtr_Radiation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "Radiation");
			PlayerV04.NativeFieldInfoPtr_Currency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "Currency");
			PlayerV04.NativeFieldInfoPtr_Keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "Keys");
			PlayerV04.NativeFieldInfoPtr_CurrencyEverCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "CurrencyEverCollected");
			PlayerV04.NativeFieldInfoPtr_GameVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "GameVersion");
			PlayerV04.NativeFieldInfoPtr_PlayerPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "PlayerPos");
			PlayerV04.NativeFieldInfoPtr_PlayerRotEuler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "PlayerRotEuler");
			PlayerV04.NativeFieldInfoPtr_Upgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "Upgrades");
			PlayerV04.NativeFieldInfoPtr_UpgradeComponents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "UpgradeComponents");
			PlayerV04.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "Ammo");
			PlayerV04.NativeFieldInfoPtr_Blueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "Blueprints");
			PlayerV04.NativeFieldInfoPtr_AvailBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "AvailBlueprints");
			PlayerV04.NativeFieldInfoPtr_FavoriteGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "FavoriteGadgets");
			PlayerV04.NativeFieldInfoPtr_ItemCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "ItemCounts");
			PlayerV04.NativeFieldInfoPtr_UnlockedZoneMaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "UnlockedZoneMaps");
			PlayerV04.NativeFieldInfoPtr_EndGameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "EndGameTime");
			PlayerV04.NativeFieldInfoPtr_Decorizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "Decorizer");
			PlayerV04.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "SceneGroup");
			PlayerV04.NativeFieldInfoPtr_ViewedItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "ViewedItems");
			PlayerV04.NativeFieldInfoPtr_ShopData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "ShopData");
			PlayerV04.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, 100690314);
			PlayerV04.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, 100690315);
			PlayerV04.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, 100690316);
			PlayerV04.NativeMethodInfoPtr__ctor_Public_Void_PlayerV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, 100690317);
			PlayerV04.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, 100690318);
			PlayerV04.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, 100690319);
			PlayerV04.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, 100690320);
			PlayerV04.NativeMethodInfoPtr_Load_Public_Static_PlayerV04_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, 100690321);
			PlayerV04.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV04_PlayerV04_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, 100690322);
			PlayerV04.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, 100690323);
		}

		// Token: 0x17004805 RID: 18437
		// (get) Token: 0x0600E183 RID: 57731 RVA: 0x003B691C File Offset: 0x003B4B1C
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279999, XrefRangeEnd = 280001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV04.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004806 RID: 18438
		// (get) Token: 0x0600E184 RID: 57732 RVA: 0x003B6960 File Offset: 0x003B4B60
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV04.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E185 RID: 57733 RVA: 0x003B69A8 File Offset: 0x003B4BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280001, XrefRangeEnd = 280028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV04() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E186 RID: 57734 RVA: 0x003B69E4 File Offset: 0x003B4BE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 280055, RefRangeEnd = 280056, XrefRangeStart = 280028, XrefRangeEnd = 280055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV04(PlayerV03 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.NativeMethodInfoPtr__ctor_Public_Void_PlayerV03_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E187 RID: 57735 RVA: 0x003B6A30 File Offset: 0x003B4C30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280056, XrefRangeEnd = 280177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV04.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E188 RID: 57736 RVA: 0x003B6A80 File Offset: 0x003B4C80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280177, XrefRangeEnd = 280286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV04.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E189 RID: 57737 RVA: 0x003B6AD0 File Offset: 0x003B4CD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280286, XrefRangeEnd = 280308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlayerV03 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV04.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV03_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E18A RID: 57738 RVA: 0x003B6B20 File Offset: 0x003B4D20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280308, XrefRangeEnd = 280338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayerV04 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.NativeMethodInfoPtr_Load_Public_Static_PlayerV04_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayerV04>(intPtr3) : null;
		}

		// Token: 0x0600E18B RID: 57739 RVA: 0x003B6B64 File Offset: 0x003B4D64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280338, XrefRangeEnd = 280379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlayerV04 expected, PlayerV04 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV04_PlayerV04_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E18C RID: 57740 RVA: 0x003B6BAC File Offset: 0x003B4DAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280379, XrefRangeEnd = 280380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(List<int> expected, List<int> actual, string property)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E18D RID: 57741 RVA: 0x00078F25 File Offset: 0x00077125
		public PlayerV04(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170047EF RID: 18415
		// (get) Token: 0x0600E18E RID: 57742 RVA: 0x003B6C08 File Offset: 0x003B4E08
		// (set) Token: 0x0600E18F RID: 57743 RVA: 0x00078F2E File Offset: 0x0007712E
		public unsafe int Health
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Health);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Health)) = value;
			}
		}

		// Token: 0x170047F0 RID: 18416
		// (get) Token: 0x0600E190 RID: 57744 RVA: 0x003B6C30 File Offset: 0x003B4E30
		// (set) Token: 0x0600E191 RID: 57745 RVA: 0x00078F49 File Offset: 0x00077149
		public unsafe int Energy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Energy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Energy)) = value;
			}
		}

		// Token: 0x170047F1 RID: 18417
		// (get) Token: 0x0600E192 RID: 57746 RVA: 0x003B6C58 File Offset: 0x003B4E58
		// (set) Token: 0x0600E193 RID: 57747 RVA: 0x00078F64 File Offset: 0x00077164
		public unsafe int Radiation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Radiation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Radiation)) = value;
			}
		}

		// Token: 0x170047F2 RID: 18418
		// (get) Token: 0x0600E194 RID: 57748 RVA: 0x003B6C80 File Offset: 0x003B4E80
		// (set) Token: 0x0600E195 RID: 57749 RVA: 0x00078F7F File Offset: 0x0007717F
		public unsafe int Currency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Currency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Currency)) = value;
			}
		}

		// Token: 0x170047F3 RID: 18419
		// (get) Token: 0x0600E196 RID: 57750 RVA: 0x003B6CA8 File Offset: 0x003B4EA8
		// (set) Token: 0x0600E197 RID: 57751 RVA: 0x00078F9A File Offset: 0x0007719A
		public unsafe int Keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Keys);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Keys)) = value;
			}
		}

		// Token: 0x170047F4 RID: 18420
		// (get) Token: 0x0600E198 RID: 57752 RVA: 0x003B6CD0 File Offset: 0x003B4ED0
		// (set) Token: 0x0600E199 RID: 57753 RVA: 0x00078FB5 File Offset: 0x000771B5
		public unsafe int CurrencyEverCollected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_CurrencyEverCollected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_CurrencyEverCollected)) = value;
			}
		}

		// Token: 0x170047F5 RID: 18421
		// (get) Token: 0x0600E19A RID: 57754 RVA: 0x003B6CF8 File Offset: 0x003B4EF8
		// (set) Token: 0x0600E19B RID: 57755 RVA: 0x00078FD0 File Offset: 0x000771D0
		public unsafe string GameVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_GameVersion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_GameVersion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170047F6 RID: 18422
		// (get) Token: 0x0600E19C RID: 57756 RVA: 0x003B6D20 File Offset: 0x003B4F20
		// (set) Token: 0x0600E19D RID: 57757 RVA: 0x00078FEF File Offset: 0x000771EF
		public unsafe Vector3V01 PlayerPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_PlayerPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_PlayerPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047F7 RID: 18423
		// (get) Token: 0x0600E19E RID: 57758 RVA: 0x003B6D50 File Offset: 0x003B4F50
		// (set) Token: 0x0600E19F RID: 57759 RVA: 0x0007900E File Offset: 0x0007720E
		public unsafe Vector3V01 PlayerRotEuler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_PlayerRotEuler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_PlayerRotEuler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047F8 RID: 18424
		// (get) Token: 0x0600E1A0 RID: 57760 RVA: 0x003B6D80 File Offset: 0x003B4F80
		// (set) Token: 0x0600E1A1 RID: 57761 RVA: 0x0007902D File Offset: 0x0007722D
		public unsafe UpgradesV01 Upgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Upgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Upgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047F9 RID: 18425
		// (get) Token: 0x0600E1A2 RID: 57762 RVA: 0x003B6DB0 File Offset: 0x003B4FB0
		// (set) Token: 0x0600E1A3 RID: 57763 RVA: 0x0007904C File Offset: 0x0007724C
		public unsafe UpgradeComponentsV02 UpgradeComponents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_UpgradeComponents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_UpgradeComponents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047FA RID: 18426
		// (get) Token: 0x0600E1A4 RID: 57764 RVA: 0x003B6DE0 File Offset: 0x003B4FE0
		// (set) Token: 0x0600E1A5 RID: 57765 RVA: 0x0007906B File Offset: 0x0007726B
		public unsafe List<AmmoDataV01> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047FB RID: 18427
		// (get) Token: 0x0600E1A6 RID: 57766 RVA: 0x003B6E10 File Offset: 0x003B5010
		// (set) Token: 0x0600E1A7 RID: 57767 RVA: 0x0007908A File Offset: 0x0007728A
		public unsafe List<int> Blueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Blueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Blueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047FC RID: 18428
		// (get) Token: 0x0600E1A8 RID: 57768 RVA: 0x003B6E40 File Offset: 0x003B5040
		// (set) Token: 0x0600E1A9 RID: 57769 RVA: 0x000790A9 File Offset: 0x000772A9
		public unsafe List<int> AvailBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_AvailBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_AvailBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047FD RID: 18429
		// (get) Token: 0x0600E1AA RID: 57770 RVA: 0x003B6E70 File Offset: 0x003B5070
		// (set) Token: 0x0600E1AB RID: 57771 RVA: 0x000790C8 File Offset: 0x000772C8
		public unsafe List<int> FavoriteGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_FavoriteGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_FavoriteGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047FE RID: 18430
		// (get) Token: 0x0600E1AC RID: 57772 RVA: 0x003B6EA0 File Offset: 0x003B50A0
		// (set) Token: 0x0600E1AD RID: 57773 RVA: 0x000790E7 File Offset: 0x000772E7
		public unsafe Dictionary<int, int> ItemCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_ItemCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_ItemCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047FF RID: 18431
		// (get) Token: 0x0600E1AE RID: 57774 RVA: 0x003B6ED0 File Offset: 0x003B50D0
		// (set) Token: 0x0600E1AF RID: 57775 RVA: 0x00079106 File Offset: 0x00077306
		public unsafe List<int> UnlockedZoneMaps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_UnlockedZoneMaps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_UnlockedZoneMaps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004800 RID: 18432
		// (get) Token: 0x0600E1B0 RID: 57776 RVA: 0x003B6F00 File Offset: 0x003B5100
		// (set) Token: 0x0600E1B1 RID: 57777 RVA: 0x00079125 File Offset: 0x00077325
		public Nullable<double> EndGameTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_EndGameTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_EndGameTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17004801 RID: 18433
		// (get) Token: 0x0600E1B2 RID: 57778 RVA: 0x003B6F30 File Offset: 0x003B5130
		// (set) Token: 0x0600E1B3 RID: 57779 RVA: 0x00079153 File Offset: 0x00077353
		public unsafe DecorizerV01 Decorizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Decorizer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecorizerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_Decorizer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004802 RID: 18434
		// (get) Token: 0x0600E1B4 RID: 57780 RVA: 0x003B6F60 File Offset: 0x003B5160
		// (set) Token: 0x0600E1B5 RID: 57781 RVA: 0x00079172 File Offset: 0x00077372
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x17004803 RID: 18435
		// (get) Token: 0x0600E1B6 RID: 57782 RVA: 0x003B6F88 File Offset: 0x003B5188
		// (set) Token: 0x0600E1B7 RID: 57783 RVA: 0x0007918D File Offset: 0x0007738D
		public unsafe ViewedItemsV01 ViewedItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_ViewedItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItemsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_ViewedItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004804 RID: 18436
		// (get) Token: 0x0600E1B8 RID: 57784 RVA: 0x003B6FB8 File Offset: 0x003B51B8
		// (set) Token: 0x0600E1B9 RID: 57785 RVA: 0x000791AC File Offset: 0x000773AC
		public unsafe ShopDataV01 ShopData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_ShopData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV04.NativeFieldInfoPtr_ShopData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040092AF RID: 37551
		private static readonly IntPtr NativeFieldInfoPtr_Health;

		// Token: 0x040092B0 RID: 37552
		private static readonly IntPtr NativeFieldInfoPtr_Energy;

		// Token: 0x040092B1 RID: 37553
		private static readonly IntPtr NativeFieldInfoPtr_Radiation;

		// Token: 0x040092B2 RID: 37554
		private static readonly IntPtr NativeFieldInfoPtr_Currency;

		// Token: 0x040092B3 RID: 37555
		private static readonly IntPtr NativeFieldInfoPtr_Keys;

		// Token: 0x040092B4 RID: 37556
		private static readonly IntPtr NativeFieldInfoPtr_CurrencyEverCollected;

		// Token: 0x040092B5 RID: 37557
		private static readonly IntPtr NativeFieldInfoPtr_GameVersion;

		// Token: 0x040092B6 RID: 37558
		private static readonly IntPtr NativeFieldInfoPtr_PlayerPos;

		// Token: 0x040092B7 RID: 37559
		private static readonly IntPtr NativeFieldInfoPtr_PlayerRotEuler;

		// Token: 0x040092B8 RID: 37560
		private static readonly IntPtr NativeFieldInfoPtr_Upgrades;

		// Token: 0x040092B9 RID: 37561
		private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponents;

		// Token: 0x040092BA RID: 37562
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x040092BB RID: 37563
		private static readonly IntPtr NativeFieldInfoPtr_Blueprints;

		// Token: 0x040092BC RID: 37564
		private static readonly IntPtr NativeFieldInfoPtr_AvailBlueprints;

		// Token: 0x040092BD RID: 37565
		private static readonly IntPtr NativeFieldInfoPtr_FavoriteGadgets;

		// Token: 0x040092BE RID: 37566
		private static readonly IntPtr NativeFieldInfoPtr_ItemCounts;

		// Token: 0x040092BF RID: 37567
		private static readonly IntPtr NativeFieldInfoPtr_UnlockedZoneMaps;

		// Token: 0x040092C0 RID: 37568
		private static readonly IntPtr NativeFieldInfoPtr_EndGameTime;

		// Token: 0x040092C1 RID: 37569
		private static readonly IntPtr NativeFieldInfoPtr_Decorizer;

		// Token: 0x040092C2 RID: 37570
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x040092C3 RID: 37571
		private static readonly IntPtr NativeFieldInfoPtr_ViewedItems;

		// Token: 0x040092C4 RID: 37572
		private static readonly IntPtr NativeFieldInfoPtr_ShopData;

		// Token: 0x040092C5 RID: 37573
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040092C6 RID: 37574
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040092C7 RID: 37575
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040092C8 RID: 37576
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlayerV03_0;

		// Token: 0x040092C9 RID: 37577
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040092CA RID: 37578
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040092CB RID: 37579
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV03_0;

		// Token: 0x040092CC RID: 37580
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlayerV04_BinaryReader_0;

		// Token: 0x040092CD RID: 37581
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV04_PlayerV04_0;

		// Token: 0x040092CE RID: 37582
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0;

		// Token: 0x020016D5 RID: 5845
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlayerV04+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060181DF RID: 98783 RVA: 0x005AC634 File Offset: 0x005AA834
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerV04>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr);
				PlayerV04.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, "<>9");
				PlayerV04.__c.NativeFieldInfoPtr___9__28_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, "<>9__28_0");
				PlayerV04.__c.NativeFieldInfoPtr___9__28_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, "<>9__28_1");
				PlayerV04.__c.NativeFieldInfoPtr___9__28_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, "<>9__28_2");
				PlayerV04.__c.NativeFieldInfoPtr___9__28_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, "<>9__28_3");
				PlayerV04.__c.NativeFieldInfoPtr___9__28_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, "<>9__28_4");
				PlayerV04.__c.NativeFieldInfoPtr___9__28_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, "<>9__28_5");
				PlayerV04.__c.NativeFieldInfoPtr___9__29_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, "<>9__29_0");
				PlayerV04.__c.NativeFieldInfoPtr___9__29_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, "<>9__29_1");
				PlayerV04.__c.NativeFieldInfoPtr___9__29_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, "<>9__29_2");
				PlayerV04.__c.NativeFieldInfoPtr___9__29_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, "<>9__29_3");
				PlayerV04.__c.NativeFieldInfoPtr___9__29_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, "<>9__29_4");
				PlayerV04.__c.NativeFieldInfoPtr___9__29_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, "<>9__29_5");
				PlayerV04.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, 100690325);
				PlayerV04.__c.NativeMethodInfoPtr__LoadData_b__28_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, 100690326);
				PlayerV04.__c.NativeMethodInfoPtr__LoadData_b__28_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, 100690327);
				PlayerV04.__c.NativeMethodInfoPtr__LoadData_b__28_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, 100690328);
				PlayerV04.__c.NativeMethodInfoPtr__LoadData_b__28_3_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, 100690329);
				PlayerV04.__c.NativeMethodInfoPtr__LoadData_b__28_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, 100690330);
				PlayerV04.__c.NativeMethodInfoPtr__LoadData_b__28_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, 100690331);
				PlayerV04.__c.NativeMethodInfoPtr__WriteData_b__29_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, 100690332);
				PlayerV04.__c.NativeMethodInfoPtr__WriteData_b__29_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, 100690333);
				PlayerV04.__c.NativeMethodInfoPtr__WriteData_b__29_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, 100690334);
				PlayerV04.__c.NativeMethodInfoPtr__WriteData_b__29_3_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, 100690335);
				PlayerV04.__c.NativeMethodInfoPtr__WriteData_b__29_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, 100690336);
				PlayerV04.__c.NativeMethodInfoPtr__WriteData_b__29_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr, 100690337);
			}

			// Token: 0x060181E0 RID: 98784 RVA: 0x005AC868 File Offset: 0x005AAA68
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV04.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060181E1 RID: 98785 RVA: 0x005AC8A4 File Offset: 0x005AAAA4
			[CallerCount(0)]
			public unsafe int _LoadData_b__28_0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.__c.NativeMethodInfoPtr__LoadData_b__28_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181E2 RID: 98786 RVA: 0x005AC8F0 File Offset: 0x005AAAF0
			[CallerCount(0)]
			public unsafe int _LoadData_b__28_1(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.__c.NativeMethodInfoPtr__LoadData_b__28_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181E3 RID: 98787 RVA: 0x005AC93C File Offset: 0x005AAB3C
			[CallerCount(0)]
			public unsafe int _LoadData_b__28_2(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.__c.NativeMethodInfoPtr__LoadData_b__28_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181E4 RID: 98788 RVA: 0x005AC988 File Offset: 0x005AAB88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__28_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.__c.NativeMethodInfoPtr__LoadData_b__28_3_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181E5 RID: 98789 RVA: 0x005AC9D8 File Offset: 0x005AABD8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__28_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.__c.NativeMethodInfoPtr__LoadData_b__28_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181E6 RID: 98790 RVA: 0x005ACA28 File Offset: 0x005AAC28
			[CallerCount(0)]
			public unsafe int _LoadData_b__28_5(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.__c.NativeMethodInfoPtr__LoadData_b__28_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181E7 RID: 98791 RVA: 0x005ACA74 File Offset: 0x005AAC74
			[CallerCount(0)]
			public unsafe int _WriteData_b__29_0(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.__c.NativeMethodInfoPtr__WriteData_b__29_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181E8 RID: 98792 RVA: 0x005ACAC0 File Offset: 0x005AACC0
			[CallerCount(0)]
			public unsafe int _WriteData_b__29_1(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.__c.NativeMethodInfoPtr__WriteData_b__29_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181E9 RID: 98793 RVA: 0x005ACB0C File Offset: 0x005AAD0C
			[CallerCount(0)]
			public unsafe int _WriteData_b__29_2(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.__c.NativeMethodInfoPtr__WriteData_b__29_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181EA RID: 98794 RVA: 0x005ACB58 File Offset: 0x005AAD58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__29_3(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.__c.NativeMethodInfoPtr__WriteData_b__29_3_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060181EB RID: 98795 RVA: 0x005ACBA8 File Offset: 0x005AADA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__29_4(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.__c.NativeMethodInfoPtr__WriteData_b__29_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060181EC RID: 98796 RVA: 0x005ACBF8 File Offset: 0x005AADF8
			[CallerCount(0)]
			public unsafe int _WriteData_b__29_5(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV04.__c.NativeMethodInfoPtr__WriteData_b__29_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181ED RID: 98797 RVA: 0x000CBAE1 File Offset: 0x000C9CE1
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B8D RID: 31629
			// (get) Token: 0x060181EE RID: 98798 RVA: 0x005ACC44 File Offset: 0x005AAE44
			// (set) Token: 0x060181EF RID: 98799 RVA: 0x000CBAEA File Offset: 0x000C9CEA
			public unsafe static PlayerV04.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV04.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV04.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV04.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B8E RID: 31630
			// (get) Token: 0x060181F0 RID: 98800 RVA: 0x005ACC6C File Offset: 0x005AAE6C
			// (set) Token: 0x060181F1 RID: 98801 RVA: 0x000CBAFC File Offset: 0x000C9CFC
			public unsafe static Func<int, int> __9__28_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV04.__c.NativeFieldInfoPtr___9__28_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV04.__c.NativeFieldInfoPtr___9__28_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B8F RID: 31631
			// (get) Token: 0x060181F2 RID: 98802 RVA: 0x005ACC94 File Offset: 0x005AAE94
			// (set) Token: 0x060181F3 RID: 98803 RVA: 0x000CBB0E File Offset: 0x000C9D0E
			public unsafe static Func<int, int> __9__28_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV04.__c.NativeFieldInfoPtr___9__28_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV04.__c.NativeFieldInfoPtr___9__28_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B90 RID: 31632
			// (get) Token: 0x060181F4 RID: 98804 RVA: 0x005ACCBC File Offset: 0x005AAEBC
			// (set) Token: 0x060181F5 RID: 98805 RVA: 0x000CBB20 File Offset: 0x000C9D20
			public unsafe static Func<int, int> __9__28_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV04.__c.NativeFieldInfoPtr___9__28_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV04.__c.NativeFieldInfoPtr___9__28_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B91 RID: 31633
			// (get) Token: 0x060181F6 RID: 98806 RVA: 0x005ACCE4 File Offset: 0x005AAEE4
			// (set) Token: 0x060181F7 RID: 98807 RVA: 0x000CBB32 File Offset: 0x000C9D32
			public unsafe static Func<BinaryReader, int> __9__28_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV04.__c.NativeFieldInfoPtr___9__28_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV04.__c.NativeFieldInfoPtr___9__28_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B92 RID: 31634
			// (get) Token: 0x060181F8 RID: 98808 RVA: 0x005ACD0C File Offset: 0x005AAF0C
			// (set) Token: 0x060181F9 RID: 98809 RVA: 0x000CBB44 File Offset: 0x000C9D44
			public unsafe static Func<BinaryReader, int> __9__28_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV04.__c.NativeFieldInfoPtr___9__28_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV04.__c.NativeFieldInfoPtr___9__28_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B93 RID: 31635
			// (get) Token: 0x060181FA RID: 98810 RVA: 0x005ACD34 File Offset: 0x005AAF34
			// (set) Token: 0x060181FB RID: 98811 RVA: 0x000CBB56 File Offset: 0x000C9D56
			public unsafe static Func<int, int> __9__28_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV04.__c.NativeFieldInfoPtr___9__28_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV04.__c.NativeFieldInfoPtr___9__28_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B94 RID: 31636
			// (get) Token: 0x060181FC RID: 98812 RVA: 0x005ACD5C File Offset: 0x005AAF5C
			// (set) Token: 0x060181FD RID: 98813 RVA: 0x000CBB68 File Offset: 0x000C9D68
			public unsafe static Func<int, int> __9__29_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV04.__c.NativeFieldInfoPtr___9__29_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV04.__c.NativeFieldInfoPtr___9__29_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B95 RID: 31637
			// (get) Token: 0x060181FE RID: 98814 RVA: 0x005ACD84 File Offset: 0x005AAF84
			// (set) Token: 0x060181FF RID: 98815 RVA: 0x000CBB7A File Offset: 0x000C9D7A
			public unsafe static Func<int, int> __9__29_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV04.__c.NativeFieldInfoPtr___9__29_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV04.__c.NativeFieldInfoPtr___9__29_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B96 RID: 31638
			// (get) Token: 0x06018200 RID: 98816 RVA: 0x005ACDAC File Offset: 0x005AAFAC
			// (set) Token: 0x06018201 RID: 98817 RVA: 0x000CBB8C File Offset: 0x000C9D8C
			public unsafe static Func<int, int> __9__29_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV04.__c.NativeFieldInfoPtr___9__29_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV04.__c.NativeFieldInfoPtr___9__29_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B97 RID: 31639
			// (get) Token: 0x06018202 RID: 98818 RVA: 0x005ACDD4 File Offset: 0x005AAFD4
			// (set) Token: 0x06018203 RID: 98819 RVA: 0x000CBB9E File Offset: 0x000C9D9E
			public unsafe static Action<BinaryWriter, int> __9__29_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV04.__c.NativeFieldInfoPtr___9__29_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV04.__c.NativeFieldInfoPtr___9__29_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B98 RID: 31640
			// (get) Token: 0x06018204 RID: 98820 RVA: 0x005ACDFC File Offset: 0x005AAFFC
			// (set) Token: 0x06018205 RID: 98821 RVA: 0x000CBBB0 File Offset: 0x000C9DB0
			public unsafe static Action<BinaryWriter, int> __9__29_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV04.__c.NativeFieldInfoPtr___9__29_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV04.__c.NativeFieldInfoPtr___9__29_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B99 RID: 31641
			// (get) Token: 0x06018206 RID: 98822 RVA: 0x005ACE24 File Offset: 0x005AB024
			// (set) Token: 0x06018207 RID: 98823 RVA: 0x000CBBC2 File Offset: 0x000C9DC2
			public unsafe static Func<int, int> __9__29_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV04.__c.NativeFieldInfoPtr___9__29_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV04.__c.NativeFieldInfoPtr___9__29_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F998 RID: 63896
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F999 RID: 63897
			private static readonly IntPtr NativeFieldInfoPtr___9__28_0;

			// Token: 0x0400F99A RID: 63898
			private static readonly IntPtr NativeFieldInfoPtr___9__28_1;

			// Token: 0x0400F99B RID: 63899
			private static readonly IntPtr NativeFieldInfoPtr___9__28_2;

			// Token: 0x0400F99C RID: 63900
			private static readonly IntPtr NativeFieldInfoPtr___9__28_3;

			// Token: 0x0400F99D RID: 63901
			private static readonly IntPtr NativeFieldInfoPtr___9__28_4;

			// Token: 0x0400F99E RID: 63902
			private static readonly IntPtr NativeFieldInfoPtr___9__28_5;

			// Token: 0x0400F99F RID: 63903
			private static readonly IntPtr NativeFieldInfoPtr___9__29_0;

			// Token: 0x0400F9A0 RID: 63904
			private static readonly IntPtr NativeFieldInfoPtr___9__29_1;

			// Token: 0x0400F9A1 RID: 63905
			private static readonly IntPtr NativeFieldInfoPtr___9__29_2;

			// Token: 0x0400F9A2 RID: 63906
			private static readonly IntPtr NativeFieldInfoPtr___9__29_3;

			// Token: 0x0400F9A3 RID: 63907
			private static readonly IntPtr NativeFieldInfoPtr___9__29_4;

			// Token: 0x0400F9A4 RID: 63908
			private static readonly IntPtr NativeFieldInfoPtr___9__29_5;

			// Token: 0x0400F9A5 RID: 63909
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F9A6 RID: 63910
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_0_Internal_Int32_Int32_0;

			// Token: 0x0400F9A7 RID: 63911
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_1_Internal_Int32_Int32_0;

			// Token: 0x0400F9A8 RID: 63912
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_2_Internal_Int32_Int32_0;

			// Token: 0x0400F9A9 RID: 63913
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_3_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F9AA RID: 63914
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F9AB RID: 63915
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__28_5_Internal_Int32_Int32_0;

			// Token: 0x0400F9AC RID: 63916
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_0_Internal_Int32_Int32_0;

			// Token: 0x0400F9AD RID: 63917
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_1_Internal_Int32_Int32_0;

			// Token: 0x0400F9AE RID: 63918
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_2_Internal_Int32_Int32_0;

			// Token: 0x0400F9AF RID: 63919
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_3_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F9B0 RID: 63920
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F9B1 RID: 63921
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__29_5_Internal_Int32_Int32_0;
		}
	}
}
