using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World.SDF
{
	// Token: 0x02000462 RID: 1122
	public class SDF : ScriptableObject
	{
		// Token: 0x0600612A RID: 24874 RVA: 0x00213144 File Offset: 0x00211344
		// Note: this type is marked as 'beforefieldinit'.
		static SDF()
		{
			Il2CppClassPointerStore<SDF>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.SDF", "SDF");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SDF>.NativeClassPtr);
			SDF.NativeFieldInfoPtr_SDFTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SDF>.NativeClassPtr, "SDFTexture");
			SDF.NativeFieldInfoPtr_SDFPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SDF>.NativeClassPtr, "SDFPosition");
			SDF.NativeFieldInfoPtr_SDFScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SDF>.NativeClassPtr, "SDFScale");
			SDF.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SDF>.NativeClassPtr, "SceneGroup");
			SDF.NativeMethodInfoPtr_IsInside_Public_Boolean_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SDF>.NativeClassPtr, 100675823);
			SDF.NativeMethodInfoPtr_GetDistance_Public_Single_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SDF>.NativeClassPtr, 100675824);
			SDF.NativeMethodInfoPtr_SampleSDF_Public_Single_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SDF>.NativeClassPtr, 100675825);
			SDF.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SDF>.NativeClassPtr, 100675826);
		}

		// Token: 0x0600612B RID: 24875 RVA: 0x00213214 File Offset: 0x00211414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143024, XrefRangeEnd = 143025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsInside(Vector3 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SDF.NativeMethodInfoPtr_IsInside_Public_Boolean_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600612C RID: 24876 RVA: 0x00213260 File Offset: 0x00211460
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 143026, RefRangeEnd = 143037, XrefRangeStart = 143025, XrefRangeEnd = 143026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetDistance(Vector3 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SDF.NativeMethodInfoPtr_GetDistance_Public_Single_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600612D RID: 24877 RVA: 0x002132AC File Offset: 0x002114AC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 143041, RefRangeEnd = 143052, XrefRangeStart = 143037, XrefRangeEnd = 143041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float SampleSDF(Vector3 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SDF.NativeMethodInfoPtr_SampleSDF_Public_Single_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600612E RID: 24878 RVA: 0x002132F8 File Offset: 0x002114F8
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SDF() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SDF>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SDF.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600612F RID: 24879 RVA: 0x00034EC4 File Offset: 0x000330C4
		public SDF(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F39 RID: 7993
		// (get) Token: 0x06006130 RID: 24880 RVA: 0x00213334 File Offset: 0x00211534
		// (set) Token: 0x06006131 RID: 24881 RVA: 0x00034ECD File Offset: 0x000330CD
		public unsafe Texture3D SDFTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDF.NativeFieldInfoPtr_SDFTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDF.NativeFieldInfoPtr_SDFTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F3A RID: 7994
		// (get) Token: 0x06006132 RID: 24882 RVA: 0x00213364 File Offset: 0x00211564
		// (set) Token: 0x06006133 RID: 24883 RVA: 0x00034EEC File Offset: 0x000330EC
		public unsafe Vector3 SDFPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDF.NativeFieldInfoPtr_SDFPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDF.NativeFieldInfoPtr_SDFPosition)) = value;
			}
		}

		// Token: 0x17001F3B RID: 7995
		// (get) Token: 0x06006134 RID: 24884 RVA: 0x0021338C File Offset: 0x0021158C
		// (set) Token: 0x06006135 RID: 24885 RVA: 0x00034F07 File Offset: 0x00033107
		public unsafe Vector3 SDFScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDF.NativeFieldInfoPtr_SDFScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDF.NativeFieldInfoPtr_SDFScale)) = value;
			}
		}

		// Token: 0x17001F3C RID: 7996
		// (get) Token: 0x06006136 RID: 24886 RVA: 0x002133B4 File Offset: 0x002115B4
		// (set) Token: 0x06006137 RID: 24887 RVA: 0x00034F22 File Offset: 0x00033122
		public unsafe SceneGroup SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDF.NativeFieldInfoPtr_SceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDF.NativeFieldInfoPtr_SceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003F72 RID: 16242
		private static readonly IntPtr NativeFieldInfoPtr_SDFTexture;

		// Token: 0x04003F73 RID: 16243
		private static readonly IntPtr NativeFieldInfoPtr_SDFPosition;

		// Token: 0x04003F74 RID: 16244
		private static readonly IntPtr NativeFieldInfoPtr_SDFScale;

		// Token: 0x04003F75 RID: 16245
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x04003F76 RID: 16246
		private static readonly IntPtr NativeMethodInfoPtr_IsInside_Public_Boolean_Vector3_0;

		// Token: 0x04003F77 RID: 16247
		private static readonly IntPtr NativeMethodInfoPtr_GetDistance_Public_Single_Vector3_0;

		// Token: 0x04003F78 RID: 16248
		private static readonly IntPtr NativeMethodInfoPtr_SampleSDF_Public_Single_Vector3_0;

		// Token: 0x04003F79 RID: 16249
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
