using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Platform;

namespace Il2CppMonomiPark.SlimeRancher.Options.Conditions
{
	// Token: 0x02000B48 RID: 2888
	public class IsPlatformOptionCondition : OptionConditionAsset
	{
		// Token: 0x0600ECB6 RID: 60598 RVA: 0x003DA5A8 File Offset: 0x003D87A8
		// Note: this type is marked as 'beforefieldinit'.
		static IsPlatformOptionCondition()
		{
			Il2CppClassPointerStore<IsPlatformOptionCondition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options.Conditions", "IsPlatformOptionCondition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IsPlatformOptionCondition>.NativeClassPtr);
			IsPlatformOptionCondition.NativeFieldInfoPtr__isNot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IsPlatformOptionCondition>.NativeClassPtr, "_isNot");
			IsPlatformOptionCondition.NativeFieldInfoPtr__storeAndPlatform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IsPlatformOptionCondition>.NativeClassPtr, "_storeAndPlatform");
			IsPlatformOptionCondition.NativeMethodInfoPtr_IsSatisfied_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IsPlatformOptionCondition>.NativeClassPtr, 100692489);
			IsPlatformOptionCondition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IsPlatformOptionCondition>.NativeClassPtr, 100692490);
		}

		// Token: 0x0600ECB7 RID: 60599 RVA: 0x003DA628 File Offset: 0x003D8828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305913, XrefRangeEnd = 305920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsSatisfied()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IsPlatformOptionCondition.NativeMethodInfoPtr_IsSatisfied_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600ECB8 RID: 60600 RVA: 0x003DA670 File Offset: 0x003D8870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305920, XrefRangeEnd = 305928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IsPlatformOptionCondition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IsPlatformOptionCondition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IsPlatformOptionCondition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600ECB9 RID: 60601 RVA: 0x0007F4E9 File Offset: 0x0007D6E9
		public IsPlatformOptionCondition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004C2F RID: 19503
		// (get) Token: 0x0600ECBA RID: 60602 RVA: 0x003DA6AC File Offset: 0x003D88AC
		// (set) Token: 0x0600ECBB RID: 60603 RVA: 0x0007F4F2 File Offset: 0x0007D6F2
		public unsafe bool _isNot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IsPlatformOptionCondition.NativeFieldInfoPtr__isNot);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IsPlatformOptionCondition.NativeFieldInfoPtr__isNot)) = value;
			}
		}

		// Token: 0x17004C30 RID: 19504
		// (get) Token: 0x0600ECBC RID: 60604 RVA: 0x003DA6D4 File Offset: 0x003D88D4
		// (set) Token: 0x0600ECBD RID: 60605 RVA: 0x0007F50D File Offset: 0x0007D70D
		public unsafe Il2CppStructArray<StoreAndPlatform> _storeAndPlatform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IsPlatformOptionCondition.NativeFieldInfoPtr__storeAndPlatform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<StoreAndPlatform>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IsPlatformOptionCondition.NativeFieldInfoPtr__storeAndPlatform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040099AC RID: 39340
		private static readonly IntPtr NativeFieldInfoPtr__isNot;

		// Token: 0x040099AD RID: 39341
		private static readonly IntPtr NativeFieldInfoPtr__storeAndPlatform;

		// Token: 0x040099AE RID: 39342
		private static readonly IntPtr NativeMethodInfoPtr_IsSatisfied_Public_Virtual_Boolean_0;

		// Token: 0x040099AF RID: 39343
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
