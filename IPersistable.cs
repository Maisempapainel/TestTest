using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AAA RID: 2730
	public class IPersistable : Il2CppObjectBase
	{
		// Token: 0x0600DF18 RID: 57112 RVA: 0x003AF138 File Offset: 0x003AD338
		// Note: this type is marked as 'beforefieldinit'.
		static IPersistable()
		{
			Il2CppClassPointerStore<IPersistable>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "IPersistable");
			IPersistable.NativeMethodInfoPtr_Load_Public_Abstract_Virtual_New_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPersistable>.NativeClassPtr, 100690021);
			IPersistable.NativeMethodInfoPtr_Write_Public_Abstract_Virtual_New_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPersistable>.NativeClassPtr, 100690022);
		}

		// Token: 0x0600DF19 RID: 57113 RVA: 0x003AF188 File Offset: 0x003AD388
		[CallerCount(0)]
		public unsafe virtual void Load(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPersistable.NativeMethodInfoPtr_Load_Public_Abstract_Virtual_New_Void_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF1A RID: 57114 RVA: 0x003AF1D8 File Offset: 0x003AD3D8
		[CallerCount(0)]
		public unsafe virtual void Write(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPersistable.NativeMethodInfoPtr_Write_Public_Abstract_Virtual_New_Void_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF1B RID: 57115 RVA: 0x000776B1 File Offset: 0x000758B1
		public IPersistable(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400913A RID: 37178
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Abstract_Virtual_New_Void_Stream_0;

		// Token: 0x0400913B RID: 37179
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Abstract_Virtual_New_Void_Stream_0;
	}
}
