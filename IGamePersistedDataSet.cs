using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A9A RID: 2714
	public class IGamePersistedDataSet : Il2CppObjectBase
	{
		// Token: 0x0600DE2B RID: 56875 RVA: 0x000770A3 File Offset: 0x000752A3
		// Note: this type is marked as 'beforefieldinit'.
		static IGamePersistedDataSet()
		{
			Il2CppClassPointerStore<IGamePersistedDataSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "IGamePersistedDataSet");
			IGamePersistedDataSet.NativeMethodInfoPtr_LoadSummary_Public_Abstract_Virtual_New_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGamePersistedDataSet>.NativeClassPtr, 100689861);
		}

		// Token: 0x0600DE2C RID: 56876 RVA: 0x003ABB1C File Offset: 0x003A9D1C
		[CallerCount(0)]
		public unsafe virtual void LoadSummary(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGamePersistedDataSet.NativeMethodInfoPtr_LoadSummary_Public_Abstract_Virtual_New_Void_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE2D RID: 56877 RVA: 0x000770D2 File Offset: 0x000752D2
		public IGamePersistedDataSet(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400909E RID: 37022
		private static readonly IntPtr NativeMethodInfoPtr_LoadSummary_Public_Abstract_Virtual_New_Void_Stream_0;
	}
}
