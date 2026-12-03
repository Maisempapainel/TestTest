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
	// Token: 0x02000ABD RID: 2749
	public class PlayerV06 : VersionedPersistedDataSet<PlayerV05>
	{
		// Token: 0x0600E1F4 RID: 57844 RVA: 0x003B79A8 File Offset: 0x003B5BA8
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerV06()
		{
			Il2CppClassPointerStore<PlayerV06>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlayerV06");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr);
			PlayerV06.NativeFieldInfoPtr_Health = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "Health");
			PlayerV06.NativeFieldInfoPtr_Energy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "Energy");
			PlayerV06.NativeFieldInfoPtr_Radiation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "Radiation");
			PlayerV06.NativeFieldInfoPtr_Keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "Keys");
			PlayerV06.NativeFieldInfoPtr_Currencies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "Currencies");
			PlayerV06.NativeFieldInfoPtr_GameVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "GameVersion");
			PlayerV06.NativeFieldInfoPtr_PlayerPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "PlayerPos");
			PlayerV06.NativeFieldInfoPtr_PlayerRotEuler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "PlayerRotEuler");
			PlayerV06.NativeFieldInfoPtr_Upgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "Upgrades");
			PlayerV06.NativeFieldInfoPtr_UpgradeComponents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "UpgradeComponents");
			PlayerV06.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "Ammo");
			PlayerV06.NativeFieldInfoPtr_Blueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "Blueprints");
			PlayerV06.NativeFieldInfoPtr_AvailBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "AvailBlueprints");
			PlayerV06.NativeFieldInfoPtr_FavoriteGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "FavoriteGadgets");
			PlayerV06.NativeFieldInfoPtr_ItemCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "ItemCounts");
			PlayerV06.NativeFieldInfoPtr_UnlockedZoneMaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "UnlockedZoneMaps");
			PlayerV06.NativeFieldInfoPtr_EndGameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "EndGameTime");
			PlayerV06.NativeFieldInfoPtr_Decorizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "Decorizer");
			PlayerV06.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "SceneGroup");
			PlayerV06.NativeFieldInfoPtr_ViewedItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "ViewedItems");
			PlayerV06.NativeFieldInfoPtr_ShopData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "ShopData");
			PlayerV06.NativeFieldInfoPtr_UnstableDrainData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "UnstableDrainData");
			PlayerV06.NativeFieldInfoPtr_EndGameRewardsData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "EndGameRewardsData");
			PlayerV06.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, 100690362);
			PlayerV06.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, 100690363);
			PlayerV06.NativeMethodInfoPtr__ctor_Public_Void_PlayerV05_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, 100690364);
			PlayerV06.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, 100690365);
			PlayerV06.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, 100690366);
			PlayerV06.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV05_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, 100690367);
			PlayerV06.NativeMethodInfoPtr_Load_Public_Static_PlayerV06_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, 100690368);
			PlayerV06.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV06_PlayerV06_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, 100690369);
			PlayerV06.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, 100690370);
			PlayerV06.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, 100690371);
		}

		// Token: 0x17004837 RID: 18487
		// (get) Token: 0x0600E1F5 RID: 57845 RVA: 0x003B7C6C File Offset: 0x003B5E6C
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV06.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E1F6 RID: 57846 RVA: 0x003B7CB4 File Offset: 0x003B5EB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 280848, RefRangeEnd = 280849, XrefRangeStart = 280804, XrefRangeEnd = 280848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV06() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E1F7 RID: 57847 RVA: 0x003B7CF0 File Offset: 0x003B5EF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 280893, RefRangeEnd = 280894, XrefRangeStart = 280849, XrefRangeEnd = 280893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV06(PlayerV05 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.NativeMethodInfoPtr__ctor_Public_Void_PlayerV05_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E1F8 RID: 57848 RVA: 0x003B7D3C File Offset: 0x003B5F3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280894, XrefRangeEnd = 281025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV06.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E1F9 RID: 57849 RVA: 0x003B7D8C File Offset: 0x003B5F8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 281025, XrefRangeEnd = 281137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV06.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E1FA RID: 57850 RVA: 0x003B7DDC File Offset: 0x003B5FDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 281137, XrefRangeEnd = 281173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlayerV05 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV06.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV05_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E1FB RID: 57851 RVA: 0x003B7E2C File Offset: 0x003B602C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 281173, XrefRangeEnd = 281178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayerV06 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.NativeMethodInfoPtr_Load_Public_Static_PlayerV06_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayerV06>(intPtr3) : null;
		}

		// Token: 0x0600E1FC RID: 57852 RVA: 0x003B7E70 File Offset: 0x003B6070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 281178, XrefRangeEnd = 281238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlayerV06 expected, PlayerV06 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV06_PlayerV06_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E1FD RID: 57853 RVA: 0x003B7EB8 File Offset: 0x003B60B8
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 281242, RefRangeEnd = 281256, XrefRangeStart = 281238, XrefRangeEnd = 281242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual<TListElement>(List<TListElement> expected, List<TListElement> actual, string property, Action<TListElement, TListElement> compareAssert)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(property);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(compareAssert);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.MethodInfoStoreGeneric_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0<TListElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E1FE RID: 57854 RVA: 0x003B7F24 File Offset: 0x003B6124
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 281256, XrefRangeEnd = 281257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(List<int> expected, List<int> actual, string property)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E1FF RID: 57855 RVA: 0x00079490 File Offset: 0x00077690
		public PlayerV06(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004820 RID: 18464
		// (get) Token: 0x0600E200 RID: 57856 RVA: 0x003B7F80 File Offset: 0x003B6180
		// (set) Token: 0x0600E201 RID: 57857 RVA: 0x00079499 File Offset: 0x00077699
		public unsafe int Health
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Health);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Health)) = value;
			}
		}

		// Token: 0x17004821 RID: 18465
		// (get) Token: 0x0600E202 RID: 57858 RVA: 0x003B7FA8 File Offset: 0x003B61A8
		// (set) Token: 0x0600E203 RID: 57859 RVA: 0x000794B4 File Offset: 0x000776B4
		public unsafe int Energy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Energy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Energy)) = value;
			}
		}

		// Token: 0x17004822 RID: 18466
		// (get) Token: 0x0600E204 RID: 57860 RVA: 0x003B7FD0 File Offset: 0x003B61D0
		// (set) Token: 0x0600E205 RID: 57861 RVA: 0x000794CF File Offset: 0x000776CF
		public unsafe int Radiation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Radiation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Radiation)) = value;
			}
		}

		// Token: 0x17004823 RID: 18467
		// (get) Token: 0x0600E206 RID: 57862 RVA: 0x003B7FF8 File Offset: 0x003B61F8
		// (set) Token: 0x0600E207 RID: 57863 RVA: 0x000794EA File Offset: 0x000776EA
		public unsafe int Keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Keys);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Keys)) = value;
			}
		}

		// Token: 0x17004824 RID: 18468
		// (get) Token: 0x0600E208 RID: 57864 RVA: 0x003B8020 File Offset: 0x003B6220
		// (set) Token: 0x0600E209 RID: 57865 RVA: 0x00079505 File Offset: 0x00077705
		public unsafe List<CurrencyDataV01> Currencies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Currencies);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<CurrencyDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Currencies), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004825 RID: 18469
		// (get) Token: 0x0600E20A RID: 57866 RVA: 0x003B8050 File Offset: 0x003B6250
		// (set) Token: 0x0600E20B RID: 57867 RVA: 0x00079524 File Offset: 0x00077724
		public unsafe string GameVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_GameVersion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_GameVersion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004826 RID: 18470
		// (get) Token: 0x0600E20C RID: 57868 RVA: 0x003B8078 File Offset: 0x003B6278
		// (set) Token: 0x0600E20D RID: 57869 RVA: 0x00079543 File Offset: 0x00077743
		public unsafe Vector3V01 PlayerPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_PlayerPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_PlayerPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004827 RID: 18471
		// (get) Token: 0x0600E20E RID: 57870 RVA: 0x003B80A8 File Offset: 0x003B62A8
		// (set) Token: 0x0600E20F RID: 57871 RVA: 0x00079562 File Offset: 0x00077762
		public unsafe Vector3V01 PlayerRotEuler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_PlayerRotEuler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_PlayerRotEuler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004828 RID: 18472
		// (get) Token: 0x0600E210 RID: 57872 RVA: 0x003B80D8 File Offset: 0x003B62D8
		// (set) Token: 0x0600E211 RID: 57873 RVA: 0x00079581 File Offset: 0x00077781
		public unsafe UpgradesV01 Upgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Upgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Upgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004829 RID: 18473
		// (get) Token: 0x0600E212 RID: 57874 RVA: 0x003B8108 File Offset: 0x003B6308
		// (set) Token: 0x0600E213 RID: 57875 RVA: 0x000795A0 File Offset: 0x000777A0
		public unsafe UpgradeComponentsV02 UpgradeComponents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_UpgradeComponents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_UpgradeComponents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700482A RID: 18474
		// (get) Token: 0x0600E214 RID: 57876 RVA: 0x003B8138 File Offset: 0x003B6338
		// (set) Token: 0x0600E215 RID: 57877 RVA: 0x000795BF File Offset: 0x000777BF
		public unsafe List<AmmoDataV01> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700482B RID: 18475
		// (get) Token: 0x0600E216 RID: 57878 RVA: 0x003B8168 File Offset: 0x003B6368
		// (set) Token: 0x0600E217 RID: 57879 RVA: 0x000795DE File Offset: 0x000777DE
		public unsafe List<int> Blueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Blueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Blueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700482C RID: 18476
		// (get) Token: 0x0600E218 RID: 57880 RVA: 0x003B8198 File Offset: 0x003B6398
		// (set) Token: 0x0600E219 RID: 57881 RVA: 0x000795FD File Offset: 0x000777FD
		public unsafe List<int> AvailBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_AvailBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_AvailBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700482D RID: 18477
		// (get) Token: 0x0600E21A RID: 57882 RVA: 0x003B81C8 File Offset: 0x003B63C8
		// (set) Token: 0x0600E21B RID: 57883 RVA: 0x0007961C File Offset: 0x0007781C
		public unsafe List<int> FavoriteGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_FavoriteGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_FavoriteGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700482E RID: 18478
		// (get) Token: 0x0600E21C RID: 57884 RVA: 0x003B81F8 File Offset: 0x003B63F8
		// (set) Token: 0x0600E21D RID: 57885 RVA: 0x0007963B File Offset: 0x0007783B
		public unsafe Dictionary<int, int> ItemCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_ItemCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_ItemCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700482F RID: 18479
		// (get) Token: 0x0600E21E RID: 57886 RVA: 0x003B8228 File Offset: 0x003B6428
		// (set) Token: 0x0600E21F RID: 57887 RVA: 0x0007965A File Offset: 0x0007785A
		public unsafe List<int> UnlockedZoneMaps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_UnlockedZoneMaps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_UnlockedZoneMaps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004830 RID: 18480
		// (get) Token: 0x0600E220 RID: 57888 RVA: 0x003B8258 File Offset: 0x003B6458
		// (set) Token: 0x0600E221 RID: 57889 RVA: 0x00079679 File Offset: 0x00077879
		public Nullable<double> EndGameTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_EndGameTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_EndGameTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17004831 RID: 18481
		// (get) Token: 0x0600E222 RID: 57890 RVA: 0x003B8288 File Offset: 0x003B6488
		// (set) Token: 0x0600E223 RID: 57891 RVA: 0x000796A7 File Offset: 0x000778A7
		public unsafe DecorizerV01 Decorizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Decorizer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecorizerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_Decorizer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004832 RID: 18482
		// (get) Token: 0x0600E224 RID: 57892 RVA: 0x003B82B8 File Offset: 0x003B64B8
		// (set) Token: 0x0600E225 RID: 57893 RVA: 0x000796C6 File Offset: 0x000778C6
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x17004833 RID: 18483
		// (get) Token: 0x0600E226 RID: 57894 RVA: 0x003B82E0 File Offset: 0x003B64E0
		// (set) Token: 0x0600E227 RID: 57895 RVA: 0x000796E1 File Offset: 0x000778E1
		public unsafe ViewedItemsV01 ViewedItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_ViewedItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItemsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_ViewedItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004834 RID: 18484
		// (get) Token: 0x0600E228 RID: 57896 RVA: 0x003B8310 File Offset: 0x003B6510
		// (set) Token: 0x0600E229 RID: 57897 RVA: 0x00079700 File Offset: 0x00077900
		public unsafe ShopDataV02 ShopData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_ShopData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopDataV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_ShopData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004835 RID: 18485
		// (get) Token: 0x0600E22A RID: 57898 RVA: 0x003B8340 File Offset: 0x003B6540
		// (set) Token: 0x0600E22B RID: 57899 RVA: 0x0007971F File Offset: 0x0007791F
		public unsafe UnstableDrainDataV01 UnstableDrainData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_UnstableDrainData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnstableDrainDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_UnstableDrainData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004836 RID: 18486
		// (get) Token: 0x0600E22C RID: 57900 RVA: 0x003B8370 File Offset: 0x003B6570
		// (set) Token: 0x0600E22D RID: 57901 RVA: 0x0007973E File Offset: 0x0007793E
		public unsafe EndGameRewardsDataV01 EndGameRewardsData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_EndGameRewardsData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndGameRewardsDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV06.NativeFieldInfoPtr_EndGameRewardsData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040092F0 RID: 37616
		private static readonly IntPtr NativeFieldInfoPtr_Health;

		// Token: 0x040092F1 RID: 37617
		private static readonly IntPtr NativeFieldInfoPtr_Energy;

		// Token: 0x040092F2 RID: 37618
		private static readonly IntPtr NativeFieldInfoPtr_Radiation;

		// Token: 0x040092F3 RID: 37619
		private static readonly IntPtr NativeFieldInfoPtr_Keys;

		// Token: 0x040092F4 RID: 37620
		private static readonly IntPtr NativeFieldInfoPtr_Currencies;

		// Token: 0x040092F5 RID: 37621
		private static readonly IntPtr NativeFieldInfoPtr_GameVersion;

		// Token: 0x040092F6 RID: 37622
		private static readonly IntPtr NativeFieldInfoPtr_PlayerPos;

		// Token: 0x040092F7 RID: 37623
		private static readonly IntPtr NativeFieldInfoPtr_PlayerRotEuler;

		// Token: 0x040092F8 RID: 37624
		private static readonly IntPtr NativeFieldInfoPtr_Upgrades;

		// Token: 0x040092F9 RID: 37625
		private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponents;

		// Token: 0x040092FA RID: 37626
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x040092FB RID: 37627
		private static readonly IntPtr NativeFieldInfoPtr_Blueprints;

		// Token: 0x040092FC RID: 37628
		private static readonly IntPtr NativeFieldInfoPtr_AvailBlueprints;

		// Token: 0x040092FD RID: 37629
		private static readonly IntPtr NativeFieldInfoPtr_FavoriteGadgets;

		// Token: 0x040092FE RID: 37630
		private static readonly IntPtr NativeFieldInfoPtr_ItemCounts;

		// Token: 0x040092FF RID: 37631
		private static readonly IntPtr NativeFieldInfoPtr_UnlockedZoneMaps;

		// Token: 0x04009300 RID: 37632
		private static readonly IntPtr NativeFieldInfoPtr_EndGameTime;

		// Token: 0x04009301 RID: 37633
		private static readonly IntPtr NativeFieldInfoPtr_Decorizer;

		// Token: 0x04009302 RID: 37634
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x04009303 RID: 37635
		private static readonly IntPtr NativeFieldInfoPtr_ViewedItems;

		// Token: 0x04009304 RID: 37636
		private static readonly IntPtr NativeFieldInfoPtr_ShopData;

		// Token: 0x04009305 RID: 37637
		private static readonly IntPtr NativeFieldInfoPtr_UnstableDrainData;

		// Token: 0x04009306 RID: 37638
		private static readonly IntPtr NativeFieldInfoPtr_EndGameRewardsData;

		// Token: 0x04009307 RID: 37639
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009308 RID: 37640
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009309 RID: 37641
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlayerV05_0;

		// Token: 0x0400930A RID: 37642
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400930B RID: 37643
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400930C RID: 37644
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV05_0;

		// Token: 0x0400930D RID: 37645
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlayerV06_BinaryReader_0;

		// Token: 0x0400930E RID: 37646
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV06_PlayerV06_0;

		// Token: 0x0400930F RID: 37647
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0;

		// Token: 0x04009310 RID: 37648
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0;

		// Token: 0x020016D7 RID: 5847
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlayerV06+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018231 RID: 98865 RVA: 0x005AD664 File Offset: 0x005AB864
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerV06>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr);
				PlayerV06.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, "<>9");
				PlayerV06.__c.NativeFieldInfoPtr___9__27_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, "<>9__27_0");
				PlayerV06.__c.NativeFieldInfoPtr___9__27_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, "<>9__27_1");
				PlayerV06.__c.NativeFieldInfoPtr___9__27_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, "<>9__27_2");
				PlayerV06.__c.NativeFieldInfoPtr___9__27_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, "<>9__27_3");
				PlayerV06.__c.NativeFieldInfoPtr___9__27_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, "<>9__27_4");
				PlayerV06.__c.NativeFieldInfoPtr___9__27_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, "<>9__27_5");
				PlayerV06.__c.NativeFieldInfoPtr___9__28_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, "<>9__28_0");
				PlayerV06.__c.NativeFieldInfoPtr___9__28_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, "<>9__28_1");
				PlayerV06.__c.NativeFieldInfoPtr___9__28_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, "<>9__28_2");
				PlayerV06.__c.NativeFieldInfoPtr___9__28_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, "<>9__28_3");
				PlayerV06.__c.NativeFieldInfoPtr___9__28_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, "<>9__28_4");
				PlayerV06.__c.NativeFieldInfoPtr___9__28_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, "<>9__28_5");
				PlayerV06.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, 100690373);
				PlayerV06.__c.NativeMethodInfoPtr__LoadData_b__27_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, 100690374);
				PlayerV06.__c.NativeMethodInfoPtr__LoadData_b__27_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, 100690375);
				PlayerV06.__c.NativeMethodInfoPtr__LoadData_b__27_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, 100690376);
				PlayerV06.__c.NativeMethodInfoPtr__LoadData_b__27_3_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, 100690377);
				PlayerV06.__c.NativeMethodInfoPtr__LoadData_b__27_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, 100690378);
				PlayerV06.__c.NativeMethodInfoPtr__LoadData_b__27_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, 100690379);
				PlayerV06.__c.NativeMethodInfoPtr__WriteData_b__28_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, 100690380);
				PlayerV06.__c.NativeMethodInfoPtr__WriteData_b__28_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, 100690381);
				PlayerV06.__c.NativeMethodInfoPtr__WriteData_b__28_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, 100690382);
				PlayerV06.__c.NativeMethodInfoPtr__WriteData_b__28_3_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, 100690383);
				PlayerV06.__c.NativeMethodInfoPtr__WriteData_b__28_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, 100690384);
				PlayerV06.__c.NativeMethodInfoPtr__WriteData_b__28_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr, 100690385);
			}

			// Token: 0x06018232 RID: 98866 RVA: 0x005AD898 File Offset: 0x005ABA98
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV06.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018233 RID: 98867 RVA: 0x005AD8D4 File Offset: 0x005ABAD4
			[CallerCount(0)]
			public unsafe int _LoadData_b__27_0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.__c.NativeMethodInfoPtr__LoadData_b__27_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018234 RID: 98868 RVA: 0x005AD920 File Offset: 0x005ABB20
			[CallerCount(0)]
			public unsafe int _LoadData_b__27_1(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.__c.NativeMethodInfoPtr__LoadData_b__27_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018235 RID: 98869 RVA: 0x005AD96C File Offset: 0x005ABB6C
			[CallerCount(0)]
			public unsafe int _LoadData_b__27_2(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.__c.NativeMethodInfoPtr__LoadData_b__27_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018236 RID: 98870 RVA: 0x005AD9B8 File Offset: 0x005ABBB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__27_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.__c.NativeMethodInfoPtr__LoadData_b__27_3_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018237 RID: 98871 RVA: 0x005ADA08 File Offset: 0x005ABC08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__27_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.__c.NativeMethodInfoPtr__LoadData_b__27_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018238 RID: 98872 RVA: 0x005ADA58 File Offset: 0x005ABC58
			[CallerCount(0)]
			public unsafe int _LoadData_b__27_5(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.__c.NativeMethodInfoPtr__LoadData_b__27_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018239 RID: 98873 RVA: 0x005ADAA4 File Offset: 0x005ABCA4
			[CallerCount(0)]
			public unsafe int _WriteData_b__28_0(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.__c.NativeMethodInfoPtr__WriteData_b__28_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601823A RID: 98874 RVA: 0x005ADAF0 File Offset: 0x005ABCF0
			[CallerCount(0)]
			public unsafe int _WriteData_b__28_1(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.__c.NativeMethodInfoPtr__WriteData_b__28_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601823B RID: 98875 RVA: 0x005ADB3C File Offset: 0x005ABD3C
			[CallerCount(0)]
			public unsafe int _WriteData_b__28_2(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.__c.NativeMethodInfoPtr__WriteData_b__28_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601823C RID: 98876 RVA: 0x005ADB88 File Offset: 0x005ABD88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__28_3(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.__c.NativeMethodInfoPtr__WriteData_b__28_3_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601823D RID: 98877 RVA: 0x005ADBD8 File Offset: 0x005ABDD8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__28_4(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.__c.NativeMethodInfoPtr__WriteData_b__28_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601823E RID: 98878 RVA: 0x005ADC28 File Offset: 0x005ABE28
			[CallerCount(0)]
			public unsafe int _WriteData_b__28_5(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV06.__c.NativeMethodInfoPtr__WriteData_b__28_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601823F RID: 98879 RVA: 0x000CBCC7 File Offset: 0x000C9EC7
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007BA7 RID: 31655
			// (get) Token: 0x06018240 RID: 98880 RVA: 0x005ADC74 File Offset: 0x005ABE74
			// (set) Token: 0x06018241 RID: 98881 RVA: 0x000CBCD0 File Offset: 0x000C9ED0
			public unsafe static PlayerV06.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV06.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV06.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV06.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BA8 RID: 31656
			// (get) Token: 0x06018242 RID: 98882 RVA: 0x005ADC9C File Offset: 0x005ABE9C
			// (set) Token: 0x06018243 RID: 98883 RVA: 0x000CBCE2 File Offset: 0x000C9EE2
			public unsafe static Func<int, int> __9__27_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV06.__c.NativeFieldInfoPtr___9__27_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV06.__c.NativeFieldInfoPtr___9__27_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BA9 RID: 31657
			// (get) Token: 0x06018244 RID: 98884 RVA: 0x005ADCC4 File Offset: 0x005ABEC4
			// (set) Token: 0x06018245 RID: 98885 RVA: 0x000CBCF4 File Offset: 0x000C9EF4
			public unsafe static Func<int, int> __9__27_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV06.__c.NativeFieldInfoPtr___9__27_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV06.__c.NativeFieldInfoPtr___9__27_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BAA RID: 31658
			// (get) Token: 0x06018246 RID: 98886 RVA: 0x005ADCEC File Offset: 0x005ABEEC
			// (set) Token: 0x06018247 RID: 98887 RVA: 0x000CBD06 File Offset: 0x000C9F06
			public unsafe static Func<int, int> __9__27_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV06.__c.NativeFieldInfoPtr___9__27_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV06.__c.NativeFieldInfoPtr___9__27_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BAB RID: 31659
			// (get) Token: 0x06018248 RID: 98888 RVA: 0x005ADD14 File Offset: 0x005ABF14
			// (set) Token: 0x06018249 RID: 98889 RVA: 0x000CBD18 File Offset: 0x000C9F18
			public unsafe static Func<BinaryReader, int> __9__27_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV06.__c.NativeFieldInfoPtr___9__27_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV06.__c.NativeFieldInfoPtr___9__27_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BAC RID: 31660
			// (get) Token: 0x0601824A RID: 98890 RVA: 0x005ADD3C File Offset: 0x005ABF3C
			// (set) Token: 0x0601824B RID: 98891 RVA: 0x000CBD2A File Offset: 0x000C9F2A
			public unsafe static Func<BinaryReader, int> __9__27_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV06.__c.NativeFieldInfoPtr___9__27_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV06.__c.NativeFieldInfoPtr___9__27_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BAD RID: 31661
			// (get) Token: 0x0601824C RID: 98892 RVA: 0x005ADD64 File Offset: 0x005ABF64
			// (set) Token: 0x0601824D RID: 98893 RVA: 0x000CBD3C File Offset: 0x000C9F3C
			public unsafe static Func<int, int> __9__27_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV06.__c.NativeFieldInfoPtr___9__27_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV06.__c.NativeFieldInfoPtr___9__27_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BAE RID: 31662
			// (get) Token: 0x0601824E RID: 98894 RVA: 0x005ADD8C File Offset: 0x005ABF8C
			// (set) Token: 0x0601824F RID: 98895 RVA: 0x000CBD4E File Offset: 0x000C9F4E
			public unsafe static Func<int, int> __9__28_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV06.__c.NativeFieldInfoPtr___9__28_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV06.__c.NativeFieldInfoPtr___9__28_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BAF RID: 31663
			// (get) Token: 0x06018250 RID: 98896 RVA: 0x005ADDB4 File Offset: 0x005ABFB4
			// (set) Token: 0x06018251 RID: 98897 RVA: 0x000CBD60 File Offset: 0x000C9F60
			public unsafe static Func<int, int> __9__28_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV06.__c.NativeFieldInfoPtr___9__28_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV06.__c.NativeFieldInfoPtr___9__28_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BB0 RID: 31664
			// (get) Token: 0x06018252 RID: 98898 RVA: 0x005ADDDC File Offset: 0x005ABFDC
			// (set) Token: 0x06018253 RID: 98899 RVA: 0x000CBD72 File Offset: 0x000C9F72
			public unsafe static Func<int, int> __9__28_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV06.__c.NativeFieldInfoPtr___9__28_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV06.__c.NativeFieldInfoPtr___9__28_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BB1 RID: 31665
			// (get) Token: 0x06018254 RID: 98900 RVA: 0x005ADE04 File Offset: 0x005AC004
			// (set) Token: 0x06018255 RID: 98901 RVA: 0x000CBD84 File Offset: 0x000C9F84
			public unsafe static Action<BinaryWriter, int> __9__28_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV06.__c.NativeFieldInfoPtr___9__28_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV06.__c.NativeFieldInfoPtr___9__28_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BB2 RID: 31666
			// (get) Token: 0x06018256 RID: 98902 RVA: 0x005ADE2C File Offset: 0x005AC02C
			// (set) Token: 0x06018257 RID: 98903 RVA: 0x000CBD96 File Offset: 0x000C9F96
			public unsafe static Action<BinaryWriter, int> __9__28_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV06.__c.NativeFieldInfoPtr___9__28_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV06.__c.NativeFieldInfoPtr___9__28_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BB3 RID: 31667
			// (get) Token: 0x06018258 RID: 98904 RVA: 0x005ADE54 File Offset: 0x005AC054
			// (set) Token: 0x06018259 RID: 98905 RVA: 0x000CBDA8 File Offset: 0x000C9FA8
			public unsafe static Func<int, int> __9__28_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV06.__c.NativeFieldInfoPtr___9__28_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV06.__c.NativeFieldInfoPtr___9__28_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F9CC RID: 63948
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F9CD RID: 63949
			private static readonly IntPtr NativeFieldInfoPtr___9__27_0;

			// Token: 0x0400F9CE RID: 63950
			private static readonly IntPtr NativeFieldInfoPtr___9__27_1;

			// Token: 0x0400F9CF RID: 63951
			private static readonly IntPtr NativeFieldInfoPtr___9__27_2;

			// Token: 0x0400F9D0 RID: 63952
			private static readonly IntPtr NativeFieldInfoPtr___9__27_3;

			// Token: 0x0400F9D1 RID: 63953
			private static readonly IntPtr NativeFieldInfoPtr___9__27_4;

			// Token: 0x0400F9D2 RID: 63954
			private static readonly IntPtr NativeFieldInfoPtr___9__27_5;

			// Token: 0x0400F9D3 RID: 63955
			private static readonly IntPtr NativeFieldInfoPtr___9__28_0;

			// Token: 0x0400F9D4 RID: 63956
			private static readonly IntPtr NativeFieldInfoPtr___9__28_1;

			// Token: 0x0400F9D5 RID: 63957
			private static readonly IntPtr NativeFieldInfoPtr___9__28_2;

			// Token: 0x0400F9D6 RID: 63958
			private static readonly IntPtr NativeFieldInfoPtr___9__28_3;

			// Token: 0x0400F9D7 RID: 63959
			private static readonly IntPtr NativeFieldInfoPtr___9__28_4;

			// Token: 0x0400F9D8 RID: 63960
			private static readonly IntPtr NativeFieldInfoPtr___9__28_5;

			// Token: 0x0400F9D9 RID: 63961
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F9DA RID: 63962
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_0_Internal_Int32_Int32_0;

			// Token: 0x0400F9DB RID: 63963
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_1_Internal_Int32_Int32_0;

			// Token: 0x0400F9DC RID: 63964
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_2_Internal_Int32_Int32_0;

			// Token: 0x0400F9DD RID: 63965
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_3_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F9DE RID: 63966
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F9DF RID: 63967
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_5_Internal_Int32_Int32_0;

			// Token: 0x0400F9E0 RID: 63968
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_0_Internal_Int32_Int32_0;

			// Token: 0x0400F9E1 RID: 63969
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_1_Internal_Int32_Int32_0;

			// Token: 0x0400F9E2 RID: 63970
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_2_Internal_Int32_Int32_0;

			// Token: 0x0400F9E3 RID: 63971
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_3_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F9E4 RID: 63972
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F9E5 RID: 63973
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_5_Internal_Int32_Int32_0;
		}

		// Token: 0x020016D8 RID: 5848
		private sealed class MethodInfoStoreGeneric_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0<TListElement>
		{
			// Token: 0x0400F9E6 RID: 63974
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayerV06.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_TListElement_List_1_TListElement_String_Action_2_TListElement_TListElement_0, Il2CppClassPointerStore<PlayerV06>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TListElement>.NativeClassPtr))
			}))));
		}
	}
}
