using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000ABA RID: 2746
	public class PlayerV03 : VersionedPersistedDataSet<PlayerV02>
	{
		// Token: 0x0600E14C RID: 57676 RVA: 0x003B5D34 File Offset: 0x003B3F34
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerV03()
		{
			Il2CppClassPointerStore<PlayerV03>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlayerV03");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr);
			PlayerV03.NativeFieldInfoPtr_Health = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "Health");
			PlayerV03.NativeFieldInfoPtr_Energy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "Energy");
			PlayerV03.NativeFieldInfoPtr_Radiation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "Radiation");
			PlayerV03.NativeFieldInfoPtr_Currency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "Currency");
			PlayerV03.NativeFieldInfoPtr_Keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "Keys");
			PlayerV03.NativeFieldInfoPtr_CurrencyEverCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "CurrencyEverCollected");
			PlayerV03.NativeFieldInfoPtr_GameVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "GameVersion");
			PlayerV03.NativeFieldInfoPtr_PlayerPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "PlayerPos");
			PlayerV03.NativeFieldInfoPtr_PlayerRotEuler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "PlayerRotEuler");
			PlayerV03.NativeFieldInfoPtr_Upgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "Upgrades");
			PlayerV03.NativeFieldInfoPtr_UpgradeComponents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "UpgradeComponents");
			PlayerV03.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "Ammo");
			PlayerV03.NativeFieldInfoPtr_Blueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "Blueprints");
			PlayerV03.NativeFieldInfoPtr_AvailBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "AvailBlueprints");
			PlayerV03.NativeFieldInfoPtr_FavoriteGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "FavoriteGadgets");
			PlayerV03.NativeFieldInfoPtr_ItemCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "ItemCounts");
			PlayerV03.NativeFieldInfoPtr_UnlockedZoneMaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "UnlockedZoneMaps");
			PlayerV03.NativeFieldInfoPtr_EndGameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "EndGameTime");
			PlayerV03.NativeFieldInfoPtr_Decorizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "Decorizer");
			PlayerV03.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "SceneGroup");
			PlayerV03.NativeFieldInfoPtr_ViewedItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "ViewedItems");
			PlayerV03.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, 100690290);
			PlayerV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, 100690291);
			PlayerV03.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, 100690292);
			PlayerV03.NativeMethodInfoPtr__ctor_Public_Void_PlayerV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, 100690293);
			PlayerV03.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, 100690294);
			PlayerV03.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, 100690295);
			PlayerV03.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, 100690296);
			PlayerV03.NativeMethodInfoPtr_Load_Public_Static_PlayerV03_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, 100690297);
			PlayerV03.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV03_PlayerV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, 100690298);
			PlayerV03.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, 100690299);
		}

		// Token: 0x170047ED RID: 18413
		// (get) Token: 0x0600E14D RID: 57677 RVA: 0x003B5FD0 File Offset: 0x003B41D0
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279636, XrefRangeEnd = 279638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV03.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170047EE RID: 18414
		// (get) Token: 0x0600E14E RID: 57678 RVA: 0x003B6014 File Offset: 0x003B4214
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E14F RID: 57679 RVA: 0x003B605C File Offset: 0x003B425C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279638, XrefRangeEnd = 279660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV03() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E150 RID: 57680 RVA: 0x003B6098 File Offset: 0x003B4298
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 279682, RefRangeEnd = 279683, XrefRangeStart = 279660, XrefRangeEnd = 279682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV03(PlayerV02 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.NativeMethodInfoPtr__ctor_Public_Void_PlayerV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E151 RID: 57681 RVA: 0x003B60E4 File Offset: 0x003B42E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279683, XrefRangeEnd = 279804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV03.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E152 RID: 57682 RVA: 0x003B6134 File Offset: 0x003B4334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279804, XrefRangeEnd = 279912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV03.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E153 RID: 57683 RVA: 0x003B6184 File Offset: 0x003B4384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279912, XrefRangeEnd = 279933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlayerV02 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV03.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV02_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E154 RID: 57684 RVA: 0x003B61D4 File Offset: 0x003B43D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279933, XrefRangeEnd = 279958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayerV03 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.NativeMethodInfoPtr_Load_Public_Static_PlayerV03_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayerV03>(intPtr3) : null;
		}

		// Token: 0x0600E155 RID: 57685 RVA: 0x003B6218 File Offset: 0x003B4418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279958, XrefRangeEnd = 279998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlayerV03 expected, PlayerV03 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV03_PlayerV03_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E156 RID: 57686 RVA: 0x003B6260 File Offset: 0x003B4460
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279998, XrefRangeEnd = 279999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(List<int> expected, List<int> actual, string property)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E157 RID: 57687 RVA: 0x00078C9E File Offset: 0x00076E9E
		public PlayerV03(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170047D8 RID: 18392
		// (get) Token: 0x0600E158 RID: 57688 RVA: 0x003B62BC File Offset: 0x003B44BC
		// (set) Token: 0x0600E159 RID: 57689 RVA: 0x00078CA7 File Offset: 0x00076EA7
		public unsafe int Health
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Health);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Health)) = value;
			}
		}

		// Token: 0x170047D9 RID: 18393
		// (get) Token: 0x0600E15A RID: 57690 RVA: 0x003B62E4 File Offset: 0x003B44E4
		// (set) Token: 0x0600E15B RID: 57691 RVA: 0x00078CC2 File Offset: 0x00076EC2
		public unsafe int Energy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Energy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Energy)) = value;
			}
		}

		// Token: 0x170047DA RID: 18394
		// (get) Token: 0x0600E15C RID: 57692 RVA: 0x003B630C File Offset: 0x003B450C
		// (set) Token: 0x0600E15D RID: 57693 RVA: 0x00078CDD File Offset: 0x00076EDD
		public unsafe int Radiation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Radiation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Radiation)) = value;
			}
		}

		// Token: 0x170047DB RID: 18395
		// (get) Token: 0x0600E15E RID: 57694 RVA: 0x003B6334 File Offset: 0x003B4534
		// (set) Token: 0x0600E15F RID: 57695 RVA: 0x00078CF8 File Offset: 0x00076EF8
		public unsafe int Currency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Currency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Currency)) = value;
			}
		}

		// Token: 0x170047DC RID: 18396
		// (get) Token: 0x0600E160 RID: 57696 RVA: 0x003B635C File Offset: 0x003B455C
		// (set) Token: 0x0600E161 RID: 57697 RVA: 0x00078D13 File Offset: 0x00076F13
		public unsafe int Keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Keys);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Keys)) = value;
			}
		}

		// Token: 0x170047DD RID: 18397
		// (get) Token: 0x0600E162 RID: 57698 RVA: 0x003B6384 File Offset: 0x003B4584
		// (set) Token: 0x0600E163 RID: 57699 RVA: 0x00078D2E File Offset: 0x00076F2E
		public unsafe int CurrencyEverCollected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_CurrencyEverCollected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_CurrencyEverCollected)) = value;
			}
		}

		// Token: 0x170047DE RID: 18398
		// (get) Token: 0x0600E164 RID: 57700 RVA: 0x003B63AC File Offset: 0x003B45AC
		// (set) Token: 0x0600E165 RID: 57701 RVA: 0x00078D49 File Offset: 0x00076F49
		public unsafe string GameVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_GameVersion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_GameVersion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170047DF RID: 18399
		// (get) Token: 0x0600E166 RID: 57702 RVA: 0x003B63D4 File Offset: 0x003B45D4
		// (set) Token: 0x0600E167 RID: 57703 RVA: 0x00078D68 File Offset: 0x00076F68
		public unsafe Vector3V01 PlayerPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_PlayerPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_PlayerPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047E0 RID: 18400
		// (get) Token: 0x0600E168 RID: 57704 RVA: 0x003B6404 File Offset: 0x003B4604
		// (set) Token: 0x0600E169 RID: 57705 RVA: 0x00078D87 File Offset: 0x00076F87
		public unsafe Vector3V01 PlayerRotEuler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_PlayerRotEuler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_PlayerRotEuler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047E1 RID: 18401
		// (get) Token: 0x0600E16A RID: 57706 RVA: 0x003B6434 File Offset: 0x003B4634
		// (set) Token: 0x0600E16B RID: 57707 RVA: 0x00078DA6 File Offset: 0x00076FA6
		public unsafe UpgradesV01 Upgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Upgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Upgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047E2 RID: 18402
		// (get) Token: 0x0600E16C RID: 57708 RVA: 0x003B6464 File Offset: 0x003B4664
		// (set) Token: 0x0600E16D RID: 57709 RVA: 0x00078DC5 File Offset: 0x00076FC5
		public unsafe UpgradeComponentsV02 UpgradeComponents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_UpgradeComponents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_UpgradeComponents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047E3 RID: 18403
		// (get) Token: 0x0600E16E RID: 57710 RVA: 0x003B6494 File Offset: 0x003B4694
		// (set) Token: 0x0600E16F RID: 57711 RVA: 0x00078DE4 File Offset: 0x00076FE4
		public unsafe List<AmmoDataV01> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047E4 RID: 18404
		// (get) Token: 0x0600E170 RID: 57712 RVA: 0x003B64C4 File Offset: 0x003B46C4
		// (set) Token: 0x0600E171 RID: 57713 RVA: 0x00078E03 File Offset: 0x00077003
		public unsafe List<int> Blueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Blueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Blueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047E5 RID: 18405
		// (get) Token: 0x0600E172 RID: 57714 RVA: 0x003B64F4 File Offset: 0x003B46F4
		// (set) Token: 0x0600E173 RID: 57715 RVA: 0x00078E22 File Offset: 0x00077022
		public unsafe List<int> AvailBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_AvailBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_AvailBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047E6 RID: 18406
		// (get) Token: 0x0600E174 RID: 57716 RVA: 0x003B6524 File Offset: 0x003B4724
		// (set) Token: 0x0600E175 RID: 57717 RVA: 0x00078E41 File Offset: 0x00077041
		public unsafe List<int> FavoriteGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_FavoriteGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_FavoriteGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047E7 RID: 18407
		// (get) Token: 0x0600E176 RID: 57718 RVA: 0x003B6554 File Offset: 0x003B4754
		// (set) Token: 0x0600E177 RID: 57719 RVA: 0x00078E60 File Offset: 0x00077060
		public unsafe Dictionary<int, int> ItemCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_ItemCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_ItemCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047E8 RID: 18408
		// (get) Token: 0x0600E178 RID: 57720 RVA: 0x003B6584 File Offset: 0x003B4784
		// (set) Token: 0x0600E179 RID: 57721 RVA: 0x00078E7F File Offset: 0x0007707F
		public unsafe List<int> UnlockedZoneMaps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_UnlockedZoneMaps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_UnlockedZoneMaps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047E9 RID: 18409
		// (get) Token: 0x0600E17A RID: 57722 RVA: 0x003B65B4 File Offset: 0x003B47B4
		// (set) Token: 0x0600E17B RID: 57723 RVA: 0x00078E9E File Offset: 0x0007709E
		public Nullable<double> EndGameTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_EndGameTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_EndGameTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170047EA RID: 18410
		// (get) Token: 0x0600E17C RID: 57724 RVA: 0x003B65E4 File Offset: 0x003B47E4
		// (set) Token: 0x0600E17D RID: 57725 RVA: 0x00078ECC File Offset: 0x000770CC
		public unsafe DecorizerV01 Decorizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Decorizer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecorizerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_Decorizer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047EB RID: 18411
		// (get) Token: 0x0600E17E RID: 57726 RVA: 0x003B6614 File Offset: 0x003B4814
		// (set) Token: 0x0600E17F RID: 57727 RVA: 0x00078EEB File Offset: 0x000770EB
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x170047EC RID: 18412
		// (get) Token: 0x0600E180 RID: 57728 RVA: 0x003B663C File Offset: 0x003B483C
		// (set) Token: 0x0600E181 RID: 57729 RVA: 0x00078F06 File Offset: 0x00077106
		public unsafe ViewedItemsV01 ViewedItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_ViewedItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItemsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV03.NativeFieldInfoPtr_ViewedItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009290 RID: 37520
		private static readonly IntPtr NativeFieldInfoPtr_Health;

		// Token: 0x04009291 RID: 37521
		private static readonly IntPtr NativeFieldInfoPtr_Energy;

		// Token: 0x04009292 RID: 37522
		private static readonly IntPtr NativeFieldInfoPtr_Radiation;

		// Token: 0x04009293 RID: 37523
		private static readonly IntPtr NativeFieldInfoPtr_Currency;

		// Token: 0x04009294 RID: 37524
		private static readonly IntPtr NativeFieldInfoPtr_Keys;

		// Token: 0x04009295 RID: 37525
		private static readonly IntPtr NativeFieldInfoPtr_CurrencyEverCollected;

		// Token: 0x04009296 RID: 37526
		private static readonly IntPtr NativeFieldInfoPtr_GameVersion;

		// Token: 0x04009297 RID: 37527
		private static readonly IntPtr NativeFieldInfoPtr_PlayerPos;

		// Token: 0x04009298 RID: 37528
		private static readonly IntPtr NativeFieldInfoPtr_PlayerRotEuler;

		// Token: 0x04009299 RID: 37529
		private static readonly IntPtr NativeFieldInfoPtr_Upgrades;

		// Token: 0x0400929A RID: 37530
		private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponents;

		// Token: 0x0400929B RID: 37531
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x0400929C RID: 37532
		private static readonly IntPtr NativeFieldInfoPtr_Blueprints;

		// Token: 0x0400929D RID: 37533
		private static readonly IntPtr NativeFieldInfoPtr_AvailBlueprints;

		// Token: 0x0400929E RID: 37534
		private static readonly IntPtr NativeFieldInfoPtr_FavoriteGadgets;

		// Token: 0x0400929F RID: 37535
		private static readonly IntPtr NativeFieldInfoPtr_ItemCounts;

		// Token: 0x040092A0 RID: 37536
		private static readonly IntPtr NativeFieldInfoPtr_UnlockedZoneMaps;

		// Token: 0x040092A1 RID: 37537
		private static readonly IntPtr NativeFieldInfoPtr_EndGameTime;

		// Token: 0x040092A2 RID: 37538
		private static readonly IntPtr NativeFieldInfoPtr_Decorizer;

		// Token: 0x040092A3 RID: 37539
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x040092A4 RID: 37540
		private static readonly IntPtr NativeFieldInfoPtr_ViewedItems;

		// Token: 0x040092A5 RID: 37541
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040092A6 RID: 37542
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040092A7 RID: 37543
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040092A8 RID: 37544
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlayerV02_0;

		// Token: 0x040092A9 RID: 37545
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040092AA RID: 37546
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040092AB RID: 37547
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV02_0;

		// Token: 0x040092AC RID: 37548
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlayerV03_BinaryReader_0;

		// Token: 0x040092AD RID: 37549
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV03_PlayerV03_0;

		// Token: 0x040092AE RID: 37550
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0;

		// Token: 0x020016D4 RID: 5844
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlayerV03+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060181B6 RID: 98742 RVA: 0x005ABE1C File Offset: 0x005AA01C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerV03>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr);
				PlayerV03.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, "<>9");
				PlayerV03.__c.NativeFieldInfoPtr___9__27_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, "<>9__27_0");
				PlayerV03.__c.NativeFieldInfoPtr___9__27_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, "<>9__27_1");
				PlayerV03.__c.NativeFieldInfoPtr___9__27_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, "<>9__27_2");
				PlayerV03.__c.NativeFieldInfoPtr___9__27_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, "<>9__27_3");
				PlayerV03.__c.NativeFieldInfoPtr___9__27_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, "<>9__27_4");
				PlayerV03.__c.NativeFieldInfoPtr___9__27_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, "<>9__27_5");
				PlayerV03.__c.NativeFieldInfoPtr___9__28_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, "<>9__28_0");
				PlayerV03.__c.NativeFieldInfoPtr___9__28_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, "<>9__28_1");
				PlayerV03.__c.NativeFieldInfoPtr___9__28_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, "<>9__28_2");
				PlayerV03.__c.NativeFieldInfoPtr___9__28_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, "<>9__28_3");
				PlayerV03.__c.NativeFieldInfoPtr___9__28_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, "<>9__28_4");
				PlayerV03.__c.NativeFieldInfoPtr___9__28_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, "<>9__28_5");
				PlayerV03.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, 100690301);
				PlayerV03.__c.NativeMethodInfoPtr__LoadData_b__27_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, 100690302);
				PlayerV03.__c.NativeMethodInfoPtr__LoadData_b__27_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, 100690303);
				PlayerV03.__c.NativeMethodInfoPtr__LoadData_b__27_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, 100690304);
				PlayerV03.__c.NativeMethodInfoPtr__LoadData_b__27_3_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, 100690305);
				PlayerV03.__c.NativeMethodInfoPtr__LoadData_b__27_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, 100690306);
				PlayerV03.__c.NativeMethodInfoPtr__LoadData_b__27_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, 100690307);
				PlayerV03.__c.NativeMethodInfoPtr__WriteData_b__28_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, 100690308);
				PlayerV03.__c.NativeMethodInfoPtr__WriteData_b__28_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, 100690309);
				PlayerV03.__c.NativeMethodInfoPtr__WriteData_b__28_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, 100690310);
				PlayerV03.__c.NativeMethodInfoPtr__WriteData_b__28_3_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, 100690311);
				PlayerV03.__c.NativeMethodInfoPtr__WriteData_b__28_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, 100690312);
				PlayerV03.__c.NativeMethodInfoPtr__WriteData_b__28_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr, 100690313);
			}

			// Token: 0x060181B7 RID: 98743 RVA: 0x005AC050 File Offset: 0x005AA250
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV03.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060181B8 RID: 98744 RVA: 0x005AC08C File Offset: 0x005AA28C
			[CallerCount(0)]
			public unsafe int _LoadData_b__27_0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.__c.NativeMethodInfoPtr__LoadData_b__27_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181B9 RID: 98745 RVA: 0x005AC0D8 File Offset: 0x005AA2D8
			[CallerCount(0)]
			public unsafe int _LoadData_b__27_1(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.__c.NativeMethodInfoPtr__LoadData_b__27_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181BA RID: 98746 RVA: 0x005AC124 File Offset: 0x005AA324
			[CallerCount(0)]
			public unsafe int _LoadData_b__27_2(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.__c.NativeMethodInfoPtr__LoadData_b__27_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181BB RID: 98747 RVA: 0x005AC170 File Offset: 0x005AA370
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__27_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.__c.NativeMethodInfoPtr__LoadData_b__27_3_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181BC RID: 98748 RVA: 0x005AC1C0 File Offset: 0x005AA3C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__27_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.__c.NativeMethodInfoPtr__LoadData_b__27_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181BD RID: 98749 RVA: 0x005AC210 File Offset: 0x005AA410
			[CallerCount(0)]
			public unsafe int _LoadData_b__27_5(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.__c.NativeMethodInfoPtr__LoadData_b__27_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181BE RID: 98750 RVA: 0x005AC25C File Offset: 0x005AA45C
			[CallerCount(0)]
			public unsafe int _WriteData_b__28_0(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.__c.NativeMethodInfoPtr__WriteData_b__28_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181BF RID: 98751 RVA: 0x005AC2A8 File Offset: 0x005AA4A8
			[CallerCount(0)]
			public unsafe int _WriteData_b__28_1(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.__c.NativeMethodInfoPtr__WriteData_b__28_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181C0 RID: 98752 RVA: 0x005AC2F4 File Offset: 0x005AA4F4
			[CallerCount(0)]
			public unsafe int _WriteData_b__28_2(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.__c.NativeMethodInfoPtr__WriteData_b__28_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181C1 RID: 98753 RVA: 0x005AC340 File Offset: 0x005AA540
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__28_3(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.__c.NativeMethodInfoPtr__WriteData_b__28_3_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060181C2 RID: 98754 RVA: 0x005AC390 File Offset: 0x005AA590
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__28_4(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.__c.NativeMethodInfoPtr__WriteData_b__28_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060181C3 RID: 98755 RVA: 0x005AC3E0 File Offset: 0x005AA5E0
			[CallerCount(0)]
			public unsafe int _WriteData_b__28_5(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV03.__c.NativeMethodInfoPtr__WriteData_b__28_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060181C4 RID: 98756 RVA: 0x000CB9EE File Offset: 0x000C9BEE
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B80 RID: 31616
			// (get) Token: 0x060181C5 RID: 98757 RVA: 0x005AC42C File Offset: 0x005AA62C
			// (set) Token: 0x060181C6 RID: 98758 RVA: 0x000CB9F7 File Offset: 0x000C9BF7
			public unsafe static PlayerV03.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV03.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV03.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV03.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B81 RID: 31617
			// (get) Token: 0x060181C7 RID: 98759 RVA: 0x005AC454 File Offset: 0x005AA654
			// (set) Token: 0x060181C8 RID: 98760 RVA: 0x000CBA09 File Offset: 0x000C9C09
			public unsafe static Func<int, int> __9__27_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV03.__c.NativeFieldInfoPtr___9__27_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV03.__c.NativeFieldInfoPtr___9__27_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B82 RID: 31618
			// (get) Token: 0x060181C9 RID: 98761 RVA: 0x005AC47C File Offset: 0x005AA67C
			// (set) Token: 0x060181CA RID: 98762 RVA: 0x000CBA1B File Offset: 0x000C9C1B
			public unsafe static Func<int, int> __9__27_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV03.__c.NativeFieldInfoPtr___9__27_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV03.__c.NativeFieldInfoPtr___9__27_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B83 RID: 31619
			// (get) Token: 0x060181CB RID: 98763 RVA: 0x005AC4A4 File Offset: 0x005AA6A4
			// (set) Token: 0x060181CC RID: 98764 RVA: 0x000CBA2D File Offset: 0x000C9C2D
			public unsafe static Func<int, int> __9__27_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV03.__c.NativeFieldInfoPtr___9__27_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV03.__c.NativeFieldInfoPtr___9__27_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B84 RID: 31620
			// (get) Token: 0x060181CD RID: 98765 RVA: 0x005AC4CC File Offset: 0x005AA6CC
			// (set) Token: 0x060181CE RID: 98766 RVA: 0x000CBA3F File Offset: 0x000C9C3F
			public unsafe static Func<BinaryReader, int> __9__27_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV03.__c.NativeFieldInfoPtr___9__27_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV03.__c.NativeFieldInfoPtr___9__27_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B85 RID: 31621
			// (get) Token: 0x060181CF RID: 98767 RVA: 0x005AC4F4 File Offset: 0x005AA6F4
			// (set) Token: 0x060181D0 RID: 98768 RVA: 0x000CBA51 File Offset: 0x000C9C51
			public unsafe static Func<BinaryReader, int> __9__27_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV03.__c.NativeFieldInfoPtr___9__27_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV03.__c.NativeFieldInfoPtr___9__27_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B86 RID: 31622
			// (get) Token: 0x060181D1 RID: 98769 RVA: 0x005AC51C File Offset: 0x005AA71C
			// (set) Token: 0x060181D2 RID: 98770 RVA: 0x000CBA63 File Offset: 0x000C9C63
			public unsafe static Func<int, int> __9__27_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV03.__c.NativeFieldInfoPtr___9__27_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV03.__c.NativeFieldInfoPtr___9__27_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B87 RID: 31623
			// (get) Token: 0x060181D3 RID: 98771 RVA: 0x005AC544 File Offset: 0x005AA744
			// (set) Token: 0x060181D4 RID: 98772 RVA: 0x000CBA75 File Offset: 0x000C9C75
			public unsafe static Func<int, int> __9__28_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV03.__c.NativeFieldInfoPtr___9__28_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV03.__c.NativeFieldInfoPtr___9__28_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B88 RID: 31624
			// (get) Token: 0x060181D5 RID: 98773 RVA: 0x005AC56C File Offset: 0x005AA76C
			// (set) Token: 0x060181D6 RID: 98774 RVA: 0x000CBA87 File Offset: 0x000C9C87
			public unsafe static Func<int, int> __9__28_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV03.__c.NativeFieldInfoPtr___9__28_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV03.__c.NativeFieldInfoPtr___9__28_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B89 RID: 31625
			// (get) Token: 0x060181D7 RID: 98775 RVA: 0x005AC594 File Offset: 0x005AA794
			// (set) Token: 0x060181D8 RID: 98776 RVA: 0x000CBA99 File Offset: 0x000C9C99
			public unsafe static Func<int, int> __9__28_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV03.__c.NativeFieldInfoPtr___9__28_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV03.__c.NativeFieldInfoPtr___9__28_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B8A RID: 31626
			// (get) Token: 0x060181D9 RID: 98777 RVA: 0x005AC5BC File Offset: 0x005AA7BC
			// (set) Token: 0x060181DA RID: 98778 RVA: 0x000CBAAB File Offset: 0x000C9CAB
			public unsafe static Action<BinaryWriter, int> __9__28_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV03.__c.NativeFieldInfoPtr___9__28_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV03.__c.NativeFieldInfoPtr___9__28_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B8B RID: 31627
			// (get) Token: 0x060181DB RID: 98779 RVA: 0x005AC5E4 File Offset: 0x005AA7E4
			// (set) Token: 0x060181DC RID: 98780 RVA: 0x000CBABD File Offset: 0x000C9CBD
			public unsafe static Action<BinaryWriter, int> __9__28_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV03.__c.NativeFieldInfoPtr___9__28_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV03.__c.NativeFieldInfoPtr___9__28_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B8C RID: 31628
			// (get) Token: 0x060181DD RID: 98781 RVA: 0x005AC60C File Offset: 0x005AA80C
			// (set) Token: 0x060181DE RID: 98782 RVA: 0x000CBACF File Offset: 0x000C9CCF
			public unsafe static Func<int, int> __9__28_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV03.__c.NativeFieldInfoPtr___9__28_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV03.__c.NativeFieldInfoPtr___9__28_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F97E RID: 63870
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F97F RID: 63871
			private static readonly IntPtr NativeFieldInfoPtr___9__27_0;

			// Token: 0x0400F980 RID: 63872
			private static readonly IntPtr NativeFieldInfoPtr___9__27_1;

			// Token: 0x0400F981 RID: 63873
			private static readonly IntPtr NativeFieldInfoPtr___9__27_2;

			// Token: 0x0400F982 RID: 63874
			private static readonly IntPtr NativeFieldInfoPtr___9__27_3;

			// Token: 0x0400F983 RID: 63875
			private static readonly IntPtr NativeFieldInfoPtr___9__27_4;

			// Token: 0x0400F984 RID: 63876
			private static readonly IntPtr NativeFieldInfoPtr___9__27_5;

			// Token: 0x0400F985 RID: 63877
			private static readonly IntPtr NativeFieldInfoPtr___9__28_0;

			// Token: 0x0400F986 RID: 63878
			private static readonly IntPtr NativeFieldInfoPtr___9__28_1;

			// Token: 0x0400F987 RID: 63879
			private static readonly IntPtr NativeFieldInfoPtr___9__28_2;

			// Token: 0x0400F988 RID: 63880
			private static readonly IntPtr NativeFieldInfoPtr___9__28_3;

			// Token: 0x0400F989 RID: 63881
			private static readonly IntPtr NativeFieldInfoPtr___9__28_4;

			// Token: 0x0400F98A RID: 63882
			private static readonly IntPtr NativeFieldInfoPtr___9__28_5;

			// Token: 0x0400F98B RID: 63883
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F98C RID: 63884
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_0_Internal_Int32_Int32_0;

			// Token: 0x0400F98D RID: 63885
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_1_Internal_Int32_Int32_0;

			// Token: 0x0400F98E RID: 63886
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_2_Internal_Int32_Int32_0;

			// Token: 0x0400F98F RID: 63887
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_3_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F990 RID: 63888
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F991 RID: 63889
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_5_Internal_Int32_Int32_0;

			// Token: 0x0400F992 RID: 63890
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_0_Internal_Int32_Int32_0;

			// Token: 0x0400F993 RID: 63891
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_1_Internal_Int32_Int32_0;

			// Token: 0x0400F994 RID: 63892
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_2_Internal_Int32_Int32_0;

			// Token: 0x0400F995 RID: 63893
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_3_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F996 RID: 63894
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F997 RID: 63895
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_5_Internal_Int32_Int32_0;
		}
	}
}
