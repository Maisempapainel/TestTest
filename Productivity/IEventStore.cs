using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Drone.Productivity
{
	// Token: 0x02000C46 RID: 3142
	public class IEventStore : Il2CppObjectBase
	{
		// Token: 0x0601022E RID: 66094 RVA: 0x00421010 File Offset: 0x0041F210
		// Note: this type is marked as 'beforefieldinit'.
		static IEventStore()
		{
			Il2CppClassPointerStore<IEventStore>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone.Productivity", "IEventStore");
			IEventStore.NativeMethodInfoPtr_RecordEvent_Public_Abstract_Virtual_New_Void_IEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IEventStore>.NativeClassPtr, 100695096);
			IEventStore.NativeMethodInfoPtr_TryConsumeEvents_Public_Abstract_Virtual_New_Boolean_IList_1_IEvent_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IEventStore>.NativeClassPtr, 100695097);
		}

		// Token: 0x0601022F RID: 66095 RVA: 0x00421060 File Offset: 0x0041F260
		[CallerCount(0)]
		public unsafe virtual void RecordEvent(IEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IEventStore.NativeMethodInfoPtr_RecordEvent_Public_Abstract_Virtual_New_Void_IEvent_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010230 RID: 66096 RVA: 0x004210B0 File Offset: 0x0041F2B0
		[CallerCount(0)]
		public unsafe virtual bool TryConsumeEvents(IList<IEvent> list, int maxEvents = 2147483647)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxEvents;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IEventStore.NativeMethodInfoPtr_TryConsumeEvents_Public_Abstract_Virtual_New_Boolean_IList_1_IEvent_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010231 RID: 66097 RVA: 0x0008AA49 File Offset: 0x00088C49
		public IEventStore(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A79F RID: 42911
		private static readonly IntPtr NativeMethodInfoPtr_RecordEvent_Public_Abstract_Virtual_New_Void_IEvent_0;

		// Token: 0x0400A7A0 RID: 42912
		private static readonly IntPtr NativeMethodInfoPtr_TryConsumeEvents_Public_Abstract_Virtual_New_Boolean_IList_1_IEvent_Int32_0;
	}
}
