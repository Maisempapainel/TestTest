using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.UI;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200042F RID: 1071
	public class EventFiringInteractable : BaseUIInteractable
	{
		// Token: 0x06005D41 RID: 23873 RVA: 0x00206F88 File Offset: 0x00205188
		// Note: this type is marked as 'beforefieldinit'.
		static EventFiringInteractable()
		{
			Il2CppClassPointerStore<EventFiringInteractable>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "EventFiringInteractable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventFiringInteractable>.NativeClassPtr);
			EventFiringInteractable.NativeFieldInfoPtr__eventProducer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventFiringInteractable>.NativeClassPtr, "_eventProducer");
			EventFiringInteractable.NativeFieldInfoPtr__eventId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventFiringInteractable>.NativeClassPtr, "_eventId");
			EventFiringInteractable.NativeMethodInfoPtr_OnInteract_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventFiringInteractable>.NativeClassPtr, 100675391);
			EventFiringInteractable.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventFiringInteractable>.NativeClassPtr, 100675392);
		}

		// Token: 0x06005D42 RID: 23874 RVA: 0x00207008 File Offset: 0x00205208
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139271, XrefRangeEnd = 139276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnInteract()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventFiringInteractable.NativeMethodInfoPtr_OnInteract_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D43 RID: 23875 RVA: 0x00207044 File Offset: 0x00205244
		[CallerCount(125)]
		[CachedScanResults(RefRangeStart = 40248, RefRangeEnd = 40373, XrefRangeStart = 40248, XrefRangeEnd = 40373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventFiringInteractable() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventFiringInteractable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventFiringInteractable.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D44 RID: 23876 RVA: 0x00032BD1 File Offset: 0x00030DD1
		public EventFiringInteractable(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001DF3 RID: 7667
		// (get) Token: 0x06005D45 RID: 23877 RVA: 0x00207080 File Offset: 0x00205280
		// (set) Token: 0x06005D46 RID: 23878 RVA: 0x00032BDA File Offset: 0x00030DDA
		public unsafe StringEventProducer _eventProducer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventFiringInteractable.NativeFieldInfoPtr__eventProducer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventFiringInteractable.NativeFieldInfoPtr__eventProducer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DF4 RID: 7668
		// (get) Token: 0x06005D47 RID: 23879 RVA: 0x002070B0 File Offset: 0x002052B0
		// (set) Token: 0x06005D48 RID: 23880 RVA: 0x00032BF9 File Offset: 0x00030DF9
		public unsafe string _eventId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventFiringInteractable.NativeFieldInfoPtr__eventId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventFiringInteractable.NativeFieldInfoPtr__eventId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003D0D RID: 15629
		private static readonly IntPtr NativeFieldInfoPtr__eventProducer;

		// Token: 0x04003D0E RID: 15630
		private static readonly IntPtr NativeFieldInfoPtr__eventId;

		// Token: 0x04003D0F RID: 15631
		private static readonly IntPtr NativeMethodInfoPtr_OnInteract_Protected_Virtual_Void_0;

		// Token: 0x04003D10 RID: 15632
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
