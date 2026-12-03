using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.VFX.Weather;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World.SDF
{
	// Token: 0x02000465 RID: 1125
	public class ZoneSDFMaterialBinder : MonoBehaviour
	{
		// Token: 0x06006185 RID: 24965 RVA: 0x00214258 File Offset: 0x00212458
		// Note: this type is marked as 'beforefieldinit'.
		static ZoneSDFMaterialBinder()
		{
			Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.SDF", "ZoneSDFMaterialBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr);
			ZoneSDFMaterialBinder.NativeFieldInfoPtr__zoneSDF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr, "_zoneSDF");
			ZoneSDFMaterialBinder.NativeFieldInfoPtr__weatherMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr, "_weatherMask");
			ZoneSDFMaterialBinder.NativeFieldInfoPtr__sdfProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr, "_sdfProperty");
			ZoneSDFMaterialBinder.NativeFieldInfoPtr__sdfPositionProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr, "_sdfPositionProperty");
			ZoneSDFMaterialBinder.NativeFieldInfoPtr__sdfScaleProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr, "_sdfScaleProperty");
			ZoneSDFMaterialBinder.NativeFieldInfoPtr__weatherMaskSDFProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr, "_weatherMaskSDFProperty");
			ZoneSDFMaterialBinder.NativeFieldInfoPtr__weatherMaskSDFPositionProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr, "_weatherMaskSDFPositionProperty");
			ZoneSDFMaterialBinder.NativeFieldInfoPtr__weatherMaskSDFScaleProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr, "_weatherMaskSDFScaleProperty");
			ZoneSDFMaterialBinder.NativeFieldInfoPtr__weatherMaskExistseProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr, "_weatherMaskExistseProperty");
			ZoneSDFMaterialBinder.NativeFieldInfoPtr__sdfMaterialRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr, "_sdfMaterialRenderer");
			ZoneSDFMaterialBinder.NativeFieldInfoPtr__sdfMaterialDecalProjector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr, "_sdfMaterialDecalProjector");
			ZoneSDFMaterialBinder.NativeMethodInfoPtr_OnValidate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr, 100675855);
			ZoneSDFMaterialBinder.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr, 100675856);
			ZoneSDFMaterialBinder.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr, 100675857);
			ZoneSDFMaterialBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr, 100675858);
		}

		// Token: 0x06006186 RID: 24966 RVA: 0x002143B4 File Offset: 0x002125B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143270, XrefRangeEnd = 143281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDFMaterialBinder.NativeMethodInfoPtr_OnValidate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006187 RID: 24967 RVA: 0x002143E8 File Offset: 0x002125E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143281, XrefRangeEnd = 143348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDFMaterialBinder.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006188 RID: 24968 RVA: 0x0021441C File Offset: 0x0021261C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143348, XrefRangeEnd = 143361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDFMaterialBinder.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006189 RID: 24969 RVA: 0x00214450 File Offset: 0x00212650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143361, XrefRangeEnd = 143383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ZoneSDFMaterialBinder() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZoneSDFMaterialBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDFMaterialBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600618A RID: 24970 RVA: 0x00035191 File Offset: 0x00033391
		public ZoneSDFMaterialBinder(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F59 RID: 8025
		// (get) Token: 0x0600618B RID: 24971 RVA: 0x0021448C File Offset: 0x0021268C
		// (set) Token: 0x0600618C RID: 24972 RVA: 0x0003519A File Offset: 0x0003339A
		public unsafe ZoneSDF _zoneSDF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__zoneSDF);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneSDF>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__zoneSDF), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F5A RID: 8026
		// (get) Token: 0x0600618D RID: 24973 RVA: 0x002144BC File Offset: 0x002126BC
		// (set) Token: 0x0600618E RID: 24974 RVA: 0x000351B9 File Offset: 0x000333B9
		public unsafe WeatherVFXControl.Weather _weatherMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__weatherMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__weatherMask)) = value;
			}
		}

		// Token: 0x17001F5B RID: 8027
		// (get) Token: 0x0600618F RID: 24975 RVA: 0x002144E4 File Offset: 0x002126E4
		// (set) Token: 0x06006190 RID: 24976 RVA: 0x000351D4 File Offset: 0x000333D4
		public unsafe int _sdfProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__sdfProperty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__sdfProperty)) = value;
			}
		}

		// Token: 0x17001F5C RID: 8028
		// (get) Token: 0x06006191 RID: 24977 RVA: 0x0021450C File Offset: 0x0021270C
		// (set) Token: 0x06006192 RID: 24978 RVA: 0x000351EF File Offset: 0x000333EF
		public unsafe int _sdfPositionProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__sdfPositionProperty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__sdfPositionProperty)) = value;
			}
		}

		// Token: 0x17001F5D RID: 8029
		// (get) Token: 0x06006193 RID: 24979 RVA: 0x00214534 File Offset: 0x00212734
		// (set) Token: 0x06006194 RID: 24980 RVA: 0x0003520A File Offset: 0x0003340A
		public unsafe int _sdfScaleProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__sdfScaleProperty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__sdfScaleProperty)) = value;
			}
		}

		// Token: 0x17001F5E RID: 8030
		// (get) Token: 0x06006195 RID: 24981 RVA: 0x0021455C File Offset: 0x0021275C
		// (set) Token: 0x06006196 RID: 24982 RVA: 0x00035225 File Offset: 0x00033425
		public unsafe int _weatherMaskSDFProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__weatherMaskSDFProperty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__weatherMaskSDFProperty)) = value;
			}
		}

		// Token: 0x17001F5F RID: 8031
		// (get) Token: 0x06006197 RID: 24983 RVA: 0x00214584 File Offset: 0x00212784
		// (set) Token: 0x06006198 RID: 24984 RVA: 0x00035240 File Offset: 0x00033440
		public unsafe int _weatherMaskSDFPositionProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__weatherMaskSDFPositionProperty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__weatherMaskSDFPositionProperty)) = value;
			}
		}

		// Token: 0x17001F60 RID: 8032
		// (get) Token: 0x06006199 RID: 24985 RVA: 0x002145AC File Offset: 0x002127AC
		// (set) Token: 0x0600619A RID: 24986 RVA: 0x0003525B File Offset: 0x0003345B
		public unsafe int _weatherMaskSDFScaleProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__weatherMaskSDFScaleProperty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__weatherMaskSDFScaleProperty)) = value;
			}
		}

		// Token: 0x17001F61 RID: 8033
		// (get) Token: 0x0600619B RID: 24987 RVA: 0x002145D4 File Offset: 0x002127D4
		// (set) Token: 0x0600619C RID: 24988 RVA: 0x00035276 File Offset: 0x00033476
		public unsafe int _weatherMaskExistseProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__weatherMaskExistseProperty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__weatherMaskExistseProperty)) = value;
			}
		}

		// Token: 0x17001F62 RID: 8034
		// (get) Token: 0x0600619D RID: 24989 RVA: 0x002145FC File Offset: 0x002127FC
		// (set) Token: 0x0600619E RID: 24990 RVA: 0x00035291 File Offset: 0x00033491
		public unsafe Material _sdfMaterialRenderer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__sdfMaterialRenderer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__sdfMaterialRenderer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F63 RID: 8035
		// (get) Token: 0x0600619F RID: 24991 RVA: 0x0021462C File Offset: 0x0021282C
		// (set) Token: 0x060061A0 RID: 24992 RVA: 0x000352B0 File Offset: 0x000334B0
		public unsafe Material _sdfMaterialDecalProjector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__sdfMaterialDecalProjector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDFMaterialBinder.NativeFieldInfoPtr__sdfMaterialDecalProjector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003FAC RID: 16300
		private static readonly IntPtr NativeFieldInfoPtr__zoneSDF;

		// Token: 0x04003FAD RID: 16301
		private static readonly IntPtr NativeFieldInfoPtr__weatherMask;

		// Token: 0x04003FAE RID: 16302
		private static readonly IntPtr NativeFieldInfoPtr__sdfProperty;

		// Token: 0x04003FAF RID: 16303
		private static readonly IntPtr NativeFieldInfoPtr__sdfPositionProperty;

		// Token: 0x04003FB0 RID: 16304
		private static readonly IntPtr NativeFieldInfoPtr__sdfScaleProperty;

		// Token: 0x04003FB1 RID: 16305
		private static readonly IntPtr NativeFieldInfoPtr__weatherMaskSDFProperty;

		// Token: 0x04003FB2 RID: 16306
		private static readonly IntPtr NativeFieldInfoPtr__weatherMaskSDFPositionProperty;

		// Token: 0x04003FB3 RID: 16307
		private static readonly IntPtr NativeFieldInfoPtr__weatherMaskSDFScaleProperty;

		// Token: 0x04003FB4 RID: 16308
		private static readonly IntPtr NativeFieldInfoPtr__weatherMaskExistseProperty;

		// Token: 0x04003FB5 RID: 16309
		private static readonly IntPtr NativeFieldInfoPtr__sdfMaterialRenderer;

		// Token: 0x04003FB6 RID: 16310
		private static readonly IntPtr NativeFieldInfoPtr__sdfMaterialDecalProjector;

		// Token: 0x04003FB7 RID: 16311
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Private_Void_0;

		// Token: 0x04003FB8 RID: 16312
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04003FB9 RID: 16313
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04003FBA RID: 16314
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
