using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AB9 RID: 2745
	public class PlayerV02 : VersionedPersistedDataSet<PlayerV01>
	{
		// Token: 0x0600E118 RID: 57624 RVA: 0x003B5440 File Offset: 0x003B3640
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerV02()
		{
			Il2CppClassPointerStore<PlayerV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlayerV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr);
			PlayerV02.NativeFieldInfoPtr_Health = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "Health");
			PlayerV02.NativeFieldInfoPtr_Energy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "Energy");
			PlayerV02.NativeFieldInfoPtr_Radiation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "Radiation");
			PlayerV02.NativeFieldInfoPtr_Currency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "Currency");
			PlayerV02.NativeFieldInfoPtr_Keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "Keys");
			PlayerV02.NativeFieldInfoPtr_CurrencyEverCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "CurrencyEverCollected");
			PlayerV02.NativeFieldInfoPtr_GameVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "GameVersion");
			PlayerV02.NativeFieldInfoPtr_PlayerPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "PlayerPos");
			PlayerV02.NativeFieldInfoPtr_PlayerRotEuler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "PlayerRotEuler");
			PlayerV02.NativeFieldInfoPtr_Upgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "Upgrades");
			PlayerV02.NativeFieldInfoPtr_UpgradeComponents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "UpgradeComponents");
			PlayerV02.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "Ammo");
			PlayerV02.NativeFieldInfoPtr_Blueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "Blueprints");
			PlayerV02.NativeFieldInfoPtr_AvailBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "AvailBlueprints");
			PlayerV02.NativeFieldInfoPtr_FavoriteGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "FavoriteGadgets");
			PlayerV02.NativeFieldInfoPtr_ItemCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "ItemCounts");
			PlayerV02.NativeFieldInfoPtr_UnlockedZoneMaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "UnlockedZoneMaps");
			PlayerV02.NativeFieldInfoPtr_EndGameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "EndGameTime");
			PlayerV02.NativeFieldInfoPtr_Decorizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "Decorizer");
			PlayerV02.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "SceneGroup");
			PlayerV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, 100690266);
			PlayerV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, 100690267);
			PlayerV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, 100690268);
			PlayerV02.NativeMethodInfoPtr__ctor_Public_Void_PlayerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, 100690269);
			PlayerV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, 100690270);
			PlayerV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, 100690271);
			PlayerV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, 100690272);
			PlayerV02.NativeMethodInfoPtr_Load_Public_Static_PlayerV02_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, 100690273);
			PlayerV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV02_PlayerV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, 100690274);
			PlayerV02.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, 100690275);
		}

		// Token: 0x170047D6 RID: 18390
		// (get) Token: 0x0600E119 RID: 57625 RVA: 0x003B56C8 File Offset: 0x003B38C8
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279289, XrefRangeEnd = 279291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170047D7 RID: 18391
		// (get) Token: 0x0600E11A RID: 57626 RVA: 0x003B570C File Offset: 0x003B390C
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E11B RID: 57627 RVA: 0x003B5754 File Offset: 0x003B3954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279291, XrefRangeEnd = 279308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E11C RID: 57628 RVA: 0x003B5790 File Offset: 0x003B3990
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 279325, RefRangeEnd = 279326, XrefRangeStart = 279308, XrefRangeEnd = 279325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV02(PlayerV01 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.NativeMethodInfoPtr__ctor_Public_Void_PlayerV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E11D RID: 57629 RVA: 0x003B57DC File Offset: 0x003B39DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279326, XrefRangeEnd = 279447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E11E RID: 57630 RVA: 0x003B582C File Offset: 0x003B3A2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279447, XrefRangeEnd = 279554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E11F RID: 57631 RVA: 0x003B587C File Offset: 0x003B3A7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279554, XrefRangeEnd = 279576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlayerV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E120 RID: 57632 RVA: 0x003B58CC File Offset: 0x003B3ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279576, XrefRangeEnd = 279596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayerV02 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.NativeMethodInfoPtr_Load_Public_Static_PlayerV02_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayerV02>(intPtr3) : null;
		}

		// Token: 0x0600E121 RID: 57633 RVA: 0x003B5910 File Offset: 0x003B3B10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279596, XrefRangeEnd = 279635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlayerV02 expected, PlayerV02 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV02_PlayerV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E122 RID: 57634 RVA: 0x003B5958 File Offset: 0x003B3B58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279635, XrefRangeEnd = 279636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(List<int> expected, List<int> actual, string property)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E123 RID: 57635 RVA: 0x00078A36 File Offset: 0x00076C36
		public PlayerV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170047C2 RID: 18370
		// (get) Token: 0x0600E124 RID: 57636 RVA: 0x003B59B4 File Offset: 0x003B3BB4
		// (set) Token: 0x0600E125 RID: 57637 RVA: 0x00078A3F File Offset: 0x00076C3F
		public unsafe int Health
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Health);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Health)) = value;
			}
		}

		// Token: 0x170047C3 RID: 18371
		// (get) Token: 0x0600E126 RID: 57638 RVA: 0x003B59DC File Offset: 0x003B3BDC
		// (set) Token: 0x0600E127 RID: 57639 RVA: 0x00078A5A File Offset: 0x00076C5A
		public unsafe int Energy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Energy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Energy)) = value;
			}
		}

		// Token: 0x170047C4 RID: 18372
		// (get) Token: 0x0600E128 RID: 57640 RVA: 0x003B5A04 File Offset: 0x003B3C04
		// (set) Token: 0x0600E129 RID: 57641 RVA: 0x00078A75 File Offset: 0x00076C75
		public unsafe int Radiation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Radiation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Radiation)) = value;
			}
		}

		// Token: 0x170047C5 RID: 18373
		// (get) Token: 0x0600E12A RID: 57642 RVA: 0x003B5A2C File Offset: 0x003B3C2C
		// (set) Token: 0x0600E12B RID: 57643 RVA: 0x00078A90 File Offset: 0x00076C90
		public unsafe int Currency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Currency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Currency)) = value;
			}
		}

		// Token: 0x170047C6 RID: 18374
		// (get) Token: 0x0600E12C RID: 57644 RVA: 0x003B5A54 File Offset: 0x003B3C54
		// (set) Token: 0x0600E12D RID: 57645 RVA: 0x00078AAB File Offset: 0x00076CAB
		public unsafe int Keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Keys);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Keys)) = value;
			}
		}

		// Token: 0x170047C7 RID: 18375
		// (get) Token: 0x0600E12E RID: 57646 RVA: 0x003B5A7C File Offset: 0x003B3C7C
		// (set) Token: 0x0600E12F RID: 57647 RVA: 0x00078AC6 File Offset: 0x00076CC6
		public unsafe int CurrencyEverCollected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_CurrencyEverCollected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_CurrencyEverCollected)) = value;
			}
		}

		// Token: 0x170047C8 RID: 18376
		// (get) Token: 0x0600E130 RID: 57648 RVA: 0x003B5AA4 File Offset: 0x003B3CA4
		// (set) Token: 0x0600E131 RID: 57649 RVA: 0x00078AE1 File Offset: 0x00076CE1
		public unsafe string GameVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_GameVersion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_GameVersion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170047C9 RID: 18377
		// (get) Token: 0x0600E132 RID: 57650 RVA: 0x003B5ACC File Offset: 0x003B3CCC
		// (set) Token: 0x0600E133 RID: 57651 RVA: 0x00078B00 File Offset: 0x00076D00
		public unsafe Vector3V01 PlayerPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_PlayerPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_PlayerPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047CA RID: 18378
		// (get) Token: 0x0600E134 RID: 57652 RVA: 0x003B5AFC File Offset: 0x003B3CFC
		// (set) Token: 0x0600E135 RID: 57653 RVA: 0x00078B1F File Offset: 0x00076D1F
		public unsafe Vector3V01 PlayerRotEuler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_PlayerRotEuler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_PlayerRotEuler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047CB RID: 18379
		// (get) Token: 0x0600E136 RID: 57654 RVA: 0x003B5B2C File Offset: 0x003B3D2C
		// (set) Token: 0x0600E137 RID: 57655 RVA: 0x00078B3E File Offset: 0x00076D3E
		public unsafe UpgradesV01 Upgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Upgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Upgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047CC RID: 18380
		// (get) Token: 0x0600E138 RID: 57656 RVA: 0x003B5B5C File Offset: 0x003B3D5C
		// (set) Token: 0x0600E139 RID: 57657 RVA: 0x00078B5D File Offset: 0x00076D5D
		public unsafe UpgradeComponentsV02 UpgradeComponents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_UpgradeComponents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_UpgradeComponents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047CD RID: 18381
		// (get) Token: 0x0600E13A RID: 57658 RVA: 0x003B5B8C File Offset: 0x003B3D8C
		// (set) Token: 0x0600E13B RID: 57659 RVA: 0x00078B7C File Offset: 0x00076D7C
		public unsafe List<AmmoDataV01> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047CE RID: 18382
		// (get) Token: 0x0600E13C RID: 57660 RVA: 0x003B5BBC File Offset: 0x003B3DBC
		// (set) Token: 0x0600E13D RID: 57661 RVA: 0x00078B9B File Offset: 0x00076D9B
		public unsafe List<int> Blueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Blueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Blueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047CF RID: 18383
		// (get) Token: 0x0600E13E RID: 57662 RVA: 0x003B5BEC File Offset: 0x003B3DEC
		// (set) Token: 0x0600E13F RID: 57663 RVA: 0x00078BBA File Offset: 0x00076DBA
		public unsafe List<int> AvailBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_AvailBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_AvailBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047D0 RID: 18384
		// (get) Token: 0x0600E140 RID: 57664 RVA: 0x003B5C1C File Offset: 0x003B3E1C
		// (set) Token: 0x0600E141 RID: 57665 RVA: 0x00078BD9 File Offset: 0x00076DD9
		public unsafe List<int> FavoriteGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_FavoriteGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_FavoriteGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047D1 RID: 18385
		// (get) Token: 0x0600E142 RID: 57666 RVA: 0x003B5C4C File Offset: 0x003B3E4C
		// (set) Token: 0x0600E143 RID: 57667 RVA: 0x00078BF8 File Offset: 0x00076DF8
		public unsafe Dictionary<int, int> ItemCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_ItemCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_ItemCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047D2 RID: 18386
		// (get) Token: 0x0600E144 RID: 57668 RVA: 0x003B5C7C File Offset: 0x003B3E7C
		// (set) Token: 0x0600E145 RID: 57669 RVA: 0x00078C17 File Offset: 0x00076E17
		public unsafe List<int> UnlockedZoneMaps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_UnlockedZoneMaps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_UnlockedZoneMaps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047D3 RID: 18387
		// (get) Token: 0x0600E146 RID: 57670 RVA: 0x003B5CAC File Offset: 0x003B3EAC
		// (set) Token: 0x0600E147 RID: 57671 RVA: 0x00078C36 File Offset: 0x00076E36
		public Nullable<double> EndGameTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_EndGameTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_EndGameTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170047D4 RID: 18388
		// (get) Token: 0x0600E148 RID: 57672 RVA: 0x003B5CDC File Offset: 0x003B3EDC
		// (set) Token: 0x0600E149 RID: 57673 RVA: 0x00078C64 File Offset: 0x00076E64
		public unsafe DecorizerV01 Decorizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Decorizer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecorizerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_Decorizer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047D5 RID: 18389
		// (get) Token: 0x0600E14A RID: 57674 RVA: 0x003B5D0C File Offset: 0x003B3F0C
		// (set) Token: 0x0600E14B RID: 57675 RVA: 0x00078C83 File Offset: 0x00076E83
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV02.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x04009272 RID: 37490
		private static readonly IntPtr NativeFieldInfoPtr_Health;

		// Token: 0x04009273 RID: 37491
		private static readonly IntPtr NativeFieldInfoPtr_Energy;

		// Token: 0x04009274 RID: 37492
		private static readonly IntPtr NativeFieldInfoPtr_Radiation;

		// Token: 0x04009275 RID: 37493
		private static readonly IntPtr NativeFieldInfoPtr_Currency;

		// Token: 0x04009276 RID: 37494
		private static readonly IntPtr NativeFieldInfoPtr_Keys;

		// Token: 0x04009277 RID: 37495
		private static readonly IntPtr NativeFieldInfoPtr_CurrencyEverCollected;

		// Token: 0x04009278 RID: 37496
		private static readonly IntPtr NativeFieldInfoPtr_GameVersion;

		// Token: 0x04009279 RID: 37497
		private static readonly IntPtr NativeFieldInfoPtr_PlayerPos;

		// Token: 0x0400927A RID: 37498
		private static readonly IntPtr NativeFieldInfoPtr_PlayerRotEuler;

		// Token: 0x0400927B RID: 37499
		private static readonly IntPtr NativeFieldInfoPtr_Upgrades;

		// Token: 0x0400927C RID: 37500
		private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponents;

		// Token: 0x0400927D RID: 37501
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x0400927E RID: 37502
		private static readonly IntPtr NativeFieldInfoPtr_Blueprints;

		// Token: 0x0400927F RID: 37503
		private static readonly IntPtr NativeFieldInfoPtr_AvailBlueprints;

		// Token: 0x04009280 RID: 37504
		private static readonly IntPtr NativeFieldInfoPtr_FavoriteGadgets;

		// Token: 0x04009281 RID: 37505
		private static readonly IntPtr NativeFieldInfoPtr_ItemCounts;

		// Token: 0x04009282 RID: 37506
		private static readonly IntPtr NativeFieldInfoPtr_UnlockedZoneMaps;

		// Token: 0x04009283 RID: 37507
		private static readonly IntPtr NativeFieldInfoPtr_EndGameTime;

		// Token: 0x04009284 RID: 37508
		private static readonly IntPtr NativeFieldInfoPtr_Decorizer;

		// Token: 0x04009285 RID: 37509
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x04009286 RID: 37510
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009287 RID: 37511
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009288 RID: 37512
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009289 RID: 37513
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlayerV01_0;

		// Token: 0x0400928A RID: 37514
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400928B RID: 37515
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400928C RID: 37516
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV01_0;

		// Token: 0x0400928D RID: 37517
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlayerV02_BinaryReader_0;

		// Token: 0x0400928E RID: 37518
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV02_PlayerV02_0;

		// Token: 0x0400928F RID: 37519
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0;

		// Token: 0x020016D3 RID: 5843
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlayerV02+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601818D RID: 98701 RVA: 0x005AB604 File Offset: 0x005A9804
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerV02>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr);
				PlayerV02.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, "<>9");
				PlayerV02.__c.NativeFieldInfoPtr___9__26_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, "<>9__26_0");
				PlayerV02.__c.NativeFieldInfoPtr___9__26_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, "<>9__26_1");
				PlayerV02.__c.NativeFieldInfoPtr___9__26_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, "<>9__26_2");
				PlayerV02.__c.NativeFieldInfoPtr___9__26_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, "<>9__26_3");
				PlayerV02.__c.NativeFieldInfoPtr___9__26_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, "<>9__26_4");
				PlayerV02.__c.NativeFieldInfoPtr___9__26_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, "<>9__26_5");
				PlayerV02.__c.NativeFieldInfoPtr___9__27_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, "<>9__27_0");
				PlayerV02.__c.NativeFieldInfoPtr___9__27_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, "<>9__27_1");
				PlayerV02.__c.NativeFieldInfoPtr___9__27_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, "<>9__27_2");
				PlayerV02.__c.NativeFieldInfoPtr___9__27_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, "<>9__27_3");
				PlayerV02.__c.NativeFieldInfoPtr___9__27_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, "<>9__27_4");
				PlayerV02.__c.NativeFieldInfoPtr___9__27_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, "<>9__27_5");
				PlayerV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, 100690277);
				PlayerV02.__c.NativeMethodInfoPtr__LoadData_b__26_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, 100690278);
				PlayerV02.__c.NativeMethodInfoPtr__LoadData_b__26_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, 100690279);
				PlayerV02.__c.NativeMethodInfoPtr__LoadData_b__26_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, 100690280);
				PlayerV02.__c.NativeMethodInfoPtr__LoadData_b__26_3_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, 100690281);
				PlayerV02.__c.NativeMethodInfoPtr__LoadData_b__26_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, 100690282);
				PlayerV02.__c.NativeMethodInfoPtr__LoadData_b__26_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, 100690283);
				PlayerV02.__c.NativeMethodInfoPtr__WriteData_b__27_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, 100690284);
				PlayerV02.__c.NativeMethodInfoPtr__WriteData_b__27_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, 100690285);
				PlayerV02.__c.NativeMethodInfoPtr__WriteData_b__27_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, 100690286);
				PlayerV02.__c.NativeMethodInfoPtr__WriteData_b__27_3_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, 100690287);
				PlayerV02.__c.NativeMethodInfoPtr__WriteData_b__27_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, 100690288);
				PlayerV02.__c.NativeMethodInfoPtr__WriteData_b__27_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr, 100690289);
			}

			// Token: 0x0601818E RID: 98702 RVA: 0x005AB838 File Offset: 0x005A9A38
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV02.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601818F RID: 98703 RVA: 0x005AB874 File Offset: 0x005A9A74
			[CallerCount(0)]
			public unsafe int _LoadData_b__26_0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.__c.NativeMethodInfoPtr__LoadData_b__26_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018190 RID: 98704 RVA: 0x005AB8C0 File Offset: 0x005A9AC0
			[CallerCount(0)]
			public unsafe int _LoadData_b__26_1(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.__c.NativeMethodInfoPtr__LoadData_b__26_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018191 RID: 98705 RVA: 0x005AB90C File Offset: 0x005A9B0C
			[CallerCount(0)]
			public unsafe int _LoadData_b__26_2(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.__c.NativeMethodInfoPtr__LoadData_b__26_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018192 RID: 98706 RVA: 0x005AB958 File Offset: 0x005A9B58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__26_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.__c.NativeMethodInfoPtr__LoadData_b__26_3_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018193 RID: 98707 RVA: 0x005AB9A8 File Offset: 0x005A9BA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__26_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.__c.NativeMethodInfoPtr__LoadData_b__26_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018194 RID: 98708 RVA: 0x005AB9F8 File Offset: 0x005A9BF8
			[CallerCount(0)]
			public unsafe int _LoadData_b__26_5(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.__c.NativeMethodInfoPtr__LoadData_b__26_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018195 RID: 98709 RVA: 0x005ABA44 File Offset: 0x005A9C44
			[CallerCount(0)]
			public unsafe int _WriteData_b__27_0(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.__c.NativeMethodInfoPtr__WriteData_b__27_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018196 RID: 98710 RVA: 0x005ABA90 File Offset: 0x005A9C90
			[CallerCount(0)]
			public unsafe int _WriteData_b__27_1(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.__c.NativeMethodInfoPtr__WriteData_b__27_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018197 RID: 98711 RVA: 0x005ABADC File Offset: 0x005A9CDC
			[CallerCount(0)]
			public unsafe int _WriteData_b__27_2(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.__c.NativeMethodInfoPtr__WriteData_b__27_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018198 RID: 98712 RVA: 0x005ABB28 File Offset: 0x005A9D28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_3(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.__c.NativeMethodInfoPtr__WriteData_b__27_3_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018199 RID: 98713 RVA: 0x005ABB78 File Offset: 0x005A9D78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_4(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.__c.NativeMethodInfoPtr__WriteData_b__27_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601819A RID: 98714 RVA: 0x005ABBC8 File Offset: 0x005A9DC8
			[CallerCount(0)]
			public unsafe int _WriteData_b__27_5(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV02.__c.NativeMethodInfoPtr__WriteData_b__27_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601819B RID: 98715 RVA: 0x000CB8FB File Offset: 0x000C9AFB
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B73 RID: 31603
			// (get) Token: 0x0601819C RID: 98716 RVA: 0x005ABC14 File Offset: 0x005A9E14
			// (set) Token: 0x0601819D RID: 98717 RVA: 0x000CB904 File Offset: 0x000C9B04
			public unsafe static PlayerV02.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV02.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV02.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV02.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B74 RID: 31604
			// (get) Token: 0x0601819E RID: 98718 RVA: 0x005ABC3C File Offset: 0x005A9E3C
			// (set) Token: 0x0601819F RID: 98719 RVA: 0x000CB916 File Offset: 0x000C9B16
			public unsafe static Func<int, int> __9__26_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV02.__c.NativeFieldInfoPtr___9__26_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV02.__c.NativeFieldInfoPtr___9__26_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B75 RID: 31605
			// (get) Token: 0x060181A0 RID: 98720 RVA: 0x005ABC64 File Offset: 0x005A9E64
			// (set) Token: 0x060181A1 RID: 98721 RVA: 0x000CB928 File Offset: 0x000C9B28
			public unsafe static Func<int, int> __9__26_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV02.__c.NativeFieldInfoPtr___9__26_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV02.__c.NativeFieldInfoPtr___9__26_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B76 RID: 31606
			// (get) Token: 0x060181A2 RID: 98722 RVA: 0x005ABC8C File Offset: 0x005A9E8C
			// (set) Token: 0x060181A3 RID: 98723 RVA: 0x000CB93A File Offset: 0x000C9B3A
			public unsafe static Func<int, int> __9__26_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV02.__c.NativeFieldInfoPtr___9__26_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV02.__c.NativeFieldInfoPtr___9__26_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B77 RID: 31607
			// (get) Token: 0x060181A4 RID: 98724 RVA: 0x005ABCB4 File Offset: 0x005A9EB4
			// (set) Token: 0x060181A5 RID: 98725 RVA: 0x000CB94C File Offset: 0x000C9B4C
			public unsafe static Func<BinaryReader, int> __9__26_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV02.__c.NativeFieldInfoPtr___9__26_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV02.__c.NativeFieldInfoPtr___9__26_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B78 RID: 31608
			// (get) Token: 0x060181A6 RID: 98726 RVA: 0x005ABCDC File Offset: 0x005A9EDC
			// (set) Token: 0x060181A7 RID: 98727 RVA: 0x000CB95E File Offset: 0x000C9B5E
			public unsafe static Func<BinaryReader, int> __9__26_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV02.__c.NativeFieldInfoPtr___9__26_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV02.__c.NativeFieldInfoPtr___9__26_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B79 RID: 31609
			// (get) Token: 0x060181A8 RID: 98728 RVA: 0x005ABD04 File Offset: 0x005A9F04
			// (set) Token: 0x060181A9 RID: 98729 RVA: 0x000CB970 File Offset: 0x000C9B70
			public unsafe static Func<int, int> __9__26_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV02.__c.NativeFieldInfoPtr___9__26_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV02.__c.NativeFieldInfoPtr___9__26_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B7A RID: 31610
			// (get) Token: 0x060181AA RID: 98730 RVA: 0x005ABD2C File Offset: 0x005A9F2C
			// (set) Token: 0x060181AB RID: 98731 RVA: 0x000CB982 File Offset: 0x000C9B82
			public unsafe static Func<int, int> __9__27_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV02.__c.NativeFieldInfoPtr___9__27_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV02.__c.NativeFieldInfoPtr___9__27_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B7B RID: 31611
			// (get) Token: 0x060181AC RID: 98732 RVA: 0x005ABD54 File Offset: 0x005A9F54
			// (set) Token: 0x060181AD RID: 98733 RVA: 0x000CB994 File Offset: 0x000C9B94
			public unsafe static Func<int, int> __9__27_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV02.__c.NativeFieldInfoPtr___9__27_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV02.__c.NativeFieldInfoPtr___9__27_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B7C RID: 31612
			// (get) Token: 0x060181AE RID: 98734 RVA: 0x005ABD7C File Offset: 0x005A9F7C
			// (set) Token: 0x060181AF RID: 98735 RVA: 0x000CB9A6 File Offset: 0x000C9BA6
			public unsafe static Func<int, int> __9__27_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV02.__c.NativeFieldInfoPtr___9__27_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV02.__c.NativeFieldInfoPtr___9__27_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B7D RID: 31613
			// (get) Token: 0x060181B0 RID: 98736 RVA: 0x005ABDA4 File Offset: 0x005A9FA4
			// (set) Token: 0x060181B1 RID: 98737 RVA: 0x000CB9B8 File Offset: 0x000C9BB8
			public unsafe static Action<BinaryWriter, int> __9__27_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV02.__c.NativeFieldInfoPtr___9__27_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV02.__c.NativeFieldInfoPtr___9__27_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B7E RID: 31614
			// (get) Token: 0x060181B2 RID: 98738 RVA: 0x005ABDCC File Offset: 0x005A9FCC
			// (set) Token: 0x060181B3 RID: 98739 RVA: 0x000CB9CA File Offset: 0x000C9BCA
			public unsafe static Action<BinaryWriter, int> __9__27_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV02.__c.NativeFieldInfoPtr___9__27_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV02.__c.NativeFieldInfoPtr___9__27_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B7F RID: 31615
			// (get) Token: 0x060181B4 RID: 98740 RVA: 0x005ABDF4 File Offset: 0x005A9FF4
			// (set) Token: 0x060181B5 RID: 98741 RVA: 0x000CB9DC File Offset: 0x000C9BDC
			public unsafe static Func<int, int> __9__27_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV02.__c.NativeFieldInfoPtr___9__27_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV02.__c.NativeFieldInfoPtr___9__27_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F964 RID: 63844
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F965 RID: 63845
			private static readonly IntPtr NativeFieldInfoPtr___9__26_0;

			// Token: 0x0400F966 RID: 63846
			private static readonly IntPtr NativeFieldInfoPtr___9__26_1;

			// Token: 0x0400F967 RID: 63847
			private static readonly IntPtr NativeFieldInfoPtr___9__26_2;

			// Token: 0x0400F968 RID: 63848
			private static readonly IntPtr NativeFieldInfoPtr___9__26_3;

			// Token: 0x0400F969 RID: 63849
			private static readonly IntPtr NativeFieldInfoPtr___9__26_4;

			// Token: 0x0400F96A RID: 63850
			private static readonly IntPtr NativeFieldInfoPtr___9__26_5;

			// Token: 0x0400F96B RID: 63851
			private static readonly IntPtr NativeFieldInfoPtr___9__27_0;

			// Token: 0x0400F96C RID: 63852
			private static readonly IntPtr NativeFieldInfoPtr___9__27_1;

			// Token: 0x0400F96D RID: 63853
			private static readonly IntPtr NativeFieldInfoPtr___9__27_2;

			// Token: 0x0400F96E RID: 63854
			private static readonly IntPtr NativeFieldInfoPtr___9__27_3;

			// Token: 0x0400F96F RID: 63855
			private static readonly IntPtr NativeFieldInfoPtr___9__27_4;

			// Token: 0x0400F970 RID: 63856
			private static readonly IntPtr NativeFieldInfoPtr___9__27_5;

			// Token: 0x0400F971 RID: 63857
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F972 RID: 63858
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_0_Internal_Int32_Int32_0;

			// Token: 0x0400F973 RID: 63859
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_1_Internal_Int32_Int32_0;

			// Token: 0x0400F974 RID: 63860
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_2_Internal_Int32_Int32_0;

			// Token: 0x0400F975 RID: 63861
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_3_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F976 RID: 63862
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F977 RID: 63863
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_5_Internal_Int32_Int32_0;

			// Token: 0x0400F978 RID: 63864
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_0_Internal_Int32_Int32_0;

			// Token: 0x0400F979 RID: 63865
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_1_Internal_Int32_Int32_0;

			// Token: 0x0400F97A RID: 63866
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_2_Internal_Int32_Int32_0;

			// Token: 0x0400F97B RID: 63867
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_3_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F97C RID: 63868
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F97D RID: 63869
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_5_Internal_Int32_Int32_0;
		}
	}
}
