using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B35 RID: 2869
	public class OptionsConfiguration : ListAsset<OptionsItemCategory>
	{
		// Token: 0x0600EB7A RID: 60282 RVA: 0x003D63C8 File Offset: 0x003D45C8
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsConfiguration()
		{
			Il2CppClassPointerStore<OptionsConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "OptionsConfiguration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsConfiguration>.NativeClassPtr);
			OptionsConfiguration.NativeMethodInfoPtr_GetDefinitionsFromCategory_Public_IEnumerable_1_OptionsItemDefinition_OptionsItemCategory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsConfiguration>.NativeClassPtr, 100692305);
			OptionsConfiguration.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsConfiguration>.NativeClassPtr, 100692306);
		}

		// Token: 0x0600EB7B RID: 60283 RVA: 0x003D6420 File Offset: 0x003D4620
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 304654, RefRangeEnd = 304656, XrefRangeStart = 304648, XrefRangeEnd = 304654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<OptionsItemDefinition> GetDefinitionsFromCategory(OptionsItemCategory category)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(category);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsConfiguration.NativeMethodInfoPtr_GetDefinitionsFromCategory_Public_IEnumerable_1_OptionsItemDefinition_OptionsItemCategory_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<OptionsItemDefinition>>(intPtr3) : null;
		}

		// Token: 0x0600EB7C RID: 60284 RVA: 0x003D6470 File Offset: 0x003D4670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304656, XrefRangeEnd = 304659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsConfiguration() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsConfiguration>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsConfiguration.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB7D RID: 60285 RVA: 0x0007EB5C File Offset: 0x0007CD5C
		public OptionsConfiguration(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040098DA RID: 39130
		private static readonly IntPtr NativeMethodInfoPtr_GetDefinitionsFromCategory_Public_IEnumerable_1_OptionsItemDefinition_OptionsItemCategory_0;

		// Token: 0x040098DB RID: 39131
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
