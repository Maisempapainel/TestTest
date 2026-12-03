using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D32 RID: 3378
	public class PuzzleSlotModel : Il2CppSystem.Object
	{
		// Token: 0x0601178A RID: 71562 RVA: 0x00469E38 File Offset: 0x00468038
		// Note: this type is marked as 'beforefieldinit'.
		static PuzzleSlotModel()
		{
			Il2CppClassPointerStore<PuzzleSlotModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "PuzzleSlotModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PuzzleSlotModel>.NativeClassPtr);
			PuzzleSlotModel.NativeFieldInfoPtr_filled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PuzzleSlotModel>.NativeClassPtr, "filled");
			PuzzleSlotModel.NativeFieldInfoPtr_gameObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PuzzleSlotModel>.NativeClassPtr, "gameObj");
			PuzzleSlotModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleSlotModel>.NativeClassPtr, 100697697);
			PuzzleSlotModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleSlotModel>.NativeClassPtr, 100697698);
			PuzzleSlotModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleSlotModel>.NativeClassPtr, 100697699);
			PuzzleSlotModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleSlotModel>.NativeClassPtr, 100697700);
			PuzzleSlotModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleSlotModel>.NativeClassPtr, 100697701);
			PuzzleSlotModel.NativeMethodInfoPtr_Push_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleSlotModel>.NativeClassPtr, 100697702);
			PuzzleSlotModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleSlotModel>.NativeClassPtr, 100697703);
		}

		// Token: 0x0601178B RID: 71563 RVA: 0x00469F1C File Offset: 0x0046811C
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PuzzleSlotModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PuzzleSlotModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleSlotModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601178C RID: 71564 RVA: 0x00469F58 File Offset: 0x00468158
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 112187, RefRangeEnd = 112198, XrefRangeStart = 112187, XrefRangeEnd = 112198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGameObject(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleSlotModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601178D RID: 71565 RVA: 0x00469F9C File Offset: 0x0046819C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 144205, RefRangeEnd = 144211, XrefRangeStart = 144205, XrefRangeEnd = 144211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleSlotModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601178E RID: 71566 RVA: 0x00469FD0 File Offset: 0x004681D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350699, RefRangeEnd = 350700, XrefRangeStart = 350688, XrefRangeEnd = 350699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleSlotModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601178F RID: 71567 RVA: 0x0046A004 File Offset: 0x00468204
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350711, RefRangeEnd = 350712, XrefRangeStart = 350700, XrefRangeEnd = 350711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleSlotModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011790 RID: 71568 RVA: 0x0046A038 File Offset: 0x00468238
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 117561, RefRangeEnd = 117562, XrefRangeStart = 117561, XrefRangeEnd = 117562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(bool filled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref filled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleSlotModel.NativeMethodInfoPtr_Push_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011791 RID: 71569 RVA: 0x0046A078 File Offset: 0x00468278
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 347987, RefRangeEnd = 347989, XrefRangeStart = 347987, XrefRangeEnd = 347989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out bool filled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &filled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleSlotModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011792 RID: 71570 RVA: 0x0009592E File Offset: 0x00093B2E
		public PuzzleSlotModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A3E RID: 23102
		// (get) Token: 0x06011793 RID: 71571 RVA: 0x0046A0B8 File Offset: 0x004682B8
		// (set) Token: 0x06011794 RID: 71572 RVA: 0x00095937 File Offset: 0x00093B37
		public unsafe bool filled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleSlotModel.NativeFieldInfoPtr_filled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleSlotModel.NativeFieldInfoPtr_filled)) = value;
			}
		}

		// Token: 0x17005A3F RID: 23103
		// (get) Token: 0x06011795 RID: 71573 RVA: 0x0046A0E0 File Offset: 0x004682E0
		// (set) Token: 0x06011796 RID: 71574 RVA: 0x00095952 File Offset: 0x00093B52
		public unsafe GameObject gameObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleSlotModel.NativeFieldInfoPtr_gameObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleSlotModel.NativeFieldInfoPtr_gameObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B59D RID: 46493
		private static readonly IntPtr NativeFieldInfoPtr_filled;

		// Token: 0x0400B59E RID: 46494
		private static readonly IntPtr NativeFieldInfoPtr_gameObj;

		// Token: 0x0400B59F RID: 46495
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400B5A0 RID: 46496
		private static readonly IntPtr NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0;

		// Token: 0x0400B5A1 RID: 46497
		private static readonly IntPtr NativeMethodInfoPtr_RemoveGameObject_Public_Void_0;

		// Token: 0x0400B5A2 RID: 46498
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B5A3 RID: 46499
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B5A4 RID: 46500
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Boolean_0;

		// Token: 0x0400B5A5 RID: 46501
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Boolean_0;

		// Token: 0x02001897 RID: 6295
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019C7E RID: 105598 RVA: 0x005FE688 File Offset: 0x005FC888
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<PuzzleSlotModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PuzzleSlotModel>.NativeClassPtr, "Participant");
				PuzzleSlotModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PuzzleSlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleSlotModel.Participant>.NativeClassPtr, 100697704);
				PuzzleSlotModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PuzzleSlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleSlotModel.Participant>.NativeClassPtr, 100697705);
				PuzzleSlotModel.Participant.NativeMethodInfoPtr_OnFilledChangedFromModel_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleSlotModel.Participant>.NativeClassPtr, 100697706);
			}

			// Token: 0x06019C7F RID: 105599 RVA: 0x005FE6E8 File Offset: 0x005FC8E8
			[CallerCount(0)]
			public unsafe virtual void InitModel(PuzzleSlotModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PuzzleSlotModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PuzzleSlotModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C80 RID: 105600 RVA: 0x005FE738 File Offset: 0x005FC938
			[CallerCount(0)]
			public unsafe virtual void SetModel(PuzzleSlotModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PuzzleSlotModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PuzzleSlotModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C81 RID: 105601 RVA: 0x005FE788 File Offset: 0x005FC988
			[CallerCount(0)]
			public unsafe virtual void OnFilledChangedFromModel()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PuzzleSlotModel.Participant.NativeMethodInfoPtr_OnFilledChangedFromModel_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C82 RID: 105602 RVA: 0x000D7467 File Offset: 0x000D5667
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A39 RID: 68153
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PuzzleSlotModel_0;

			// Token: 0x04010A3A RID: 68154
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PuzzleSlotModel_0;

			// Token: 0x04010A3B RID: 68155
			private static readonly IntPtr NativeMethodInfoPtr_OnFilledChangedFromModel_Public_Abstract_Virtual_New_Void_0;
		}
	}
}
