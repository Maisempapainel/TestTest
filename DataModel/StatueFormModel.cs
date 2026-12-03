using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D48 RID: 3400
	public class StatueFormModel : ActorModel
	{
		// Token: 0x060118E4 RID: 71908 RVA: 0x0046EBD8 File Offset: 0x0046CDD8
		// Note: this type is marked as 'beforefieldinit'.
		static StatueFormModel()
		{
			Il2CppClassPointerStore<StatueFormModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "StatueFormModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StatueFormModel>.NativeClassPtr);
			StatueFormModel.NativeFieldInfoPtr_referencedActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StatueFormModel>.NativeClassPtr, "referencedActorId");
			StatueFormModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatueFormModel>.NativeClassPtr, 100697891);
			StatueFormModel.NativeMethodInfoPtr_Push_Public_Void_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatueFormModel>.NativeClassPtr, 100697892);
			StatueFormModel.NativeMethodInfoPtr_Pull_Public_Void_byref_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatueFormModel>.NativeClassPtr, 100697893);
			StatueFormModel.NativeMethodInfoPtr_GetPrefab_Public_Virtual_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatueFormModel>.NativeClassPtr, 100697894);
		}

		// Token: 0x060118E5 RID: 71909 RVA: 0x0046EC6C File Offset: 0x0046CE6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342973, RefRangeEnd = 342974, XrefRangeStart = 342973, XrefRangeEnd = 342974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StatueFormModel(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 position, Quaternion rotation) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StatueFormModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatueFormModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118E6 RID: 71910 RVA: 0x0046ECF4 File Offset: 0x0046CEF4
		[CallerCount(0)]
		public unsafe void Push(ActorId referencedActorId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref referencedActorId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatueFormModel.NativeMethodInfoPtr_Push_Public_Void_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118E7 RID: 71911 RVA: 0x0046ED34 File Offset: 0x0046CF34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352460, RefRangeEnd = 352461, XrefRangeStart = 352460, XrefRangeEnd = 352460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out ActorId referencedActorId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &referencedActorId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatueFormModel.NativeMethodInfoPtr_Pull_Public_Void_byref_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118E8 RID: 71912 RVA: 0x0046ED74 File Offset: 0x0046CF74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 352461, XrefRangeEnd = 352483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override GameObject GetPrefab()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StatueFormModel.NativeMethodInfoPtr_GetPrefab_Public_Virtual_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060118E9 RID: 71913 RVA: 0x0009637D File Offset: 0x0009457D
		public StatueFormModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A93 RID: 23187
		// (get) Token: 0x060118EA RID: 71914 RVA: 0x0046EDC0 File Offset: 0x0046CFC0
		// (set) Token: 0x060118EB RID: 71915 RVA: 0x00096386 File Offset: 0x00094586
		public unsafe ActorId referencedActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatueFormModel.NativeFieldInfoPtr_referencedActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatueFormModel.NativeFieldInfoPtr_referencedActorId)) = value;
			}
		}

		// Token: 0x0400B67D RID: 46717
		private static readonly IntPtr NativeFieldInfoPtr_referencedActorId;

		// Token: 0x0400B67E RID: 46718
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0;

		// Token: 0x0400B67F RID: 46719
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_ActorId_0;

		// Token: 0x0400B680 RID: 46720
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_ActorId_0;

		// Token: 0x0400B681 RID: 46721
		private static readonly IntPtr NativeMethodInfoPtr_GetPrefab_Public_Virtual_GameObject_0;
	}
}
