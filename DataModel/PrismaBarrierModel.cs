using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D2E RID: 3374
	public class PrismaBarrierModel : Il2CppSystem.Object
	{
		// Token: 0x0601173D RID: 71485 RVA: 0x004689B4 File Offset: 0x00466BB4
		// Note: this type is marked as 'beforefieldinit'.
		static PrismaBarrierModel()
		{
			Il2CppClassPointerStore<PrismaBarrierModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "PrismaBarrierModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrismaBarrierModel>.NativeClassPtr);
			PrismaBarrierModel.NativeFieldInfoPtr_Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaBarrierModel>.NativeClassPtr, "Id");
			PrismaBarrierModel.NativeFieldInfoPtr__gameObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaBarrierModel>.NativeClassPtr, "_gameObj");
			PrismaBarrierModel.NativeFieldInfoPtr_ActivationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaBarrierModel>.NativeClassPtr, "ActivationTime");
			PrismaBarrierModel.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierModel>.NativeClassPtr, 100697626);
			PrismaBarrierModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierModel>.NativeClassPtr, 100697627);
			PrismaBarrierModel.NativeMethodInfoPtr_HasGameObject_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierModel>.NativeClassPtr, 100697628);
			PrismaBarrierModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierModel>.NativeClassPtr, 100697629);
			PrismaBarrierModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierModel>.NativeClassPtr, 100697630);
			PrismaBarrierModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierModel>.NativeClassPtr, 100697631);
			PrismaBarrierModel.NativeMethodInfoPtr_Push_Public_Void_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierModel>.NativeClassPtr, 100697632);
			PrismaBarrierModel.NativeMethodInfoPtr_Pull_Public_Void_byref_String_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierModel>.NativeClassPtr, 100697633);
		}

		// Token: 0x0601173E RID: 71486 RVA: 0x00468AC0 File Offset: 0x00466CC0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 349779, RefRangeEnd = 349781, XrefRangeStart = 349777, XrefRangeEnd = 349779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PrismaBarrierModel(string id) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrismaBarrierModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaBarrierModel.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601173F RID: 71487 RVA: 0x00468B0C File Offset: 0x00466D0C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 112187, RefRangeEnd = 112198, XrefRangeStart = 112187, XrefRangeEnd = 112198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGameObject(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaBarrierModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011740 RID: 71488 RVA: 0x00468B50 File Offset: 0x00466D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349781, XrefRangeEnd = 349785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaBarrierModel.NativeMethodInfoPtr_HasGameObject_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011741 RID: 71489 RVA: 0x00468B8C File Offset: 0x00466D8C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 144205, RefRangeEnd = 144211, XrefRangeStart = 144205, XrefRangeEnd = 144211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaBarrierModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011742 RID: 71490 RVA: 0x00468BC0 File Offset: 0x00466DC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349794, RefRangeEnd = 349795, XrefRangeStart = 349785, XrefRangeEnd = 349794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaBarrierModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011743 RID: 71491 RVA: 0x00468BF4 File Offset: 0x00466DF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349804, RefRangeEnd = 349805, XrefRangeStart = 349795, XrefRangeEnd = 349804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaBarrierModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011744 RID: 71492 RVA: 0x00468C28 File Offset: 0x00466E28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349806, RefRangeEnd = 349807, XrefRangeStart = 349805, XrefRangeEnd = 349806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(string id, double activationTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref activationTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaBarrierModel.NativeMethodInfoPtr_Push_Public_Void_String_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011745 RID: 71493 RVA: 0x00468C78 File Offset: 0x00466E78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349808, RefRangeEnd = 349809, XrefRangeStart = 349807, XrefRangeEnd = 349808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out string id, out double activationTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &activationTime;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PrismaBarrierModel.NativeMethodInfoPtr_Pull_Public_Void_byref_String_byref_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			id = IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06011746 RID: 71494 RVA: 0x000957AA File Offset: 0x000939AA
		public PrismaBarrierModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A31 RID: 23089
		// (get) Token: 0x06011747 RID: 71495 RVA: 0x00468CD0 File Offset: 0x00466ED0
		// (set) Token: 0x06011748 RID: 71496 RVA: 0x000957B3 File Offset: 0x000939B3
		public unsafe string Id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaBarrierModel.NativeFieldInfoPtr_Id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaBarrierModel.NativeFieldInfoPtr_Id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005A32 RID: 23090
		// (get) Token: 0x06011749 RID: 71497 RVA: 0x00468CF8 File Offset: 0x00466EF8
		// (set) Token: 0x0601174A RID: 71498 RVA: 0x000957D2 File Offset: 0x000939D2
		public unsafe GameObject _gameObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaBarrierModel.NativeFieldInfoPtr__gameObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaBarrierModel.NativeFieldInfoPtr__gameObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A33 RID: 23091
		// (get) Token: 0x0601174B RID: 71499 RVA: 0x00468D28 File Offset: 0x00466F28
		// (set) Token: 0x0601174C RID: 71500 RVA: 0x000957F1 File Offset: 0x000939F1
		public unsafe double ActivationTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaBarrierModel.NativeFieldInfoPtr_ActivationTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaBarrierModel.NativeFieldInfoPtr_ActivationTime)) = value;
			}
		}

		// Token: 0x0400B564 RID: 46436
		private static readonly IntPtr NativeFieldInfoPtr_Id;

		// Token: 0x0400B565 RID: 46437
		private static readonly IntPtr NativeFieldInfoPtr__gameObj;

		// Token: 0x0400B566 RID: 46438
		private static readonly IntPtr NativeFieldInfoPtr_ActivationTime;

		// Token: 0x0400B567 RID: 46439
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400B568 RID: 46440
		private static readonly IntPtr NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0;

		// Token: 0x0400B569 RID: 46441
		private static readonly IntPtr NativeMethodInfoPtr_HasGameObject_Public_Boolean_0;

		// Token: 0x0400B56A RID: 46442
		private static readonly IntPtr NativeMethodInfoPtr_RemoveGameObject_Public_Void_0;

		// Token: 0x0400B56B RID: 46443
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B56C RID: 46444
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B56D RID: 46445
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_String_Double_0;

		// Token: 0x0400B56E RID: 46446
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_String_byref_Double_0;

		// Token: 0x0200188F RID: 6287
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019C2A RID: 105514 RVA: 0x000D7179 File Offset: 0x000D5379
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<PrismaBarrierModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PrismaBarrierModel>.NativeClassPtr, "Participant");
				PrismaBarrierModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PrismaBarrierModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierModel.Participant>.NativeClassPtr, 100697634);
				PrismaBarrierModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PrismaBarrierModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierModel.Participant>.NativeClassPtr, 100697635);
			}

			// Token: 0x06019C2B RID: 105515 RVA: 0x005FD770 File Offset: 0x005FB970
			[CallerCount(0)]
			public unsafe virtual void InitModel(PrismaBarrierModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaBarrierModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PrismaBarrierModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C2C RID: 105516 RVA: 0x005FD7C0 File Offset: 0x005FB9C0
			[CallerCount(0)]
			public unsafe virtual void SetModel(PrismaBarrierModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaBarrierModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PrismaBarrierModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C2D RID: 105517 RVA: 0x000D71B7 File Offset: 0x000D53B7
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A0B RID: 68107
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PrismaBarrierModel_0;

			// Token: 0x04010A0C RID: 68108
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PrismaBarrierModel_0;
		}
	}
}
