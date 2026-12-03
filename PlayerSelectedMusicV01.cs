using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Audio.Music;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AB7 RID: 2743
	public class PlayerSelectedMusicV01 : PersistedDataSet
	{
		// Token: 0x0600E0D6 RID: 57558 RVA: 0x003B47D8 File Offset: 0x003B29D8
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerSelectedMusicV01()
		{
			Il2CppClassPointerStore<PlayerSelectedMusicV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlayerSelectedMusicV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerSelectedMusicV01>.NativeClassPtr);
			PlayerSelectedMusicV01.NativeFieldInfoPtr__selectedTrackPersistentIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerSelectedMusicV01>.NativeClassPtr, "_selectedTrackPersistentIds");
			PlayerSelectedMusicV01.NativeFieldInfoPtr__playMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerSelectedMusicV01>.NativeClassPtr, "_playMode");
			PlayerSelectedMusicV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSelectedMusicV01>.NativeClassPtr, 100690235);
			PlayerSelectedMusicV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSelectedMusicV01>.NativeClassPtr, 100690236);
			PlayerSelectedMusicV01.NativeMethodInfoPtr_get_SelectedTrackPersistentIds_Public_get_IReadOnlyList_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSelectedMusicV01>.NativeClassPtr, 100690237);
			PlayerSelectedMusicV01.NativeMethodInfoPtr_get_PlayMode_Public_get_PlayerMusicPlayMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSelectedMusicV01>.NativeClassPtr, 100690238);
			PlayerSelectedMusicV01.NativeMethodInfoPtr_set_PlayMode_Public_set_Void_PlayerMusicPlayMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSelectedMusicV01>.NativeClassPtr, 100690239);
			PlayerSelectedMusicV01.NativeMethodInfoPtr_SetTrackPersistentIds_Public_Void_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSelectedMusicV01>.NativeClassPtr, 100690240);
			PlayerSelectedMusicV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSelectedMusicV01>.NativeClassPtr, 100690241);
			PlayerSelectedMusicV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSelectedMusicV01>.NativeClassPtr, 100690242);
			PlayerSelectedMusicV01.NativeMethodInfoPtr_MakeSample_Public_Static_PlayerSelectedMusicV01_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSelectedMusicV01>.NativeClassPtr, 100690243);
			PlayerSelectedMusicV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerSelectedMusicV01_PlayerSelectedMusicV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSelectedMusicV01>.NativeClassPtr, 100690244);
			PlayerSelectedMusicV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerSelectedMusicV01>.NativeClassPtr, 100690245);
		}

		// Token: 0x170047A9 RID: 18345
		// (get) Token: 0x0600E0D7 RID: 57559 RVA: 0x003B490C File Offset: 0x003B2B0C
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278933, XrefRangeEnd = 278935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerSelectedMusicV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170047AA RID: 18346
		// (get) Token: 0x0600E0D8 RID: 57560 RVA: 0x003B4950 File Offset: 0x003B2B50
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerSelectedMusicV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170047AB RID: 18347
		// (get) Token: 0x0600E0D9 RID: 57561 RVA: 0x003B4998 File Offset: 0x003B2B98
		public unsafe IReadOnlyList<int> SelectedTrackPersistentIds
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerSelectedMusicV01.NativeMethodInfoPtr_get_SelectedTrackPersistentIds_Public_get_IReadOnlyList_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<int>>(intPtr3) : null;
			}
		}

		// Token: 0x170047AC RID: 18348
		// (get) Token: 0x0600E0DA RID: 57562 RVA: 0x003B49D8 File Offset: 0x003B2BD8
		// (set) Token: 0x0600E0DB RID: 57563 RVA: 0x003B4A14 File Offset: 0x003B2C14
		public unsafe PlayerMusicPlayMode PlayMode
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 269, RefRangeEnd = 276, XrefRangeStart = 269, XrefRangeEnd = 276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerSelectedMusicV01.NativeMethodInfoPtr_get_PlayMode_Public_get_PlayerMusicPlayMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 68904, RefRangeEnd = 68910, XrefRangeStart = 68904, XrefRangeEnd = 68910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerSelectedMusicV01.NativeMethodInfoPtr_set_PlayMode_Public_set_Void_PlayerMusicPlayMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600E0DC RID: 57564 RVA: 0x003B4A54 File Offset: 0x003B2C54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 278940, RefRangeEnd = 278941, XrefRangeStart = 278935, XrefRangeEnd = 278940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTrackPersistentIds(IEnumerable<int> persistIds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistIds);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerSelectedMusicV01.NativeMethodInfoPtr_SetTrackPersistentIds_Public_Void_IEnumerable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E0DD RID: 57565 RVA: 0x003B4A98 File Offset: 0x003B2C98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278941, XrefRangeEnd = 278946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerSelectedMusicV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E0DE RID: 57566 RVA: 0x003B4AE8 File Offset: 0x003B2CE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278946, XrefRangeEnd = 278961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerSelectedMusicV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E0DF RID: 57567 RVA: 0x003B4B38 File Offset: 0x003B2D38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278961, XrefRangeEnd = 278975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayerSelectedMusicV01 MakeSample([Optional] Il2CppStructArray<int> persistIds)
		{
			if (persistIds == null)
			{
				persistIds = new Il2CppStructArray<int>(0L);
			}
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistIds);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerSelectedMusicV01.NativeMethodInfoPtr_MakeSample_Public_Static_PlayerSelectedMusicV01_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayerSelectedMusicV01>(intPtr3) : null;
		}

		// Token: 0x0600E0E0 RID: 57568 RVA: 0x003B4B8C File Offset: 0x003B2D8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 278996, RefRangeEnd = 278997, XrefRangeStart = 278975, XrefRangeEnd = 278996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlayerSelectedMusicV01 a, PlayerSelectedMusicV01 b)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerSelectedMusicV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerSelectedMusicV01_PlayerSelectedMusicV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E0E1 RID: 57569 RVA: 0x003B4BD4 File Offset: 0x003B2DD4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 279005, RefRangeEnd = 279008, XrefRangeStart = 278997, XrefRangeEnd = 279005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerSelectedMusicV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerSelectedMusicV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerSelectedMusicV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E0E2 RID: 57570 RVA: 0x0007879D File Offset: 0x0007699D
		public static PlayerSelectedMusicV01 MakeSample(params int[] persistIds)
		{
			return PlayerSelectedMusicV01.MakeSample(new Il2CppStructArray<int>(persistIds));
		}

		// Token: 0x0600E0E3 RID: 57571 RVA: 0x000787AA File Offset: 0x000769AA
		public PlayerSelectedMusicV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170047A7 RID: 18343
		// (get) Token: 0x0600E0E4 RID: 57572 RVA: 0x003B4C10 File Offset: 0x003B2E10
		// (set) Token: 0x0600E0E5 RID: 57573 RVA: 0x000787B3 File Offset: 0x000769B3
		public unsafe List<int> _selectedTrackPersistentIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerSelectedMusicV01.NativeFieldInfoPtr__selectedTrackPersistentIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerSelectedMusicV01.NativeFieldInfoPtr__selectedTrackPersistentIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047A8 RID: 18344
		// (get) Token: 0x0600E0E6 RID: 57574 RVA: 0x003B4C40 File Offset: 0x003B2E40
		// (set) Token: 0x0600E0E7 RID: 57575 RVA: 0x000787D2 File Offset: 0x000769D2
		public unsafe PlayerMusicPlayMode _playMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerSelectedMusicV01.NativeFieldInfoPtr__playMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerSelectedMusicV01.NativeFieldInfoPtr__playMode)) = value;
			}
		}

		// Token: 0x0400924A RID: 37450
		private static readonly IntPtr NativeFieldInfoPtr__selectedTrackPersistentIds;

		// Token: 0x0400924B RID: 37451
		private static readonly IntPtr NativeFieldInfoPtr__playMode;

		// Token: 0x0400924C RID: 37452
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400924D RID: 37453
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400924E RID: 37454
		private static readonly IntPtr NativeMethodInfoPtr_get_SelectedTrackPersistentIds_Public_get_IReadOnlyList_1_Int32_0;

		// Token: 0x0400924F RID: 37455
		private static readonly IntPtr NativeMethodInfoPtr_get_PlayMode_Public_get_PlayerMusicPlayMode_0;

		// Token: 0x04009250 RID: 37456
		private static readonly IntPtr NativeMethodInfoPtr_set_PlayMode_Public_set_Void_PlayerMusicPlayMode_0;

		// Token: 0x04009251 RID: 37457
		private static readonly IntPtr NativeMethodInfoPtr_SetTrackPersistentIds_Public_Void_IEnumerable_1_Int32_0;

		// Token: 0x04009252 RID: 37458
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009253 RID: 37459
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009254 RID: 37460
		private static readonly IntPtr NativeMethodInfoPtr_MakeSample_Public_Static_PlayerSelectedMusicV01_Il2CppStructArray_1_Int32_0;

		// Token: 0x04009255 RID: 37461
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlayerSelectedMusicV01_PlayerSelectedMusicV01_0;

		// Token: 0x04009256 RID: 37462
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
