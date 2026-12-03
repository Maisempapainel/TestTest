using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000ABC RID: 2748
	public class PlayerV05 : VersionedPersistedDataSet<PlayerV04>
	{
		// Token: 0x0600E1BA RID: 57786 RVA: 0x003B6FE8 File Offset: 0x003B51E8
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerV05()
		{
			Il2CppClassPointerStore<PlayerV05>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlayerV05");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr);
			PlayerV05.NativeFieldInfoPtr_Health = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "Health");
			PlayerV05.NativeFieldInfoPtr_Energy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "Energy");
			PlayerV05.NativeFieldInfoPtr_Radiation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "Radiation");
			PlayerV05.NativeFieldInfoPtr_Currency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "Currency");
			PlayerV05.NativeFieldInfoPtr_Keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "Keys");
			PlayerV05.NativeFieldInfoPtr_CurrencyEverCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "CurrencyEverCollected");
			PlayerV05.NativeFieldInfoPtr_GameVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "GameVersion");
			PlayerV05.NativeFieldInfoPtr_PlayerPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "PlayerPos");
			PlayerV05.NativeFieldInfoPtr_PlayerRotEuler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "PlayerRotEuler");
			PlayerV05.NativeFieldInfoPtr_Upgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "Upgrades");
			PlayerV05.NativeFieldInfoPtr_UpgradeComponents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "UpgradeComponents");
			PlayerV05.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "Ammo");
			PlayerV05.NativeFieldInfoPtr_Blueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "Blueprints");
			PlayerV05.NativeFieldInfoPtr_AvailBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "AvailBlueprints");
			PlayerV05.NativeFieldInfoPtr_FavoriteGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "FavoriteGadgets");
			PlayerV05.NativeFieldInfoPtr_ItemCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "ItemCounts");
			PlayerV05.NativeFieldInfoPtr_UnlockedZoneMaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "UnlockedZoneMaps");
			PlayerV05.NativeFieldInfoPtr_EndGameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "EndGameTime");
			PlayerV05.NativeFieldInfoPtr_Decorizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "Decorizer");
			PlayerV05.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "SceneGroup");
			PlayerV05.NativeFieldInfoPtr_ViewedItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "ViewedItems");
			PlayerV05.NativeFieldInfoPtr_ShopData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "ShopData");
			PlayerV05.NativeFieldInfoPtr_UnstableDrainData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "UnstableDrainData");
			PlayerV05.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, 100690338);
			PlayerV05.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, 100690339);
			PlayerV05.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, 100690340);
			PlayerV05.NativeMethodInfoPtr__ctor_Public_Void_PlayerV04_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, 100690341);
			PlayerV05.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, 100690342);
			PlayerV05.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, 100690343);
			PlayerV05.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV04_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, 100690344);
			PlayerV05.NativeMethodInfoPtr_Load_Public_Static_PlayerV05_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, 100690345);
			PlayerV05.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV05_PlayerV05_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, 100690346);
			PlayerV05.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, 100690347);
		}

		// Token: 0x1700481E RID: 18462
		// (get) Token: 0x0600E1BB RID: 57787 RVA: 0x003B72AC File Offset: 0x003B54AC
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280380, XrefRangeEnd = 280382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV05.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700481F RID: 18463
		// (get) Token: 0x0600E1BC RID: 57788 RVA: 0x003B72F0 File Offset: 0x003B54F0
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV05.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E1BD RID: 57789 RVA: 0x003B7338 File Offset: 0x003B5538
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 280414, RefRangeEnd = 280415, XrefRangeStart = 280382, XrefRangeEnd = 280414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV05() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E1BE RID: 57790 RVA: 0x003B7374 File Offset: 0x003B5574
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 280447, RefRangeEnd = 280448, XrefRangeStart = 280415, XrefRangeEnd = 280447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV05(PlayerV04 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.NativeMethodInfoPtr__ctor_Public_Void_PlayerV04_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E1BF RID: 57791 RVA: 0x003B73C0 File Offset: 0x003B55C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280448, XrefRangeEnd = 280569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV05.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E1C0 RID: 57792 RVA: 0x003B7410 File Offset: 0x003B5610
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280569, XrefRangeEnd = 280679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV05.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E1C1 RID: 57793 RVA: 0x003B7460 File Offset: 0x003B5660
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280679, XrefRangeEnd = 280721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlayerV04 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV05.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV04_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E1C2 RID: 57794 RVA: 0x003B74B0 File Offset: 0x003B56B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 280756, RefRangeEnd = 280757, XrefRangeStart = 280721, XrefRangeEnd = 280756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayerV05 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.NativeMethodInfoPtr_Load_Public_Static_PlayerV05_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayerV05>(intPtr3) : null;
		}

		// Token: 0x0600E1C3 RID: 57795 RVA: 0x003B74F4 File Offset: 0x003B56F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 280802, RefRangeEnd = 280803, XrefRangeStart = 280757, XrefRangeEnd = 280802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlayerV05 expected, PlayerV05 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV05_PlayerV05_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E1C4 RID: 57796 RVA: 0x003B753C File Offset: 0x003B573C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280803, XrefRangeEnd = 280804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(List<int> expected, List<int> actual, string property)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E1C5 RID: 57797 RVA: 0x000791CB File Offset: 0x000773CB
		public PlayerV05(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004807 RID: 18439
		// (get) Token: 0x0600E1C6 RID: 57798 RVA: 0x003B7598 File Offset: 0x003B5798
		// (set) Token: 0x0600E1C7 RID: 57799 RVA: 0x000791D4 File Offset: 0x000773D4
		public unsafe int Health
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Health);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Health)) = value;
			}
		}

		// Token: 0x17004808 RID: 18440
		// (get) Token: 0x0600E1C8 RID: 57800 RVA: 0x003B75C0 File Offset: 0x003B57C0
		// (set) Token: 0x0600E1C9 RID: 57801 RVA: 0x000791EF File Offset: 0x000773EF
		public unsafe int Energy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Energy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Energy)) = value;
			}
		}

		// Token: 0x17004809 RID: 18441
		// (get) Token: 0x0600E1CA RID: 57802 RVA: 0x003B75E8 File Offset: 0x003B57E8
		// (set) Token: 0x0600E1CB RID: 57803 RVA: 0x0007920A File Offset: 0x0007740A
		public unsafe int Radiation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Radiation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Radiation)) = value;
			}
		}

		// Token: 0x1700480A RID: 18442
		// (get) Token: 0x0600E1CC RID: 57804 RVA: 0x003B7610 File Offset: 0x003B5810
		// (set) Token: 0x0600E1CD RID: 57805 RVA: 0x00079225 File Offset: 0x00077425
		public unsafe int Currency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Currency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Currency)) = value;
			}
		}

		// Token: 0x1700480B RID: 18443
		// (get) Token: 0x0600E1CE RID: 57806 RVA: 0x003B7638 File Offset: 0x003B5838
		// (set) Token: 0x0600E1CF RID: 57807 RVA: 0x00079240 File Offset: 0x00077440
		public unsafe int Keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Keys);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Keys)) = value;
			}
		}

		// Token: 0x1700480C RID: 18444
		// (get) Token: 0x0600E1D0 RID: 57808 RVA: 0x003B7660 File Offset: 0x003B5860
		// (set) Token: 0x0600E1D1 RID: 57809 RVA: 0x0007925B File Offset: 0x0007745B
		public unsafe int CurrencyEverCollected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_CurrencyEverCollected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_CurrencyEverCollected)) = value;
			}
		}

		// Token: 0x1700480D RID: 18445
		// (get) Token: 0x0600E1D2 RID: 57810 RVA: 0x003B7688 File Offset: 0x003B5888
		// (set) Token: 0x0600E1D3 RID: 57811 RVA: 0x00079276 File Offset: 0x00077476
		public unsafe string GameVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_GameVersion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_GameVersion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700480E RID: 18446
		// (get) Token: 0x0600E1D4 RID: 57812 RVA: 0x003B76B0 File Offset: 0x003B58B0
		// (set) Token: 0x0600E1D5 RID: 57813 RVA: 0x00079295 File Offset: 0x00077495
		public unsafe Vector3V01 PlayerPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_PlayerPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_PlayerPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700480F RID: 18447
		// (get) Token: 0x0600E1D6 RID: 57814 RVA: 0x003B76E0 File Offset: 0x003B58E0
		// (set) Token: 0x0600E1D7 RID: 57815 RVA: 0x000792B4 File Offset: 0x000774B4
		public unsafe Vector3V01 PlayerRotEuler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_PlayerRotEuler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_PlayerRotEuler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004810 RID: 18448
		// (get) Token: 0x0600E1D8 RID: 57816 RVA: 0x003B7710 File Offset: 0x003B5910
		// (set) Token: 0x0600E1D9 RID: 57817 RVA: 0x000792D3 File Offset: 0x000774D3
		public unsafe UpgradesV01 Upgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Upgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Upgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004811 RID: 18449
		// (get) Token: 0x0600E1DA RID: 57818 RVA: 0x003B7740 File Offset: 0x003B5940
		// (set) Token: 0x0600E1DB RID: 57819 RVA: 0x000792F2 File Offset: 0x000774F2
		public unsafe UpgradeComponentsV02 UpgradeComponents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_UpgradeComponents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_UpgradeComponents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004812 RID: 18450
		// (get) Token: 0x0600E1DC RID: 57820 RVA: 0x003B7770 File Offset: 0x003B5970
		// (set) Token: 0x0600E1DD RID: 57821 RVA: 0x00079311 File Offset: 0x00077511
		public unsafe List<AmmoDataV01> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004813 RID: 18451
		// (get) Token: 0x0600E1DE RID: 57822 RVA: 0x003B77A0 File Offset: 0x003B59A0
		// (set) Token: 0x0600E1DF RID: 57823 RVA: 0x00079330 File Offset: 0x00077530
		public unsafe List<int> Blueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Blueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Blueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004814 RID: 18452
		// (get) Token: 0x0600E1E0 RID: 57824 RVA: 0x003B77D0 File Offset: 0x003B59D0
		// (set) Token: 0x0600E1E1 RID: 57825 RVA: 0x0007934F File Offset: 0x0007754F
		public unsafe List<int> AvailBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_AvailBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_AvailBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004815 RID: 18453
		// (get) Token: 0x0600E1E2 RID: 57826 RVA: 0x003B7800 File Offset: 0x003B5A00
		// (set) Token: 0x0600E1E3 RID: 57827 RVA: 0x0007936E File Offset: 0x0007756E
		public unsafe List<int> FavoriteGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_FavoriteGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_FavoriteGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004816 RID: 18454
		// (get) Token: 0x0600E1E4 RID: 57828 RVA: 0x003B7830 File Offset: 0x003B5A30
		// (set) Token: 0x0600E1E5 RID: 57829 RVA: 0x0007938D File Offset: 0x0007758D
		public unsafe Dictionary<int, int> ItemCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_ItemCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_ItemCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004817 RID: 18455
		// (get) Token: 0x0600E1E6 RID: 57830 RVA: 0x003B7860 File Offset: 0x003B5A60
		// (set) Token: 0x0600E1E7 RID: 57831 RVA: 0x000793AC File Offset: 0x000775AC
		public unsafe List<int> UnlockedZoneMaps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_UnlockedZoneMaps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_UnlockedZoneMaps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004818 RID: 18456
		// (get) Token: 0x0600E1E8 RID: 57832 RVA: 0x003B7890 File Offset: 0x003B5A90
		// (set) Token: 0x0600E1E9 RID: 57833 RVA: 0x000793CB File Offset: 0x000775CB
		public Nullable<double> EndGameTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_EndGameTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_EndGameTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17004819 RID: 18457
		// (get) Token: 0x0600E1EA RID: 57834 RVA: 0x003B78C0 File Offset: 0x003B5AC0
		// (set) Token: 0x0600E1EB RID: 57835 RVA: 0x000793F9 File Offset: 0x000775F9
		public unsafe DecorizerV01 Decorizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Decorizer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecorizerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_Decorizer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700481A RID: 18458
		// (get) Token: 0x0600E1EC RID: 57836 RVA: 0x003B78F0 File Offset: 0x003B5AF0
		// (set) Token: 0x0600E1ED RID: 57837 RVA: 0x00079418 File Offset: 0x00077618
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x1700481B RID: 18459
		// (get) Token: 0x0600E1EE RID: 57838 RVA: 0x003B7918 File Offset: 0x003B5B18
		// (set) Token: 0x0600E1EF RID: 57839 RVA: 0x00079433 File Offset: 0x00077633
		public unsafe ViewedItemsV01 ViewedItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_ViewedItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItemsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_ViewedItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700481C RID: 18460
		// (get) Token: 0x0600E1F0 RID: 57840 RVA: 0x003B7948 File Offset: 0x003B5B48
		// (set) Token: 0x0600E1F1 RID: 57841 RVA: 0x00079452 File Offset: 0x00077652
		public unsafe ShopDataV01 ShopData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_ShopData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_ShopData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700481D RID: 18461
		// (get) Token: 0x0600E1F2 RID: 57842 RVA: 0x003B7978 File Offset: 0x003B5B78
		// (set) Token: 0x0600E1F3 RID: 57843 RVA: 0x00079471 File Offset: 0x00077671
		public unsafe UnstableDrainDataV01 UnstableDrainData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_UnstableDrainData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnstableDrainDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV05.NativeFieldInfoPtr_UnstableDrainData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040092CF RID: 37583
		private static readonly IntPtr NativeFieldInfoPtr_Health;

		// Token: 0x040092D0 RID: 37584
		private static readonly IntPtr NativeFieldInfoPtr_Energy;

		// Token: 0x040092D1 RID: 37585
		private static readonly IntPtr NativeFieldInfoPtr_Radiation;

		// Token: 0x040092D2 RID: 37586
		private static readonly IntPtr NativeFieldInfoPtr_Currency;

		// Token: 0x040092D3 RID: 37587
		private static readonly IntPtr NativeFieldInfoPtr_Keys;

		// Token: 0x040092D4 RID: 37588
		private static readonly IntPtr NativeFieldInfoPtr_CurrencyEverCollected;

		// Token: 0x040092D5 RID: 37589
		private static readonly IntPtr NativeFieldInfoPtr_GameVersion;

		// Token: 0x040092D6 RID: 37590
		private static readonly IntPtr NativeFieldInfoPtr_PlayerPos;

		// Token: 0x040092D7 RID: 37591
		private static readonly IntPtr NativeFieldInfoPtr_PlayerRotEuler;

		// Token: 0x040092D8 RID: 37592
		private static readonly IntPtr NativeFieldInfoPtr_Upgrades;

		// Token: 0x040092D9 RID: 37593
		private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponents;

		// Token: 0x040092DA RID: 37594
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x040092DB RID: 37595
		private static readonly IntPtr NativeFieldInfoPtr_Blueprints;

		// Token: 0x040092DC RID: 37596
		private static readonly IntPtr NativeFieldInfoPtr_AvailBlueprints;

		// Token: 0x040092DD RID: 37597
		private static readonly IntPtr NativeFieldInfoPtr_FavoriteGadgets;

		// Token: 0x040092DE RID: 37598
		private static readonly IntPtr NativeFieldInfoPtr_ItemCounts;

		// Token: 0x040092DF RID: 37599
		private static readonly IntPtr NativeFieldInfoPtr_UnlockedZoneMaps;

		// Token: 0x040092E0 RID: 37600
		private static readonly IntPtr NativeFieldInfoPtr_EndGameTime;

		// Token: 0x040092E1 RID: 37601
		private static readonly IntPtr NativeFieldInfoPtr_Decorizer;

		// Token: 0x040092E2 RID: 37602
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x040092E3 RID: 37603
		private static readonly IntPtr NativeFieldInfoPtr_ViewedItems;

		// Token: 0x040092E4 RID: 37604
		private static readonly IntPtr NativeFieldInfoPtr_ShopData;

		// Token: 0x040092E5 RID: 37605
		private static readonly IntPtr NativeFieldInfoPtr_UnstableDrainData;

		// Token: 0x040092E6 RID: 37606
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040092E7 RID: 37607
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040092E8 RID: 37608
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040092E9 RID: 37609
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlayerV04_0;

		// Token: 0x040092EA RID: 37610
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040092EB RID: 37611
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040092EC RID: 37612
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlayerV04_0;

		// Token: 0x040092ED RID: 37613
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlayerV05_BinaryReader_0;

		// Token: 0x040092EE RID: 37614
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV05_PlayerV05_0;

		// Token: 0x040092EF RID: 37615
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_String_0;

		// Token: 0x020016D6 RID: 5846
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlayerV05+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018208 RID: 98824 RVA: 0x005ACE4C File Offset: 0x005AB04C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerV05>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr);
				PlayerV05.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, "<>9");
				PlayerV05.__c.NativeFieldInfoPtr___9__29_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, "<>9__29_0");
				PlayerV05.__c.NativeFieldInfoPtr___9__29_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, "<>9__29_1");
				PlayerV05.__c.NativeFieldInfoPtr___9__29_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, "<>9__29_2");
				PlayerV05.__c.NativeFieldInfoPtr___9__29_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, "<>9__29_3");
				PlayerV05.__c.NativeFieldInfoPtr___9__29_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, "<>9__29_4");
				PlayerV05.__c.NativeFieldInfoPtr___9__29_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, "<>9__29_5");
				PlayerV05.__c.NativeFieldInfoPtr___9__30_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, "<>9__30_0");
				PlayerV05.__c.NativeFieldInfoPtr___9__30_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, "<>9__30_1");
				PlayerV05.__c.NativeFieldInfoPtr___9__30_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, "<>9__30_2");
				PlayerV05.__c.NativeFieldInfoPtr___9__30_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, "<>9__30_3");
				PlayerV05.__c.NativeFieldInfoPtr___9__30_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, "<>9__30_4");
				PlayerV05.__c.NativeFieldInfoPtr___9__30_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, "<>9__30_5");
				PlayerV05.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, 100690349);
				PlayerV05.__c.NativeMethodInfoPtr__LoadData_b__29_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, 100690350);
				PlayerV05.__c.NativeMethodInfoPtr__LoadData_b__29_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, 100690351);
				PlayerV05.__c.NativeMethodInfoPtr__LoadData_b__29_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, 100690352);
				PlayerV05.__c.NativeMethodInfoPtr__LoadData_b__29_3_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, 100690353);
				PlayerV05.__c.NativeMethodInfoPtr__LoadData_b__29_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, 100690354);
				PlayerV05.__c.NativeMethodInfoPtr__LoadData_b__29_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, 100690355);
				PlayerV05.__c.NativeMethodInfoPtr__WriteData_b__30_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, 100690356);
				PlayerV05.__c.NativeMethodInfoPtr__WriteData_b__30_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, 100690357);
				PlayerV05.__c.NativeMethodInfoPtr__WriteData_b__30_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, 100690358);
				PlayerV05.__c.NativeMethodInfoPtr__WriteData_b__30_3_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, 100690359);
				PlayerV05.__c.NativeMethodInfoPtr__WriteData_b__30_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, 100690360);
				PlayerV05.__c.NativeMethodInfoPtr__WriteData_b__30_5_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr, 100690361);
			}

			// Token: 0x06018209 RID: 98825 RVA: 0x005AD080 File Offset: 0x005AB280
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV05.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601820A RID: 98826 RVA: 0x005AD0BC File Offset: 0x005AB2BC
			[CallerCount(0)]
			public unsafe int _LoadData_b__29_0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.__c.NativeMethodInfoPtr__LoadData_b__29_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601820B RID: 98827 RVA: 0x005AD108 File Offset: 0x005AB308
			[CallerCount(0)]
			public unsafe int _LoadData_b__29_1(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.__c.NativeMethodInfoPtr__LoadData_b__29_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601820C RID: 98828 RVA: 0x005AD154 File Offset: 0x005AB354
			[CallerCount(0)]
			public unsafe int _LoadData_b__29_2(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.__c.NativeMethodInfoPtr__LoadData_b__29_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601820D RID: 98829 RVA: 0x005AD1A0 File Offset: 0x005AB3A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__29_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.__c.NativeMethodInfoPtr__LoadData_b__29_3_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601820E RID: 98830 RVA: 0x005AD1F0 File Offset: 0x005AB3F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__29_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.__c.NativeMethodInfoPtr__LoadData_b__29_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601820F RID: 98831 RVA: 0x005AD240 File Offset: 0x005AB440
			[CallerCount(0)]
			public unsafe int _LoadData_b__29_5(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.__c.NativeMethodInfoPtr__LoadData_b__29_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018210 RID: 98832 RVA: 0x005AD28C File Offset: 0x005AB48C
			[CallerCount(0)]
			public unsafe int _WriteData_b__30_0(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.__c.NativeMethodInfoPtr__WriteData_b__30_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018211 RID: 98833 RVA: 0x005AD2D8 File Offset: 0x005AB4D8
			[CallerCount(0)]
			public unsafe int _WriteData_b__30_1(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.__c.NativeMethodInfoPtr__WriteData_b__30_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018212 RID: 98834 RVA: 0x005AD324 File Offset: 0x005AB524
			[CallerCount(0)]
			public unsafe int _WriteData_b__30_2(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.__c.NativeMethodInfoPtr__WriteData_b__30_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018213 RID: 98835 RVA: 0x005AD370 File Offset: 0x005AB570
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_3(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.__c.NativeMethodInfoPtr__WriteData_b__30_3_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018214 RID: 98836 RVA: 0x005AD3C0 File Offset: 0x005AB5C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_4(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.__c.NativeMethodInfoPtr__WriteData_b__30_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018215 RID: 98837 RVA: 0x005AD410 File Offset: 0x005AB610
			[CallerCount(0)]
			public unsafe int _WriteData_b__30_5(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV05.__c.NativeMethodInfoPtr__WriteData_b__30_5_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018216 RID: 98838 RVA: 0x000CBBD4 File Offset: 0x000C9DD4
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B9A RID: 31642
			// (get) Token: 0x06018217 RID: 98839 RVA: 0x005AD45C File Offset: 0x005AB65C
			// (set) Token: 0x06018218 RID: 98840 RVA: 0x000CBBDD File Offset: 0x000C9DDD
			public unsafe static PlayerV05.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV05.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV05.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV05.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B9B RID: 31643
			// (get) Token: 0x06018219 RID: 98841 RVA: 0x005AD484 File Offset: 0x005AB684
			// (set) Token: 0x0601821A RID: 98842 RVA: 0x000CBBEF File Offset: 0x000C9DEF
			public unsafe static Func<int, int> __9__29_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV05.__c.NativeFieldInfoPtr___9__29_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV05.__c.NativeFieldInfoPtr___9__29_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B9C RID: 31644
			// (get) Token: 0x0601821B RID: 98843 RVA: 0x005AD4AC File Offset: 0x005AB6AC
			// (set) Token: 0x0601821C RID: 98844 RVA: 0x000CBC01 File Offset: 0x000C9E01
			public unsafe static Func<int, int> __9__29_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV05.__c.NativeFieldInfoPtr___9__29_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV05.__c.NativeFieldInfoPtr___9__29_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B9D RID: 31645
			// (get) Token: 0x0601821D RID: 98845 RVA: 0x005AD4D4 File Offset: 0x005AB6D4
			// (set) Token: 0x0601821E RID: 98846 RVA: 0x000CBC13 File Offset: 0x000C9E13
			public unsafe static Func<int, int> __9__29_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV05.__c.NativeFieldInfoPtr___9__29_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV05.__c.NativeFieldInfoPtr___9__29_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B9E RID: 31646
			// (get) Token: 0x0601821F RID: 98847 RVA: 0x005AD4FC File Offset: 0x005AB6FC
			// (set) Token: 0x06018220 RID: 98848 RVA: 0x000CBC25 File Offset: 0x000C9E25
			public unsafe static Func<BinaryReader, int> __9__29_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV05.__c.NativeFieldInfoPtr___9__29_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV05.__c.NativeFieldInfoPtr___9__29_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B9F RID: 31647
			// (get) Token: 0x06018221 RID: 98849 RVA: 0x005AD524 File Offset: 0x005AB724
			// (set) Token: 0x06018222 RID: 98850 RVA: 0x000CBC37 File Offset: 0x000C9E37
			public unsafe static Func<BinaryReader, int> __9__29_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV05.__c.NativeFieldInfoPtr___9__29_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV05.__c.NativeFieldInfoPtr___9__29_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BA0 RID: 31648
			// (get) Token: 0x06018223 RID: 98851 RVA: 0x005AD54C File Offset: 0x005AB74C
			// (set) Token: 0x06018224 RID: 98852 RVA: 0x000CBC49 File Offset: 0x000C9E49
			public unsafe static Func<int, int> __9__29_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV05.__c.NativeFieldInfoPtr___9__29_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV05.__c.NativeFieldInfoPtr___9__29_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BA1 RID: 31649
			// (get) Token: 0x06018225 RID: 98853 RVA: 0x005AD574 File Offset: 0x005AB774
			// (set) Token: 0x06018226 RID: 98854 RVA: 0x000CBC5B File Offset: 0x000C9E5B
			public unsafe static Func<int, int> __9__30_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV05.__c.NativeFieldInfoPtr___9__30_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV05.__c.NativeFieldInfoPtr___9__30_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BA2 RID: 31650
			// (get) Token: 0x06018227 RID: 98855 RVA: 0x005AD59C File Offset: 0x005AB79C
			// (set) Token: 0x06018228 RID: 98856 RVA: 0x000CBC6D File Offset: 0x000C9E6D
			public unsafe static Func<int, int> __9__30_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV05.__c.NativeFieldInfoPtr___9__30_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV05.__c.NativeFieldInfoPtr___9__30_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BA3 RID: 31651
			// (get) Token: 0x06018229 RID: 98857 RVA: 0x005AD5C4 File Offset: 0x005AB7C4
			// (set) Token: 0x0601822A RID: 98858 RVA: 0x000CBC7F File Offset: 0x000C9E7F
			public unsafe static Func<int, int> __9__30_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV05.__c.NativeFieldInfoPtr___9__30_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV05.__c.NativeFieldInfoPtr___9__30_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BA4 RID: 31652
			// (get) Token: 0x0601822B RID: 98859 RVA: 0x005AD5EC File Offset: 0x005AB7EC
			// (set) Token: 0x0601822C RID: 98860 RVA: 0x000CBC91 File Offset: 0x000C9E91
			public unsafe static Action<BinaryWriter, int> __9__30_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV05.__c.NativeFieldInfoPtr___9__30_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV05.__c.NativeFieldInfoPtr___9__30_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BA5 RID: 31653
			// (get) Token: 0x0601822D RID: 98861 RVA: 0x005AD614 File Offset: 0x005AB814
			// (set) Token: 0x0601822E RID: 98862 RVA: 0x000CBCA3 File Offset: 0x000C9EA3
			public unsafe static Action<BinaryWriter, int> __9__30_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV05.__c.NativeFieldInfoPtr___9__30_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV05.__c.NativeFieldInfoPtr___9__30_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007BA6 RID: 31654
			// (get) Token: 0x0601822F RID: 98863 RVA: 0x005AD63C File Offset: 0x005AB83C
			// (set) Token: 0x06018230 RID: 98864 RVA: 0x000CBCB5 File Offset: 0x000C9EB5
			public unsafe static Func<int, int> __9__30_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV05.__c.NativeFieldInfoPtr___9__30_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV05.__c.NativeFieldInfoPtr___9__30_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F9B2 RID: 63922
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F9B3 RID: 63923
			private static readonly IntPtr NativeFieldInfoPtr___9__29_0;

			// Token: 0x0400F9B4 RID: 63924
			private static readonly IntPtr NativeFieldInfoPtr___9__29_1;

			// Token: 0x0400F9B5 RID: 63925
			private static readonly IntPtr NativeFieldInfoPtr___9__29_2;

			// Token: 0x0400F9B6 RID: 63926
			private static readonly IntPtr NativeFieldInfoPtr___9__29_3;

			// Token: 0x0400F9B7 RID: 63927
			private static readonly IntPtr NativeFieldInfoPtr___9__29_4;

			// Token: 0x0400F9B8 RID: 63928
			private static readonly IntPtr NativeFieldInfoPtr___9__29_5;

			// Token: 0x0400F9B9 RID: 63929
			private static readonly IntPtr NativeFieldInfoPtr___9__30_0;

			// Token: 0x0400F9BA RID: 63930
			private static readonly IntPtr NativeFieldInfoPtr___9__30_1;

			// Token: 0x0400F9BB RID: 63931
			private static readonly IntPtr NativeFieldInfoPtr___9__30_2;

			// Token: 0x0400F9BC RID: 63932
			private static readonly IntPtr NativeFieldInfoPtr___9__30_3;

			// Token: 0x0400F9BD RID: 63933
			private static readonly IntPtr NativeFieldInfoPtr___9__30_4;

			// Token: 0x0400F9BE RID: 63934
			private static readonly IntPtr NativeFieldInfoPtr___9__30_5;

			// Token: 0x0400F9BF RID: 63935
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F9C0 RID: 63936
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_0_Internal_Int32_Int32_0;

			// Token: 0x0400F9C1 RID: 63937
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_1_Internal_Int32_Int32_0;

			// Token: 0x0400F9C2 RID: 63938
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_2_Internal_Int32_Int32_0;

			// Token: 0x0400F9C3 RID: 63939
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_3_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F9C4 RID: 63940
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F9C5 RID: 63941
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_5_Internal_Int32_Int32_0;

			// Token: 0x0400F9C6 RID: 63942
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_0_Internal_Int32_Int32_0;

			// Token: 0x0400F9C7 RID: 63943
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_1_Internal_Int32_Int32_0;

			// Token: 0x0400F9C8 RID: 63944
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_2_Internal_Int32_Int32_0;

			// Token: 0x0400F9C9 RID: 63945
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_3_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F9CA RID: 63946
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F9CB RID: 63947
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_5_Internal_Int32_Int32_0;
		}
	}
}
