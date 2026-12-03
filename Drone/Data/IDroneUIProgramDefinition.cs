using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x020008A9 RID: 2217
	public class IDroneUIProgramDefinition : Il2CppObjectBase
	{
		// Token: 0x0600B3B4 RID: 46004 RVA: 0x0005FE1E File Offset: 0x0005E01E
		// Note: this type is marked as 'beforefieldinit'.
		static IDroneUIProgramDefinition()
		{
			Il2CppClassPointerStore<IDroneUIProgramDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "IDroneUIProgramDefinition");
			IDroneUIProgramDefinition.NativeMethodInfoPtr_get_SortIndex_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneUIProgramDefinition>.NativeClassPtr, 100685363);
		}

		// Token: 0x17003869 RID: 14441
		// (get) Token: 0x0600B3B5 RID: 46005 RVA: 0x00324E38 File Offset: 0x00323038
		public unsafe virtual int SortIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneUIProgramDefinition.NativeMethodInfoPtr_get_SortIndex_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600B3B6 RID: 46006 RVA: 0x0005FE4D File Offset: 0x0005E04D
		public IDroneUIProgramDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040075B2 RID: 30130
		private static readonly IntPtr NativeMethodInfoPtr_get_SortIndex_Public_Abstract_Virtual_New_get_Int32_0;
	}
}
