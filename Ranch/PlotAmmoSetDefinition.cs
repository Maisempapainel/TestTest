using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Util;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A53 RID: 2643
	public class PlotAmmoSetDefinition : ScriptableObjectWithGuid
	{
		// Token: 0x0600D6DB RID: 55003 RVA: 0x00072AEE File Offset: 0x00070CEE
		// Note: this type is marked as 'beforefieldinit'.
		static PlotAmmoSetDefinition()
		{
			Il2CppClassPointerStore<PlotAmmoSetDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "PlotAmmoSetDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlotAmmoSetDefinition>.NativeClassPtr);
			PlotAmmoSetDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlotAmmoSetDefinition>.NativeClassPtr, 100689179);
		}

		// Token: 0x0600D6DC RID: 55004 RVA: 0x00394F18 File Offset: 0x00393118
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 39376, RefRangeEnd = 39380, XrefRangeStart = 39376, XrefRangeEnd = 39380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlotAmmoSetDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlotAmmoSetDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlotAmmoSetDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6DD RID: 55005 RVA: 0x00072B27 File Offset: 0x00070D27
		public PlotAmmoSetDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04008C1C RID: 35868
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
