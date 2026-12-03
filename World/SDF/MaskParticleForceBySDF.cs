using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.VFX.Weather;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World.SDF
{
	// Token: 0x02000461 RID: 1121
	public class MaskParticleForceBySDF : MonoBehaviour
	{
		// Token: 0x06006117 RID: 24855 RVA: 0x00212E90 File Offset: 0x00211090
		// Note: this type is marked as 'beforefieldinit'.
		static MaskParticleForceBySDF()
		{
			Il2CppClassPointerStore<MaskParticleForceBySDF>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.SDF", "MaskParticleForceBySDF");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MaskParticleForceBySDF>.NativeClassPtr);
			MaskParticleForceBySDF.NativeFieldInfoPtr_insideOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskParticleForceBySDF>.NativeClassPtr, "insideOffset");
			MaskParticleForceBySDF.NativeFieldInfoPtr_distanceScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskParticleForceBySDF>.NativeClassPtr, "distanceScale");
			MaskParticleForceBySDF.NativeFieldInfoPtr_useLayerMasking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskParticleForceBySDF>.NativeClassPtr, "useLayerMasking");
			MaskParticleForceBySDF.NativeFieldInfoPtr_insideLayers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskParticleForceBySDF>.NativeClassPtr, "insideLayers");
			MaskParticleForceBySDF.NativeFieldInfoPtr_outsideLayers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskParticleForceBySDF>.NativeClassPtr, "outsideLayers");
			MaskParticleForceBySDF.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskParticleForceBySDF>.NativeClassPtr, "initialized");
			MaskParticleForceBySDF.NativeFieldInfoPtr_WeatherAreaMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskParticleForceBySDF>.NativeClassPtr, "WeatherAreaMask");
			MaskParticleForceBySDF.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskParticleForceBySDF>.NativeClassPtr, 100675820);
			MaskParticleForceBySDF.NativeMethodInfoPtr_Init_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskParticleForceBySDF>.NativeClassPtr, 100675821);
			MaskParticleForceBySDF.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskParticleForceBySDF>.NativeClassPtr, 100675822);
		}

		// Token: 0x06006118 RID: 24856 RVA: 0x00212F88 File Offset: 0x00211188
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142989, XrefRangeEnd = 142991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskParticleForceBySDF.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006119 RID: 24857 RVA: 0x00212FBC File Offset: 0x002111BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 143020, RefRangeEnd = 143021, XrefRangeStart = 142991, XrefRangeEnd = 143020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskParticleForceBySDF.NativeMethodInfoPtr_Init_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600611A RID: 24858 RVA: 0x00212FF0 File Offset: 0x002111F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143021, XrefRangeEnd = 143024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MaskParticleForceBySDF() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MaskParticleForceBySDF>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskParticleForceBySDF.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600611B RID: 24859 RVA: 0x00034DFE File Offset: 0x00032FFE
		public MaskParticleForceBySDF(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F32 RID: 7986
		// (get) Token: 0x0600611C RID: 24860 RVA: 0x0021302C File Offset: 0x0021122C
		// (set) Token: 0x0600611D RID: 24861 RVA: 0x00034E07 File Offset: 0x00033007
		public unsafe float insideOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskParticleForceBySDF.NativeFieldInfoPtr_insideOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskParticleForceBySDF.NativeFieldInfoPtr_insideOffset)) = value;
			}
		}

		// Token: 0x17001F33 RID: 7987
		// (get) Token: 0x0600611E RID: 24862 RVA: 0x00213054 File Offset: 0x00211254
		// (set) Token: 0x0600611F RID: 24863 RVA: 0x00034E22 File Offset: 0x00033022
		public unsafe float distanceScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskParticleForceBySDF.NativeFieldInfoPtr_distanceScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskParticleForceBySDF.NativeFieldInfoPtr_distanceScale)) = value;
			}
		}

		// Token: 0x17001F34 RID: 7988
		// (get) Token: 0x06006120 RID: 24864 RVA: 0x0021307C File Offset: 0x0021127C
		// (set) Token: 0x06006121 RID: 24865 RVA: 0x00034E3D File Offset: 0x0003303D
		public unsafe bool useLayerMasking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskParticleForceBySDF.NativeFieldInfoPtr_useLayerMasking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskParticleForceBySDF.NativeFieldInfoPtr_useLayerMasking)) = value;
			}
		}

		// Token: 0x17001F35 RID: 7989
		// (get) Token: 0x06006122 RID: 24866 RVA: 0x002130A4 File Offset: 0x002112A4
		// (set) Token: 0x06006123 RID: 24867 RVA: 0x00034E58 File Offset: 0x00033058
		public unsafe LayerMask insideLayers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskParticleForceBySDF.NativeFieldInfoPtr_insideLayers);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskParticleForceBySDF.NativeFieldInfoPtr_insideLayers)) = value;
			}
		}

		// Token: 0x17001F36 RID: 7990
		// (get) Token: 0x06006124 RID: 24868 RVA: 0x002130CC File Offset: 0x002112CC
		// (set) Token: 0x06006125 RID: 24869 RVA: 0x00034E73 File Offset: 0x00033073
		public unsafe LayerMask outsideLayers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskParticleForceBySDF.NativeFieldInfoPtr_outsideLayers);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskParticleForceBySDF.NativeFieldInfoPtr_outsideLayers)) = value;
			}
		}

		// Token: 0x17001F37 RID: 7991
		// (get) Token: 0x06006126 RID: 24870 RVA: 0x002130F4 File Offset: 0x002112F4
		// (set) Token: 0x06006127 RID: 24871 RVA: 0x00034E8E File Offset: 0x0003308E
		public unsafe bool initialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskParticleForceBySDF.NativeFieldInfoPtr_initialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskParticleForceBySDF.NativeFieldInfoPtr_initialized)) = value;
			}
		}

		// Token: 0x17001F38 RID: 7992
		// (get) Token: 0x06006128 RID: 24872 RVA: 0x0021311C File Offset: 0x0021131C
		// (set) Token: 0x06006129 RID: 24873 RVA: 0x00034EA9 File Offset: 0x000330A9
		public unsafe WeatherVFXControl.Weather WeatherAreaMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskParticleForceBySDF.NativeFieldInfoPtr_WeatherAreaMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskParticleForceBySDF.NativeFieldInfoPtr_WeatherAreaMask)) = value;
			}
		}

		// Token: 0x04003F68 RID: 16232
		private static readonly IntPtr NativeFieldInfoPtr_insideOffset;

		// Token: 0x04003F69 RID: 16233
		private static readonly IntPtr NativeFieldInfoPtr_distanceScale;

		// Token: 0x04003F6A RID: 16234
		private static readonly IntPtr NativeFieldInfoPtr_useLayerMasking;

		// Token: 0x04003F6B RID: 16235
		private static readonly IntPtr NativeFieldInfoPtr_insideLayers;

		// Token: 0x04003F6C RID: 16236
		private static readonly IntPtr NativeFieldInfoPtr_outsideLayers;

		// Token: 0x04003F6D RID: 16237
		private static readonly IntPtr NativeFieldInfoPtr_initialized;

		// Token: 0x04003F6E RID: 16238
		private static readonly IntPtr NativeFieldInfoPtr_WeatherAreaMask;

		// Token: 0x04003F6F RID: 16239
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04003F70 RID: 16240
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_0;

		// Token: 0x04003F71 RID: 16241
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
