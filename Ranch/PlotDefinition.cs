using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Util;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A54 RID: 2644
	public class PlotDefinition : ScriptableObjectWithGuid
	{
		// Token: 0x0600D6DE RID: 55006 RVA: 0x00394F54 File Offset: 0x00393154
		// Note: this type is marked as 'beforefieldinit'.
		static PlotDefinition()
		{
			Il2CppClassPointerStore<PlotDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "PlotDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlotDefinition>.NativeClassPtr);
			PlotDefinition.NativeFieldInfoPtr_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlotDefinition>.NativeClassPtr, "Type");
			PlotDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlotDefinition>.NativeClassPtr, 100689180);
		}

		// Token: 0x0600D6DF RID: 55007 RVA: 0x00394FAC File Offset: 0x003931AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 39376, RefRangeEnd = 39380, XrefRangeStart = 39376, XrefRangeEnd = 39380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlotDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlotDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlotDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6E0 RID: 55008 RVA: 0x00072B30 File Offset: 0x00070D30
		public PlotDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004403 RID: 17411
		// (get) Token: 0x0600D6E1 RID: 55009 RVA: 0x00394FE8 File Offset: 0x003931E8
		// (set) Token: 0x0600D6E2 RID: 55010 RVA: 0x00072B39 File Offset: 0x00070D39
		public unsafe LandPlot.Id Type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotDefinition.NativeFieldInfoPtr_Type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlotDefinition.NativeFieldInfoPtr_Type)) = value;
			}
		}

		// Token: 0x04008C1D RID: 35869
		private static readonly IntPtr NativeFieldInfoPtr_Type;

		// Token: 0x04008C1E RID: 35870
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
