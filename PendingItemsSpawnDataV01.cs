using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AA9 RID: 2729
	public class PendingItemsSpawnDataV01 : PersistedDataSet
	{
		// Token: 0x0600DF0C RID: 57100 RVA: 0x003AEDFC File Offset: 0x003ACFFC
		// Note: this type is marked as 'beforefieldinit'.
		static PendingItemsSpawnDataV01()
		{
			Il2CppClassPointerStore<PendingItemsSpawnDataV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PendingItemsSpawnDataV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PendingItemsSpawnDataV01>.NativeClassPtr);
			PendingItemsSpawnDataV01.NativeFieldInfoPtr_ItemSourcesWithPendingSpawns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PendingItemsSpawnDataV01>.NativeClassPtr, "ItemSourcesWithPendingSpawns");
			PendingItemsSpawnDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01>.NativeClassPtr, 100690003);
			PendingItemsSpawnDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01>.NativeClassPtr, 100690004);
			PendingItemsSpawnDataV01.NativeMethodInfoPtr_RemoveMissingReferenceIds_Public_Void_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01>.NativeClassPtr, 100690005);
			PendingItemsSpawnDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01>.NativeClassPtr, 100690006);
			PendingItemsSpawnDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01>.NativeClassPtr, 100690007);
			PendingItemsSpawnDataV01.NativeMethodInfoPtr_GetSample_Public_Static_PendingItemsSpawnDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01>.NativeClassPtr, 100690008);
			PendingItemsSpawnDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PendingItemsSpawnDataV01_PendingItemsSpawnDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01>.NativeClassPtr, 100690009);
			PendingItemsSpawnDataV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01>.NativeClassPtr, 100690010);
		}

		// Token: 0x17004700 RID: 18176
		// (get) Token: 0x0600DF0D RID: 57101 RVA: 0x003AEEE0 File Offset: 0x003AD0E0
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269923, XrefRangeEnd = 269925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PendingItemsSpawnDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004701 RID: 18177
		// (get) Token: 0x0600DF0E RID: 57102 RVA: 0x003AEF24 File Offset: 0x003AD124
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PendingItemsSpawnDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DF0F RID: 57103 RVA: 0x003AEF6C File Offset: 0x003AD16C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 269948, RefRangeEnd = 269949, XrefRangeStart = 269925, XrefRangeEnd = 269948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveMissingReferenceIds(ILoadReferenceTranslation loadTranslation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(loadTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PendingItemsSpawnDataV01.NativeMethodInfoPtr_RemoveMissingReferenceIds_Public_Void_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF10 RID: 57104 RVA: 0x003AEFB0 File Offset: 0x003AD1B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269949, XrefRangeEnd = 269970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PendingItemsSpawnDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF11 RID: 57105 RVA: 0x003AF000 File Offset: 0x003AD200
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269970, XrefRangeEnd = 269980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PendingItemsSpawnDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF12 RID: 57106 RVA: 0x003AF050 File Offset: 0x003AD250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269980, XrefRangeEnd = 270003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PendingItemsSpawnDataV01 GetSample()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PendingItemsSpawnDataV01.NativeMethodInfoPtr_GetSample_Public_Static_PendingItemsSpawnDataV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PendingItemsSpawnDataV01>(intPtr3) : null;
		}

		// Token: 0x0600DF13 RID: 57107 RVA: 0x003AF084 File Offset: 0x003AD284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270003, XrefRangeEnd = 270017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PendingItemsSpawnDataV01 first, PendingItemsSpawnDataV01 second)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PendingItemsSpawnDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PendingItemsSpawnDataV01_PendingItemsSpawnDataV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF14 RID: 57108 RVA: 0x003AF0CC File Offset: 0x003AD2CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 270025, RefRangeEnd = 270027, XrefRangeStart = 270017, XrefRangeEnd = 270025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PendingItemsSpawnDataV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PendingItemsSpawnDataV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PendingItemsSpawnDataV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF15 RID: 57109 RVA: 0x00077689 File Offset: 0x00075889
		public PendingItemsSpawnDataV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170046FF RID: 18175
		// (get) Token: 0x0600DF16 RID: 57110 RVA: 0x003AF108 File Offset: 0x003AD308
		// (set) Token: 0x0600DF17 RID: 57111 RVA: 0x00077692 File Offset: 0x00075892
		public unsafe List<PendingItemsSpawnDataV01.PendingSpawnSource> ItemSourcesWithPendingSpawns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PendingItemsSpawnDataV01.NativeFieldInfoPtr_ItemSourcesWithPendingSpawns);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PendingItemsSpawnDataV01.PendingSpawnSource>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PendingItemsSpawnDataV01.NativeFieldInfoPtr_ItemSourcesWithPendingSpawns), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009131 RID: 37169
		private static readonly IntPtr NativeFieldInfoPtr_ItemSourcesWithPendingSpawns;

		// Token: 0x04009132 RID: 37170
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009133 RID: 37171
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009134 RID: 37172
		private static readonly IntPtr NativeMethodInfoPtr_RemoveMissingReferenceIds_Public_Void_ILoadReferenceTranslation_0;

		// Token: 0x04009135 RID: 37173
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009136 RID: 37174
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009137 RID: 37175
		private static readonly IntPtr NativeMethodInfoPtr_GetSample_Public_Static_PendingItemsSpawnDataV01_0;

		// Token: 0x04009138 RID: 37176
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PendingItemsSpawnDataV01_PendingItemsSpawnDataV01_0;

		// Token: 0x04009139 RID: 37177
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020016A5 RID: 5797
		public class PendingSpawnSource : Object
		{
			// Token: 0x06018030 RID: 98352 RVA: 0x005A6BD8 File Offset: 0x005A4DD8
			// Note: this type is marked as 'beforefieldinit'.
			static PendingSpawnSource()
			{
				Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnSource>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PendingItemsSpawnDataV01>.NativeClassPtr, "PendingSpawnSource");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnSource>.NativeClassPtr);
				PendingItemsSpawnDataV01.PendingSpawnSource.NativeFieldInfoPtr_SourceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnSource>.NativeClassPtr, "SourceId");
				PendingItemsSpawnDataV01.PendingSpawnSource.NativeFieldInfoPtr_PendingItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnSource>.NativeClassPtr, "PendingItems");
				PendingItemsSpawnDataV01.PendingSpawnSource.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnSource>.NativeClassPtr, 100690011);
				PendingItemsSpawnDataV01.PendingSpawnSource.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnSource>.NativeClassPtr, 100690012);
				PendingItemsSpawnDataV01.PendingSpawnSource.NativeMethodInfoPtr_MakeEmpty_Public_Static_PendingSpawnSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnSource>.NativeClassPtr, 100690013);
				PendingItemsSpawnDataV01.PendingSpawnSource.NativeMethodInfoPtr_Load_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnSource>.NativeClassPtr, 100690014);
				PendingItemsSpawnDataV01.PendingSpawnSource.NativeMethodInfoPtr_Write_Public_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnSource>.NativeClassPtr, 100690015);
				PendingItemsSpawnDataV01.PendingSpawnSource.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PendingSpawnSource_PendingSpawnSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnSource>.NativeClassPtr, 100690016);
				PendingItemsSpawnDataV01.PendingSpawnSource.NativeMethodInfoPtr_GetSample_Public_Static_PendingSpawnSource_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnSource>.NativeClassPtr, 100690017);
			}

			// Token: 0x06018031 RID: 98353 RVA: 0x005A6CB8 File Offset: 0x005A4EB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269831, XrefRangeEnd = 269839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PendingSpawnSource() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnSource>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PendingItemsSpawnDataV01.PendingSpawnSource.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018032 RID: 98354 RVA: 0x005A6CF4 File Offset: 0x005A4EF4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 269848, RefRangeEnd = 269850, XrefRangeStart = 269839, XrefRangeEnd = 269848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PendingSpawnSource(string sourceId) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnSource>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PendingItemsSpawnDataV01.PendingSpawnSource.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018033 RID: 98355 RVA: 0x005A6D40 File Offset: 0x005A4F40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269850, XrefRangeEnd = 269861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static PendingItemsSpawnDataV01.PendingSpawnSource MakeEmpty()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PendingItemsSpawnDataV01.PendingSpawnSource.NativeMethodInfoPtr_MakeEmpty_Public_Static_PendingSpawnSource_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PendingItemsSpawnDataV01.PendingSpawnSource>(intPtr3) : null;
			}

			// Token: 0x06018034 RID: 98356 RVA: 0x005A6D74 File Offset: 0x005A4F74
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 269872, RefRangeEnd = 269873, XrefRangeStart = 269861, XrefRangeEnd = 269872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Load(BinaryReader reader)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PendingItemsSpawnDataV01.PendingSpawnSource.NativeMethodInfoPtr_Load_Public_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018035 RID: 98357 RVA: 0x005A6DB8 File Offset: 0x005A4FB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269873, XrefRangeEnd = 269878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Write(BinaryWriter writer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PendingItemsSpawnDataV01.PendingSpawnSource.NativeMethodInfoPtr_Write_Public_Void_BinaryWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018036 RID: 98358 RVA: 0x005A6DFC File Offset: 0x005A4FFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269878, XrefRangeEnd = 269885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void AssertAreEqual(PendingItemsSpawnDataV01.PendingSpawnSource first, PendingItemsSpawnDataV01.PendingSpawnSource second)
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PendingItemsSpawnDataV01.PendingSpawnSource.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PendingSpawnSource_PendingSpawnSource_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018037 RID: 98359 RVA: 0x005A6E44 File Offset: 0x005A5044
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 269919, RefRangeEnd = 269921, XrefRangeStart = 269885, XrefRangeEnd = 269919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static PendingItemsSpawnDataV01.PendingSpawnSource GetSample(string sourceId)
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PendingItemsSpawnDataV01.PendingSpawnSource.NativeMethodInfoPtr_GetSample_Public_Static_PendingSpawnSource_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PendingItemsSpawnDataV01.PendingSpawnSource>(intPtr3) : null;
			}

			// Token: 0x06018038 RID: 98360 RVA: 0x000CB0BC File Offset: 0x000C92BC
			public PendingSpawnSource(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B1B RID: 31515
			// (get) Token: 0x06018039 RID: 98361 RVA: 0x005A6E88 File Offset: 0x005A5088
			// (set) Token: 0x0601803A RID: 98362 RVA: 0x000CB0C5 File Offset: 0x000C92C5
			public unsafe string SourceId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PendingItemsSpawnDataV01.PendingSpawnSource.NativeFieldInfoPtr_SourceId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PendingItemsSpawnDataV01.PendingSpawnSource.NativeFieldInfoPtr_SourceId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17007B1C RID: 31516
			// (get) Token: 0x0601803B RID: 98363 RVA: 0x005A6EB0 File Offset: 0x005A50B0
			// (set) Token: 0x0601803C RID: 98364 RVA: 0x000CB0E4 File Offset: 0x000C92E4
			public unsafe List<PendingItemsSpawnDataV01.PendingSpawnItem> PendingItems
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PendingItemsSpawnDataV01.PendingSpawnSource.NativeFieldInfoPtr_PendingItems);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PendingItemsSpawnDataV01.PendingSpawnItem>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PendingItemsSpawnDataV01.PendingSpawnSource.NativeFieldInfoPtr_PendingItems), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F892 RID: 63634
			private static readonly IntPtr NativeFieldInfoPtr_SourceId;

			// Token: 0x0400F893 RID: 63635
			private static readonly IntPtr NativeFieldInfoPtr_PendingItems;

			// Token: 0x0400F894 RID: 63636
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

			// Token: 0x0400F895 RID: 63637
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

			// Token: 0x0400F896 RID: 63638
			private static readonly IntPtr NativeMethodInfoPtr_MakeEmpty_Public_Static_PendingSpawnSource_0;

			// Token: 0x0400F897 RID: 63639
			private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Void_BinaryReader_0;

			// Token: 0x0400F898 RID: 63640
			private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Void_BinaryWriter_0;

			// Token: 0x0400F899 RID: 63641
			private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PendingSpawnSource_PendingSpawnSource_0;

			// Token: 0x0400F89A RID: 63642
			private static readonly IntPtr NativeMethodInfoPtr_GetSample_Public_Static_PendingSpawnSource_String_0;
		}

		// Token: 0x020016A6 RID: 5798
		public sealed class PendingSpawnItem : ValueType
		{
			// Token: 0x0601803D RID: 98365 RVA: 0x005A6EE0 File Offset: 0x005A50E0
			// Note: this type is marked as 'beforefieldinit'.
			static PendingSpawnItem()
			{
				Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PendingItemsSpawnDataV01>.NativeClassPtr, "PendingSpawnItem");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnItem>.NativeClassPtr);
				PendingItemsSpawnDataV01.PendingSpawnItem.NativeFieldInfoPtr_ReferenceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnItem>.NativeClassPtr, "ReferenceId");
				PendingItemsSpawnDataV01.PendingSpawnItem.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnItem>.NativeClassPtr, "Count");
				PendingItemsSpawnDataV01.PendingSpawnItem.NativeMethodInfoPtr_Load_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnItem>.NativeClassPtr, 100690018);
				PendingItemsSpawnDataV01.PendingSpawnItem.NativeMethodInfoPtr_Write_Public_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnItem>.NativeClassPtr, 100690019);
				PendingItemsSpawnDataV01.PendingSpawnItem.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_byref_PendingSpawnItem_byref_PendingSpawnItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnItem>.NativeClassPtr, 100690020);
			}

			// Token: 0x0601803E RID: 98366 RVA: 0x005A6F70 File Offset: 0x005A5170
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269921, XrefRangeEnd = 269922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Load(BinaryReader reader)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PendingItemsSpawnDataV01.PendingSpawnItem.NativeMethodInfoPtr_Load_Public_Void_BinaryReader_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601803F RID: 98367 RVA: 0x005A6FB8 File Offset: 0x005A51B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269922, XrefRangeEnd = 269923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Write(BinaryWriter writer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PendingItemsSpawnDataV01.PendingSpawnItem.NativeMethodInfoPtr_Write_Public_Void_BinaryWriter_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018040 RID: 98368 RVA: 0x005A7000 File Offset: 0x005A5200
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void AssertAreEqual([In] ref PendingItemsSpawnDataV01.PendingSpawnItem first, [In] ref PendingItemsSpawnDataV01.PendingSpawnItem second)
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(first));
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(second));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PendingItemsSpawnDataV01.PendingSpawnItem.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_byref_PendingSpawnItem_byref_PendingSpawnItem_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018041 RID: 98369 RVA: 0x000CB103 File Offset: 0x000C9303
			public PendingSpawnItem(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06018042 RID: 98370 RVA: 0x000CB10C File Offset: 0x000C930C
			public PendingSpawnItem() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PendingItemsSpawnDataV01.PendingSpawnItem>.NativeClassPtr))
			{
			}

			// Token: 0x17007B1D RID: 31517
			// (get) Token: 0x06018043 RID: 98371 RVA: 0x005A7054 File Offset: 0x005A5254
			// (set) Token: 0x06018044 RID: 98372 RVA: 0x000CB11E File Offset: 0x000C931E
			public unsafe string ReferenceId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PendingItemsSpawnDataV01.PendingSpawnItem.NativeFieldInfoPtr_ReferenceId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PendingItemsSpawnDataV01.PendingSpawnItem.NativeFieldInfoPtr_ReferenceId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17007B1E RID: 31518
			// (get) Token: 0x06018045 RID: 98373 RVA: 0x005A707C File Offset: 0x005A527C
			// (set) Token: 0x06018046 RID: 98374 RVA: 0x000CB13D File Offset: 0x000C933D
			public unsafe int Count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PendingItemsSpawnDataV01.PendingSpawnItem.NativeFieldInfoPtr_Count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PendingItemsSpawnDataV01.PendingSpawnItem.NativeFieldInfoPtr_Count)) = value;
				}
			}

			// Token: 0x0400F89B RID: 63643
			private static readonly IntPtr NativeFieldInfoPtr_ReferenceId;

			// Token: 0x0400F89C RID: 63644
			private static readonly IntPtr NativeFieldInfoPtr_Count;

			// Token: 0x0400F89D RID: 63645
			private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Void_BinaryReader_0;

			// Token: 0x0400F89E RID: 63646
			private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Void_BinaryWriter_0;

			// Token: 0x0400F89F RID: 63647
			private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_byref_PendingSpawnItem_byref_PendingSpawnItem_0;
		}
	}
}
