using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Event;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000430 RID: 1072
	public class EventTrigger : MonoBehaviour
	{
		// Token: 0x06005D49 RID: 23881 RVA: 0x002070D8 File Offset: 0x002052D8
		// Note: this type is marked as 'beforefieldinit'.
		static EventTrigger()
		{
			Il2CppClassPointerStore<EventTrigger>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "EventTrigger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventTrigger>.NativeClassPtr);
			EventTrigger.NativeFieldInfoPtr__eventId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventTrigger>.NativeClassPtr, "_eventId");
			EventTrigger.NativeFieldInfoPtr__eventProducer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventTrigger>.NativeClassPtr, "_eventProducer");
			EventTrigger.NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventTrigger>.NativeClassPtr, 100675393);
			EventTrigger.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventTrigger>.NativeClassPtr, 100675394);
		}

		// Token: 0x06005D4A RID: 23882 RVA: 0x00207158 File Offset: 0x00205358
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139276, XrefRangeEnd = 139280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerEnter(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventTrigger.NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D4B RID: 23883 RVA: 0x0020719C File Offset: 0x0020539C
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventTrigger() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventTrigger>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventTrigger.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D4C RID: 23884 RVA: 0x00032C18 File Offset: 0x00030E18
		public EventTrigger(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001DF5 RID: 7669
		// (get) Token: 0x06005D4D RID: 23885 RVA: 0x002071D8 File Offset: 0x002053D8
		// (set) Token: 0x06005D4E RID: 23886 RVA: 0x00032C21 File Offset: 0x00030E21
		public unsafe string _eventId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventTrigger.NativeFieldInfoPtr__eventId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventTrigger.NativeFieldInfoPtr__eventId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001DF6 RID: 7670
		// (get) Token: 0x06005D4F RID: 23887 RVA: 0x00207200 File Offset: 0x00205400
		// (set) Token: 0x06005D50 RID: 23888 RVA: 0x00032C40 File Offset: 0x00030E40
		public unsafe StringEventProducer _eventProducer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventTrigger.NativeFieldInfoPtr__eventProducer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventTrigger.NativeFieldInfoPtr__eventProducer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003D11 RID: 15633
		private static readonly IntPtr NativeFieldInfoPtr__eventId;

		// Token: 0x04003D12 RID: 15634
		private static readonly IntPtr NativeFieldInfoPtr__eventProducer;

		// Token: 0x04003D13 RID: 15635
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0;

		// Token: 0x04003D14 RID: 15636
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
