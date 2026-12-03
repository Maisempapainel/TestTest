using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A4F RID: 2639
	public class PaletteMaterialMap : Il2CppSystem.Object
	{
		// Token: 0x0600D6C1 RID: 54977 RVA: 0x003948A0 File Offset: 0x00392AA0
		// Note: this type is marked as 'beforefieldinit'.
		static PaletteMaterialMap()
		{
			Il2CppClassPointerStore<PaletteMaterialMap>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "PaletteMaterialMap");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PaletteMaterialMap>.NativeClassPtr);
			PaletteMaterialMap.NativeFieldInfoPtr__map = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaletteMaterialMap>.NativeClassPtr, "_map");
			PaletteMaterialMap.NativeMethodInfoPtr_RegisterTargetMaterial_Public_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteMaterialMap>.NativeClassPtr, 100689163);
			PaletteMaterialMap.NativeMethodInfoPtr_TryGetPaletteMaterial_Public_Boolean_Material_byref_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteMaterialMap>.NativeClassPtr, 100689164);
			PaletteMaterialMap.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteMaterialMap>.NativeClassPtr, 100689165);
			PaletteMaterialMap.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteMaterialMap>.NativeClassPtr, 100689166);
			PaletteMaterialMap.NativeMethodInfoPtr_ReleaseUnmanagedResources_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteMaterialMap>.NativeClassPtr, 100689167);
			PaletteMaterialMap.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteMaterialMap>.NativeClassPtr, 100689168);
		}

		// Token: 0x0600D6C2 RID: 54978 RVA: 0x0039495C File Offset: 0x00392B5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258838, XrefRangeEnd = 258853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterTargetMaterial(Material material)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteMaterialMap.NativeMethodInfoPtr_RegisterTargetMaterial_Public_Void_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6C3 RID: 54979 RVA: 0x003949A0 File Offset: 0x00392BA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258853, XrefRangeEnd = 258857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetPaletteMaterial(Material mat, out Material paletteMaterial)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PaletteMaterialMap.NativeMethodInfoPtr_TryGetPaletteMaterial_Public_Boolean_Material_byref_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			paletteMaterial = ((intPtr4 == 0) ? null : new Material(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600D6C4 RID: 54980 RVA: 0x00394A10 File Offset: 0x00392C10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258857, XrefRangeEnd = 258861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PaletteMaterialMap.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6C5 RID: 54981 RVA: 0x00394A4C File Offset: 0x00392C4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258861, XrefRangeEnd = 258866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteMaterialMap.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6C6 RID: 54982 RVA: 0x00394A80 File Offset: 0x00392C80
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 258887, RefRangeEnd = 258890, XrefRangeStart = 258866, XrefRangeEnd = 258887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseUnmanagedResources()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteMaterialMap.NativeMethodInfoPtr_ReleaseUnmanagedResources_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6C7 RID: 54983 RVA: 0x00394AB4 File Offset: 0x00392CB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258890, XrefRangeEnd = 258898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PaletteMaterialMap() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PaletteMaterialMap>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteMaterialMap.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6C8 RID: 54984 RVA: 0x00072A72 File Offset: 0x00070C72
		public PaletteMaterialMap(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004401 RID: 17409
		// (get) Token: 0x0600D6C9 RID: 54985 RVA: 0x00394AF0 File Offset: 0x00392CF0
		// (set) Token: 0x0600D6CA RID: 54986 RVA: 0x00072A7B File Offset: 0x00070C7B
		public unsafe Dictionary<Material, Material> _map
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteMaterialMap.NativeFieldInfoPtr__map);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Material, Material>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteMaterialMap.NativeFieldInfoPtr__map), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008C0B RID: 35851
		private static readonly IntPtr NativeFieldInfoPtr__map;

		// Token: 0x04008C0C RID: 35852
		private static readonly IntPtr NativeMethodInfoPtr_RegisterTargetMaterial_Public_Void_Material_0;

		// Token: 0x04008C0D RID: 35853
		private static readonly IntPtr NativeMethodInfoPtr_TryGetPaletteMaterial_Public_Boolean_Material_byref_Material_0;

		// Token: 0x04008C0E RID: 35854
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04008C0F RID: 35855
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04008C10 RID: 35856
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseUnmanagedResources_Private_Void_0;

		// Token: 0x04008C11 RID: 35857
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
