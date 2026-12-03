using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D1D RID: 3357
	public class IdentifiableModel : Il2CppSystem.Object
	{
		// Token: 0x060115AD RID: 71085 RVA: 0x0046294C File Offset: 0x00460B4C
		// Note: this type is marked as 'beforefieldinit'.
		static IdentifiableModel()
		{
			Il2CppClassPointerStore<IdentifiableModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "IdentifiableModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IdentifiableModel>.NativeClassPtr);
			IdentifiableModel.NativeFieldInfoPtr_sceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableModel>.NativeClassPtr, "sceneGroup");
			IdentifiableModel.NativeFieldInfoPtr__ident = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableModel>.NativeClassPtr, "_ident");
			IdentifiableModel.NativeFieldInfoPtr_lastPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableModel>.NativeClassPtr, "lastPosition");
			IdentifiableModel.NativeFieldInfoPtr_actorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableModel>.NativeClassPtr, "actorId");
			IdentifiableModel.NativeMethodInfoPtr_get_SceneGroup_Public_Virtual_New_get_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableModel>.NativeClassPtr, 100697393);
			IdentifiableModel.NativeMethodInfoPtr_set_SceneGroup_Public_Virtual_New_set_Void_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableModel>.NativeClassPtr, 100697394);
			IdentifiableModel.NativeMethodInfoPtr_get_ident_Public_get_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableModel>.NativeClassPtr, 100697395);
			IdentifiableModel.NativeMethodInfoPtr__ctor_Protected_Void_ActorId_IdentifiableType_SceneGroup_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableModel>.NativeClassPtr, 100697396);
			IdentifiableModel.NativeMethodInfoPtr_GetGameObject_Public_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableModel>.NativeClassPtr, 100697397);
			IdentifiableModel.NativeMethodInfoPtr_GetPrefab_Public_Virtual_New_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableModel>.NativeClassPtr, 100697398);
			IdentifiableModel.NativeMethodInfoPtr_get_Transform_Public_Abstract_Virtual_New_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableModel>.NativeClassPtr, 100697399);
		}

		// Token: 0x170059C6 RID: 22982
		// (get) Token: 0x060115AE RID: 71086 RVA: 0x00462A58 File Offset: 0x00460C58
		// (set) Token: 0x060115AF RID: 71087 RVA: 0x00462AA4 File Offset: 0x00460CA4
		public unsafe virtual SceneGroup SceneGroup
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IdentifiableModel.NativeMethodInfoPtr_get_SceneGroup_Public_Virtual_New_get_SceneGroup_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IdentifiableModel.NativeMethodInfoPtr_set_SceneGroup_Public_Virtual_New_set_Void_SceneGroup_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170059C7 RID: 22983
		// (get) Token: 0x060115B0 RID: 71088 RVA: 0x00462AF4 File Offset: 0x00460CF4
		public unsafe IdentifiableType ident
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableModel.NativeMethodInfoPtr_get_ident_Public_get_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
			}
		}

		// Token: 0x060115B1 RID: 71089 RVA: 0x00462B34 File Offset: 0x00460D34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 347952, RefRangeEnd = 347954, XrefRangeStart = 347949, XrefRangeEnd = 347952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentifiableModel(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 position) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdentifiableModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableModel.NativeMethodInfoPtr__ctor_Protected_Void_ActorId_IdentifiableType_SceneGroup_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115B2 RID: 71090 RVA: 0x00462BB0 File Offset: 0x00460DB0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 347958, RefRangeEnd = 347964, XrefRangeStart = 347954, XrefRangeEnd = 347958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameObject GetGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableModel.NativeMethodInfoPtr_GetGameObject_Public_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060115B3 RID: 71091 RVA: 0x00462BF0 File Offset: 0x00460DF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347964, RefRangeEnd = 347965, XrefRangeStart = 347964, XrefRangeEnd = 347964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual GameObject GetPrefab()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IdentifiableModel.NativeMethodInfoPtr_GetPrefab_Public_Virtual_New_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x170059C8 RID: 22984
		// (get) Token: 0x060115B4 RID: 71092 RVA: 0x00462C3C File Offset: 0x00460E3C
		public unsafe virtual Transform Transform
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IdentifiableModel.NativeMethodInfoPtr_get_Transform_Public_Abstract_Virtual_New_get_Transform_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x060115B5 RID: 71093 RVA: 0x00094D23 File Offset: 0x00092F23
		public IdentifiableModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170059C2 RID: 22978
		// (get) Token: 0x060115B6 RID: 71094 RVA: 0x00462C88 File Offset: 0x00460E88
		// (set) Token: 0x060115B7 RID: 71095 RVA: 0x00094D2C File Offset: 0x00092F2C
		public unsafe SceneGroup sceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableModel.NativeFieldInfoPtr_sceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableModel.NativeFieldInfoPtr_sceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059C3 RID: 22979
		// (get) Token: 0x060115B8 RID: 71096 RVA: 0x00462CB8 File Offset: 0x00460EB8
		// (set) Token: 0x060115B9 RID: 71097 RVA: 0x00094D4B File Offset: 0x00092F4B
		public unsafe IdentifiableType _ident
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableModel.NativeFieldInfoPtr__ident);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableModel.NativeFieldInfoPtr__ident), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059C4 RID: 22980
		// (get) Token: 0x060115BA RID: 71098 RVA: 0x00462CE8 File Offset: 0x00460EE8
		// (set) Token: 0x060115BB RID: 71099 RVA: 0x00094D6A File Offset: 0x00092F6A
		public unsafe Vector3 lastPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableModel.NativeFieldInfoPtr_lastPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableModel.NativeFieldInfoPtr_lastPosition)) = value;
			}
		}

		// Token: 0x170059C5 RID: 22981
		// (get) Token: 0x060115BC RID: 71100 RVA: 0x00462D10 File Offset: 0x00460F10
		// (set) Token: 0x060115BD RID: 71101 RVA: 0x00094D85 File Offset: 0x00092F85
		public unsafe ActorId actorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableModel.NativeFieldInfoPtr_actorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableModel.NativeFieldInfoPtr_actorId)) = value;
			}
		}

		// Token: 0x0400B450 RID: 46160
		private static readonly IntPtr NativeFieldInfoPtr_sceneGroup;

		// Token: 0x0400B451 RID: 46161
		private static readonly IntPtr NativeFieldInfoPtr__ident;

		// Token: 0x0400B452 RID: 46162
		private static readonly IntPtr NativeFieldInfoPtr_lastPosition;

		// Token: 0x0400B453 RID: 46163
		private static readonly IntPtr NativeFieldInfoPtr_actorId;

		// Token: 0x0400B454 RID: 46164
		private static readonly IntPtr NativeMethodInfoPtr_get_SceneGroup_Public_Virtual_New_get_SceneGroup_0;

		// Token: 0x0400B455 RID: 46165
		private static readonly IntPtr NativeMethodInfoPtr_set_SceneGroup_Public_Virtual_New_set_Void_SceneGroup_0;

		// Token: 0x0400B456 RID: 46166
		private static readonly IntPtr NativeMethodInfoPtr_get_ident_Public_get_IdentifiableType_0;

		// Token: 0x0400B457 RID: 46167
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_ActorId_IdentifiableType_SceneGroup_Vector3_0;

		// Token: 0x0400B458 RID: 46168
		private static readonly IntPtr NativeMethodInfoPtr_GetGameObject_Public_GameObject_0;

		// Token: 0x0400B459 RID: 46169
		private static readonly IntPtr NativeMethodInfoPtr_GetPrefab_Public_Virtual_New_GameObject_0;

		// Token: 0x0400B45A RID: 46170
		private static readonly IntPtr NativeMethodInfoPtr_get_Transform_Public_Abstract_Virtual_New_get_Transform_0;
	}
}
