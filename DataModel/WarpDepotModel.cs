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
	// Token: 0x02000D52 RID: 3410
	public class WarpDepotModel : GadgetModel
	{
		// Token: 0x0601198C RID: 72076 RVA: 0x004716B8 File Offset: 0x0046F8B8
		// Note: this type is marked as 'beforefieldinit'.
		static WarpDepotModel()
		{
			Il2CppClassPointerStore<WarpDepotModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "WarpDepotModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WarpDepotModel>.NativeClassPtr);
			WarpDepotModel.NativeFieldInfoPtr_isPrimary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WarpDepotModel>.NativeClassPtr, "isPrimary");
			WarpDepotModel.NativeFieldInfoPtr_ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WarpDepotModel>.NativeClassPtr, "ammo");
			WarpDepotModel.NativeFieldInfoPtr_linkedModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WarpDepotModel>.NativeClassPtr, "linkedModel");
			WarpDepotModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WarpDepotModel>.NativeClassPtr, 100698031);
			WarpDepotModel.NativeMethodInfoPtr_Push_Public_Void_Il2CppReferenceArray_1_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WarpDepotModel>.NativeClassPtr, 100698032);
			WarpDepotModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Il2CppReferenceArray_1_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WarpDepotModel>.NativeClassPtr, 100698033);
			WarpDepotModel.NativeMethodInfoPtr_ShouldDestroyPair_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WarpDepotModel>.NativeClassPtr, 100698034);
			WarpDepotModel.NativeMethodInfoPtr_GetLinkedGadget_Public_Virtual_Final_New_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WarpDepotModel>.NativeClassPtr, 100698035);
			WarpDepotModel.NativeMethodInfoPtr__GetLinkedGadget_b__7_0_Private_Boolean_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WarpDepotModel>.NativeClassPtr, 100698036);
		}

		// Token: 0x0601198D RID: 72077 RVA: 0x0047179C File Offset: 0x0046F99C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353695, RefRangeEnd = 353696, XrefRangeStart = 353689, XrefRangeEnd = 353695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WarpDepotModel(ActorId actorId, IdentifiableType identType, SceneGroup sceneGroup, Vector3 pos, bool isPrePlaced) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WarpDepotModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrePlaced;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WarpDepotModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601198E RID: 72078 RVA: 0x00471824 File Offset: 0x0046FA24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353698, RefRangeEnd = 353699, XrefRangeStart = 353696, XrefRangeEnd = 353698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(Il2CppReferenceArray<AmmoSlot> slots)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(slots);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WarpDepotModel.NativeMethodInfoPtr_Push_Public_Void_Il2CppReferenceArray_1_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601198F RID: 72079 RVA: 0x00471868 File Offset: 0x0046FA68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353701, RefRangeEnd = 353702, XrefRangeStart = 353699, XrefRangeEnd = 353701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out Il2CppReferenceArray<AmmoSlot> slots)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WarpDepotModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Il2CppReferenceArray_1_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			slots = ((intPtr4 == 0) ? null : new Il2CppReferenceArray<AmmoSlot>(intPtr4));
		}

		// Token: 0x06011990 RID: 72080 RVA: 0x004718BC File Offset: 0x0046FABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353702, XrefRangeEnd = 353717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ShouldDestroyPair()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WarpDepotModel.NativeMethodInfoPtr_ShouldDestroyPair_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011991 RID: 72081 RVA: 0x004718F8 File Offset: 0x0046FAF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353717, XrefRangeEnd = 353734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual GadgetModel GetLinkedGadget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WarpDepotModel.NativeMethodInfoPtr_GetLinkedGadget_Public_Virtual_Final_New_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetModel>(intPtr3) : null;
		}

		// Token: 0x06011992 RID: 72082 RVA: 0x00471938 File Offset: 0x0046FB38
		[CallerCount(0)]
		public unsafe bool _GetLinkedGadget_b__7_0(GadgetModel gadget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WarpDepotModel.NativeMethodInfoPtr__GetLinkedGadget_b__7_0_Private_Boolean_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011993 RID: 72083 RVA: 0x0009676F File Offset: 0x0009496F
		public WarpDepotModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005AB6 RID: 23222
		// (get) Token: 0x06011994 RID: 72084 RVA: 0x00471988 File Offset: 0x0046FB88
		// (set) Token: 0x06011995 RID: 72085 RVA: 0x00096778 File Offset: 0x00094978
		public unsafe bool isPrimary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WarpDepotModel.NativeFieldInfoPtr_isPrimary);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WarpDepotModel.NativeFieldInfoPtr_isPrimary)) = value;
			}
		}

		// Token: 0x17005AB7 RID: 23223
		// (get) Token: 0x06011996 RID: 72086 RVA: 0x004719B0 File Offset: 0x0046FBB0
		// (set) Token: 0x06011997 RID: 72087 RVA: 0x00096793 File Offset: 0x00094993
		public unsafe AmmoModel ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WarpDepotModel.NativeFieldInfoPtr_ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AmmoModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WarpDepotModel.NativeFieldInfoPtr_ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005AB8 RID: 23224
		// (get) Token: 0x06011998 RID: 72088 RVA: 0x004719E0 File Offset: 0x0046FBE0
		// (set) Token: 0x06011999 RID: 72089 RVA: 0x000967B2 File Offset: 0x000949B2
		public unsafe WarpDepotModel linkedModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WarpDepotModel.NativeFieldInfoPtr_linkedModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WarpDepotModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WarpDepotModel.NativeFieldInfoPtr_linkedModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B6F4 RID: 46836
		private static readonly IntPtr NativeFieldInfoPtr_isPrimary;

		// Token: 0x0400B6F5 RID: 46837
		private static readonly IntPtr NativeFieldInfoPtr_ammo;

		// Token: 0x0400B6F6 RID: 46838
		private static readonly IntPtr NativeFieldInfoPtr_linkedModel;

		// Token: 0x0400B6F7 RID: 46839
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0;

		// Token: 0x0400B6F8 RID: 46840
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Il2CppReferenceArray_1_AmmoSlot_0;

		// Token: 0x0400B6F9 RID: 46841
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Il2CppReferenceArray_1_AmmoSlot_0;

		// Token: 0x0400B6FA RID: 46842
		private static readonly IntPtr NativeMethodInfoPtr_ShouldDestroyPair_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x0400B6FB RID: 46843
		private static readonly IntPtr NativeMethodInfoPtr_GetLinkedGadget_Public_Virtual_Final_New_GadgetModel_0;

		// Token: 0x0400B6FC RID: 46844
		private static readonly IntPtr NativeMethodInfoPtr__GetLinkedGadget_b__7_0_Private_Boolean_GadgetModel_0;
	}
}
