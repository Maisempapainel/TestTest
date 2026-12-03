using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AF6 RID: 2806
	public class ISummaryLoader : Il2CppObjectBase
	{
		// Token: 0x0600E692 RID: 59026 RVA: 0x0007BD1C File Offset: 0x00079F1C
		// Note: this type is marked as 'beforefieldinit'.
		static ISummaryLoader()
		{
			Il2CppClassPointerStore<ISummaryLoader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ISummaryLoader");
			ISummaryLoader.NativeMethodInfoPtr_LoadSummary_Public_Abstract_Virtual_New_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISummaryLoader>.NativeClassPtr, 100691051);
		}

		// Token: 0x0600E693 RID: 59027 RVA: 0x003C6CD8 File Offset: 0x003C4ED8
		[CallerCount(0)]
		public unsafe virtual void LoadSummary(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISummaryLoader.NativeMethodInfoPtr_LoadSummary_Public_Abstract_Virtual_New_Void_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E694 RID: 59028 RVA: 0x0007BD4B File Offset: 0x00079F4B
		public ISummaryLoader(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040095D7 RID: 38359
		private static readonly IntPtr NativeMethodInfoPtr_LoadSummary_Public_Abstract_Virtual_New_Void_Stream_0;
	}
}
