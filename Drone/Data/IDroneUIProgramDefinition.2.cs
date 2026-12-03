using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x020008AA RID: 2218
	public class IDroneUIProgramDefinition<TEnumType> : Il2CppObjectBase where TEnumType : Enum
	{
		// Token: 0x0600B3B7 RID: 46007 RVA: 0x00324E80 File Offset: 0x00323080
		// Note: this type is marked as 'beforefieldinit'.
		static IDroneUIProgramDefinition()
		{
			Il2CppClassPointerStore<IDroneUIProgramDefinition<TEnumType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "IDroneUIProgramDefinition`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnumType>.NativeClassPtr))
			})).TypeHandle.value);
			IDroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_get_Type_Public_Abstract_Virtual_New_get_TEnumType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneUIProgramDefinition<TEnumType>>.NativeClassPtr, 100685364);
		}

		// Token: 0x1700386A RID: 14442
		// (get) Token: 0x0600B3B8 RID: 46008 RVA: 0x00324EF8 File Offset: 0x003230F8
		public unsafe virtual TEnumType Type
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_get_Type_Public_Abstract_Virtual_New_get_TEnumType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TEnumType>(intPtr, false, true);
			}
		}

		// Token: 0x0600B3B9 RID: 46009 RVA: 0x0005FE56 File Offset: 0x0005E056
		public IDroneUIProgramDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040075B3 RID: 30131
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Abstract_Virtual_New_get_TEnumType_0;
	}
}
