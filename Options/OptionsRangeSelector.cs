using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x02000671 RID: 1649
	public class OptionsRangeSelector : MonoBehaviour
	{
		// Token: 0x0600852B RID: 34091 RVA: 0x0004865D File Offset: 0x0004685D
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsRangeSelector()
		{
			Il2CppClassPointerStore<OptionsRangeSelector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "OptionsRangeSelector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsRangeSelector>.NativeClassPtr);
			OptionsRangeSelector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsRangeSelector>.NativeClassPtr, 100679605);
		}

		// Token: 0x0600852C RID: 34092 RVA: 0x00285B2C File Offset: 0x00283D2C
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsRangeSelector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsRangeSelector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsRangeSelector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600852D RID: 34093 RVA: 0x00048696 File Offset: 0x00046896
		public OptionsRangeSelector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04005617 RID: 22039
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
