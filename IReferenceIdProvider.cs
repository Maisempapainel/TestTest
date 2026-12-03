using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AAD RID: 2733
	public class IReferenceIdProvider : Il2CppObjectBase
	{
		// Token: 0x0600DF5C RID: 57180 RVA: 0x00077704 File Offset: 0x00075904
		// Note: this type is marked as 'beforefieldinit'.
		static IReferenceIdProvider()
		{
			Il2CppClassPointerStore<IReferenceIdProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "IReferenceIdProvider");
			IReferenceIdProvider.NativeMethodInfoPtr_get_ReferenceId_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IReferenceIdProvider>.NativeClassPtr, 100690105);
		}

		// Token: 0x17004708 RID: 18184
		// (get) Token: 0x0600DF5D RID: 57181 RVA: 0x003B0834 File Offset: 0x003AEA34
		public unsafe virtual string ReferenceId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IReferenceIdProvider.NativeMethodInfoPtr_get_ReferenceId_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600DF5E RID: 57182 RVA: 0x00077733 File Offset: 0x00075933
		public IReferenceIdProvider(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04009174 RID: 37236
		private static readonly IntPtr NativeMethodInfoPtr_get_ReferenceId_Public_Abstract_Virtual_New_get_String_0;
	}
}
