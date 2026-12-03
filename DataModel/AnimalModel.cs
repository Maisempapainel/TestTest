using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D04 RID: 3332
	public class AnimalModel : ResourceModel
	{
		// Token: 0x06011275 RID: 70261 RVA: 0x004557A4 File Offset: 0x004539A4
		// Note: this type is marked as 'beforefieldinit'.
		static AnimalModel()
		{
			Il2CppClassPointerStore<AnimalModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "AnimalModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimalModel>.NativeClassPtr);
			AnimalModel.NativeFieldInfoPtr_transformTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimalModel>.NativeClassPtr, "transformTime");
			AnimalModel.NativeFieldInfoPtr_nextReproduceTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimalModel>.NativeClassPtr, "nextReproduceTime");
			AnimalModel.NativeFieldInfoPtr_fashions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimalModel>.NativeClassPtr, "fashions");
			AnimalModel.NativeMethodInfoPtr_get_TimeInitialized_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimalModel>.NativeClassPtr, 100696832);
			AnimalModel.NativeMethodInfoPtr_get_TransformTimeInitialized_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimalModel>.NativeClassPtr, 100696833);
			AnimalModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimalModel>.NativeClassPtr, 100696834);
			AnimalModel.NativeMethodInfoPtr_Push_Public_Void_ActorDataV04_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimalModel>.NativeClassPtr, 100696835);
			AnimalModel.NativeMethodInfoPtr_Pull_Public_Void_ActorDataV04_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimalModel>.NativeClassPtr, 100696836);
		}

		// Token: 0x170058F4 RID: 22772
		// (get) Token: 0x06011276 RID: 70262 RVA: 0x00455874 File Offset: 0x00453A74
		public unsafe bool TimeInitialized
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 342642, RefRangeEnd = 342643, XrefRangeStart = 342642, XrefRangeEnd = 342642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimalModel.NativeMethodInfoPtr_get_TimeInitialized_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170058F5 RID: 22773
		// (get) Token: 0x06011277 RID: 70263 RVA: 0x004558B0 File Offset: 0x00453AB0
		public unsafe bool TransformTimeInitialized
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 342643, RefRangeEnd = 342644, XrefRangeStart = 342643, XrefRangeEnd = 342643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimalModel.NativeMethodInfoPtr_get_TransformTimeInitialized_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06011278 RID: 70264 RVA: 0x004558EC File Offset: 0x00453AEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342644, XrefRangeEnd = 342652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimalModel(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 position, Quaternion rotation) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnimalModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimalModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011279 RID: 70265 RVA: 0x00455974 File Offset: 0x00453B74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342652, XrefRangeEnd = 342668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(ActorDataV04 persistence, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimalModel.NativeMethodInfoPtr_Push_Public_Void_ActorDataV04_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601127A RID: 70266 RVA: 0x004559C8 File Offset: 0x00453BC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342684, RefRangeEnd = 342685, XrefRangeStart = 342668, XrefRangeEnd = 342684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(ActorDataV04 persistence, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimalModel.NativeMethodInfoPtr_Pull_Public_Void_ActorDataV04_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601127B RID: 70267 RVA: 0x000936E5 File Offset: 0x000918E5
		public AnimalModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170058F1 RID: 22769
		// (get) Token: 0x0601127C RID: 70268 RVA: 0x00455A1C File Offset: 0x00453C1C
		// (set) Token: 0x0601127D RID: 70269 RVA: 0x000936EE File Offset: 0x000918EE
		public unsafe double transformTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimalModel.NativeFieldInfoPtr_transformTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimalModel.NativeFieldInfoPtr_transformTime)) = value;
			}
		}

		// Token: 0x170058F2 RID: 22770
		// (get) Token: 0x0601127E RID: 70270 RVA: 0x00455A44 File Offset: 0x00453C44
		// (set) Token: 0x0601127F RID: 70271 RVA: 0x00093709 File Offset: 0x00091909
		public unsafe double nextReproduceTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimalModel.NativeFieldInfoPtr_nextReproduceTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimalModel.NativeFieldInfoPtr_nextReproduceTime)) = value;
			}
		}

		// Token: 0x170058F3 RID: 22771
		// (get) Token: 0x06011280 RID: 70272 RVA: 0x00455A6C File Offset: 0x00453C6C
		// (set) Token: 0x06011281 RID: 70273 RVA: 0x00093724 File Offset: 0x00091924
		public unsafe List<IdentifiableType> fashions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimalModel.NativeFieldInfoPtr_fashions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimalModel.NativeFieldInfoPtr_fashions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B201 RID: 45569
		private static readonly IntPtr NativeFieldInfoPtr_transformTime;

		// Token: 0x0400B202 RID: 45570
		private static readonly IntPtr NativeFieldInfoPtr_nextReproduceTime;

		// Token: 0x0400B203 RID: 45571
		private static readonly IntPtr NativeFieldInfoPtr_fashions;

		// Token: 0x0400B204 RID: 45572
		private static readonly IntPtr NativeMethodInfoPtr_get_TimeInitialized_Public_get_Boolean_0;

		// Token: 0x0400B205 RID: 45573
		private static readonly IntPtr NativeMethodInfoPtr_get_TransformTimeInitialized_Public_get_Boolean_0;

		// Token: 0x0400B206 RID: 45574
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0;

		// Token: 0x0400B207 RID: 45575
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_ActorDataV04_ILoadReferenceTranslation_0;

		// Token: 0x0400B208 RID: 45576
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_ActorDataV04_ISaveReferenceTranslation_0;
	}
}
