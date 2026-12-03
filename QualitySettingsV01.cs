using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000ACD RID: 2765
	public class QualitySettingsV01 : PersistedDataSet
	{
		// Token: 0x0600E408 RID: 58376 RVA: 0x003BD9C8 File Offset: 0x003BBBC8
		// Note: this type is marked as 'beforefieldinit'.
		static QualitySettingsV01()
		{
			Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "QualitySettingsV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr);
			QualitySettingsV01.NativeFieldInfoPtr_Lighting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr, "Lighting");
			QualitySettingsV01.NativeFieldInfoPtr_Textures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr, "Textures");
			QualitySettingsV01.NativeFieldInfoPtr_Antialiasing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr, "Antialiasing");
			QualitySettingsV01.NativeFieldInfoPtr_Shadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr, "Shadows");
			QualitySettingsV01.NativeFieldInfoPtr_Particles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr, "Particles");
			QualitySettingsV01.NativeFieldInfoPtr_ModelDetail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr, "ModelDetail");
			QualitySettingsV01.NativeFieldInfoPtr_WaterDetail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr, "WaterDetail");
			QualitySettingsV01.NativeFieldInfoPtr_AmbientOcclusion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr, "AmbientOcclusion");
			QualitySettingsV01.NativeFieldInfoPtr_Bloom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr, "Bloom");
			QualitySettingsV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr, 100690585);
			QualitySettingsV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr, 100690586);
			QualitySettingsV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr, 100690587);
			QualitySettingsV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr, 100690588);
			QualitySettingsV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr, 100690589);
		}

		// Token: 0x170048FD RID: 18685
		// (get) Token: 0x0600E409 RID: 58377 RVA: 0x003BDB10 File Offset: 0x003BBD10
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284682, XrefRangeEnd = 284684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), QualitySettingsV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170048FE RID: 18686
		// (get) Token: 0x0600E40A RID: 58378 RVA: 0x003BDB54 File Offset: 0x003BBD54
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), QualitySettingsV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E40B RID: 58379 RVA: 0x003BDB9C File Offset: 0x003BBD9C
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), QualitySettingsV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E40C RID: 58380 RVA: 0x003BDBEC File Offset: 0x003BBDEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284684, XrefRangeEnd = 284685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), QualitySettingsV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E40D RID: 58381 RVA: 0x003BDC3C File Offset: 0x003BBE3C
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QualitySettingsV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QualitySettingsV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualitySettingsV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E40E RID: 58382 RVA: 0x0007AC10 File Offset: 0x00078E10
		public QualitySettingsV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170048F4 RID: 18676
		// (get) Token: 0x0600E40F RID: 58383 RVA: 0x003BDC78 File Offset: 0x003BBE78
		// (set) Token: 0x0600E410 RID: 58384 RVA: 0x0007AC19 File Offset: 0x00078E19
		public unsafe int Lighting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_Lighting);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_Lighting)) = value;
			}
		}

		// Token: 0x170048F5 RID: 18677
		// (get) Token: 0x0600E411 RID: 58385 RVA: 0x003BDCA0 File Offset: 0x003BBEA0
		// (set) Token: 0x0600E412 RID: 58386 RVA: 0x0007AC34 File Offset: 0x00078E34
		public unsafe int Textures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_Textures);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_Textures)) = value;
			}
		}

		// Token: 0x170048F6 RID: 18678
		// (get) Token: 0x0600E413 RID: 58387 RVA: 0x003BDCC8 File Offset: 0x003BBEC8
		// (set) Token: 0x0600E414 RID: 58388 RVA: 0x0007AC4F File Offset: 0x00078E4F
		public unsafe int Antialiasing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_Antialiasing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_Antialiasing)) = value;
			}
		}

		// Token: 0x170048F7 RID: 18679
		// (get) Token: 0x0600E415 RID: 58389 RVA: 0x003BDCF0 File Offset: 0x003BBEF0
		// (set) Token: 0x0600E416 RID: 58390 RVA: 0x0007AC6A File Offset: 0x00078E6A
		public unsafe int Shadows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_Shadows);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_Shadows)) = value;
			}
		}

		// Token: 0x170048F8 RID: 18680
		// (get) Token: 0x0600E417 RID: 58391 RVA: 0x003BDD18 File Offset: 0x003BBF18
		// (set) Token: 0x0600E418 RID: 58392 RVA: 0x0007AC85 File Offset: 0x00078E85
		public unsafe int Particles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_Particles);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_Particles)) = value;
			}
		}

		// Token: 0x170048F9 RID: 18681
		// (get) Token: 0x0600E419 RID: 58393 RVA: 0x003BDD40 File Offset: 0x003BBF40
		// (set) Token: 0x0600E41A RID: 58394 RVA: 0x0007ACA0 File Offset: 0x00078EA0
		public unsafe int ModelDetail
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_ModelDetail);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_ModelDetail)) = value;
			}
		}

		// Token: 0x170048FA RID: 18682
		// (get) Token: 0x0600E41B RID: 58395 RVA: 0x003BDD68 File Offset: 0x003BBF68
		// (set) Token: 0x0600E41C RID: 58396 RVA: 0x0007ACBB File Offset: 0x00078EBB
		public unsafe int WaterDetail
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_WaterDetail);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_WaterDetail)) = value;
			}
		}

		// Token: 0x170048FB RID: 18683
		// (get) Token: 0x0600E41D RID: 58397 RVA: 0x003BDD90 File Offset: 0x003BBF90
		// (set) Token: 0x0600E41E RID: 58398 RVA: 0x0007ACD6 File Offset: 0x00078ED6
		public unsafe bool AmbientOcclusion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_AmbientOcclusion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_AmbientOcclusion)) = value;
			}
		}

		// Token: 0x170048FC RID: 18684
		// (get) Token: 0x0600E41F RID: 58399 RVA: 0x003BDDB8 File Offset: 0x003BBFB8
		// (set) Token: 0x0600E420 RID: 58400 RVA: 0x0007ACF1 File Offset: 0x00078EF1
		public unsafe bool Bloom
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_Bloom);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualitySettingsV01.NativeFieldInfoPtr_Bloom)) = value;
			}
		}

		// Token: 0x04009429 RID: 37929
		private static readonly IntPtr NativeFieldInfoPtr_Lighting;

		// Token: 0x0400942A RID: 37930
		private static readonly IntPtr NativeFieldInfoPtr_Textures;

		// Token: 0x0400942B RID: 37931
		private static readonly IntPtr NativeFieldInfoPtr_Antialiasing;

		// Token: 0x0400942C RID: 37932
		private static readonly IntPtr NativeFieldInfoPtr_Shadows;

		// Token: 0x0400942D RID: 37933
		private static readonly IntPtr NativeFieldInfoPtr_Particles;

		// Token: 0x0400942E RID: 37934
		private static readonly IntPtr NativeFieldInfoPtr_ModelDetail;

		// Token: 0x0400942F RID: 37935
		private static readonly IntPtr NativeFieldInfoPtr_WaterDetail;

		// Token: 0x04009430 RID: 37936
		private static readonly IntPtr NativeFieldInfoPtr_AmbientOcclusion;

		// Token: 0x04009431 RID: 37937
		private static readonly IntPtr NativeFieldInfoPtr_Bloom;

		// Token: 0x04009432 RID: 37938
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009433 RID: 37939
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009434 RID: 37940
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009435 RID: 37941
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009436 RID: 37942
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
