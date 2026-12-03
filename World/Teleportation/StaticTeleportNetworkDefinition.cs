using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Validation;

namespace Il2CppMonomiPark.SlimeRancher.World.Teleportation
{
	// Token: 0x0200045A RID: 1114
	public class StaticTeleportNetworkDefinition : ListAsset<TeleportSystemDefinition>
	{
		// Token: 0x0600608A RID: 24714 RVA: 0x00210EA4 File Offset: 0x0020F0A4
		// Note: this type is marked as 'beforefieldinit'.
		static StaticTeleportNetworkDefinition()
		{
			Il2CppClassPointerStore<StaticTeleportNetworkDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.Teleportation", "StaticTeleportNetworkDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StaticTeleportNetworkDefinition>.NativeClassPtr);
			StaticTeleportNetworkDefinition.NativeMethodInfoPtr_Validate_Public_Virtual_Void_IValidatableIssueReporter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticTeleportNetworkDefinition>.NativeClassPtr, 100675740);
			StaticTeleportNetworkDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticTeleportNetworkDefinition>.NativeClassPtr, 100675741);
		}

		// Token: 0x0600608B RID: 24715 RVA: 0x00210EFC File Offset: 0x0020F0FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142157, XrefRangeEnd = 142223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Validate(IValidatableIssueReporter issues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(issues);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StaticTeleportNetworkDefinition.NativeMethodInfoPtr_Validate_Public_Virtual_Void_IValidatableIssueReporter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600608C RID: 24716 RVA: 0x00210F4C File Offset: 0x0020F14C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142223, XrefRangeEnd = 142226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StaticTeleportNetworkDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StaticTeleportNetworkDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StaticTeleportNetworkDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600608D RID: 24717 RVA: 0x00034A03 File Offset: 0x00032C03
		public StaticTeleportNetworkDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003F09 RID: 16137
		private static readonly IntPtr NativeMethodInfoPtr_Validate_Public_Virtual_Void_IValidatableIssueReporter_0;

		// Token: 0x04003F0A RID: 16138
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
