using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Collections;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Drone.Productivity
{
	// Token: 0x02000C44 RID: 3140
	public class EventStore : Object
	{
		// Token: 0x06010220 RID: 66080 RVA: 0x00420D18 File Offset: 0x0041EF18
		// Note: this type is marked as 'beforefieldinit'.
		static EventStore()
		{
			Il2CppClassPointerStore<EventStore>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone.Productivity", "EventStore");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventStore>.NativeClassPtr);
			EventStore.NativeFieldInfoPtr_DEFAULT_CAPACITY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventStore>.NativeClassPtr, "DEFAULT_CAPACITY");
			EventStore.NativeFieldInfoPtr__events = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventStore>.NativeClassPtr, "_events");
			EventStore.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventStore>.NativeClassPtr, 100695090);
			EventStore.NativeMethodInfoPtr_RecordEvent_Public_Virtual_Final_New_Void_IEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventStore>.NativeClassPtr, 100695091);
			EventStore.NativeMethodInfoPtr_TryConsumeEvents_Public_Virtual_Final_New_Boolean_IList_1_IEvent_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventStore>.NativeClassPtr, 100695092);
			EventStore.NativeMethodInfoPtr_Push_Public_Void_List_1_DroneProductivityEventV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventStore>.NativeClassPtr, 100695093);
			EventStore.NativeMethodInfoPtr_Pull_Public_Void_List_1_DroneProductivityEventV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventStore>.NativeClassPtr, 100695094);
		}

		// Token: 0x06010221 RID: 66081 RVA: 0x00420DD4 File Offset: 0x0041EFD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 325719, RefRangeEnd = 325721, XrefRangeStart = 325711, XrefRangeEnd = 325719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventStore(int capacity = 1000) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventStore>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref capacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventStore.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010222 RID: 66082 RVA: 0x00420E1C File Offset: 0x0041F01C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325721, XrefRangeEnd = 325725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RecordEvent(IEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventStore.NativeMethodInfoPtr_RecordEvent_Public_Virtual_Final_New_Void_IEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010223 RID: 66083 RVA: 0x00420E60 File Offset: 0x0041F060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325725, XrefRangeEnd = 325729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool TryConsumeEvents(IList<IEvent> list, int maxEvents = 2147483647)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxEvents;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventStore.NativeMethodInfoPtr_TryConsumeEvents_Public_Virtual_Final_New_Boolean_IList_1_IEvent_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010224 RID: 66084 RVA: 0x00420EBC File Offset: 0x0041F0BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325758, RefRangeEnd = 325759, XrefRangeStart = 325729, XrefRangeEnd = 325758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(List<DroneProductivityEventV01> persistenceEvents, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistenceEvents);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventStore.NativeMethodInfoPtr_Push_Public_Void_List_1_DroneProductivityEventV01_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010225 RID: 66085 RVA: 0x00420F10 File Offset: 0x0041F110
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325790, RefRangeEnd = 325791, XrefRangeStart = 325759, XrefRangeEnd = 325790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(List<DroneProductivityEventV01> persistenceEvents, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistenceEvents);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventStore.NativeMethodInfoPtr_Pull_Public_Void_List_1_DroneProductivityEventV01_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010226 RID: 66086 RVA: 0x0008A9DB File Offset: 0x00088BDB
		public EventStore(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700537B RID: 21371
		// (get) Token: 0x06010227 RID: 66087 RVA: 0x00420F64 File Offset: 0x0041F164
		// (set) Token: 0x06010228 RID: 66088 RVA: 0x0008A9E4 File Offset: 0x00088BE4
		public unsafe static int DEFAULT_CAPACITY
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(EventStore.NativeFieldInfoPtr_DEFAULT_CAPACITY, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventStore.NativeFieldInfoPtr_DEFAULT_CAPACITY, (void*)(&value));
			}
		}

		// Token: 0x1700537C RID: 21372
		// (get) Token: 0x06010229 RID: 66089 RVA: 0x00420F80 File Offset: 0x0041F180
		// (set) Token: 0x0601022A RID: 66090 RVA: 0x0008A9F2 File Offset: 0x00088BF2
		public unsafe RingBuffer<IEvent> _events
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventStore.NativeFieldInfoPtr__events);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RingBuffer<IEvent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventStore.NativeFieldInfoPtr__events), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A797 RID: 42903
		private static readonly IntPtr NativeFieldInfoPtr_DEFAULT_CAPACITY;

		// Token: 0x0400A798 RID: 42904
		private static readonly IntPtr NativeFieldInfoPtr__events;

		// Token: 0x0400A799 RID: 42905
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400A79A RID: 42906
		private static readonly IntPtr NativeMethodInfoPtr_RecordEvent_Public_Virtual_Final_New_Void_IEvent_0;

		// Token: 0x0400A79B RID: 42907
		private static readonly IntPtr NativeMethodInfoPtr_TryConsumeEvents_Public_Virtual_Final_New_Boolean_IList_1_IEvent_Int32_0;

		// Token: 0x0400A79C RID: 42908
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_List_1_DroneProductivityEventV01_ILoadReferenceTranslation_0;

		// Token: 0x0400A79D RID: 42909
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_List_1_DroneProductivityEventV01_ISaveReferenceTranslation_0;
	}
}
