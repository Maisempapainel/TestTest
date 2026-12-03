using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x020000DC RID: 220
	public class FeederUpgrader : PlotUpgrader
	{
		// Token: 0x0600140A RID: 5130 RVA: 0x0011D884 File Offset: 0x0011BA84
		// Note: this type is marked as 'beforefieldinit'.
		static FeederUpgrader()
		{
			Il2CppClassPointerStore<FeederUpgrader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FeederUpgrader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FeederUpgrader>.NativeClassPtr);
			FeederUpgrader.NativeFieldInfoPtr_Feeder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FeederUpgrader>.NativeClassPtr, "Feeder");
			FeederUpgrader.NativeMethodInfoPtr_Apply_Public_Virtual_Void_Upgrade_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FeederUpgrader>.NativeClassPtr, 100665555);
			FeederUpgrader.NativeMethodInfoPtr_OnInitialPurchase_Public_Virtual_Void_Upgrade_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FeederUpgrader>.NativeClassPtr, 100665556);
			FeederUpgrader.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FeederUpgrader>.NativeClassPtr, 100665557);
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x0011D904 File Offset: 0x0011BB04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 53947, XrefRangeEnd = 53948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Apply(LandPlot.Upgrade upgrade)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref upgrade;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FeederUpgrader.NativeMethodInfoPtr_Apply_Public_Virtual_Void_Upgrade_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x0011D950 File Offset: 0x0011BB50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 53948, XrefRangeEnd = 53962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnInitialPurchase(LandPlot.Upgrade upgrade)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref upgrade;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FeederUpgrader.NativeMethodInfoPtr_OnInitialPurchase_Public_Virtual_Void_Upgrade_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x0011D99C File Offset: 0x0011BB9C
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FeederUpgrader() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FeederUpgrader>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FeederUpgrader.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x0000C6EA File Offset: 0x0000A8EA
		public FeederUpgrader(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x0600140F RID: 5135 RVA: 0x0011D9D8 File Offset: 0x0011BBD8
		// (set) Token: 0x06001410 RID: 5136 RVA: 0x0000C6F3 File Offset: 0x0000A8F3
		public unsafe GameObject Feeder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FeederUpgrader.NativeFieldInfoPtr_Feeder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FeederUpgrader.NativeFieldInfoPtr_Feeder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000CA8 RID: 3240
		private static readonly IntPtr NativeFieldInfoPtr_Feeder;

		// Token: 0x04000CA9 RID: 3241
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Virtual_Void_Upgrade_0;

		// Token: 0x04000CAA RID: 3242
		private static readonly IntPtr NativeMethodInfoPtr_OnInitialPurchase_Public_Virtual_Void_Upgrade_0;

		// Token: 0x04000CAB RID: 3243
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
