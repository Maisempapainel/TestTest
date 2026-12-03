using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AE9 RID: 2793
	public class StabilizingFieldSpawnerV01 : PersistedDataSet
	{
		// Token: 0x0600E5C2 RID: 58818 RVA: 0x003C3C74 File Offset: 0x003C1E74
		// Note: this type is marked as 'beforefieldinit'.
		static StabilizingFieldSpawnerV01()
		{
			Il2CppClassPointerStore<StabilizingFieldSpawnerV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "StabilizingFieldSpawnerV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StabilizingFieldSpawnerV01>.NativeClassPtr);
			StabilizingFieldSpawnerV01.NativeFieldInfoPtr_Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StabilizingFieldSpawnerV01>.NativeClassPtr, "Id");
			StabilizingFieldSpawnerV01.NativeFieldInfoPtr_NextTriggerTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StabilizingFieldSpawnerV01>.NativeClassPtr, "NextTriggerTime");
			StabilizingFieldSpawnerV01.NativeFieldInfoPtr_DespawnAtWorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StabilizingFieldSpawnerV01>.NativeClassPtr, "DespawnAtWorldTime");
			StabilizingFieldSpawnerV01.NativeFieldInfoPtr_HasSpawned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StabilizingFieldSpawnerV01>.NativeClassPtr, "HasSpawned");
			StabilizingFieldSpawnerV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerV01>.NativeClassPtr, 100690919);
			StabilizingFieldSpawnerV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerV01>.NativeClassPtr, 100690920);
			StabilizingFieldSpawnerV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerV01>.NativeClassPtr, 100690921);
			StabilizingFieldSpawnerV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerV01>.NativeClassPtr, 100690922);
			StabilizingFieldSpawnerV01.NativeMethodInfoPtr_Load_Public_Static_StabilizingFieldSpawnerV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerV01>.NativeClassPtr, 100690923);
			StabilizingFieldSpawnerV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_StabilizingFieldSpawnerV01_StabilizingFieldSpawnerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerV01>.NativeClassPtr, 100690924);
			StabilizingFieldSpawnerV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StabilizingFieldSpawnerV01>.NativeClassPtr, 100690925);
		}

		// Token: 0x1700498C RID: 18828
		// (get) Token: 0x0600E5C3 RID: 58819 RVA: 0x003C3D80 File Offset: 0x003C1F80
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287948, XrefRangeEnd = 287950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StabilizingFieldSpawnerV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700498D RID: 18829
		// (get) Token: 0x0600E5C4 RID: 58820 RVA: 0x003C3DC4 File Offset: 0x003C1FC4
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StabilizingFieldSpawnerV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E5C5 RID: 58821 RVA: 0x003C3E0C File Offset: 0x003C200C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287950, XrefRangeEnd = 287951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StabilizingFieldSpawnerV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5C6 RID: 58822 RVA: 0x003C3E5C File Offset: 0x003C205C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287951, XrefRangeEnd = 287952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StabilizingFieldSpawnerV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5C7 RID: 58823 RVA: 0x003C3EAC File Offset: 0x003C20AC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 287957, RefRangeEnd = 287962, XrefRangeStart = 287952, XrefRangeEnd = 287957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StabilizingFieldSpawnerV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StabilizingFieldSpawnerV01.NativeMethodInfoPtr_Load_Public_Static_StabilizingFieldSpawnerV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StabilizingFieldSpawnerV01>(intPtr3) : null;
		}

		// Token: 0x0600E5C8 RID: 58824 RVA: 0x003C3EF0 File Offset: 0x003C20F0
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(StabilizingFieldSpawnerV01 expected, StabilizingFieldSpawnerV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StabilizingFieldSpawnerV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_StabilizingFieldSpawnerV01_StabilizingFieldSpawnerV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5C9 RID: 58825 RVA: 0x003C3F38 File Offset: 0x003C2138
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StabilizingFieldSpawnerV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StabilizingFieldSpawnerV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StabilizingFieldSpawnerV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5CA RID: 58826 RVA: 0x0007B807 File Offset: 0x00079A07
		public StabilizingFieldSpawnerV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004988 RID: 18824
		// (get) Token: 0x0600E5CB RID: 58827 RVA: 0x003C3F74 File Offset: 0x003C2174
		// (set) Token: 0x0600E5CC RID: 58828 RVA: 0x0007B810 File Offset: 0x00079A10
		public unsafe string Id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerV01.NativeFieldInfoPtr_Id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerV01.NativeFieldInfoPtr_Id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004989 RID: 18825
		// (get) Token: 0x0600E5CD RID: 58829 RVA: 0x003C3F9C File Offset: 0x003C219C
		// (set) Token: 0x0600E5CE RID: 58830 RVA: 0x0007B82F File Offset: 0x00079A2F
		public unsafe double NextTriggerTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerV01.NativeFieldInfoPtr_NextTriggerTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerV01.NativeFieldInfoPtr_NextTriggerTime)) = value;
			}
		}

		// Token: 0x1700498A RID: 18826
		// (get) Token: 0x0600E5CF RID: 58831 RVA: 0x003C3FC4 File Offset: 0x003C21C4
		// (set) Token: 0x0600E5D0 RID: 58832 RVA: 0x0007B84A File Offset: 0x00079A4A
		public unsafe double DespawnAtWorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerV01.NativeFieldInfoPtr_DespawnAtWorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerV01.NativeFieldInfoPtr_DespawnAtWorldTime)) = value;
			}
		}

		// Token: 0x1700498B RID: 18827
		// (get) Token: 0x0600E5D1 RID: 58833 RVA: 0x003C3FEC File Offset: 0x003C21EC
		// (set) Token: 0x0600E5D2 RID: 58834 RVA: 0x0007B865 File Offset: 0x00079A65
		public unsafe bool HasSpawned
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerV01.NativeFieldInfoPtr_HasSpawned);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StabilizingFieldSpawnerV01.NativeFieldInfoPtr_HasSpawned)) = value;
			}
		}

		// Token: 0x0400954B RID: 38219
		private static readonly IntPtr NativeFieldInfoPtr_Id;

		// Token: 0x0400954C RID: 38220
		private static readonly IntPtr NativeFieldInfoPtr_NextTriggerTime;

		// Token: 0x0400954D RID: 38221
		private static readonly IntPtr NativeFieldInfoPtr_DespawnAtWorldTime;

		// Token: 0x0400954E RID: 38222
		private static readonly IntPtr NativeFieldInfoPtr_HasSpawned;

		// Token: 0x0400954F RID: 38223
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009550 RID: 38224
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009551 RID: 38225
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009552 RID: 38226
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009553 RID: 38227
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_StabilizingFieldSpawnerV01_BinaryReader_0;

		// Token: 0x04009554 RID: 38228
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_StabilizingFieldSpawnerV01_StabilizingFieldSpawnerV01_0;

		// Token: 0x04009555 RID: 38229
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
