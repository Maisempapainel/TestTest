using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200043B RID: 1083
	public class InRanchOverride : MonoBehaviour
	{
		// Token: 0x06005DFB RID: 24059 RVA: 0x0020982C File Offset: 0x00207A2C
		// Note: this type is marked as 'beforefieldinit'.
		static InRanchOverride()
		{
			Il2CppClassPointerStore<InRanchOverride>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "InRanchOverride");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InRanchOverride>.NativeClassPtr);
			InRanchOverride.NativeFieldInfoPtr_ALL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InRanchOverride>.NativeClassPtr, "ALL");
			InRanchOverride.NativeFieldInfoPtr__inRanch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InRanchOverride>.NativeClassPtr, "_inRanch");
			InRanchOverride.NativeFieldInfoPtr__debugMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InRanchOverride>.NativeClassPtr, "_debugMaterial");
			InRanchOverride.NativeFieldInfoPtr__debugMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InRanchOverride>.NativeClassPtr, "_debugMesh");
			InRanchOverride.NativeMethodInfoPtr_Override_Public_Static_Void_byref_Bounds_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InRanchOverride>.NativeClassPtr, 100675479);
			InRanchOverride.NativeMethodInfoPtr_Bounds_Private_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InRanchOverride>.NativeClassPtr, 100675480);
			InRanchOverride.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InRanchOverride>.NativeClassPtr, 100675481);
			InRanchOverride.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InRanchOverride>.NativeClassPtr, 100675482);
			InRanchOverride.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InRanchOverride>.NativeClassPtr, 100675483);
		}

		// Token: 0x06005DFC RID: 24060 RVA: 0x00209910 File Offset: 0x00207B10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 140570, RefRangeEnd = 140571, XrefRangeStart = 140546, XrefRangeEnd = 140570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Override([In] ref Bounds bounds, ref bool inRanch)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &bounds;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &inRanch;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InRanchOverride.NativeMethodInfoPtr_Override_Public_Static_Void_byref_Bounds_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005DFD RID: 24061 RVA: 0x00209950 File Offset: 0x00207B50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140571, XrefRangeEnd = 140574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Bounds Bounds()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InRanchOverride.NativeMethodInfoPtr_Bounds_Private_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005DFE RID: 24062 RVA: 0x0020998C File Offset: 0x00207B8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140574, XrefRangeEnd = 140584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InRanchOverride.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005DFF RID: 24063 RVA: 0x002099C0 File Offset: 0x00207BC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140584, XrefRangeEnd = 140592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InRanchOverride.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E00 RID: 24064 RVA: 0x002099F4 File Offset: 0x00207BF4
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InRanchOverride() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InRanchOverride>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InRanchOverride.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E01 RID: 24065 RVA: 0x00033195 File Offset: 0x00031395
		public InRanchOverride(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E22 RID: 7714
		// (get) Token: 0x06005E02 RID: 24066 RVA: 0x00209A30 File Offset: 0x00207C30
		// (set) Token: 0x06005E03 RID: 24067 RVA: 0x0003319E File Offset: 0x0003139E
		public unsafe static List<InRanchOverride> ALL
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InRanchOverride.NativeFieldInfoPtr_ALL, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<InRanchOverride>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InRanchOverride.NativeFieldInfoPtr_ALL, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E23 RID: 7715
		// (get) Token: 0x06005E04 RID: 24068 RVA: 0x00209A58 File Offset: 0x00207C58
		// (set) Token: 0x06005E05 RID: 24069 RVA: 0x000331B0 File Offset: 0x000313B0
		public unsafe bool _inRanch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InRanchOverride.NativeFieldInfoPtr__inRanch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InRanchOverride.NativeFieldInfoPtr__inRanch)) = value;
			}
		}

		// Token: 0x17001E24 RID: 7716
		// (get) Token: 0x06005E06 RID: 24070 RVA: 0x00209A80 File Offset: 0x00207C80
		// (set) Token: 0x06005E07 RID: 24071 RVA: 0x000331CB File Offset: 0x000313CB
		public unsafe Material _debugMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InRanchOverride.NativeFieldInfoPtr__debugMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InRanchOverride.NativeFieldInfoPtr__debugMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E25 RID: 7717
		// (get) Token: 0x06005E08 RID: 24072 RVA: 0x00209AB0 File Offset: 0x00207CB0
		// (set) Token: 0x06005E09 RID: 24073 RVA: 0x000331EA File Offset: 0x000313EA
		public unsafe Mesh _debugMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InRanchOverride.NativeFieldInfoPtr__debugMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InRanchOverride.NativeFieldInfoPtr__debugMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003D82 RID: 15746
		private static readonly IntPtr NativeFieldInfoPtr_ALL;

		// Token: 0x04003D83 RID: 15747
		private static readonly IntPtr NativeFieldInfoPtr__inRanch;

		// Token: 0x04003D84 RID: 15748
		private static readonly IntPtr NativeFieldInfoPtr__debugMaterial;

		// Token: 0x04003D85 RID: 15749
		private static readonly IntPtr NativeFieldInfoPtr__debugMesh;

		// Token: 0x04003D86 RID: 15750
		private static readonly IntPtr NativeMethodInfoPtr_Override_Public_Static_Void_byref_Bounds_byref_Boolean_0;

		// Token: 0x04003D87 RID: 15751
		private static readonly IntPtr NativeMethodInfoPtr_Bounds_Private_Bounds_0;

		// Token: 0x04003D88 RID: 15752
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04003D89 RID: 15753
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04003D8A RID: 15754
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
