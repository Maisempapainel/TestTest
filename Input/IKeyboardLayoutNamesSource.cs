using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B99 RID: 2969
	public class IKeyboardLayoutNamesSource : Il2CppObjectBase
	{
		// Token: 0x0600F288 RID: 62088 RVA: 0x0008269F File Offset: 0x0008089F
		// Note: this type is marked as 'beforefieldinit'.
		static IKeyboardLayoutNamesSource()
		{
			Il2CppClassPointerStore<IKeyboardLayoutNamesSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "IKeyboardLayoutNamesSource");
			IKeyboardLayoutNamesSource.NativeMethodInfoPtr_get_UniqueCharactersInKeyNames_Public_Abstract_Virtual_New_get_IEnumerable_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IKeyboardLayoutNamesSource>.NativeClassPtr, 100693100);
		}

		// Token: 0x17004E24 RID: 20004
		// (get) Token: 0x0600F289 RID: 62089 RVA: 0x003EC9E4 File Offset: 0x003EABE4
		public unsafe virtual IEnumerable<char> UniqueCharactersInKeyNames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IKeyboardLayoutNamesSource.NativeMethodInfoPtr_get_UniqueCharactersInKeyNames_Public_Abstract_Virtual_New_get_IEnumerable_1_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<char>>(intPtr3) : null;
			}
		}

		// Token: 0x0600F28A RID: 62090 RVA: 0x000826CE File Offset: 0x000808CE
		public IKeyboardLayoutNamesSource(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04009D58 RID: 40280
		private static readonly IntPtr NativeMethodInfoPtr_get_UniqueCharactersInKeyNames_Public_Abstract_Virtual_New_get_IEnumerable_1_Char_0;
	}
}
