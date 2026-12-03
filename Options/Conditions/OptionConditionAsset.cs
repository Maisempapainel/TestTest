using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Options.Conditions
{
	// Token: 0x02000B49 RID: 2889
	public class OptionConditionAsset : ScriptableObject
	{
		// Token: 0x0600ECBE RID: 60606 RVA: 0x003DA704 File Offset: 0x003D8904
		// Note: this type is marked as 'beforefieldinit'.
		static OptionConditionAsset()
		{
			Il2CppClassPointerStore<OptionConditionAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options.Conditions", "OptionConditionAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionConditionAsset>.NativeClassPtr);
			OptionConditionAsset.NativeMethodInfoPtr_IsSatisfied_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionConditionAsset>.NativeClassPtr, 100692491);
			OptionConditionAsset.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionConditionAsset>.NativeClassPtr, 100692492);
		}

		// Token: 0x0600ECBF RID: 60607 RVA: 0x003DA75C File Offset: 0x003D895C
		[CallerCount(0)]
		public unsafe virtual bool IsSatisfied()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionConditionAsset.NativeMethodInfoPtr_IsSatisfied_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600ECC0 RID: 60608 RVA: 0x003DA7A4 File Offset: 0x003D89A4
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionConditionAsset() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionConditionAsset>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionConditionAsset.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600ECC1 RID: 60609 RVA: 0x0007F52C File Offset: 0x0007D72C
		public OptionConditionAsset(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040099B0 RID: 39344
		private static readonly IntPtr NativeMethodInfoPtr_IsSatisfied_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040099B1 RID: 39345
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
