using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Options.Conditions
{
	// Token: 0x02000B46 RID: 2886
	public class HasSetAnySettingsOptionCondition : OptionConditionAsset
	{
		// Token: 0x0600ECAB RID: 60587 RVA: 0x003DA3FC File Offset: 0x003D85FC
		// Note: this type is marked as 'beforefieldinit'.
		static HasSetAnySettingsOptionCondition()
		{
			Il2CppClassPointerStore<HasSetAnySettingsOptionCondition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options.Conditions", "HasSetAnySettingsOptionCondition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HasSetAnySettingsOptionCondition>.NativeClassPtr);
			HasSetAnySettingsOptionCondition.NativeFieldInfoPtr__category = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HasSetAnySettingsOptionCondition>.NativeClassPtr, "_category");
			HasSetAnySettingsOptionCondition.NativeFieldInfoPtr__options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HasSetAnySettingsOptionCondition>.NativeClassPtr, "_options");
			HasSetAnySettingsOptionCondition.NativeMethodInfoPtr_IsSatisfied_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HasSetAnySettingsOptionCondition>.NativeClassPtr, 100692486);
			HasSetAnySettingsOptionCondition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HasSetAnySettingsOptionCondition>.NativeClassPtr, 100692487);
		}

		// Token: 0x0600ECAC RID: 60588 RVA: 0x003DA47C File Offset: 0x003D867C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305900, XrefRangeEnd = 305905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsSatisfied()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HasSetAnySettingsOptionCondition.NativeMethodInfoPtr_IsSatisfied_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600ECAD RID: 60589 RVA: 0x003DA4C4 File Offset: 0x003D86C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305905, XrefRangeEnd = 305913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HasSetAnySettingsOptionCondition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HasSetAnySettingsOptionCondition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HasSetAnySettingsOptionCondition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600ECAE RID: 60590 RVA: 0x0007F46A File Offset: 0x0007D66A
		public HasSetAnySettingsOptionCondition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004C2D RID: 19501
		// (get) Token: 0x0600ECAF RID: 60591 RVA: 0x003DA500 File Offset: 0x003D8700
		// (set) Token: 0x0600ECB0 RID: 60592 RVA: 0x0007F473 File Offset: 0x0007D673
		public unsafe OptionsItemCategory _category
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HasSetAnySettingsOptionCondition.NativeFieldInfoPtr__category);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsItemCategory>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HasSetAnySettingsOptionCondition.NativeFieldInfoPtr__category), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004C2E RID: 19502
		// (get) Token: 0x0600ECB1 RID: 60593 RVA: 0x003DA530 File Offset: 0x003D8730
		// (set) Token: 0x0600ECB2 RID: 60594 RVA: 0x0007F492 File Offset: 0x0007D692
		public unsafe List<OptionsItemDefinition> _options
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HasSetAnySettingsOptionCondition.NativeFieldInfoPtr__options);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<OptionsItemDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HasSetAnySettingsOptionCondition.NativeFieldInfoPtr__options), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040099A7 RID: 39335
		private static readonly IntPtr NativeFieldInfoPtr__category;

		// Token: 0x040099A8 RID: 39336
		private static readonly IntPtr NativeFieldInfoPtr__options;

		// Token: 0x040099A9 RID: 39337
		private static readonly IntPtr NativeMethodInfoPtr_IsSatisfied_Public_Virtual_Boolean_0;

		// Token: 0x040099AA RID: 39338
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
