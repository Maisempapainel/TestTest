using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D21 RID: 3361
	public class LinkedCannonModel : GadgetModel
	{
		// Token: 0x060115FB RID: 71163 RVA: 0x00463B30 File Offset: 0x00461D30
		// Note: this type is marked as 'beforefieldinit'.
		static LinkedCannonModel()
		{
			Il2CppClassPointerStore<LinkedCannonModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "LinkedCannonModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LinkedCannonModel>.NativeClassPtr);
			LinkedCannonModel.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LinkedCannonModel>.NativeClassPtr, "Ammo");
			LinkedCannonModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinkedCannonModel>.NativeClassPtr, 100697433);
			LinkedCannonModel.NativeMethodInfoPtr_Push_Public_Void_Il2CppReferenceArray_1_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinkedCannonModel>.NativeClassPtr, 100697434);
			LinkedCannonModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Il2CppReferenceArray_1_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinkedCannonModel>.NativeClassPtr, 100697435);
			LinkedCannonModel.NativeMethodInfoPtr_ShouldDestroyPair_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinkedCannonModel>.NativeClassPtr, 100697436);
			LinkedCannonModel.NativeMethodInfoPtr_GetLinkedGadget_Public_Virtual_Final_New_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinkedCannonModel>.NativeClassPtr, 100697437);
			LinkedCannonModel.NativeMethodInfoPtr__GetLinkedGadget_b__5_0_Private_Boolean_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinkedCannonModel>.NativeClassPtr, 100697438);
		}

		// Token: 0x060115FC RID: 71164 RVA: 0x00463BEC File Offset: 0x00461DEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348286, XrefRangeEnd = 348292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LinkedCannonModel(ActorId actorId, IdentifiableType identType, SceneGroup sceneGroup, Vector3 pos, bool isPrePlaced) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LinkedCannonModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrePlaced;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinkedCannonModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115FD RID: 71165 RVA: 0x00463C74 File Offset: 0x00461E74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(Il2CppReferenceArray<AmmoSlot> slots)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(slots);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinkedCannonModel.NativeMethodInfoPtr_Push_Public_Void_Il2CppReferenceArray_1_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115FE RID: 71166 RVA: 0x00463CB8 File Offset: 0x00461EB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out Il2CppReferenceArray<AmmoSlot> slots)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LinkedCannonModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Il2CppReferenceArray_1_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			slots = ((intPtr4 == 0) ? null : new Il2CppReferenceArray<AmmoSlot>(intPtr4));
		}

		// Token: 0x060115FF RID: 71167 RVA: 0x00463D0C File Offset: 0x00461F0C
		[CallerCount(228)]
		[CachedScanResults(RefRangeStart = 39905, RefRangeEnd = 40133, XrefRangeStart = 39905, XrefRangeEnd = 40133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ShouldDestroyPair()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinkedCannonModel.NativeMethodInfoPtr_ShouldDestroyPair_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011600 RID: 71168 RVA: 0x00463D48 File Offset: 0x00461F48
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 348323, RefRangeEnd = 348329, XrefRangeStart = 348292, XrefRangeEnd = 348323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual GadgetModel GetLinkedGadget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinkedCannonModel.NativeMethodInfoPtr_GetLinkedGadget_Public_Virtual_Final_New_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetModel>(intPtr3) : null;
		}

		// Token: 0x06011601 RID: 71169 RVA: 0x00463D88 File Offset: 0x00461F88
		[CallerCount(0)]
		public unsafe bool _GetLinkedGadget_b__5_0(GadgetModel gadget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinkedCannonModel.NativeMethodInfoPtr__GetLinkedGadget_b__5_0_Private_Boolean_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011602 RID: 71170 RVA: 0x00094FA5 File Offset: 0x000931A5
		public LinkedCannonModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170059D9 RID: 23001
		// (get) Token: 0x06011603 RID: 71171 RVA: 0x00463DD8 File Offset: 0x00461FD8
		// (set) Token: 0x06011604 RID: 71172 RVA: 0x00094FAE File Offset: 0x000931AE
		public unsafe AmmoModel Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkedCannonModel.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AmmoModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkedCannonModel.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B483 RID: 46211
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x0400B484 RID: 46212
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0;

		// Token: 0x0400B485 RID: 46213
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Il2CppReferenceArray_1_AmmoSlot_0;

		// Token: 0x0400B486 RID: 46214
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Il2CppReferenceArray_1_AmmoSlot_0;

		// Token: 0x0400B487 RID: 46215
		private static readonly IntPtr NativeMethodInfoPtr_ShouldDestroyPair_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x0400B488 RID: 46216
		private static readonly IntPtr NativeMethodInfoPtr_GetLinkedGadget_Public_Virtual_Final_New_GadgetModel_0;

		// Token: 0x0400B489 RID: 46217
		private static readonly IntPtr NativeMethodInfoPtr__GetLinkedGadget_b__5_0_Private_Boolean_GadgetModel_0;
	}
}
