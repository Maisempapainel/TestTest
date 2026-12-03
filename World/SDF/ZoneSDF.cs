using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.VFX.Weather;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World.SDF
{
	// Token: 0x02000464 RID: 1124
	public class ZoneSDF : MonoBehaviour
	{
		// Token: 0x06006156 RID: 24918 RVA: 0x00213974 File Offset: 0x00211B74
		// Note: this type is marked as 'beforefieldinit'.
		static ZoneSDF()
		{
			Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.SDF", "ZoneSDF");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr);
			ZoneSDF.NativeFieldInfoPtr_ZoneSDFTextureProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, "ZoneSDFTextureProperty");
			ZoneSDF.NativeFieldInfoPtr_ZoneSDFPositionProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, "ZoneSDFPositionProperty");
			ZoneSDF.NativeFieldInfoPtr_ZoneSDFScaleProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, "ZoneSDFScaleProperty");
			ZoneSDF.NativeFieldInfoPtr_WindSDFTextureProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, "WindSDFTextureProperty");
			ZoneSDF.NativeFieldInfoPtr_WindSDFPositionProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, "WindSDFPositionProperty");
			ZoneSDF.NativeFieldInfoPtr_WindSDFScaleProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, "WindSDFScaleProperty");
			ZoneSDF.NativeFieldInfoPtr__margin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, "_margin");
			ZoneSDF.NativeFieldInfoPtr__SDFInitialized_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, "<SDFInitialized>k__BackingField");
			ZoneSDF.NativeFieldInfoPtr_sdfAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, "sdfAsset");
			ZoneSDF.NativeFieldInfoPtr_rainThunderstormMaskSdfAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, "rainThunderstormMaskSdfAsset");
			ZoneSDF.NativeFieldInfoPtr_pollenMaskSdfAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, "pollenMaskSdfAsset");
			ZoneSDF.NativeFieldInfoPtr_windMaskSdfAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, "windMaskSdfAsset");
			ZoneSDF.NativeFieldInfoPtr_rainThunderstormZoneSDF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, "rainThunderstormZoneSDF");
			ZoneSDF.NativeFieldInfoPtr_pollenZoneSDF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, "pollenZoneSDF");
			ZoneSDF.NativeFieldInfoPtr_windZoneSDF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, "windZoneSDF");
			ZoneSDF.NativeMethodInfoPtr_get_SDFInitialized_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, 100675839);
			ZoneSDF.NativeMethodInfoPtr_set_SDFInitialized_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, 100675840);
			ZoneSDF.NativeMethodInfoPtr_get_Margin_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, 100675841);
			ZoneSDF.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, 100675842);
			ZoneSDF.NativeMethodInfoPtr_get_SDF_Public_get_Texture3D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, 100675843);
			ZoneSDF.NativeMethodInfoPtr_get_SDFPosition_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, 100675844);
			ZoneSDF.NativeMethodInfoPtr_get_SDFScale_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, 100675845);
			ZoneSDF.NativeMethodInfoPtr_GetWeatherMaskSDF_Public_SDF_Weather_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, 100675846);
			ZoneSDF.NativeMethodInfoPtr_GetCombinedZoneWeatherMaskSDF_Public_SDF_Weather_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, 100675847);
			ZoneSDF.NativeMethodInfoPtr_GetDistance_Public_Single_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, 100675848);
			ZoneSDF.NativeMethodInfoPtr_GetInsideness_Public_Insideness_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, 100675849);
			ZoneSDF.NativeMethodInfoPtr_GetWeatherMaskDistance_Public_Nullable_1_Single_Vector3_Weather_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, 100675850);
			ZoneSDF.NativeMethodInfoPtr_GetCombinedInsideWeatherMaskDistance_Public_Single_Vector3_Weather_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, 100675851);
			ZoneSDF.NativeMethodInfoPtr_GetExposureToWeather_Public_ExposureToWeather_Vector3_Weather_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, 100675852);
			ZoneSDF.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr, 100675853);
		}

		// Token: 0x17001F54 RID: 8020
		// (get) Token: 0x06006157 RID: 24919 RVA: 0x00213BFC File Offset: 0x00211DFC
		// (set) Token: 0x06006158 RID: 24920 RVA: 0x00213C38 File Offset: 0x00211E38
		public unsafe bool SDFInitialized
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDF.NativeMethodInfoPtr_get_SDFInitialized_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDF.NativeMethodInfoPtr_set_SDFInitialized_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001F55 RID: 8021
		// (get) Token: 0x06006159 RID: 24921 RVA: 0x00213C78 File Offset: 0x00211E78
		public unsafe float Margin
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDF.NativeMethodInfoPtr_get_Margin_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600615A RID: 24922 RVA: 0x00213CB4 File Offset: 0x00211EB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143189, XrefRangeEnd = 143210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDF.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001F56 RID: 8022
		// (get) Token: 0x0600615B RID: 24923 RVA: 0x00213CE8 File Offset: 0x00211EE8
		public unsafe Texture3D SDF
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDF.NativeMethodInfoPtr_get_SDF_Public_get_Texture3D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr3) : null;
			}
		}

		// Token: 0x17001F57 RID: 8023
		// (get) Token: 0x0600615C RID: 24924 RVA: 0x00213D28 File Offset: 0x00211F28
		public unsafe Vector3 SDFPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDF.NativeMethodInfoPtr_get_SDFPosition_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001F58 RID: 8024
		// (get) Token: 0x0600615D RID: 24925 RVA: 0x00213D64 File Offset: 0x00211F64
		public unsafe Vector3 SDFScale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDF.NativeMethodInfoPtr_get_SDFScale_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600615E RID: 24926 RVA: 0x00213DA0 File Offset: 0x00211FA0
		[CallerCount(0)]
		public unsafe SDF GetWeatherMaskSDF(WeatherVFXControl.Weather weatherMask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref weatherMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDF.NativeMethodInfoPtr_GetWeatherMaskSDF_Public_SDF_Weather_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SDF>(intPtr3) : null;
		}

		// Token: 0x0600615F RID: 24927 RVA: 0x00213DEC File Offset: 0x00211FEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 143210, RefRangeEnd = 143211, XrefRangeStart = 143210, XrefRangeEnd = 143210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SDF GetCombinedZoneWeatherMaskSDF(WeatherVFXControl.Weather weatherMask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref weatherMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDF.NativeMethodInfoPtr_GetCombinedZoneWeatherMaskSDF_Public_SDF_Weather_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SDF>(intPtr3) : null;
		}

		// Token: 0x06006160 RID: 24928 RVA: 0x00213E38 File Offset: 0x00212038
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 143212, RefRangeEnd = 143217, XrefRangeStart = 143211, XrefRangeEnd = 143212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetDistance(Vector3 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDF.NativeMethodInfoPtr_GetDistance_Public_Single_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006161 RID: 24929 RVA: 0x00213E84 File Offset: 0x00212084
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 143218, RefRangeEnd = 143219, XrefRangeStart = 143217, XrefRangeEnd = 143218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ZoneSDF.Insideness GetInsideness(Vector3 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDF.NativeMethodInfoPtr_GetInsideness_Public_Insideness_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006162 RID: 24930 RVA: 0x00213ED0 File Offset: 0x002120D0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 143222, RefRangeEnd = 143228, XrefRangeStart = 143219, XrefRangeEnd = 143222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Nullable<float> GetWeatherMaskDistance(Vector3 position, WeatherVFXControl.Weather weatherAreaMask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref position;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weatherAreaMask;
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(ZoneSDF.NativeMethodInfoPtr_GetWeatherMaskDistance_Public_Nullable_1_Single_Vector3_Weather_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new Nullable<float>(pointer);
		}

		// Token: 0x06006163 RID: 24931 RVA: 0x00213F24 File Offset: 0x00212124
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 143252, RefRangeEnd = 143265, XrefRangeStart = 143228, XrefRangeEnd = 143252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetCombinedInsideWeatherMaskDistance(Vector3 position, WeatherVFXControl.Weather weatherAreaMask = WeatherVFXControl.Weather.NONE)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref position;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weatherAreaMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDF.NativeMethodInfoPtr_GetCombinedInsideWeatherMaskDistance_Public_Single_Vector3_Weather_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006164 RID: 24932 RVA: 0x00213F7C File Offset: 0x0021217C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 143266, RefRangeEnd = 143270, XrefRangeStart = 143265, XrefRangeEnd = 143266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ZoneSDF.ExposureToWeather GetExposureToWeather(Vector3 position, WeatherVFXControl.Weather weatherAreaMask = WeatherVFXControl.Weather.NONE)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref position;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weatherAreaMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDF.NativeMethodInfoPtr_GetExposureToWeather_Public_ExposureToWeather_Vector3_Weather_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006165 RID: 24933 RVA: 0x00213FD4 File Offset: 0x002121D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ZoneSDF() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZoneSDF>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneSDF.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006166 RID: 24934 RVA: 0x00035025 File Offset: 0x00033225
		public ZoneSDF(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F45 RID: 8005
		// (get) Token: 0x06006167 RID: 24935 RVA: 0x00214010 File Offset: 0x00212210
		// (set) Token: 0x06006168 RID: 24936 RVA: 0x0003502E File Offset: 0x0003322E
		public unsafe static int ZoneSDFTextureProperty
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ZoneSDF.NativeFieldInfoPtr_ZoneSDFTextureProperty, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZoneSDF.NativeFieldInfoPtr_ZoneSDFTextureProperty, (void*)(&value));
			}
		}

		// Token: 0x17001F46 RID: 8006
		// (get) Token: 0x06006169 RID: 24937 RVA: 0x0021402C File Offset: 0x0021222C
		// (set) Token: 0x0600616A RID: 24938 RVA: 0x0003503C File Offset: 0x0003323C
		public unsafe static int ZoneSDFPositionProperty
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ZoneSDF.NativeFieldInfoPtr_ZoneSDFPositionProperty, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZoneSDF.NativeFieldInfoPtr_ZoneSDFPositionProperty, (void*)(&value));
			}
		}

		// Token: 0x17001F47 RID: 8007
		// (get) Token: 0x0600616B RID: 24939 RVA: 0x00214048 File Offset: 0x00212248
		// (set) Token: 0x0600616C RID: 24940 RVA: 0x0003504A File Offset: 0x0003324A
		public unsafe static int ZoneSDFScaleProperty
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ZoneSDF.NativeFieldInfoPtr_ZoneSDFScaleProperty, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZoneSDF.NativeFieldInfoPtr_ZoneSDFScaleProperty, (void*)(&value));
			}
		}

		// Token: 0x17001F48 RID: 8008
		// (get) Token: 0x0600616D RID: 24941 RVA: 0x00214064 File Offset: 0x00212264
		// (set) Token: 0x0600616E RID: 24942 RVA: 0x00035058 File Offset: 0x00033258
		public unsafe static int WindSDFTextureProperty
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ZoneSDF.NativeFieldInfoPtr_WindSDFTextureProperty, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZoneSDF.NativeFieldInfoPtr_WindSDFTextureProperty, (void*)(&value));
			}
		}

		// Token: 0x17001F49 RID: 8009
		// (get) Token: 0x0600616F RID: 24943 RVA: 0x00214080 File Offset: 0x00212280
		// (set) Token: 0x06006170 RID: 24944 RVA: 0x00035066 File Offset: 0x00033266
		public unsafe static int WindSDFPositionProperty
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ZoneSDF.NativeFieldInfoPtr_WindSDFPositionProperty, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZoneSDF.NativeFieldInfoPtr_WindSDFPositionProperty, (void*)(&value));
			}
		}

		// Token: 0x17001F4A RID: 8010
		// (get) Token: 0x06006171 RID: 24945 RVA: 0x0021409C File Offset: 0x0021229C
		// (set) Token: 0x06006172 RID: 24946 RVA: 0x00035074 File Offset: 0x00033274
		public unsafe static int WindSDFScaleProperty
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ZoneSDF.NativeFieldInfoPtr_WindSDFScaleProperty, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZoneSDF.NativeFieldInfoPtr_WindSDFScaleProperty, (void*)(&value));
			}
		}

		// Token: 0x17001F4B RID: 8011
		// (get) Token: 0x06006173 RID: 24947 RVA: 0x002140B8 File Offset: 0x002122B8
		// (set) Token: 0x06006174 RID: 24948 RVA: 0x00035082 File Offset: 0x00033282
		public unsafe float _margin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr__margin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr__margin)) = value;
			}
		}

		// Token: 0x17001F4C RID: 8012
		// (get) Token: 0x06006175 RID: 24949 RVA: 0x002140E0 File Offset: 0x002122E0
		// (set) Token: 0x06006176 RID: 24950 RVA: 0x0003509D File Offset: 0x0003329D
		public unsafe bool _SDFInitialized_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr__SDFInitialized_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr__SDFInitialized_k__BackingField)) = value;
			}
		}

		// Token: 0x17001F4D RID: 8013
		// (get) Token: 0x06006177 RID: 24951 RVA: 0x00214108 File Offset: 0x00212308
		// (set) Token: 0x06006178 RID: 24952 RVA: 0x000350B8 File Offset: 0x000332B8
		public unsafe SDF sdfAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr_sdfAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SDF>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr_sdfAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F4E RID: 8014
		// (get) Token: 0x06006179 RID: 24953 RVA: 0x00214138 File Offset: 0x00212338
		// (set) Token: 0x0600617A RID: 24954 RVA: 0x000350D7 File Offset: 0x000332D7
		public unsafe SDF rainThunderstormMaskSdfAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr_rainThunderstormMaskSdfAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SDF>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr_rainThunderstormMaskSdfAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F4F RID: 8015
		// (get) Token: 0x0600617B RID: 24955 RVA: 0x00214168 File Offset: 0x00212368
		// (set) Token: 0x0600617C RID: 24956 RVA: 0x000350F6 File Offset: 0x000332F6
		public unsafe SDF pollenMaskSdfAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr_pollenMaskSdfAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SDF>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr_pollenMaskSdfAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F50 RID: 8016
		// (get) Token: 0x0600617D RID: 24957 RVA: 0x00214198 File Offset: 0x00212398
		// (set) Token: 0x0600617E RID: 24958 RVA: 0x00035115 File Offset: 0x00033315
		public unsafe SDF windMaskSdfAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr_windMaskSdfAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SDF>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr_windMaskSdfAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F51 RID: 8017
		// (get) Token: 0x0600617F RID: 24959 RVA: 0x002141C8 File Offset: 0x002123C8
		// (set) Token: 0x06006180 RID: 24960 RVA: 0x00035134 File Offset: 0x00033334
		public unsafe SDF rainThunderstormZoneSDF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr_rainThunderstormZoneSDF);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SDF>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr_rainThunderstormZoneSDF), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F52 RID: 8018
		// (get) Token: 0x06006181 RID: 24961 RVA: 0x002141F8 File Offset: 0x002123F8
		// (set) Token: 0x06006182 RID: 24962 RVA: 0x00035153 File Offset: 0x00033353
		public unsafe SDF pollenZoneSDF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr_pollenZoneSDF);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SDF>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr_pollenZoneSDF), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F53 RID: 8019
		// (get) Token: 0x06006183 RID: 24963 RVA: 0x00214228 File Offset: 0x00212428
		// (set) Token: 0x06006184 RID: 24964 RVA: 0x00035172 File Offset: 0x00033372
		public unsafe SDF windZoneSDF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr_windZoneSDF);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SDF>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneSDF.NativeFieldInfoPtr_windZoneSDF), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003F8E RID: 16270
		private static readonly IntPtr NativeFieldInfoPtr_ZoneSDFTextureProperty;

		// Token: 0x04003F8F RID: 16271
		private static readonly IntPtr NativeFieldInfoPtr_ZoneSDFPositionProperty;

		// Token: 0x04003F90 RID: 16272
		private static readonly IntPtr NativeFieldInfoPtr_ZoneSDFScaleProperty;

		// Token: 0x04003F91 RID: 16273
		private static readonly IntPtr NativeFieldInfoPtr_WindSDFTextureProperty;

		// Token: 0x04003F92 RID: 16274
		private static readonly IntPtr NativeFieldInfoPtr_WindSDFPositionProperty;

		// Token: 0x04003F93 RID: 16275
		private static readonly IntPtr NativeFieldInfoPtr_WindSDFScaleProperty;

		// Token: 0x04003F94 RID: 16276
		private static readonly IntPtr NativeFieldInfoPtr__margin;

		// Token: 0x04003F95 RID: 16277
		private static readonly IntPtr NativeFieldInfoPtr__SDFInitialized_k__BackingField;

		// Token: 0x04003F96 RID: 16278
		private static readonly IntPtr NativeFieldInfoPtr_sdfAsset;

		// Token: 0x04003F97 RID: 16279
		private static readonly IntPtr NativeFieldInfoPtr_rainThunderstormMaskSdfAsset;

		// Token: 0x04003F98 RID: 16280
		private static readonly IntPtr NativeFieldInfoPtr_pollenMaskSdfAsset;

		// Token: 0x04003F99 RID: 16281
		private static readonly IntPtr NativeFieldInfoPtr_windMaskSdfAsset;

		// Token: 0x04003F9A RID: 16282
		private static readonly IntPtr NativeFieldInfoPtr_rainThunderstormZoneSDF;

		// Token: 0x04003F9B RID: 16283
		private static readonly IntPtr NativeFieldInfoPtr_pollenZoneSDF;

		// Token: 0x04003F9C RID: 16284
		private static readonly IntPtr NativeFieldInfoPtr_windZoneSDF;

		// Token: 0x04003F9D RID: 16285
		private static readonly IntPtr NativeMethodInfoPtr_get_SDFInitialized_Public_get_Boolean_0;

		// Token: 0x04003F9E RID: 16286
		private static readonly IntPtr NativeMethodInfoPtr_set_SDFInitialized_Private_set_Void_Boolean_0;

		// Token: 0x04003F9F RID: 16287
		private static readonly IntPtr NativeMethodInfoPtr_get_Margin_Public_get_Single_0;

		// Token: 0x04003FA0 RID: 16288
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04003FA1 RID: 16289
		private static readonly IntPtr NativeMethodInfoPtr_get_SDF_Public_get_Texture3D_0;

		// Token: 0x04003FA2 RID: 16290
		private static readonly IntPtr NativeMethodInfoPtr_get_SDFPosition_Public_get_Vector3_0;

		// Token: 0x04003FA3 RID: 16291
		private static readonly IntPtr NativeMethodInfoPtr_get_SDFScale_Public_get_Vector3_0;

		// Token: 0x04003FA4 RID: 16292
		private static readonly IntPtr NativeMethodInfoPtr_GetWeatherMaskSDF_Public_SDF_Weather_0;

		// Token: 0x04003FA5 RID: 16293
		private static readonly IntPtr NativeMethodInfoPtr_GetCombinedZoneWeatherMaskSDF_Public_SDF_Weather_0;

		// Token: 0x04003FA6 RID: 16294
		private static readonly IntPtr NativeMethodInfoPtr_GetDistance_Public_Single_Vector3_0;

		// Token: 0x04003FA7 RID: 16295
		private static readonly IntPtr NativeMethodInfoPtr_GetInsideness_Public_Insideness_Vector3_0;

		// Token: 0x04003FA8 RID: 16296
		private static readonly IntPtr NativeMethodInfoPtr_GetWeatherMaskDistance_Public_Nullable_1_Single_Vector3_Weather_0;

		// Token: 0x04003FA9 RID: 16297
		private static readonly IntPtr NativeMethodInfoPtr_GetCombinedInsideWeatherMaskDistance_Public_Single_Vector3_Weather_0;

		// Token: 0x04003FAA RID: 16298
		private static readonly IntPtr NativeMethodInfoPtr_GetExposureToWeather_Public_ExposureToWeather_Vector3_Weather_0;

		// Token: 0x04003FAB RID: 16299
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001376 RID: 4982
		[OriginalName("Assembly-CSharp.dll", "", "Insideness")]
		public enum Insideness
		{
			// Token: 0x0400E8C9 RID: 59593
			INSIDE,
			// Token: 0x0400E8CA RID: 59594
			OUTSIDE,
			// Token: 0x0400E8CB RID: 59595
			BOUNDARY
		}

		// Token: 0x02001377 RID: 4983
		[OriginalName("Assembly-CSharp.dll", "", "ExposureToWeather")]
		public enum ExposureToWeather
		{
			// Token: 0x0400E8CD RID: 59597
			UNEXPOSED,
			// Token: 0x0400E8CE RID: 59598
			EXPOSED,
			// Token: 0x0400E8CF RID: 59599
			BOUNDARY
		}
	}
}
