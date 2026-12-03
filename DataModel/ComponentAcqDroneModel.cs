using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D0B RID: 3339
	public class ComponentAcqDroneModel : IdentifiableModel
	{
		// Token: 0x060112CB RID: 70347 RVA: 0x004569D0 File Offset: 0x00454BD0
		// Note: this type is marked as 'beforefieldinit'.
		static ComponentAcqDroneModel()
		{
			Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "ComponentAcqDroneModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr);
			ComponentAcqDroneModel.NativeFieldInfoPtr__transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, "_transform");
			ComponentAcqDroneModel.NativeFieldInfoPtr_lastRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, "lastRotation");
			ComponentAcqDroneModel.NativeFieldInfoPtr_IsInReverse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, "IsInReverse");
			ComponentAcqDroneModel.NativeFieldInfoPtr_CurrentSplineIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, "CurrentSplineIndex");
			ComponentAcqDroneModel.NativeFieldInfoPtr_CurrentWaitTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, "CurrentWaitTime");
			ComponentAcqDroneModel.NativeFieldInfoPtr_Awarded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, "Awarded");
			ComponentAcqDroneModel.NativeFieldInfoPtr__spawnerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, "_spawnerId");
			ComponentAcqDroneModel.NativeMethodInfoPtr__ctor_Public_Void_String_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, 100696879);
			ComponentAcqDroneModel.NativeMethodInfoPtr_Init_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, 100696880);
			ComponentAcqDroneModel.NativeMethodInfoPtr_Pull_Public_Void_byref_ActorId_byref_Vector3_byref_SceneGroup_byref_Vector3_byref_Boolean_byref_Int32_byref_Double_byref_Boolean_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, 100696881);
			ComponentAcqDroneModel.NativeMethodInfoPtr_Push_Public_Void_Boolean_Int32_Double_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, 100696882);
			ComponentAcqDroneModel.NativeMethodInfoPtr_get_Transform_Public_Virtual_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, 100696883);
			ComponentAcqDroneModel.NativeMethodInfoPtr_GetPos_Public_Virtual_New_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, 100696884);
			ComponentAcqDroneModel.NativeMethodInfoPtr_GetRot_Public_Virtual_New_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, 100696885);
			ComponentAcqDroneModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, 100696886);
			ComponentAcqDroneModel.NativeMethodInfoPtr_get_SpawnerId_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, 100696887);
		}

		// Token: 0x060112CC RID: 70348 RVA: 0x00456B40 File Offset: 0x00454D40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343063, XrefRangeEnd = 343067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComponentAcqDroneModel(string spawnerId, ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 pos, Quaternion rot) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(spawnerId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actorId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneModel.NativeMethodInfoPtr__ctor_Public_Void_String_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112CD RID: 70349 RVA: 0x00456BDC File Offset: 0x00454DDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 343098, RefRangeEnd = 343100, XrefRangeStart = 343067, XrefRangeEnd = 343098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(GameObject obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneModel.NativeMethodInfoPtr_Init_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112CE RID: 70350 RVA: 0x00456C20 File Offset: 0x00454E20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343100, XrefRangeEnd = 343104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out ActorId actorId, out Vector3 position, out SceneGroup sceneGroup, out Vector3 rotation, out bool isInReverse, out int currentSplineIndex, out double currentWaitTime, out bool awarded, out string spawnerId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &position;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rotation;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isInReverse;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &currentSplineIndex;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &currentWaitTime;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &awarded;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneModel.NativeMethodInfoPtr_Pull_Public_Void_byref_ActorId_byref_Vector3_byref_SceneGroup_byref_Vector3_byref_Boolean_byref_Int32_byref_Double_byref_Boolean_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			sceneGroup = ((intPtr5 == 0) ? null : new SceneGroup(intPtr5));
			spawnerId = IL2CPP.Il2CppStringToManaged(intPtr2);
		}

		// Token: 0x060112CF RID: 70351 RVA: 0x00456CF8 File Offset: 0x00454EF8
		[CallerCount(0)]
		public unsafe void Push(bool isInReverse, int currentSplineIndex, double currentWaitTime, bool awarded)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref isInReverse;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentSplineIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentWaitTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref awarded;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneModel.NativeMethodInfoPtr_Push_Public_Void_Boolean_Int32_Double_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700590F RID: 22799
		// (get) Token: 0x060112D0 RID: 70352 RVA: 0x00456D60 File Offset: 0x00454F60
		public unsafe override Transform Transform
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ComponentAcqDroneModel.NativeMethodInfoPtr_get_Transform_Public_Virtual_get_Transform_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x060112D1 RID: 70353 RVA: 0x00456DAC File Offset: 0x00454FAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343104, XrefRangeEnd = 343108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Vector3 GetPos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ComponentAcqDroneModel.NativeMethodInfoPtr_GetPos_Public_Virtual_New_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060112D2 RID: 70354 RVA: 0x00456DF4 File Offset: 0x00454FF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343108, XrefRangeEnd = 343112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Quaternion GetRot()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ComponentAcqDroneModel.NativeMethodInfoPtr_GetRot_Public_Virtual_New_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060112D3 RID: 70355 RVA: 0x00456E3C File Offset: 0x0045503C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 343123, RefRangeEnd = 343125, XrefRangeStart = 343112, XrefRangeEnd = 343123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants(GameObject container)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(container);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17005910 RID: 22800
		// (get) Token: 0x060112D4 RID: 70356 RVA: 0x00456E80 File Offset: 0x00455080
		public unsafe string SpawnerId
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 46212, RefRangeEnd = 46229, XrefRangeStart = 46212, XrefRangeEnd = 46229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneModel.NativeMethodInfoPtr_get_SpawnerId_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060112D5 RID: 70357 RVA: 0x000939BE File Offset: 0x00091BBE
		public ComponentAcqDroneModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005908 RID: 22792
		// (get) Token: 0x060112D6 RID: 70358 RVA: 0x00456EB8 File Offset: 0x004550B8
		// (set) Token: 0x060112D7 RID: 70359 RVA: 0x000939C7 File Offset: 0x00091BC7
		public unsafe Transform _transform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.NativeFieldInfoPtr__transform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.NativeFieldInfoPtr__transform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005909 RID: 22793
		// (get) Token: 0x060112D8 RID: 70360 RVA: 0x00456EE8 File Offset: 0x004550E8
		// (set) Token: 0x060112D9 RID: 70361 RVA: 0x000939E6 File Offset: 0x00091BE6
		public unsafe Quaternion lastRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.NativeFieldInfoPtr_lastRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.NativeFieldInfoPtr_lastRotation)) = value;
			}
		}

		// Token: 0x1700590A RID: 22794
		// (get) Token: 0x060112DA RID: 70362 RVA: 0x00456F10 File Offset: 0x00455110
		// (set) Token: 0x060112DB RID: 70363 RVA: 0x00093A01 File Offset: 0x00091C01
		public unsafe bool IsInReverse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.NativeFieldInfoPtr_IsInReverse);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.NativeFieldInfoPtr_IsInReverse)) = value;
			}
		}

		// Token: 0x1700590B RID: 22795
		// (get) Token: 0x060112DC RID: 70364 RVA: 0x00456F38 File Offset: 0x00455138
		// (set) Token: 0x060112DD RID: 70365 RVA: 0x00093A1C File Offset: 0x00091C1C
		public unsafe int CurrentSplineIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.NativeFieldInfoPtr_CurrentSplineIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.NativeFieldInfoPtr_CurrentSplineIndex)) = value;
			}
		}

		// Token: 0x1700590C RID: 22796
		// (get) Token: 0x060112DE RID: 70366 RVA: 0x00456F60 File Offset: 0x00455160
		// (set) Token: 0x060112DF RID: 70367 RVA: 0x00093A37 File Offset: 0x00091C37
		public unsafe double CurrentWaitTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.NativeFieldInfoPtr_CurrentWaitTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.NativeFieldInfoPtr_CurrentWaitTime)) = value;
			}
		}

		// Token: 0x1700590D RID: 22797
		// (get) Token: 0x060112E0 RID: 70368 RVA: 0x00456F88 File Offset: 0x00455188
		// (set) Token: 0x060112E1 RID: 70369 RVA: 0x00093A52 File Offset: 0x00091C52
		public unsafe bool Awarded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.NativeFieldInfoPtr_Awarded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.NativeFieldInfoPtr_Awarded)) = value;
			}
		}

		// Token: 0x1700590E RID: 22798
		// (get) Token: 0x060112E2 RID: 70370 RVA: 0x00456FB0 File Offset: 0x004551B0
		// (set) Token: 0x060112E3 RID: 70371 RVA: 0x00093A6D File Offset: 0x00091C6D
		public unsafe string _spawnerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.NativeFieldInfoPtr__spawnerId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.NativeFieldInfoPtr__spawnerId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400B236 RID: 45622
		private static readonly IntPtr NativeFieldInfoPtr__transform;

		// Token: 0x0400B237 RID: 45623
		private static readonly IntPtr NativeFieldInfoPtr_lastRotation;

		// Token: 0x0400B238 RID: 45624
		private static readonly IntPtr NativeFieldInfoPtr_IsInReverse;

		// Token: 0x0400B239 RID: 45625
		private static readonly IntPtr NativeFieldInfoPtr_CurrentSplineIndex;

		// Token: 0x0400B23A RID: 45626
		private static readonly IntPtr NativeFieldInfoPtr_CurrentWaitTime;

		// Token: 0x0400B23B RID: 45627
		private static readonly IntPtr NativeFieldInfoPtr_Awarded;

		// Token: 0x0400B23C RID: 45628
		private static readonly IntPtr NativeFieldInfoPtr__spawnerId;

		// Token: 0x0400B23D RID: 45629
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0;

		// Token: 0x0400B23E RID: 45630
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_GameObject_0;

		// Token: 0x0400B23F RID: 45631
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_ActorId_byref_Vector3_byref_SceneGroup_byref_Vector3_byref_Boolean_byref_Int32_byref_Double_byref_Boolean_byref_String_0;

		// Token: 0x0400B240 RID: 45632
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Boolean_Int32_Double_Boolean_0;

		// Token: 0x0400B241 RID: 45633
		private static readonly IntPtr NativeMethodInfoPtr_get_Transform_Public_Virtual_get_Transform_0;

		// Token: 0x0400B242 RID: 45634
		private static readonly IntPtr NativeMethodInfoPtr_GetPos_Public_Virtual_New_Vector3_0;

		// Token: 0x0400B243 RID: 45635
		private static readonly IntPtr NativeMethodInfoPtr_GetRot_Public_Virtual_New_Quaternion_0;

		// Token: 0x0400B244 RID: 45636
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_GameObject_0;

		// Token: 0x0400B245 RID: 45637
		private static readonly IntPtr NativeMethodInfoPtr_get_SpawnerId_Public_get_String_0;

		// Token: 0x02001851 RID: 6225
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019A4D RID: 105037 RVA: 0x000D6380 File Offset: 0x000D4580
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<ComponentAcqDroneModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, "Participant");
				ComponentAcqDroneModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_ComponentAcqDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneModel.Participant>.NativeClassPtr, 100696888);
				ComponentAcqDroneModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_ComponentAcqDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneModel.Participant>.NativeClassPtr, 100696889);
			}

			// Token: 0x06019A4E RID: 105038 RVA: 0x005F7BB8 File Offset: 0x005F5DB8
			[CallerCount(0)]
			public unsafe virtual void InitModel(ComponentAcqDroneModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ComponentAcqDroneModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_ComponentAcqDroneModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A4F RID: 105039 RVA: 0x005F7C08 File Offset: 0x005F5E08
			[CallerCount(0)]
			public unsafe virtual void SetModel(ComponentAcqDroneModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ComponentAcqDroneModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_ComponentAcqDroneModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A50 RID: 105040 RVA: 0x000D63BE File Offset: 0x000D45BE
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010907 RID: 67847
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_ComponentAcqDroneModel_0;

			// Token: 0x04010908 RID: 67848
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_ComponentAcqDroneModel_0;
		}

		// Token: 0x02001852 RID: 6226
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.ComponentAcqDroneModel+<>c__DisplayClass9_0")]
		public sealed class __c__DisplayClass9_0 : Il2CppSystem.Object
		{
			// Token: 0x06019A51 RID: 105041 RVA: 0x005F7C58 File Offset: 0x005F5E58
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass9_0()
			{
				Il2CppClassPointerStore<ComponentAcqDroneModel.__c__DisplayClass9_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ComponentAcqDroneModel>.NativeClassPtr, "<>c__DisplayClass9_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComponentAcqDroneModel.__c__DisplayClass9_0>.NativeClassPtr);
				ComponentAcqDroneModel.__c__DisplayClass9_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneModel.__c__DisplayClass9_0>.NativeClassPtr, "<>4__this");
				ComponentAcqDroneModel.__c__DisplayClass9_0.NativeFieldInfoPtr_obj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneModel.__c__DisplayClass9_0>.NativeClassPtr, "obj");
				ComponentAcqDroneModel.__c__DisplayClass9_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneModel.__c__DisplayClass9_0>.NativeClassPtr, 100696890);
				ComponentAcqDroneModel.__c__DisplayClass9_0.NativeMethodInfoPtr__Init_b__0_Internal_Void_Metadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneModel.__c__DisplayClass9_0>.NativeClassPtr, 100696891);
			}

			// Token: 0x06019A52 RID: 105042 RVA: 0x005F7CD4 File Offset: 0x005F5ED4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass9_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComponentAcqDroneModel.__c__DisplayClass9_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneModel.__c__DisplayClass9_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A53 RID: 105043 RVA: 0x005F7D10 File Offset: 0x005F5F10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343053, XrefRangeEnd = 343063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Init_b__0(Destroyer.Metadata metadata)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(metadata);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneModel.__c__DisplayClass9_0.NativeMethodInfoPtr__Init_b__0_Internal_Void_Metadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A54 RID: 105044 RVA: 0x000D63C7 File Offset: 0x000D45C7
			public __c__DisplayClass9_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082CB RID: 33483
			// (get) Token: 0x06019A55 RID: 105045 RVA: 0x005F7D54 File Offset: 0x005F5F54
			// (set) Token: 0x06019A56 RID: 105046 RVA: 0x000D63D0 File Offset: 0x000D45D0
			public unsafe ComponentAcqDroneModel __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.__c__DisplayClass9_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentAcqDroneModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.__c__DisplayClass9_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082CC RID: 33484
			// (get) Token: 0x06019A57 RID: 105047 RVA: 0x005F7D84 File Offset: 0x005F5F84
			// (set) Token: 0x06019A58 RID: 105048 RVA: 0x000D63EF File Offset: 0x000D45EF
			public unsafe GameObject obj
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.__c__DisplayClass9_0.NativeFieldInfoPtr_obj);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneModel.__c__DisplayClass9_0.NativeFieldInfoPtr_obj), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010909 RID: 67849
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0401090A RID: 67850
			private static readonly IntPtr NativeFieldInfoPtr_obj;

			// Token: 0x0401090B RID: 67851
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401090C RID: 67852
			private static readonly IntPtr NativeMethodInfoPtr__Init_b__0_Internal_Void_Metadata_0;
		}
	}
}
