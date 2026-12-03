using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x020000E7 RID: 231
	public class PlortCollectorUpgrader : PlotUpgrader
	{
		// Token: 0x060014E6 RID: 5350 RVA: 0x0012016C File Offset: 0x0011E36C
		// Note: this type is marked as 'beforefieldinit'.
		static PlortCollectorUpgrader()
		{
			Il2CppClassPointerStore<PlortCollectorUpgrader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PlortCollectorUpgrader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlortCollectorUpgrader>.NativeClassPtr);
			PlortCollectorUpgrader.NativeFieldInfoPtr_Collector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollectorUpgrader>.NativeClassPtr, "Collector");
			PlortCollectorUpgrader.NativeMethodInfoPtr_Apply_Public_Virtual_Void_Upgrade_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortCollectorUpgrader>.NativeClassPtr, 100665636);
			PlortCollectorUpgrader.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortCollectorUpgrader>.NativeClassPtr, 100665637);
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x001201D8 File Offset: 0x0011E3D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54847, XrefRangeEnd = 54848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Apply(LandPlot.Upgrade upgrade)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref upgrade;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlortCollectorUpgrader.NativeMethodInfoPtr_Apply_Public_Virtual_Void_Upgrade_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x00120224 File Offset: 0x0011E424
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlortCollectorUpgrader() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlortCollectorUpgrader>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortCollectorUpgrader.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014E9 RID: 5353 RVA: 0x0000CE8D File Offset: 0x0000B08D
		public PlortCollectorUpgrader(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x060014EA RID: 5354 RVA: 0x00120260 File Offset: 0x0011E460
		// (set) Token: 0x060014EB RID: 5355 RVA: 0x0000CE96 File Offset: 0x0000B096
		public unsafe GameObject Collector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollectorUpgrader.NativeFieldInfoPtr_Collector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollectorUpgrader.NativeFieldInfoPtr_Collector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D2C RID: 3372
		private static readonly IntPtr NativeFieldInfoPtr_Collector;

		// Token: 0x04000D2D RID: 3373
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Virtual_Void_Upgrade_0;

		// Token: 0x04000D2E RID: 3374
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
