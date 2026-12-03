using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.World;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000CFF RID: 3327
	public class AccessDoorModel : Il2CppSystem.Object
	{
		// Token: 0x06011219 RID: 70169 RVA: 0x00454088 File Offset: 0x00452288
		// Note: this type is marked as 'beforefieldinit'.
		static AccessDoorModel()
		{
			Il2CppClassPointerStore<AccessDoorModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "AccessDoorModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AccessDoorModel>.NativeClassPtr);
			AccessDoorModel.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoorModel>.NativeClassPtr, "state");
			AccessDoorModel.NativeFieldInfoPtr_gameObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AccessDoorModel>.NativeClassPtr, "gameObj");
			AccessDoorModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoorModel>.NativeClassPtr, 100696768);
			AccessDoorModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoorModel>.NativeClassPtr, 100696769);
			AccessDoorModel.NativeMethodInfoPtr_HasGameObject_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoorModel>.NativeClassPtr, 100696770);
			AccessDoorModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoorModel>.NativeClassPtr, 100696771);
			AccessDoorModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoorModel>.NativeClassPtr, 100696772);
			AccessDoorModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoorModel>.NativeClassPtr, 100696773);
			AccessDoorModel.NativeMethodInfoPtr_Push_Public_Void_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoorModel>.NativeClassPtr, 100696774);
			AccessDoorModel.NativeMethodInfoPtr_Pull_Public_Void_byref_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoorModel>.NativeClassPtr, 100696775);
		}

		// Token: 0x0601121A RID: 70170 RVA: 0x00454180 File Offset: 0x00452380
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AccessDoorModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AccessDoorModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoorModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601121B RID: 70171 RVA: 0x004541BC File Offset: 0x004523BC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 112187, RefRangeEnd = 112198, XrefRangeStart = 112187, XrefRangeEnd = 112198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGameObject(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoorModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601121C RID: 70172 RVA: 0x00454200 File Offset: 0x00452400
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 339354, XrefRangeEnd = 339358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoorModel.NativeMethodInfoPtr_HasGameObject_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601121D RID: 70173 RVA: 0x0045423C File Offset: 0x0045243C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 144205, RefRangeEnd = 144211, XrefRangeStart = 144205, XrefRangeEnd = 144211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoorModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601121E RID: 70174 RVA: 0x00454270 File Offset: 0x00452470
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 339369, RefRangeEnd = 339370, XrefRangeStart = 339358, XrefRangeEnd = 339369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoorModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601121F RID: 70175 RVA: 0x004542A4 File Offset: 0x004524A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 339381, RefRangeEnd = 339382, XrefRangeStart = 339370, XrefRangeEnd = 339381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoorModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011220 RID: 70176 RVA: 0x004542D8 File Offset: 0x004524D8
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 80669, RefRangeEnd = 80677, XrefRangeStart = 80669, XrefRangeEnd = 80677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(AccessDoor.State state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoorModel.NativeMethodInfoPtr_Push_Public_Void_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011221 RID: 70177 RVA: 0x00454318 File Offset: 0x00452518
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 339382, RefRangeEnd = 339385, XrefRangeStart = 339382, XrefRangeEnd = 339382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out AccessDoor.State state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessDoorModel.NativeMethodInfoPtr_Pull_Public_Void_byref_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011222 RID: 70178 RVA: 0x00093518 File Offset: 0x00091718
		public AccessDoorModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170058E1 RID: 22753
		// (get) Token: 0x06011223 RID: 70179 RVA: 0x00454358 File Offset: 0x00452558
		// (set) Token: 0x06011224 RID: 70180 RVA: 0x00093521 File Offset: 0x00091721
		public unsafe AccessDoor.State state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoorModel.NativeFieldInfoPtr_state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoorModel.NativeFieldInfoPtr_state)) = value;
			}
		}

		// Token: 0x170058E2 RID: 22754
		// (get) Token: 0x06011225 RID: 70181 RVA: 0x00454380 File Offset: 0x00452580
		// (set) Token: 0x06011226 RID: 70182 RVA: 0x0009353C File Offset: 0x0009173C
		public unsafe GameObject gameObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoorModel.NativeFieldInfoPtr_gameObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AccessDoorModel.NativeFieldInfoPtr_gameObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B1BC RID: 45500
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x0400B1BD RID: 45501
		private static readonly IntPtr NativeFieldInfoPtr_gameObj;

		// Token: 0x0400B1BE RID: 45502
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400B1BF RID: 45503
		private static readonly IntPtr NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0;

		// Token: 0x0400B1C0 RID: 45504
		private static readonly IntPtr NativeMethodInfoPtr_HasGameObject_Public_Boolean_0;

		// Token: 0x0400B1C1 RID: 45505
		private static readonly IntPtr NativeMethodInfoPtr_RemoveGameObject_Public_Void_0;

		// Token: 0x0400B1C2 RID: 45506
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B1C3 RID: 45507
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B1C4 RID: 45508
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_State_0;

		// Token: 0x0400B1C5 RID: 45509
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_State_0;

		// Token: 0x02001848 RID: 6216
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019A12 RID: 104978 RVA: 0x000D615C File Offset: 0x000D435C
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<AccessDoorModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AccessDoorModel>.NativeClassPtr, "Participant");
				AccessDoorModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_AccessDoorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoorModel.Participant>.NativeClassPtr, 100696776);
				AccessDoorModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_AccessDoorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessDoorModel.Participant>.NativeClassPtr, 100696777);
			}

			// Token: 0x06019A13 RID: 104979 RVA: 0x005F70B0 File Offset: 0x005F52B0
			[CallerCount(0)]
			public unsafe virtual void InitModel(AccessDoorModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AccessDoorModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_AccessDoorModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A14 RID: 104980 RVA: 0x005F7100 File Offset: 0x005F5300
			[CallerCount(0)]
			public unsafe virtual void SetModel(AccessDoorModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AccessDoorModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_AccessDoorModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A15 RID: 104981 RVA: 0x000D619A File Offset: 0x000D439A
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x040108E8 RID: 67816
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_AccessDoorModel_0;

			// Token: 0x040108E9 RID: 67817
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_AccessDoorModel_0;
		}
	}
}
