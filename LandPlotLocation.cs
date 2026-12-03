using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x020000A1 RID: 161
	public class LandPlotLocation : IdHandler
	{
		// Token: 0x06000F3C RID: 3900 RVA: 0x0010E2A8 File Offset: 0x0010C4A8
		// Note: this type is marked as 'beforefieldinit'.
		static LandPlotLocation()
		{
			Il2CppClassPointerStore<LandPlotLocation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "LandPlotLocation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LandPlotLocation>.NativeClassPtr);
			LandPlotLocation.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotLocation>.NativeClassPtr, 100665033);
			LandPlotLocation.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotLocation>.NativeClassPtr, 100665034);
			LandPlotLocation.NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotLocation>.NativeClassPtr, 100665035);
			LandPlotLocation.NativeMethodInfoPtr_Replace_Public_GameObject_LandPlot_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotLocation>.NativeClassPtr, 100665036);
			LandPlotLocation.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotLocation>.NativeClassPtr, 100665037);
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x0010E33C File Offset: 0x0010C53C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49050, XrefRangeEnd = 49056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotLocation.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x0010E370 File Offset: 0x0010C570
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49056, XrefRangeEnd = 49063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotLocation.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x0010E3A4 File Offset: 0x0010C5A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49063, XrefRangeEnd = 49065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string IdPrefix()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LandPlotLocation.NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x0010E3E8 File Offset: 0x0010C5E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 49099, RefRangeEnd = 49100, XrefRangeStart = 49065, XrefRangeEnd = 49099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameObject Replace(LandPlot oldLandPlot, GameObject replacementPrefab)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldLandPlot);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(replacementPrefab);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotLocation.NativeMethodInfoPtr_Replace_Public_GameObject_LandPlot_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x0010E44C File Offset: 0x0010C64C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 43666, RefRangeEnd = 43680, XrefRangeStart = 43666, XrefRangeEnd = 43680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LandPlotLocation() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LandPlotLocation>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotLocation.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x0000A00B File Offset: 0x0000820B
		public LandPlotLocation(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04000999 RID: 2457
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x0400099A RID: 2458
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x0400099B RID: 2459
		private static readonly IntPtr NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0;

		// Token: 0x0400099C RID: 2460
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Public_GameObject_LandPlot_GameObject_0;

		// Token: 0x0400099D RID: 2461
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
