using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Labyrinth;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.SlimeRancher.UI.Map;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D2F RID: 3375
	public class PrismaDetectorGadgetModel : GadgetModel
	{
		// Token: 0x0601174D RID: 71501 RVA: 0x00468D50 File Offset: 0x00466F50
		// Note: this type is marked as 'beforefieldinit'.
		static PrismaDetectorGadgetModel()
		{
			Il2CppClassPointerStore<PrismaDetectorGadgetModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "PrismaDetectorGadgetModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrismaDetectorGadgetModel>.NativeClassPtr);
			PrismaDetectorGadgetModel.NativeFieldInfoPtr__detectedDisruptionAreas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDetectorGadgetModel>.NativeClassPtr, "_detectedDisruptionAreas");
			PrismaDetectorGadgetModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDetectorGadgetModel>.NativeClassPtr, 100697636);
			PrismaDetectorGadgetModel.NativeMethodInfoPtr_SetDisruptionAreas_Public_Void_List_1_DisruptionAreaDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDetectorGadgetModel>.NativeClassPtr, 100697637);
			PrismaDetectorGadgetModel.NativeMethodInfoPtr_Push_Public_Void_List_1_Int32_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDetectorGadgetModel>.NativeClassPtr, 100697638);
			PrismaDetectorGadgetModel.NativeMethodInfoPtr_Pull_Public_Void_byref_List_1_Int32_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDetectorGadgetModel>.NativeClassPtr, 100697639);
			PrismaDetectorGadgetModel.NativeMethodInfoPtr_GetCurrentStatusMappingPrioritized_Public_DisruptionStatusIconMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDetectorGadgetModel>.NativeClassPtr, 100697640);
			PrismaDetectorGadgetModel.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Map_IMapMarkerDescriptorProvider_GetMapMarkerDescriptor_Private_Virtual_Final_New_IMapMarkerDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDetectorGadgetModel>.NativeClassPtr, 100697641);
		}

		// Token: 0x0601174E RID: 71502 RVA: 0x00468E0C File Offset: 0x0046700C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 342975, RefRangeEnd = 342977, XrefRangeStart = 342975, XrefRangeEnd = 342977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PrismaDetectorGadgetModel(ActorId actorId, IdentifiableType identType, SceneGroup sceneGroup, Vector3 pos, bool isPrePlaced) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrismaDetectorGadgetModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrePlaced;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDetectorGadgetModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601174F RID: 71503 RVA: 0x00468E94 File Offset: 0x00467094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDisruptionAreas(List<DisruptionAreaDefinition> relevantAreas)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(relevantAreas);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDetectorGadgetModel.NativeMethodInfoPtr_SetDisruptionAreas_Public_Void_List_1_DisruptionAreaDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011750 RID: 71504 RVA: 0x00468ED8 File Offset: 0x004670D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349809, XrefRangeEnd = 349825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(List<int> detectedDisruptionAreas, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(detectedDisruptionAreas);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDetectorGadgetModel.NativeMethodInfoPtr_Push_Public_Void_List_1_Int32_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011751 RID: 71505 RVA: 0x00468F2C File Offset: 0x0046712C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349825, XrefRangeEnd = 349841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out List<int> detectedDisruptionAreas, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PrismaDetectorGadgetModel.NativeMethodInfoPtr_Pull_Public_Void_byref_List_1_Int32_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			detectedDisruptionAreas = ((intPtr4 == 0) ? null : new List<int>(intPtr4));
		}

		// Token: 0x06011752 RID: 71506 RVA: 0x00468F90 File Offset: 0x00467190
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 349880, RefRangeEnd = 349882, XrefRangeStart = 349841, XrefRangeEnd = 349880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PrismaDetectorGadgetModel.DisruptionStatusIconMapping GetCurrentStatusMappingPrioritized()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(PrismaDetectorGadgetModel.NativeMethodInfoPtr_GetCurrentStatusMappingPrioritized_Public_DisruptionStatusIconMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new PrismaDetectorGadgetModel.DisruptionStatusIconMapping(pointer);
		}

		// Token: 0x06011753 RID: 71507 RVA: 0x00468FC8 File Offset: 0x004671C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349882, XrefRangeEnd = 349890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe virtual IMapMarkerDescriptor MonomiPark_SlimeRancher_UI_Map_IMapMarkerDescriptorProvider_GetMapMarkerDescriptor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDetectorGadgetModel.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Map_IMapMarkerDescriptorProvider_GetMapMarkerDescriptor_Private_Virtual_Final_New_IMapMarkerDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMapMarkerDescriptor>(intPtr3) : null;
		}

		// Token: 0x06011754 RID: 71508 RVA: 0x0009580C File Offset: 0x00093A0C
		public PrismaDetectorGadgetModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A34 RID: 23092
		// (get) Token: 0x06011755 RID: 71509 RVA: 0x00469008 File Offset: 0x00467208
		// (set) Token: 0x06011756 RID: 71510 RVA: 0x00095815 File Offset: 0x00093A15
		public unsafe List<DisruptionAreaDefinition> _detectedDisruptionAreas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDetectorGadgetModel.NativeFieldInfoPtr__detectedDisruptionAreas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DisruptionAreaDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDetectorGadgetModel.NativeFieldInfoPtr__detectedDisruptionAreas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B56F RID: 46447
		private static readonly IntPtr NativeFieldInfoPtr__detectedDisruptionAreas;

		// Token: 0x0400B570 RID: 46448
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0;

		// Token: 0x0400B571 RID: 46449
		private static readonly IntPtr NativeMethodInfoPtr_SetDisruptionAreas_Public_Void_List_1_DisruptionAreaDefinition_0;

		// Token: 0x0400B572 RID: 46450
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_List_1_Int32_ILoadReferenceTranslation_0;

		// Token: 0x0400B573 RID: 46451
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_List_1_Int32_ISaveReferenceTranslation_0;

		// Token: 0x0400B574 RID: 46452
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentStatusMappingPrioritized_Public_DisruptionStatusIconMapping_0;

		// Token: 0x0400B575 RID: 46453
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Map_IMapMarkerDescriptorProvider_GetMapMarkerDescriptor_Private_Virtual_Final_New_IMapMarkerDescriptor_0;

		// Token: 0x02001890 RID: 6288
		[Serializable]
		public sealed class DisruptionStatusIconMapping : ValueType
		{
			// Token: 0x06019C2E RID: 105518 RVA: 0x005FD810 File Offset: 0x005FBA10
			// Note: this type is marked as 'beforefieldinit'.
			static DisruptionStatusIconMapping()
			{
				Il2CppClassPointerStore<PrismaDetectorGadgetModel.DisruptionStatusIconMapping>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PrismaDetectorGadgetModel>.NativeClassPtr, "DisruptionStatusIconMapping");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrismaDetectorGadgetModel.DisruptionStatusIconMapping>.NativeClassPtr);
				PrismaDetectorGadgetModel.DisruptionStatusIconMapping.NativeFieldInfoPtr_status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDetectorGadgetModel.DisruptionStatusIconMapping>.NativeClassPtr, "status");
				PrismaDetectorGadgetModel.DisruptionStatusIconMapping.NativeFieldInfoPtr_icon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDetectorGadgetModel.DisruptionStatusIconMapping>.NativeClassPtr, "icon");
			}

			// Token: 0x06019C2F RID: 105519 RVA: 0x000D71C0 File Offset: 0x000D53C0
			public DisruptionStatusIconMapping(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019C30 RID: 105520 RVA: 0x000D71C9 File Offset: 0x000D53C9
			public DisruptionStatusIconMapping() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrismaDetectorGadgetModel.DisruptionStatusIconMapping>.NativeClassPtr))
			{
			}

			// Token: 0x17008323 RID: 33571
			// (get) Token: 0x06019C31 RID: 105521 RVA: 0x005FD864 File Offset: 0x005FBA64
			// (set) Token: 0x06019C32 RID: 105522 RVA: 0x000D71DB File Offset: 0x000D53DB
			public unsafe DisruptionDetector.DetectedDisruptionStatus status
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDetectorGadgetModel.DisruptionStatusIconMapping.NativeFieldInfoPtr_status);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDetectorGadgetModel.DisruptionStatusIconMapping.NativeFieldInfoPtr_status)) = value;
				}
			}

			// Token: 0x17008324 RID: 33572
			// (get) Token: 0x06019C33 RID: 105523 RVA: 0x005FD88C File Offset: 0x005FBA8C
			// (set) Token: 0x06019C34 RID: 105524 RVA: 0x000D71F6 File Offset: 0x000D53F6
			public unsafe Sprite icon
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDetectorGadgetModel.DisruptionStatusIconMapping.NativeFieldInfoPtr_icon);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDetectorGadgetModel.DisruptionStatusIconMapping.NativeFieldInfoPtr_icon), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010A0D RID: 68109
			private static readonly IntPtr NativeFieldInfoPtr_status;

			// Token: 0x04010A0E RID: 68110
			private static readonly IntPtr NativeFieldInfoPtr_icon;
		}
	}
}
