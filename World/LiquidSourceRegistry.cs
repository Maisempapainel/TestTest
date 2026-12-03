using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200043D RID: 1085
	public class LiquidSourceRegistry : Il2CppSystem.Object
	{
		// Token: 0x06005E3A RID: 24122 RVA: 0x0020A1D8 File Offset: 0x002083D8
		// Note: this type is marked as 'beforefieldinit'.
		static LiquidSourceRegistry()
		{
			Il2CppClassPointerStore<LiquidSourceRegistry>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "LiquidSourceRegistry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LiquidSourceRegistry>.NativeClassPtr);
			LiquidSourceRegistry.NativeFieldInfoPtr__sources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiquidSourceRegistry>.NativeClassPtr, "_sources");
			LiquidSourceRegistry.NativeMethodInfoPtr_Register_Public_Void_LiquidSourceSurface_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiquidSourceRegistry>.NativeClassPtr, 100675495);
			LiquidSourceRegistry.NativeMethodInfoPtr_Unregister_Public_Void_LiquidSourceSurface_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiquidSourceRegistry>.NativeClassPtr, 100675496);
			LiquidSourceRegistry.NativeMethodInfoPtr_InitForLevel_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiquidSourceRegistry>.NativeClassPtr, 100675497);
			LiquidSourceRegistry.NativeMethodInfoPtr_TryGetPositionOfNearestLiquid_Public_Boolean_Vector3_Single_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiquidSourceRegistry>.NativeClassPtr, 100675498);
			LiquidSourceRegistry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiquidSourceRegistry>.NativeClassPtr, 100675499);
		}

		// Token: 0x06005E3B RID: 24123 RVA: 0x0020A280 File Offset: 0x00208480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140682, XrefRangeEnd = 140688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Register(LiquidSourceSurface source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiquidSourceRegistry.NativeMethodInfoPtr_Register_Public_Void_LiquidSourceSurface_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E3C RID: 24124 RVA: 0x0020A2C4 File Offset: 0x002084C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140688, XrefRangeEnd = 140692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Unregister(LiquidSourceSurface source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiquidSourceRegistry.NativeMethodInfoPtr_Unregister_Public_Void_LiquidSourceSurface_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E3D RID: 24125 RVA: 0x0020A308 File Offset: 0x00208508
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 140694, RefRangeEnd = 140695, XrefRangeStart = 140692, XrefRangeEnd = 140694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitForLevel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiquidSourceRegistry.NativeMethodInfoPtr_InitForLevel_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E3E RID: 24126 RVA: 0x0020A33C File Offset: 0x0020853C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 140716, RefRangeEnd = 140718, XrefRangeStart = 140695, XrefRangeEnd = 140716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetPositionOfNearestLiquid(Vector3 position, float radius, out Vector3 liquidPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref position;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &liquidPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiquidSourceRegistry.NativeMethodInfoPtr_TryGetPositionOfNearestLiquid_Public_Boolean_Vector3_Single_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005E3F RID: 24127 RVA: 0x0020A3A4 File Offset: 0x002085A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 140726, RefRangeEnd = 140727, XrefRangeStart = 140718, XrefRangeEnd = 140726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LiquidSourceRegistry() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LiquidSourceRegistry>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiquidSourceRegistry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E40 RID: 24128 RVA: 0x00033465 File Offset: 0x00031665
		public LiquidSourceRegistry(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E3A RID: 7738
		// (get) Token: 0x06005E41 RID: 24129 RVA: 0x0020A3E0 File Offset: 0x002085E0
		// (set) Token: 0x06005E42 RID: 24130 RVA: 0x0003346E File Offset: 0x0003166E
		public unsafe List<LiquidSourceSurface> _sources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiquidSourceRegistry.NativeFieldInfoPtr__sources);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<LiquidSourceSurface>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiquidSourceRegistry.NativeFieldInfoPtr__sources), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003DA5 RID: 15781
		private static readonly IntPtr NativeFieldInfoPtr__sources;

		// Token: 0x04003DA6 RID: 15782
		private static readonly IntPtr NativeMethodInfoPtr_Register_Public_Void_LiquidSourceSurface_0;

		// Token: 0x04003DA7 RID: 15783
		private static readonly IntPtr NativeMethodInfoPtr_Unregister_Public_Void_LiquidSourceSurface_0;

		// Token: 0x04003DA8 RID: 15784
		private static readonly IntPtr NativeMethodInfoPtr_InitForLevel_Public_Void_0;

		// Token: 0x04003DA9 RID: 15785
		private static readonly IntPtr NativeMethodInfoPtr_TryGetPositionOfNearestLiquid_Public_Boolean_Vector3_Single_byref_Vector3_0;

		// Token: 0x04003DAA RID: 15786
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
