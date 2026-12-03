using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World.SDF
{
	// Token: 0x02000463 RID: 1123
	public class SDFVisibilityHelper : MonoBehaviour
	{
		// Token: 0x06006138 RID: 24888 RVA: 0x002133E4 File Offset: 0x002115E4
		// Note: this type is marked as 'beforefieldinit'.
		static SDFVisibilityHelper()
		{
			Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.SDF", "SDFVisibilityHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr);
			SDFVisibilityHelper.NativeFieldInfoPtr_sdf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, "sdf");
			SDFVisibilityHelper.NativeFieldInfoPtr_SDFVisDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, "SDFVisDepth");
			SDFVisibilityHelper.NativeFieldInfoPtr_SDFVisXray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, "SDFVisXray");
			SDFVisibilityHelper.NativeFieldInfoPtr_xrayMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, "xrayMode");
			SDFVisibilityHelper.NativeFieldInfoPtr_quadsHidden = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, "quadsHidden");
			SDFVisibilityHelper.NativeFieldInfoPtr_sdfDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, "sdfDistance");
			SDFVisibilityHelper.NativeFieldInfoPtr_isInside = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, "isInside");
			SDFVisibilityHelper.NativeFieldInfoPtr_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, "Instance");
			SDFVisibilityHelper.NativeMethodInfoPtr_ResetStaticState_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, 100675827);
			SDFVisibilityHelper.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, 100675828);
			SDFVisibilityHelper.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, 100675829);
			SDFVisibilityHelper.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, 100675830);
			SDFVisibilityHelper.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, 100675831);
			SDFVisibilityHelper.NativeMethodInfoPtr_ToggleHdeQuads_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, 100675832);
			SDFVisibilityHelper.NativeMethodInfoPtr_HideQuadsInHierarchy_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, 100675833);
			SDFVisibilityHelper.NativeMethodInfoPtr_FindApplyZoneSDF_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, 100675834);
			SDFVisibilityHelper.NativeMethodInfoPtr_ApplySDF_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, 100675835);
			SDFVisibilityHelper.NativeMethodInfoPtr_ToggleXray_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, 100675836);
			SDFVisibilityHelper.NativeMethodInfoPtr_UpdateXrayMode_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, 100675837);
			SDFVisibilityHelper.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr, 100675838);
		}

		// Token: 0x06006139 RID: 24889 RVA: 0x002135A4 File Offset: 0x002117A4
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ResetStaticState()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SDFVisibilityHelper.NativeMethodInfoPtr_ResetStaticState_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600613A RID: 24890 RVA: 0x002135CC File Offset: 0x002117CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143052, XrefRangeEnd = 143058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SDFVisibilityHelper.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600613B RID: 24891 RVA: 0x00213600 File Offset: 0x00211800
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SDFVisibilityHelper.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600613C RID: 24892 RVA: 0x00213634 File Offset: 0x00211834
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SDFVisibilityHelper.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600613D RID: 24893 RVA: 0x00213668 File Offset: 0x00211868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143058, XrefRangeEnd = 143065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SDFVisibilityHelper.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600613E RID: 24894 RVA: 0x0021369C File Offset: 0x0021189C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143065, XrefRangeEnd = 143066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ToggleHdeQuads()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SDFVisibilityHelper.NativeMethodInfoPtr_ToggleHdeQuads_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600613F RID: 24895 RVA: 0x002136D0 File Offset: 0x002118D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 143105, RefRangeEnd = 143107, XrefRangeStart = 143066, XrefRangeEnd = 143105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HideQuadsInHierarchy(bool hideQuads)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref hideQuads;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SDFVisibilityHelper.NativeMethodInfoPtr_HideQuadsInHierarchy_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006140 RID: 24896 RVA: 0x00213710 File Offset: 0x00211910
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 143148, RefRangeEnd = 143149, XrefRangeStart = 143107, XrefRangeEnd = 143148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FindApplyZoneSDF()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SDFVisibilityHelper.NativeMethodInfoPtr_FindApplyZoneSDF_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006141 RID: 24897 RVA: 0x00213744 File Offset: 0x00211944
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143149, XrefRangeEnd = 143170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplySDF()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SDFVisibilityHelper.NativeMethodInfoPtr_ApplySDF_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006142 RID: 24898 RVA: 0x00213778 File Offset: 0x00211978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143170, XrefRangeEnd = 143179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ToggleXray()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SDFVisibilityHelper.NativeMethodInfoPtr_ToggleXray_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006143 RID: 24899 RVA: 0x002137AC File Offset: 0x002119AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143179, XrefRangeEnd = 143188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateXrayMode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SDFVisibilityHelper.NativeMethodInfoPtr_UpdateXrayMode_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006144 RID: 24900 RVA: 0x002137E0 File Offset: 0x002119E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143188, XrefRangeEnd = 143189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SDFVisibilityHelper() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SDFVisibilityHelper>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SDFVisibilityHelper.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006145 RID: 24901 RVA: 0x00034F41 File Offset: 0x00033141
		public SDFVisibilityHelper(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F3D RID: 7997
		// (get) Token: 0x06006146 RID: 24902 RVA: 0x0021381C File Offset: 0x00211A1C
		// (set) Token: 0x06006147 RID: 24903 RVA: 0x00034F4A File Offset: 0x0003314A
		public unsafe SDF sdf
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDFVisibilityHelper.NativeFieldInfoPtr_sdf);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SDF>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDFVisibilityHelper.NativeFieldInfoPtr_sdf), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F3E RID: 7998
		// (get) Token: 0x06006148 RID: 24904 RVA: 0x0021384C File Offset: 0x00211A4C
		// (set) Token: 0x06006149 RID: 24905 RVA: 0x00034F69 File Offset: 0x00033169
		public unsafe Material SDFVisDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDFVisibilityHelper.NativeFieldInfoPtr_SDFVisDepth);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDFVisibilityHelper.NativeFieldInfoPtr_SDFVisDepth), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F3F RID: 7999
		// (get) Token: 0x0600614A RID: 24906 RVA: 0x0021387C File Offset: 0x00211A7C
		// (set) Token: 0x0600614B RID: 24907 RVA: 0x00034F88 File Offset: 0x00033188
		public unsafe Material SDFVisXray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDFVisibilityHelper.NativeFieldInfoPtr_SDFVisXray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDFVisibilityHelper.NativeFieldInfoPtr_SDFVisXray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F40 RID: 8000
		// (get) Token: 0x0600614C RID: 24908 RVA: 0x002138AC File Offset: 0x00211AAC
		// (set) Token: 0x0600614D RID: 24909 RVA: 0x00034FA7 File Offset: 0x000331A7
		public unsafe bool xrayMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDFVisibilityHelper.NativeFieldInfoPtr_xrayMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDFVisibilityHelper.NativeFieldInfoPtr_xrayMode)) = value;
			}
		}

		// Token: 0x17001F41 RID: 8001
		// (get) Token: 0x0600614E RID: 24910 RVA: 0x002138D4 File Offset: 0x00211AD4
		// (set) Token: 0x0600614F RID: 24911 RVA: 0x00034FC2 File Offset: 0x000331C2
		public unsafe bool quadsHidden
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDFVisibilityHelper.NativeFieldInfoPtr_quadsHidden);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDFVisibilityHelper.NativeFieldInfoPtr_quadsHidden)) = value;
			}
		}

		// Token: 0x17001F42 RID: 8002
		// (get) Token: 0x06006150 RID: 24912 RVA: 0x002138FC File Offset: 0x00211AFC
		// (set) Token: 0x06006151 RID: 24913 RVA: 0x00034FDD File Offset: 0x000331DD
		public unsafe float sdfDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDFVisibilityHelper.NativeFieldInfoPtr_sdfDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDFVisibilityHelper.NativeFieldInfoPtr_sdfDistance)) = value;
			}
		}

		// Token: 0x17001F43 RID: 8003
		// (get) Token: 0x06006152 RID: 24914 RVA: 0x00213924 File Offset: 0x00211B24
		// (set) Token: 0x06006153 RID: 24915 RVA: 0x00034FF8 File Offset: 0x000331F8
		public unsafe bool isInside
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDFVisibilityHelper.NativeFieldInfoPtr_isInside);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SDFVisibilityHelper.NativeFieldInfoPtr_isInside)) = value;
			}
		}

		// Token: 0x17001F44 RID: 8004
		// (get) Token: 0x06006154 RID: 24916 RVA: 0x0021394C File Offset: 0x00211B4C
		// (set) Token: 0x06006155 RID: 24917 RVA: 0x00035013 File Offset: 0x00033213
		public unsafe static SDFVisibilityHelper Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SDFVisibilityHelper.NativeFieldInfoPtr_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SDFVisibilityHelper>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SDFVisibilityHelper.NativeFieldInfoPtr_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003F7A RID: 16250
		private static readonly IntPtr NativeFieldInfoPtr_sdf;

		// Token: 0x04003F7B RID: 16251
		private static readonly IntPtr NativeFieldInfoPtr_SDFVisDepth;

		// Token: 0x04003F7C RID: 16252
		private static readonly IntPtr NativeFieldInfoPtr_SDFVisXray;

		// Token: 0x04003F7D RID: 16253
		private static readonly IntPtr NativeFieldInfoPtr_xrayMode;

		// Token: 0x04003F7E RID: 16254
		private static readonly IntPtr NativeFieldInfoPtr_quadsHidden;

		// Token: 0x04003F7F RID: 16255
		private static readonly IntPtr NativeFieldInfoPtr_sdfDistance;

		// Token: 0x04003F80 RID: 16256
		private static readonly IntPtr NativeFieldInfoPtr_isInside;

		// Token: 0x04003F81 RID: 16257
		private static readonly IntPtr NativeFieldInfoPtr_Instance;

		// Token: 0x04003F82 RID: 16258
		private static readonly IntPtr NativeMethodInfoPtr_ResetStaticState_Private_Static_Void_0;

		// Token: 0x04003F83 RID: 16259
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04003F84 RID: 16260
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04003F85 RID: 16261
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04003F86 RID: 16262
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04003F87 RID: 16263
		private static readonly IntPtr NativeMethodInfoPtr_ToggleHdeQuads_Private_Void_0;

		// Token: 0x04003F88 RID: 16264
		private static readonly IntPtr NativeMethodInfoPtr_HideQuadsInHierarchy_Public_Void_Boolean_0;

		// Token: 0x04003F89 RID: 16265
		private static readonly IntPtr NativeMethodInfoPtr_FindApplyZoneSDF_Public_Void_0;

		// Token: 0x04003F8A RID: 16266
		private static readonly IntPtr NativeMethodInfoPtr_ApplySDF_Public_Void_0;

		// Token: 0x04003F8B RID: 16267
		private static readonly IntPtr NativeMethodInfoPtr_ToggleXray_Public_Void_0;

		// Token: 0x04003F8C RID: 16268
		private static readonly IntPtr NativeMethodInfoPtr_UpdateXrayMode_Public_Void_0;

		// Token: 0x04003F8D RID: 16269
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
