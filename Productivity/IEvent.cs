using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppMonomiPark.SlimeRancher.Persist;

namespace Il2CppMonomiPark.SlimeRancher.Drone.Productivity
{
	// Token: 0x02000C45 RID: 3141
	public class IEvent : Il2CppObjectBase
	{
		// Token: 0x0601022B RID: 66091 RVA: 0x0008AA11 File Offset: 0x00088C11
		// Note: this type is marked as 'beforefieldinit'.
		static IEvent()
		{
			Il2CppClassPointerStore<IEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone.Productivity", "IEvent");
			IEvent.NativeMethodInfoPtr_Save_Public_Abstract_Virtual_New_Void_ISaveReferenceTranslation_DroneProductivityEventV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IEvent>.NativeClassPtr, 100695095);
		}

		// Token: 0x0601022C RID: 66092 RVA: 0x00420FB0 File Offset: 0x0041F1B0
		[CallerCount(0)]
		public unsafe virtual void Save(ISaveReferenceTranslation lookups, DroneProductivityEventV01 persisted)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(persisted);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IEvent.NativeMethodInfoPtr_Save_Public_Abstract_Virtual_New_Void_ISaveReferenceTranslation_DroneProductivityEventV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601022D RID: 66093 RVA: 0x0008AA40 File Offset: 0x00088C40
		public IEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A79E RID: 42910
		private static readonly IntPtr NativeMethodInfoPtr_Save_Public_Abstract_Virtual_New_Void_ISaveReferenceTranslation_DroneProductivityEventV01_0;
	}
}
