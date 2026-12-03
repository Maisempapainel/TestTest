using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A84 RID: 2692
	public class EventRecordV01 : PersistedDataSet
	{
		// Token: 0x0600DACC RID: 56012 RVA: 0x003A1968 File Offset: 0x0039FB68
		// Note: this type is marked as 'beforefieldinit'.
		static EventRecordV01()
		{
			Il2CppClassPointerStore<EventRecordV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "EventRecordV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventRecordV01>.NativeClassPtr);
			EventRecordV01.NativeFieldInfoPtr_Entries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventRecordV01>.NativeClassPtr, "Entries");
			EventRecordV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventRecordV01>.NativeClassPtr, 100689631);
			EventRecordV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventRecordV01>.NativeClassPtr, 100689632);
			EventRecordV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventRecordV01>.NativeClassPtr, 100689633);
			EventRecordV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventRecordV01>.NativeClassPtr, 100689634);
			EventRecordV01.NativeMethodInfoPtr_Load_Public_Static_EventRecordV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventRecordV01>.NativeClassPtr, 100689635);
			EventRecordV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_EventRecordV01_EventRecordV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventRecordV01>.NativeClassPtr, 100689636);
			EventRecordV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventRecordV01>.NativeClassPtr, 100689637);
		}

		// Token: 0x1700455A RID: 17754
		// (get) Token: 0x0600DACD RID: 56013 RVA: 0x003A1A38 File Offset: 0x0039FC38
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263444, XrefRangeEnd = 263446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventRecordV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700455B RID: 17755
		// (get) Token: 0x0600DACE RID: 56014 RVA: 0x003A1A7C File Offset: 0x0039FC7C
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventRecordV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DACF RID: 56015 RVA: 0x003A1AC4 File Offset: 0x0039FCC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263446, XrefRangeEnd = 263450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventRecordV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DAD0 RID: 56016 RVA: 0x003A1B14 File Offset: 0x0039FD14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263450, XrefRangeEnd = 263453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventRecordV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DAD1 RID: 56017 RVA: 0x003A1B64 File Offset: 0x0039FD64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 263458, RefRangeEnd = 263460, XrefRangeStart = 263453, XrefRangeEnd = 263458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EventRecordV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventRecordV01.NativeMethodInfoPtr_Load_Public_Static_EventRecordV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventRecordV01>(intPtr3) : null;
		}

		// Token: 0x0600DAD2 RID: 56018 RVA: 0x003A1BA8 File Offset: 0x0039FDA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 263467, RefRangeEnd = 263469, XrefRangeStart = 263460, XrefRangeEnd = 263467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(EventRecordV01 expected, EventRecordV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventRecordV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_EventRecordV01_EventRecordV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DAD3 RID: 56019 RVA: 0x003A1BF0 File Offset: 0x0039FDF0
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 263477, RefRangeEnd = 263498, XrefRangeStart = 263469, XrefRangeEnd = 263477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventRecordV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventRecordV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventRecordV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DAD4 RID: 56020 RVA: 0x00074C2E File Offset: 0x00072E2E
		public EventRecordV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004559 RID: 17753
		// (get) Token: 0x0600DAD5 RID: 56021 RVA: 0x003A1C2C File Offset: 0x0039FE2C
		// (set) Token: 0x0600DAD6 RID: 56022 RVA: 0x00074C37 File Offset: 0x00072E37
		public unsafe List<EventRecordEntryV01> Entries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventRecordV01.NativeFieldInfoPtr_Entries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<EventRecordEntryV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventRecordV01.NativeFieldInfoPtr_Entries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008E98 RID: 36504
		private static readonly IntPtr NativeFieldInfoPtr_Entries;

		// Token: 0x04008E99 RID: 36505
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008E9A RID: 36506
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008E9B RID: 36507
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008E9C RID: 36508
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008E9D RID: 36509
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_EventRecordV01_BinaryReader_0;

		// Token: 0x04008E9E RID: 36510
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_EventRecordV01_EventRecordV01_0;

		// Token: 0x04008E9F RID: 36511
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
