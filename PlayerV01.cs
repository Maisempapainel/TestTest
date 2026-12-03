using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AB8 RID: 2744
	public class PlayerV01 : PersistedDataSet
	{
		// Token: 0x0600E0E8 RID: 57576 RVA: 0x003B4C68 File Offset: 0x003B2E68
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerV01()
		{
			Il2CppClassPointerStore<PlayerV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlayerV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr);
			PlayerV01.NativeFieldInfoPtr_Health = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "Health");
			PlayerV01.NativeFieldInfoPtr_Energy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "Energy");
			PlayerV01.NativeFieldInfoPtr_Radiation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "Radiation");
			PlayerV01.NativeFieldInfoPtr_Currency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "Currency");
			PlayerV01.NativeFieldInfoPtr_Keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "Keys");
			PlayerV01.NativeFieldInfoPtr_CurrencyEverCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "CurrencyEverCollected");
			PlayerV01.NativeFieldInfoPtr_GameVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "GameVersion");
			PlayerV01.NativeFieldInfoPtr_PlayerPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "PlayerPos");
			PlayerV01.NativeFieldInfoPtr_PlayerRotEuler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "PlayerRotEuler");
			PlayerV01.NativeFieldInfoPtr_Upgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "Upgrades");
			PlayerV01.NativeFieldInfoPtr_UpgradeComponents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "UpgradeComponents");
			PlayerV01.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "Ammo");
			PlayerV01.NativeFieldInfoPtr_Blueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "Blueprints");
			PlayerV01.NativeFieldInfoPtr_AvailBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "AvailBlueprints");
			PlayerV01.NativeFieldInfoPtr_ItemCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "ItemCounts");
			PlayerV01.NativeFieldInfoPtr_UnlockedZoneMaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "UnlockedZoneMaps");
			PlayerV01.NativeFieldInfoPtr_EndGameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "EndGameTime");
			PlayerV01.NativeFieldInfoPtr_Decorizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "Decorizer");
			PlayerV01.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "SceneGroup");
			PlayerV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, 100690246);
			PlayerV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, 100690247);
			PlayerV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, 100690248);
			PlayerV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, 100690249);
			PlayerV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, 100690250);
			PlayerV01.NativeMethodInfoPtr_Load_Public_Static_PlayerV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, 100690251);
			PlayerV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV01_PlayerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, 100690252);
			PlayerV01.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, 100690253);
		}

		// Token: 0x170047C0 RID: 18368
		// (get) Token: 0x0600E0E9 RID: 57577 RVA: 0x003B4EB4 File Offset: 0x003B30B4
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279008, XrefRangeEnd = 279010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170047C1 RID: 18369
		// (get) Token: 0x0600E0EA RID: 57578 RVA: 0x003B4EF8 File Offset: 0x003B30F8
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E0EB RID: 57579 RVA: 0x003B4F40 File Offset: 0x003B3140
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 279025, RefRangeEnd = 279029, XrefRangeStart = 279010, XrefRangeEnd = 279025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E0EC RID: 57580 RVA: 0x003B4F7C File Offset: 0x003B317C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279029, XrefRangeEnd = 279134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E0ED RID: 57581 RVA: 0x003B4FCC File Offset: 0x003B31CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279134, XrefRangeEnd = 279226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E0EE RID: 57582 RVA: 0x003B501C File Offset: 0x003B321C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 279244, RefRangeEnd = 279248, XrefRangeStart = 279226, XrefRangeEnd = 279244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayerV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV01.NativeMethodInfoPtr_Load_Public_Static_PlayerV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayerV01>(intPtr3) : null;
		}

		// Token: 0x0600E0EF RID: 57583 RVA: 0x003B5060 File Offset: 0x003B3260
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 279284, RefRangeEnd = 279288, XrefRangeStart = 279248, XrefRangeEnd = 279284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlayerV01 expected, PlayerV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV01_PlayerV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E0F0 RID: 57584 RVA: 0x003B50A8 File Offset: 0x003B32A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279288, XrefRangeEnd = 279289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(List<int> expected, List<int> actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV01.NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E0F1 RID: 57585 RVA: 0x000787ED File Offset: 0x000769ED
		public PlayerV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170047AD RID: 18349
		// (get) Token: 0x0600E0F2 RID: 57586 RVA: 0x003B50F0 File Offset: 0x003B32F0
		// (set) Token: 0x0600E0F3 RID: 57587 RVA: 0x000787F6 File Offset: 0x000769F6
		public unsafe int Health
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Health);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Health)) = value;
			}
		}

		// Token: 0x170047AE RID: 18350
		// (get) Token: 0x0600E0F4 RID: 57588 RVA: 0x003B5118 File Offset: 0x003B3318
		// (set) Token: 0x0600E0F5 RID: 57589 RVA: 0x00078811 File Offset: 0x00076A11
		public unsafe int Energy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Energy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Energy)) = value;
			}
		}

		// Token: 0x170047AF RID: 18351
		// (get) Token: 0x0600E0F6 RID: 57590 RVA: 0x003B5140 File Offset: 0x003B3340
		// (set) Token: 0x0600E0F7 RID: 57591 RVA: 0x0007882C File Offset: 0x00076A2C
		public unsafe int Radiation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Radiation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Radiation)) = value;
			}
		}

		// Token: 0x170047B0 RID: 18352
		// (get) Token: 0x0600E0F8 RID: 57592 RVA: 0x003B5168 File Offset: 0x003B3368
		// (set) Token: 0x0600E0F9 RID: 57593 RVA: 0x00078847 File Offset: 0x00076A47
		public unsafe int Currency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Currency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Currency)) = value;
			}
		}

		// Token: 0x170047B1 RID: 18353
		// (get) Token: 0x0600E0FA RID: 57594 RVA: 0x003B5190 File Offset: 0x003B3390
		// (set) Token: 0x0600E0FB RID: 57595 RVA: 0x00078862 File Offset: 0x00076A62
		public unsafe int Keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Keys);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Keys)) = value;
			}
		}

		// Token: 0x170047B2 RID: 18354
		// (get) Token: 0x0600E0FC RID: 57596 RVA: 0x003B51B8 File Offset: 0x003B33B8
		// (set) Token: 0x0600E0FD RID: 57597 RVA: 0x0007887D File Offset: 0x00076A7D
		public unsafe int CurrencyEverCollected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_CurrencyEverCollected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_CurrencyEverCollected)) = value;
			}
		}

		// Token: 0x170047B3 RID: 18355
		// (get) Token: 0x0600E0FE RID: 57598 RVA: 0x003B51E0 File Offset: 0x003B33E0
		// (set) Token: 0x0600E0FF RID: 57599 RVA: 0x00078898 File Offset: 0x00076A98
		public unsafe string GameVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_GameVersion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_GameVersion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170047B4 RID: 18356
		// (get) Token: 0x0600E100 RID: 57600 RVA: 0x003B5208 File Offset: 0x003B3408
		// (set) Token: 0x0600E101 RID: 57601 RVA: 0x000788B7 File Offset: 0x00076AB7
		public unsafe Vector3V01 PlayerPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_PlayerPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_PlayerPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047B5 RID: 18357
		// (get) Token: 0x0600E102 RID: 57602 RVA: 0x003B5238 File Offset: 0x003B3438
		// (set) Token: 0x0600E103 RID: 57603 RVA: 0x000788D6 File Offset: 0x00076AD6
		public unsafe Vector3V01 PlayerRotEuler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_PlayerRotEuler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_PlayerRotEuler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047B6 RID: 18358
		// (get) Token: 0x0600E104 RID: 57604 RVA: 0x003B5268 File Offset: 0x003B3468
		// (set) Token: 0x0600E105 RID: 57605 RVA: 0x000788F5 File Offset: 0x00076AF5
		public unsafe UpgradesV01 Upgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Upgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradesV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Upgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047B7 RID: 18359
		// (get) Token: 0x0600E106 RID: 57606 RVA: 0x003B5298 File Offset: 0x003B3498
		// (set) Token: 0x0600E107 RID: 57607 RVA: 0x00078914 File Offset: 0x00076B14
		public unsafe UpgradeComponentsV02 UpgradeComponents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_UpgradeComponents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_UpgradeComponents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047B8 RID: 18360
		// (get) Token: 0x0600E108 RID: 57608 RVA: 0x003B52C8 File Offset: 0x003B34C8
		// (set) Token: 0x0600E109 RID: 57609 RVA: 0x00078933 File Offset: 0x00076B33
		public unsafe List<AmmoDataV01> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047B9 RID: 18361
		// (get) Token: 0x0600E10A RID: 57610 RVA: 0x003B52F8 File Offset: 0x003B34F8
		// (set) Token: 0x0600E10B RID: 57611 RVA: 0x00078952 File Offset: 0x00076B52
		public unsafe List<int> Blueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Blueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Blueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047BA RID: 18362
		// (get) Token: 0x0600E10C RID: 57612 RVA: 0x003B5328 File Offset: 0x003B3528
		// (set) Token: 0x0600E10D RID: 57613 RVA: 0x00078971 File Offset: 0x00076B71
		public unsafe List<int> AvailBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_AvailBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_AvailBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047BB RID: 18363
		// (get) Token: 0x0600E10E RID: 57614 RVA: 0x003B5358 File Offset: 0x003B3558
		// (set) Token: 0x0600E10F RID: 57615 RVA: 0x00078990 File Offset: 0x00076B90
		public unsafe Dictionary<int, int> ItemCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_ItemCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_ItemCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047BC RID: 18364
		// (get) Token: 0x0600E110 RID: 57616 RVA: 0x003B5388 File Offset: 0x003B3588
		// (set) Token: 0x0600E111 RID: 57617 RVA: 0x000789AF File Offset: 0x00076BAF
		public unsafe List<int> UnlockedZoneMaps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_UnlockedZoneMaps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_UnlockedZoneMaps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047BD RID: 18365
		// (get) Token: 0x0600E112 RID: 57618 RVA: 0x003B53B8 File Offset: 0x003B35B8
		// (set) Token: 0x0600E113 RID: 57619 RVA: 0x000789CE File Offset: 0x00076BCE
		public Nullable<double> EndGameTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_EndGameTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_EndGameTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170047BE RID: 18366
		// (get) Token: 0x0600E114 RID: 57620 RVA: 0x003B53E8 File Offset: 0x003B35E8
		// (set) Token: 0x0600E115 RID: 57621 RVA: 0x000789FC File Offset: 0x00076BFC
		public unsafe DecorizerV01 Decorizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Decorizer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecorizerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_Decorizer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047BF RID: 18367
		// (get) Token: 0x0600E116 RID: 57622 RVA: 0x003B5418 File Offset: 0x003B3618
		// (set) Token: 0x0600E117 RID: 57623 RVA: 0x00078A1B File Offset: 0x00076C1B
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerV01.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x04009257 RID: 37463
		private static readonly IntPtr NativeFieldInfoPtr_Health;

		// Token: 0x04009258 RID: 37464
		private static readonly IntPtr NativeFieldInfoPtr_Energy;

		// Token: 0x04009259 RID: 37465
		private static readonly IntPtr NativeFieldInfoPtr_Radiation;

		// Token: 0x0400925A RID: 37466
		private static readonly IntPtr NativeFieldInfoPtr_Currency;

		// Token: 0x0400925B RID: 37467
		private static readonly IntPtr NativeFieldInfoPtr_Keys;

		// Token: 0x0400925C RID: 37468
		private static readonly IntPtr NativeFieldInfoPtr_CurrencyEverCollected;

		// Token: 0x0400925D RID: 37469
		private static readonly IntPtr NativeFieldInfoPtr_GameVersion;

		// Token: 0x0400925E RID: 37470
		private static readonly IntPtr NativeFieldInfoPtr_PlayerPos;

		// Token: 0x0400925F RID: 37471
		private static readonly IntPtr NativeFieldInfoPtr_PlayerRotEuler;

		// Token: 0x04009260 RID: 37472
		private static readonly IntPtr NativeFieldInfoPtr_Upgrades;

		// Token: 0x04009261 RID: 37473
		private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponents;

		// Token: 0x04009262 RID: 37474
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x04009263 RID: 37475
		private static readonly IntPtr NativeFieldInfoPtr_Blueprints;

		// Token: 0x04009264 RID: 37476
		private static readonly IntPtr NativeFieldInfoPtr_AvailBlueprints;

		// Token: 0x04009265 RID: 37477
		private static readonly IntPtr NativeFieldInfoPtr_ItemCounts;

		// Token: 0x04009266 RID: 37478
		private static readonly IntPtr NativeFieldInfoPtr_UnlockedZoneMaps;

		// Token: 0x04009267 RID: 37479
		private static readonly IntPtr NativeFieldInfoPtr_EndGameTime;

		// Token: 0x04009268 RID: 37480
		private static readonly IntPtr NativeFieldInfoPtr_Decorizer;

		// Token: 0x04009269 RID: 37481
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x0400926A RID: 37482
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400926B RID: 37483
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400926C RID: 37484
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400926D RID: 37485
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400926E RID: 37486
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400926F RID: 37487
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlayerV01_BinaryReader_0;

		// Token: 0x04009270 RID: 37488
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerV01_PlayerV01_0;

		// Token: 0x04009271 RID: 37489
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Private_Static_Void_List_1_Int32_List_1_Int32_0;

		// Token: 0x020016D2 RID: 5842
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlayerV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601816A RID: 98666 RVA: 0x005AAF24 File Offset: 0x005A9124
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr);
				PlayerV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, "<>9");
				PlayerV01.__c.NativeFieldInfoPtr___9__24_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, "<>9__24_0");
				PlayerV01.__c.NativeFieldInfoPtr___9__24_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, "<>9__24_1");
				PlayerV01.__c.NativeFieldInfoPtr___9__24_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, "<>9__24_2");
				PlayerV01.__c.NativeFieldInfoPtr___9__24_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, "<>9__24_3");
				PlayerV01.__c.NativeFieldInfoPtr___9__24_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, "<>9__24_4");
				PlayerV01.__c.NativeFieldInfoPtr___9__25_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, "<>9__25_0");
				PlayerV01.__c.NativeFieldInfoPtr___9__25_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, "<>9__25_1");
				PlayerV01.__c.NativeFieldInfoPtr___9__25_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, "<>9__25_2");
				PlayerV01.__c.NativeFieldInfoPtr___9__25_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, "<>9__25_3");
				PlayerV01.__c.NativeFieldInfoPtr___9__25_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, "<>9__25_4");
				PlayerV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, 100690255);
				PlayerV01.__c.NativeMethodInfoPtr__LoadData_b__24_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, 100690256);
				PlayerV01.__c.NativeMethodInfoPtr__LoadData_b__24_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, 100690257);
				PlayerV01.__c.NativeMethodInfoPtr__LoadData_b__24_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, 100690258);
				PlayerV01.__c.NativeMethodInfoPtr__LoadData_b__24_3_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, 100690259);
				PlayerV01.__c.NativeMethodInfoPtr__LoadData_b__24_4_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, 100690260);
				PlayerV01.__c.NativeMethodInfoPtr__WriteData_b__25_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, 100690261);
				PlayerV01.__c.NativeMethodInfoPtr__WriteData_b__25_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, 100690262);
				PlayerV01.__c.NativeMethodInfoPtr__WriteData_b__25_2_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, 100690263);
				PlayerV01.__c.NativeMethodInfoPtr__WriteData_b__25_3_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, 100690264);
				PlayerV01.__c.NativeMethodInfoPtr__WriteData_b__25_4_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr, 100690265);
			}

			// Token: 0x0601816B RID: 98667 RVA: 0x005AB108 File Offset: 0x005A9308
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601816C RID: 98668 RVA: 0x005AB144 File Offset: 0x005A9344
			[CallerCount(0)]
			public unsafe int _LoadData_b__24_0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV01.__c.NativeMethodInfoPtr__LoadData_b__24_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601816D RID: 98669 RVA: 0x005AB190 File Offset: 0x005A9390
			[CallerCount(0)]
			public unsafe int _LoadData_b__24_1(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV01.__c.NativeMethodInfoPtr__LoadData_b__24_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601816E RID: 98670 RVA: 0x005AB1DC File Offset: 0x005A93DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__24_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV01.__c.NativeMethodInfoPtr__LoadData_b__24_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601816F RID: 98671 RVA: 0x005AB22C File Offset: 0x005A942C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__24_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV01.__c.NativeMethodInfoPtr__LoadData_b__24_3_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018170 RID: 98672 RVA: 0x005AB27C File Offset: 0x005A947C
			[CallerCount(0)]
			public unsafe int _LoadData_b__24_4(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV01.__c.NativeMethodInfoPtr__LoadData_b__24_4_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018171 RID: 98673 RVA: 0x005AB2C8 File Offset: 0x005A94C8
			[CallerCount(0)]
			public unsafe int _WriteData_b__25_0(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV01.__c.NativeMethodInfoPtr__WriteData_b__25_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018172 RID: 98674 RVA: 0x005AB314 File Offset: 0x005A9514
			[CallerCount(0)]
			public unsafe int _WriteData_b__25_1(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV01.__c.NativeMethodInfoPtr__WriteData_b__25_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018173 RID: 98675 RVA: 0x005AB360 File Offset: 0x005A9560
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__25_2(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV01.__c.NativeMethodInfoPtr__WriteData_b__25_2_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018174 RID: 98676 RVA: 0x005AB3B0 File Offset: 0x005A95B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__25_3(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV01.__c.NativeMethodInfoPtr__WriteData_b__25_3_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018175 RID: 98677 RVA: 0x005AB400 File Offset: 0x005A9600
			[CallerCount(0)]
			public unsafe int _WriteData_b__25_4(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerV01.__c.NativeMethodInfoPtr__WriteData_b__25_4_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018176 RID: 98678 RVA: 0x000CB82C File Offset: 0x000C9A2C
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B68 RID: 31592
			// (get) Token: 0x06018177 RID: 98679 RVA: 0x005AB44C File Offset: 0x005A964C
			// (set) Token: 0x06018178 RID: 98680 RVA: 0x000CB835 File Offset: 0x000C9A35
			public unsafe static PlayerV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B69 RID: 31593
			// (get) Token: 0x06018179 RID: 98681 RVA: 0x005AB474 File Offset: 0x005A9674
			// (set) Token: 0x0601817A RID: 98682 RVA: 0x000CB847 File Offset: 0x000C9A47
			public unsafe static Func<int, int> __9__24_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV01.__c.NativeFieldInfoPtr___9__24_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV01.__c.NativeFieldInfoPtr___9__24_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B6A RID: 31594
			// (get) Token: 0x0601817B RID: 98683 RVA: 0x005AB49C File Offset: 0x005A969C
			// (set) Token: 0x0601817C RID: 98684 RVA: 0x000CB859 File Offset: 0x000C9A59
			public unsafe static Func<int, int> __9__24_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV01.__c.NativeFieldInfoPtr___9__24_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV01.__c.NativeFieldInfoPtr___9__24_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B6B RID: 31595
			// (get) Token: 0x0601817D RID: 98685 RVA: 0x005AB4C4 File Offset: 0x005A96C4
			// (set) Token: 0x0601817E RID: 98686 RVA: 0x000CB86B File Offset: 0x000C9A6B
			public unsafe static Func<BinaryReader, int> __9__24_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV01.__c.NativeFieldInfoPtr___9__24_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV01.__c.NativeFieldInfoPtr___9__24_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B6C RID: 31596
			// (get) Token: 0x0601817F RID: 98687 RVA: 0x005AB4EC File Offset: 0x005A96EC
			// (set) Token: 0x06018180 RID: 98688 RVA: 0x000CB87D File Offset: 0x000C9A7D
			public unsafe static Func<BinaryReader, int> __9__24_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV01.__c.NativeFieldInfoPtr___9__24_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV01.__c.NativeFieldInfoPtr___9__24_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B6D RID: 31597
			// (get) Token: 0x06018181 RID: 98689 RVA: 0x005AB514 File Offset: 0x005A9714
			// (set) Token: 0x06018182 RID: 98690 RVA: 0x000CB88F File Offset: 0x000C9A8F
			public unsafe static Func<int, int> __9__24_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV01.__c.NativeFieldInfoPtr___9__24_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV01.__c.NativeFieldInfoPtr___9__24_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B6E RID: 31598
			// (get) Token: 0x06018183 RID: 98691 RVA: 0x005AB53C File Offset: 0x005A973C
			// (set) Token: 0x06018184 RID: 98692 RVA: 0x000CB8A1 File Offset: 0x000C9AA1
			public unsafe static Func<int, int> __9__25_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV01.__c.NativeFieldInfoPtr___9__25_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV01.__c.NativeFieldInfoPtr___9__25_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B6F RID: 31599
			// (get) Token: 0x06018185 RID: 98693 RVA: 0x005AB564 File Offset: 0x005A9764
			// (set) Token: 0x06018186 RID: 98694 RVA: 0x000CB8B3 File Offset: 0x000C9AB3
			public unsafe static Func<int, int> __9__25_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV01.__c.NativeFieldInfoPtr___9__25_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV01.__c.NativeFieldInfoPtr___9__25_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B70 RID: 31600
			// (get) Token: 0x06018187 RID: 98695 RVA: 0x005AB58C File Offset: 0x005A978C
			// (set) Token: 0x06018188 RID: 98696 RVA: 0x000CB8C5 File Offset: 0x000C9AC5
			public unsafe static Action<BinaryWriter, int> __9__25_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV01.__c.NativeFieldInfoPtr___9__25_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV01.__c.NativeFieldInfoPtr___9__25_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B71 RID: 31601
			// (get) Token: 0x06018189 RID: 98697 RVA: 0x005AB5B4 File Offset: 0x005A97B4
			// (set) Token: 0x0601818A RID: 98698 RVA: 0x000CB8D7 File Offset: 0x000C9AD7
			public unsafe static Action<BinaryWriter, int> __9__25_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV01.__c.NativeFieldInfoPtr___9__25_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV01.__c.NativeFieldInfoPtr___9__25_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B72 RID: 31602
			// (get) Token: 0x0601818B RID: 98699 RVA: 0x005AB5DC File Offset: 0x005A97DC
			// (set) Token: 0x0601818C RID: 98700 RVA: 0x000CB8E9 File Offset: 0x000C9AE9
			public unsafe static Func<int, int> __9__25_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerV01.__c.NativeFieldInfoPtr___9__25_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerV01.__c.NativeFieldInfoPtr___9__25_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F94E RID: 63822
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F94F RID: 63823
			private static readonly IntPtr NativeFieldInfoPtr___9__24_0;

			// Token: 0x0400F950 RID: 63824
			private static readonly IntPtr NativeFieldInfoPtr___9__24_1;

			// Token: 0x0400F951 RID: 63825
			private static readonly IntPtr NativeFieldInfoPtr___9__24_2;

			// Token: 0x0400F952 RID: 63826
			private static readonly IntPtr NativeFieldInfoPtr___9__24_3;

			// Token: 0x0400F953 RID: 63827
			private static readonly IntPtr NativeFieldInfoPtr___9__24_4;

			// Token: 0x0400F954 RID: 63828
			private static readonly IntPtr NativeFieldInfoPtr___9__25_0;

			// Token: 0x0400F955 RID: 63829
			private static readonly IntPtr NativeFieldInfoPtr___9__25_1;

			// Token: 0x0400F956 RID: 63830
			private static readonly IntPtr NativeFieldInfoPtr___9__25_2;

			// Token: 0x0400F957 RID: 63831
			private static readonly IntPtr NativeFieldInfoPtr___9__25_3;

			// Token: 0x0400F958 RID: 63832
			private static readonly IntPtr NativeFieldInfoPtr___9__25_4;

			// Token: 0x0400F959 RID: 63833
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F95A RID: 63834
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__24_0_Internal_Int32_Int32_0;

			// Token: 0x0400F95B RID: 63835
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__24_1_Internal_Int32_Int32_0;

			// Token: 0x0400F95C RID: 63836
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__24_2_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F95D RID: 63837
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__24_3_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F95E RID: 63838
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__24_4_Internal_Int32_Int32_0;

			// Token: 0x0400F95F RID: 63839
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__25_0_Internal_Int32_Int32_0;

			// Token: 0x0400F960 RID: 63840
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__25_1_Internal_Int32_Int32_0;

			// Token: 0x0400F961 RID: 63841
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__25_2_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F962 RID: 63842
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__25_3_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F963 RID: 63843
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__25_4_Internal_Int32_Int32_0;
		}
	}
}
