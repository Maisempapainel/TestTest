using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D2A RID: 3370
	public class PlortDepositorModel : Il2CppSystem.Object
	{
		// Token: 0x060116F5 RID: 71413 RVA: 0x004677E0 File Offset: 0x004659E0
		// Note: this type is marked as 'beforefieldinit'.
		static PlortDepositorModel()
		{
			Il2CppClassPointerStore<PlortDepositorModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "PlortDepositorModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlortDepositorModel>.NativeClassPtr);
			PlortDepositorModel.NativeFieldInfoPtr_AmountDeposited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositorModel>.NativeClassPtr, "AmountDeposited");
			PlortDepositorModel.NativeFieldInfoPtr__gameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositorModel>.NativeClassPtr, "_gameObject");
			PlortDepositorModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositorModel>.NativeClassPtr, 100697575);
			PlortDepositorModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositorModel>.NativeClassPtr, 100697576);
			PlortDepositorModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositorModel>.NativeClassPtr, 100697577);
			PlortDepositorModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositorModel>.NativeClassPtr, 100697578);
			PlortDepositorModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositorModel>.NativeClassPtr, 100697579);
			PlortDepositorModel.NativeMethodInfoPtr_Push_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositorModel>.NativeClassPtr, 100697580);
			PlortDepositorModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositorModel>.NativeClassPtr, 100697581);
		}

		// Token: 0x060116F6 RID: 71414 RVA: 0x004678C4 File Offset: 0x00465AC4
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlortDepositorModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlortDepositorModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositorModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060116F7 RID: 71415 RVA: 0x00467900 File Offset: 0x00465B00
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 112187, RefRangeEnd = 112198, XrefRangeStart = 112187, XrefRangeEnd = 112198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGameObject(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositorModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060116F8 RID: 71416 RVA: 0x00467944 File Offset: 0x00465B44
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 144205, RefRangeEnd = 144211, XrefRangeStart = 144205, XrefRangeEnd = 144211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositorModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060116F9 RID: 71417 RVA: 0x00467978 File Offset: 0x00465B78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349524, RefRangeEnd = 349525, XrefRangeStart = 349513, XrefRangeEnd = 349524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositorModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060116FA RID: 71418 RVA: 0x004679AC File Offset: 0x00465BAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349536, RefRangeEnd = 349537, XrefRangeStart = 349525, XrefRangeEnd = 349536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositorModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060116FB RID: 71419 RVA: 0x004679E0 File Offset: 0x00465BE0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 80669, RefRangeEnd = 80677, XrefRangeStart = 80669, XrefRangeEnd = 80677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(int amountDeposited)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref amountDeposited;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositorModel.NativeMethodInfoPtr_Push_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060116FC RID: 71420 RVA: 0x00467A20 File Offset: 0x00465C20
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 339382, RefRangeEnd = 339385, XrefRangeStart = 339382, XrefRangeEnd = 339385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out int amountDeposited)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &amountDeposited;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositorModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060116FD RID: 71421 RVA: 0x0009563D File Offset: 0x0009383D
		public PlortDepositorModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A21 RID: 23073
		// (get) Token: 0x060116FE RID: 71422 RVA: 0x00467A60 File Offset: 0x00465C60
		// (set) Token: 0x060116FF RID: 71423 RVA: 0x00095646 File Offset: 0x00093846
		public unsafe int AmountDeposited
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositorModel.NativeFieldInfoPtr_AmountDeposited);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositorModel.NativeFieldInfoPtr_AmountDeposited)) = value;
			}
		}

		// Token: 0x17005A22 RID: 23074
		// (get) Token: 0x06011700 RID: 71424 RVA: 0x00467A88 File Offset: 0x00465C88
		// (set) Token: 0x06011701 RID: 71425 RVA: 0x00095661 File Offset: 0x00093861
		public unsafe GameObject _gameObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositorModel.NativeFieldInfoPtr__gameObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositorModel.NativeFieldInfoPtr__gameObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B52F RID: 46383
		private static readonly IntPtr NativeFieldInfoPtr_AmountDeposited;

		// Token: 0x0400B530 RID: 46384
		private static readonly IntPtr NativeFieldInfoPtr__gameObject;

		// Token: 0x0400B531 RID: 46385
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400B532 RID: 46386
		private static readonly IntPtr NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0;

		// Token: 0x0400B533 RID: 46387
		private static readonly IntPtr NativeMethodInfoPtr_RemoveGameObject_Public_Void_0;

		// Token: 0x0400B534 RID: 46388
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B535 RID: 46389
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B536 RID: 46390
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Int32_0;

		// Token: 0x0400B537 RID: 46391
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Int32_0;

		// Token: 0x0200188C RID: 6284
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019C14 RID: 105492 RVA: 0x005FD338 File Offset: 0x005FB538
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<PlortDepositorModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlortDepositorModel>.NativeClassPtr, "Participant");
				PlortDepositorModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PlortDepositorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositorModel.Participant>.NativeClassPtr, 100697582);
				PlortDepositorModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PlortDepositorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositorModel.Participant>.NativeClassPtr, 100697583);
				PlortDepositorModel.Participant.NativeMethodInfoPtr_OnFilledChangedFromModel_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositorModel.Participant>.NativeClassPtr, 100697584);
			}

			// Token: 0x06019C15 RID: 105493 RVA: 0x005FD398 File Offset: 0x005FB598
			[CallerCount(0)]
			public unsafe virtual void InitModel(PlortDepositorModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlortDepositorModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PlortDepositorModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C16 RID: 105494 RVA: 0x005FD3E8 File Offset: 0x005FB5E8
			[CallerCount(0)]
			public unsafe virtual void SetModel(PlortDepositorModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlortDepositorModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PlortDepositorModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C17 RID: 105495 RVA: 0x005FD438 File Offset: 0x005FB638
			[CallerCount(0)]
			public unsafe virtual void OnFilledChangedFromModel()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlortDepositorModel.Participant.NativeMethodInfoPtr_OnFilledChangedFromModel_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C18 RID: 105496 RVA: 0x000D7109 File Offset: 0x000D5309
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x040109FF RID: 68095
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PlortDepositorModel_0;

			// Token: 0x04010A00 RID: 68096
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PlortDepositorModel_0;

			// Token: 0x04010A01 RID: 68097
			private static readonly IntPtr NativeMethodInfoPtr_OnFilledChangedFromModel_Public_Abstract_Virtual_New_Void_0;
		}
	}
}
