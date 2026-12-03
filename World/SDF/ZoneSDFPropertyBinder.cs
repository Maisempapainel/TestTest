using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.VFX;
using UnityEngine.VFX.Utility;

namespace Il2CppMonomiPark.SlimeRancher.World.SDF
{
	// Token: 0x02000466 RID: 1126
	public class ZoneSDFPropertyBinder : VFXBinderBase
	{
		// Token: 0x060061A1 RID: 24993 RVA: 0x0021465C File Offset: 0x0021285C
		// Note: this type is marked as 'beforefieldinit'.
		static ZoneSDFPropertyBinder()
		{
			Il2CppClassPointerStore<ZoneSDFPropertyBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.SDF", "ZoneSDFPropertyBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZoneSDFPropertyBinder>.NativeClassPtr);
			ZoneSDFPropertyBinder.NativeFieldInfoPtr__zoneSDF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFPropertyBinder>.NativeClassPtr, "_zoneSDF");
			ZoneSDFPropertyBinder.NativeFieldInfoPtr__sdfProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFPropertyBinder>.NativeClassPtr, "_sdfProperty");
			ZoneSDFPropertyBinder.NativeFieldInfoPtr__sdfPositionProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFPropertyBinder>.NativeClassPtr, "_sdfPositionProperty");
			ZoneSDFPropertyBinder.NativeFieldInfoPtr__sdfScaleProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFPropertyBinder>.NativeClassPtr, "_sdfScaleProperty");
			ZoneSDFPropertyBinder.NativeFieldInfoPtr_updateContinuously = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFPropertyBinder>.NativeClassPtr, "updateContinuously");
			ZoneSDFPropertyBinder.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFPropertyBinder>.NativeClassPtr, "initialized");
			ZoneSDFPropertyBinder.NativeMethodInfoPtr_OnValidate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDFPropertyBinder>.NativeClassPtr, 100675859);
			ZoneSDFPropertyBinder.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDFPropertyBinder>.NativeClassPtr, 100675860);
			ZoneSDFPropertyBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDFPropertyBinder>.NativeClassPtr, 100675861);
			ZoneSDFPropertyBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDFPropertyBinder>.NativeClassPtr, 100675862);
			ZoneSDFPropertyBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDFPropertyBinder>.NativeClassPtr, 100675863);
		}

		// Token: 0x060061A2 RID: 24994 RVA: 0x00214768 File Offset: 0x00212968
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143383, XrefRangeEnd = 143394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDFPropertyBinder.NativeMethodInfoPtr_OnValidate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061A3 RID: 24995 RVA: 0x0021479C File Offset: 0x0021299C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143394, XrefRangeEnd = 143406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ZoneSDFPropertyBinder.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061A4 RID: 24996 RVA: 0x002147D8 File Offset: 0x002129D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143406, XrefRangeEnd = 143410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsValid(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ZoneSDFPropertyBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060061A5 RID: 24997 RVA: 0x00214830 File Offset: 0x00212A30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143410, XrefRangeEnd = 143413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateBinding(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ZoneSDFPropertyBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061A6 RID: 24998 RVA: 0x00214880 File Offset: 0x00212A80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143413, XrefRangeEnd = 143423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ZoneSDFPropertyBinder() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZoneSDFPropertyBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDFPropertyBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061A7 RID: 24999 RVA: 0x000352CF File Offset: 0x000334CF
		public ZoneSDFPropertyBinder(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F64 RID: 8036
		// (get) Token: 0x060061A8 RID: 25000 RVA: 0x002148BC File Offset: 0x00212ABC
		// (set) Token: 0x060061A9 RID: 25001 RVA: 0x000352D8 File Offset: 0x000334D8
		public unsafe ZoneSDF _zoneSDF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFPropertyBinder.NativeFieldInfoPtr__zoneSDF);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneSDF>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFPropertyBinder.NativeFieldInfoPtr__zoneSDF), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F65 RID: 8037
		// (get) Token: 0x060061AA RID: 25002 RVA: 0x002148EC File Offset: 0x00212AEC
		// (set) Token: 0x060061AB RID: 25003 RVA: 0x000352F7 File Offset: 0x000334F7
		public unsafe int _sdfProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFPropertyBinder.NativeFieldInfoPtr__sdfProperty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFPropertyBinder.NativeFieldInfoPtr__sdfProperty)) = value;
			}
		}

		// Token: 0x17001F66 RID: 8038
		// (get) Token: 0x060061AC RID: 25004 RVA: 0x00214914 File Offset: 0x00212B14
		// (set) Token: 0x060061AD RID: 25005 RVA: 0x00035312 File Offset: 0x00033512
		public unsafe int _sdfPositionProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFPropertyBinder.NativeFieldInfoPtr__sdfPositionProperty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFPropertyBinder.NativeFieldInfoPtr__sdfPositionProperty)) = value;
			}
		}

		// Token: 0x17001F67 RID: 8039
		// (get) Token: 0x060061AE RID: 25006 RVA: 0x0021493C File Offset: 0x00212B3C
		// (set) Token: 0x060061AF RID: 25007 RVA: 0x0003532D File Offset: 0x0003352D
		public unsafe int _sdfScaleProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFPropertyBinder.NativeFieldInfoPtr__sdfScaleProperty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFPropertyBinder.NativeFieldInfoPtr__sdfScaleProperty)) = value;
			}
		}

		// Token: 0x17001F68 RID: 8040
		// (get) Token: 0x060061B0 RID: 25008 RVA: 0x00214964 File Offset: 0x00212B64
		// (set) Token: 0x060061B1 RID: 25009 RVA: 0x00035348 File Offset: 0x00033548
		public unsafe bool updateContinuously
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFPropertyBinder.NativeFieldInfoPtr_updateContinuously);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFPropertyBinder.NativeFieldInfoPtr_updateContinuously)) = value;
			}
		}

		// Token: 0x17001F69 RID: 8041
		// (get) Token: 0x060061B2 RID: 25010 RVA: 0x0021498C File Offset: 0x00212B8C
		// (set) Token: 0x060061B3 RID: 25011 RVA: 0x00035363 File Offset: 0x00033563
		public unsafe bool initialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFPropertyBinder.NativeFieldInfoPtr_initialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFPropertyBinder.NativeFieldInfoPtr_initialized)) = value;
			}
		}

		// Token: 0x04003FBB RID: 16315
		private static readonly IntPtr NativeFieldInfoPtr__zoneSDF;

		// Token: 0x04003FBC RID: 16316
		private static readonly IntPtr NativeFieldInfoPtr__sdfProperty;

		// Token: 0x04003FBD RID: 16317
		private static readonly IntPtr NativeFieldInfoPtr__sdfPositionProperty;

		// Token: 0x04003FBE RID: 16318
		private static readonly IntPtr NativeFieldInfoPtr__sdfScaleProperty;

		// Token: 0x04003FBF RID: 16319
		private static readonly IntPtr NativeFieldInfoPtr_updateContinuously;

		// Token: 0x04003FC0 RID: 16320
		private static readonly IntPtr NativeFieldInfoPtr_initialized;

		// Token: 0x04003FC1 RID: 16321
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Private_Void_0;

		// Token: 0x04003FC2 RID: 16322
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0;

		// Token: 0x04003FC3 RID: 16323
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0;

		// Token: 0x04003FC4 RID: 16324
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0;

		// Token: 0x04003FC5 RID: 16325
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
