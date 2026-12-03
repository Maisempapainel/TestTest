using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A83 RID: 2691
	public class EventRecordEntryV01 : PersistedDataSet
	{
		// Token: 0x0600DAB4 RID: 55988 RVA: 0x003A14DC File Offset: 0x0039F6DC
		// Note: this type is marked as 'beforefieldinit'.
		static EventRecordEntryV01()
		{
			Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "EventRecordEntryV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr);
			EventRecordEntryV01.NativeFieldInfoPtr_EventKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr, "EventKey");
			EventRecordEntryV01.NativeFieldInfoPtr_DataKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr, "DataKey");
			EventRecordEntryV01.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr, "Count");
			EventRecordEntryV01.NativeFieldInfoPtr_CreatedGameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr, "CreatedGameTime");
			EventRecordEntryV01.NativeFieldInfoPtr_UpdatedGameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr, "UpdatedGameTime");
			EventRecordEntryV01.NativeFieldInfoPtr_CreatedRealTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr, "CreatedRealTime");
			EventRecordEntryV01.NativeFieldInfoPtr_UpdatedRealTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr, "UpdatedRealTime");
			EventRecordEntryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr, 100689623);
			EventRecordEntryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr, 100689624);
			EventRecordEntryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr, 100689625);
			EventRecordEntryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr, 100689626);
			EventRecordEntryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_EventRecordEntryV01_EventRecordEntryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr, 100689627);
			EventRecordEntryV01.NativeMethodInfoPtr_GetSample_Public_Static_EventRecordEntryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr, 100689628);
			EventRecordEntryV01.NativeMethodInfoPtr_GetSampleGameEvent_Public_Static_IGameEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr, 100689629);
			EventRecordEntryV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr, 100689630);
		}

		// Token: 0x17004557 RID: 17751
		// (get) Token: 0x0600DAB5 RID: 55989 RVA: 0x003A1638 File Offset: 0x0039F838
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263419, XrefRangeEnd = 263421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventRecordEntryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004558 RID: 17752
		// (get) Token: 0x0600DAB6 RID: 55990 RVA: 0x003A167C File Offset: 0x0039F87C
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventRecordEntryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DAB7 RID: 55991 RVA: 0x003A16C4 File Offset: 0x0039F8C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263421, XrefRangeEnd = 263423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventRecordEntryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DAB8 RID: 55992 RVA: 0x003A1714 File Offset: 0x0039F914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263423, XrefRangeEnd = 263424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventRecordEntryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DAB9 RID: 55993 RVA: 0x003A1764 File Offset: 0x0039F964
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(EventRecordEntryV01 expected, EventRecordEntryV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventRecordEntryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_EventRecordEntryV01_EventRecordEntryV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DABA RID: 55994 RVA: 0x003A17AC File Offset: 0x0039F9AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263424, XrefRangeEnd = 263436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EventRecordEntryV01 GetSample()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventRecordEntryV01.NativeMethodInfoPtr_GetSample_Public_Static_EventRecordEntryV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventRecordEntryV01>(intPtr3) : null;
		}

		// Token: 0x0600DABB RID: 55995 RVA: 0x003A17E0 File Offset: 0x0039F9E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263436, XrefRangeEnd = 263444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IGameEvent GetSampleGameEvent()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventRecordEntryV01.NativeMethodInfoPtr_GetSampleGameEvent_Public_Static_IGameEvent_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IGameEvent>(intPtr3) : null;
		}

		// Token: 0x0600DABC RID: 55996 RVA: 0x003A1814 File Offset: 0x0039FA14
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventRecordEntryV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventRecordEntryV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventRecordEntryV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DABD RID: 55997 RVA: 0x00074B60 File Offset: 0x00072D60
		public EventRecordEntryV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004550 RID: 17744
		// (get) Token: 0x0600DABE RID: 55998 RVA: 0x003A1850 File Offset: 0x0039FA50
		// (set) Token: 0x0600DABF RID: 55999 RVA: 0x00074B69 File Offset: 0x00072D69
		public unsafe string EventKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventRecordEntryV01.NativeFieldInfoPtr_EventKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventRecordEntryV01.NativeFieldInfoPtr_EventKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004551 RID: 17745
		// (get) Token: 0x0600DAC0 RID: 56000 RVA: 0x003A1878 File Offset: 0x0039FA78
		// (set) Token: 0x0600DAC1 RID: 56001 RVA: 0x00074B88 File Offset: 0x00072D88
		public unsafe string DataKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventRecordEntryV01.NativeFieldInfoPtr_DataKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventRecordEntryV01.NativeFieldInfoPtr_DataKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004552 RID: 17746
		// (get) Token: 0x0600DAC2 RID: 56002 RVA: 0x003A18A0 File Offset: 0x0039FAA0
		// (set) Token: 0x0600DAC3 RID: 56003 RVA: 0x00074BA7 File Offset: 0x00072DA7
		public unsafe int Count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventRecordEntryV01.NativeFieldInfoPtr_Count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventRecordEntryV01.NativeFieldInfoPtr_Count)) = value;
			}
		}

		// Token: 0x17004553 RID: 17747
		// (get) Token: 0x0600DAC4 RID: 56004 RVA: 0x003A18C8 File Offset: 0x0039FAC8
		// (set) Token: 0x0600DAC5 RID: 56005 RVA: 0x00074BC2 File Offset: 0x00072DC2
		public unsafe double CreatedGameTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventRecordEntryV01.NativeFieldInfoPtr_CreatedGameTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventRecordEntryV01.NativeFieldInfoPtr_CreatedGameTime)) = value;
			}
		}

		// Token: 0x17004554 RID: 17748
		// (get) Token: 0x0600DAC6 RID: 56006 RVA: 0x003A18F0 File Offset: 0x0039FAF0
		// (set) Token: 0x0600DAC7 RID: 56007 RVA: 0x00074BDD File Offset: 0x00072DDD
		public unsafe double UpdatedGameTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventRecordEntryV01.NativeFieldInfoPtr_UpdatedGameTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventRecordEntryV01.NativeFieldInfoPtr_UpdatedGameTime)) = value;
			}
		}

		// Token: 0x17004555 RID: 17749
		// (get) Token: 0x0600DAC8 RID: 56008 RVA: 0x003A1918 File Offset: 0x0039FB18
		// (set) Token: 0x0600DAC9 RID: 56009 RVA: 0x00074BF8 File Offset: 0x00072DF8
		public unsafe long CreatedRealTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventRecordEntryV01.NativeFieldInfoPtr_CreatedRealTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventRecordEntryV01.NativeFieldInfoPtr_CreatedRealTime)) = value;
			}
		}

		// Token: 0x17004556 RID: 17750
		// (get) Token: 0x0600DACA RID: 56010 RVA: 0x003A1940 File Offset: 0x0039FB40
		// (set) Token: 0x0600DACB RID: 56011 RVA: 0x00074C13 File Offset: 0x00072E13
		public unsafe long UpdatedRealTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventRecordEntryV01.NativeFieldInfoPtr_UpdatedRealTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventRecordEntryV01.NativeFieldInfoPtr_UpdatedRealTime)) = value;
			}
		}

		// Token: 0x04008E89 RID: 36489
		private static readonly IntPtr NativeFieldInfoPtr_EventKey;

		// Token: 0x04008E8A RID: 36490
		private static readonly IntPtr NativeFieldInfoPtr_DataKey;

		// Token: 0x04008E8B RID: 36491
		private static readonly IntPtr NativeFieldInfoPtr_Count;

		// Token: 0x04008E8C RID: 36492
		private static readonly IntPtr NativeFieldInfoPtr_CreatedGameTime;

		// Token: 0x04008E8D RID: 36493
		private static readonly IntPtr NativeFieldInfoPtr_UpdatedGameTime;

		// Token: 0x04008E8E RID: 36494
		private static readonly IntPtr NativeFieldInfoPtr_CreatedRealTime;

		// Token: 0x04008E8F RID: 36495
		private static readonly IntPtr NativeFieldInfoPtr_UpdatedRealTime;

		// Token: 0x04008E90 RID: 36496
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008E91 RID: 36497
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008E92 RID: 36498
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008E93 RID: 36499
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008E94 RID: 36500
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_EventRecordEntryV01_EventRecordEntryV01_0;

		// Token: 0x04008E95 RID: 36501
		private static readonly IntPtr NativeMethodInfoPtr_GetSample_Public_Static_EventRecordEntryV01_0;

		// Token: 0x04008E96 RID: 36502
		private static readonly IntPtr NativeMethodInfoPtr_GetSampleGameEvent_Public_Static_IGameEvent_0;

		// Token: 0x04008E97 RID: 36503
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
