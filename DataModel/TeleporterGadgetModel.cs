using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D49 RID: 3401
	public class TeleporterGadgetModel : GadgetModel
	{
		// Token: 0x060118EC RID: 71916 RVA: 0x0046EDE8 File Offset: 0x0046CFE8
		// Note: this type is marked as 'beforefieldinit'.
		static TeleporterGadgetModel()
		{
			Il2CppClassPointerStore<TeleporterGadgetModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "TeleporterGadgetModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TeleporterGadgetModel>.NativeClassPtr);
			TeleporterGadgetModel.NativeFieldInfoPtr_teleporterModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterGadgetModel>.NativeClassPtr, "teleporterModel");
			TeleporterGadgetModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterGadgetModel>.NativeClassPtr, 100697895);
			TeleporterGadgetModel.NativeMethodInfoPtr_ShouldDestroyPair_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterGadgetModel>.NativeClassPtr, 100697896);
			TeleporterGadgetModel.NativeMethodInfoPtr_DestroyGadget_Public_Virtual_Void_GameObject_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterGadgetModel>.NativeClassPtr, 100697897);
			TeleporterGadgetModel.NativeMethodInfoPtr_GetLinkedGadget_Public_Virtual_Final_New_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterGadgetModel>.NativeClassPtr, 100697898);
			TeleporterGadgetModel.NativeMethodInfoPtr__GetLinkedGadget_b__4_0_Private_Boolean_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterGadgetModel>.NativeClassPtr, 100697899);
		}

		// Token: 0x060118ED RID: 71917 RVA: 0x0046EE90 File Offset: 0x0046D090
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 342975, RefRangeEnd = 342977, XrefRangeStart = 342975, XrefRangeEnd = 342977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TeleporterGadgetModel(ActorId actorId, IdentifiableType identType, SceneGroup sceneGroup, Vector3 pos, bool isPrePlaced) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TeleporterGadgetModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrePlaced;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterGadgetModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118EE RID: 71918 RVA: 0x0046EF18 File Offset: 0x0046D118
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 352483, XrefRangeEnd = 352486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ShouldDestroyPair()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterGadgetModel.NativeMethodInfoPtr_ShouldDestroyPair_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060118EF RID: 71919 RVA: 0x0046EF54 File Offset: 0x0046D154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 352486, XrefRangeEnd = 352499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void DestroyGadget(GameObject destroyFX, bool userDestroyed = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(destroyFX);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref userDestroyed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TeleporterGadgetModel.NativeMethodInfoPtr_DestroyGadget_Public_Virtual_Void_GameObject_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118F0 RID: 71920 RVA: 0x0046EFB0 File Offset: 0x0046D1B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352516, RefRangeEnd = 352517, XrefRangeStart = 352499, XrefRangeEnd = 352516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual GadgetModel GetLinkedGadget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterGadgetModel.NativeMethodInfoPtr_GetLinkedGadget_Public_Virtual_Final_New_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetModel>(intPtr3) : null;
		}

		// Token: 0x060118F1 RID: 71921 RVA: 0x0046EFF0 File Offset: 0x0046D1F0
		[CallerCount(0)]
		public unsafe bool _GetLinkedGadget_b__4_0(GadgetModel gadget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterGadgetModel.NativeMethodInfoPtr__GetLinkedGadget_b__4_0_Private_Boolean_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060118F2 RID: 71922 RVA: 0x000963A1 File Offset: 0x000945A1
		public TeleporterGadgetModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A94 RID: 23188
		// (get) Token: 0x060118F3 RID: 71923 RVA: 0x0046F040 File Offset: 0x0046D240
		// (set) Token: 0x060118F4 RID: 71924 RVA: 0x000963AA File Offset: 0x000945AA
		public unsafe TeleporterModel teleporterModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterGadgetModel.NativeFieldInfoPtr_teleporterModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TeleporterModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterGadgetModel.NativeFieldInfoPtr_teleporterModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B682 RID: 46722
		private static readonly IntPtr NativeFieldInfoPtr_teleporterModel;

		// Token: 0x0400B683 RID: 46723
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0;

		// Token: 0x0400B684 RID: 46724
		private static readonly IntPtr NativeMethodInfoPtr_ShouldDestroyPair_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x0400B685 RID: 46725
		private static readonly IntPtr NativeMethodInfoPtr_DestroyGadget_Public_Virtual_Void_GameObject_Boolean_0;

		// Token: 0x0400B686 RID: 46726
		private static readonly IntPtr NativeMethodInfoPtr_GetLinkedGadget_Public_Virtual_Final_New_GadgetModel_0;

		// Token: 0x0400B687 RID: 46727
		private static readonly IntPtr NativeMethodInfoPtr__GetLinkedGadget_b__4_0_Private_Boolean_GadgetModel_0;
	}
}
