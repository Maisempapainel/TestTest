using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D1E RID: 3358
	public class InitialDynamicObjectModel : Il2CppSystem.Object
	{
		// Token: 0x060115BE RID: 71102 RVA: 0x00462D38 File Offset: 0x00460F38
		// Note: this type is marked as 'beforefieldinit'.
		static InitialDynamicObjectModel()
		{
			Il2CppClassPointerStore<InitialDynamicObjectModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "InitialDynamicObjectModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InitialDynamicObjectModel>.NativeClassPtr);
			InitialDynamicObjectModel.NativeFieldInfoPtr__initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InitialDynamicObjectModel>.NativeClassPtr, "_initialized");
			InitialDynamicObjectModel.NativeFieldInfoPtr_gameObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InitialDynamicObjectModel>.NativeClassPtr, "gameObj");
			InitialDynamicObjectModel.NativeMethodInfoPtr_get_Initialized_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialDynamicObjectModel>.NativeClassPtr, 100697400);
			InitialDynamicObjectModel.NativeMethodInfoPtr_set_Initialized_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialDynamicObjectModel>.NativeClassPtr, 100697401);
			InitialDynamicObjectModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialDynamicObjectModel>.NativeClassPtr, 100697402);
			InitialDynamicObjectModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialDynamicObjectModel>.NativeClassPtr, 100697403);
			InitialDynamicObjectModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialDynamicObjectModel>.NativeClassPtr, 100697404);
			InitialDynamicObjectModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialDynamicObjectModel>.NativeClassPtr, 100697405);
			InitialDynamicObjectModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialDynamicObjectModel>.NativeClassPtr, 100697406);
			InitialDynamicObjectModel.NativeMethodInfoPtr_Push_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialDynamicObjectModel>.NativeClassPtr, 100697407);
			InitialDynamicObjectModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialDynamicObjectModel>.NativeClassPtr, 100697408);
		}

		// Token: 0x170059CB RID: 22987
		// (get) Token: 0x060115BF RID: 71103 RVA: 0x00462E44 File Offset: 0x00461044
		// (set) Token: 0x060115C0 RID: 71104 RVA: 0x00462E80 File Offset: 0x00461080
		public unsafe bool Initialized
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialDynamicObjectModel.NativeMethodInfoPtr_get_Initialized_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 117561, RefRangeEnd = 117562, XrefRangeStart = 117561, XrefRangeEnd = 117562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialDynamicObjectModel.NativeMethodInfoPtr_set_Initialized_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060115C1 RID: 71105 RVA: 0x00462EC0 File Offset: 0x004610C0
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InitialDynamicObjectModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InitialDynamicObjectModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialDynamicObjectModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115C2 RID: 71106 RVA: 0x00462EFC File Offset: 0x004610FC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 112187, RefRangeEnd = 112198, XrefRangeStart = 112187, XrefRangeEnd = 112198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGameObject(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialDynamicObjectModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115C3 RID: 71107 RVA: 0x00462F40 File Offset: 0x00461140
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 144205, RefRangeEnd = 144211, XrefRangeStart = 144205, XrefRangeEnd = 144211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialDynamicObjectModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115C4 RID: 71108 RVA: 0x00462F74 File Offset: 0x00461174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347965, XrefRangeEnd = 347976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialDynamicObjectModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115C5 RID: 71109 RVA: 0x00462FA8 File Offset: 0x004611A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347976, XrefRangeEnd = 347987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialDynamicObjectModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115C6 RID: 71110 RVA: 0x00462FDC File Offset: 0x004611DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 117561, RefRangeEnd = 117562, XrefRangeStart = 117561, XrefRangeEnd = 117562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(bool initialized)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref initialized;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialDynamicObjectModel.NativeMethodInfoPtr_Push_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115C7 RID: 71111 RVA: 0x0046301C File Offset: 0x0046121C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 347987, RefRangeEnd = 347989, XrefRangeStart = 347987, XrefRangeEnd = 347987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out bool initialized)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &initialized;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialDynamicObjectModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115C8 RID: 71112 RVA: 0x00094DA0 File Offset: 0x00092FA0
		public InitialDynamicObjectModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170059C9 RID: 22985
		// (get) Token: 0x060115C9 RID: 71113 RVA: 0x0046305C File Offset: 0x0046125C
		// (set) Token: 0x060115CA RID: 71114 RVA: 0x00094DA9 File Offset: 0x00092FA9
		public unsafe bool _initialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InitialDynamicObjectModel.NativeFieldInfoPtr__initialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InitialDynamicObjectModel.NativeFieldInfoPtr__initialized)) = value;
			}
		}

		// Token: 0x170059CA RID: 22986
		// (get) Token: 0x060115CB RID: 71115 RVA: 0x00463084 File Offset: 0x00461284
		// (set) Token: 0x060115CC RID: 71116 RVA: 0x00094DC4 File Offset: 0x00092FC4
		public unsafe GameObject gameObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InitialDynamicObjectModel.NativeFieldInfoPtr_gameObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InitialDynamicObjectModel.NativeFieldInfoPtr_gameObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B45B RID: 46171
		private static readonly IntPtr NativeFieldInfoPtr__initialized;

		// Token: 0x0400B45C RID: 46172
		private static readonly IntPtr NativeFieldInfoPtr_gameObj;

		// Token: 0x0400B45D RID: 46173
		private static readonly IntPtr NativeMethodInfoPtr_get_Initialized_Public_get_Boolean_0;

		// Token: 0x0400B45E RID: 46174
		private static readonly IntPtr NativeMethodInfoPtr_set_Initialized_Public_set_Void_Boolean_0;

		// Token: 0x0400B45F RID: 46175
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400B460 RID: 46176
		private static readonly IntPtr NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0;

		// Token: 0x0400B461 RID: 46177
		private static readonly IntPtr NativeMethodInfoPtr_RemoveGameObject_Public_Void_0;

		// Token: 0x0400B462 RID: 46178
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B463 RID: 46179
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B464 RID: 46180
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Boolean_0;

		// Token: 0x0400B465 RID: 46181
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Boolean_0;

		// Token: 0x02001881 RID: 6273
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019BBA RID: 105402 RVA: 0x000D6EC4 File Offset: 0x000D50C4
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<InitialDynamicObjectModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InitialDynamicObjectModel>.NativeClassPtr, "Participant");
				InitialDynamicObjectModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_InitialDynamicObjectModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialDynamicObjectModel.Participant>.NativeClassPtr, 100697409);
				InitialDynamicObjectModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_InitialDynamicObjectModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialDynamicObjectModel.Participant>.NativeClassPtr, 100697410);
			}

			// Token: 0x06019BBB RID: 105403 RVA: 0x005FC144 File Offset: 0x005FA344
			[CallerCount(0)]
			public unsafe virtual void InitModel(InitialDynamicObjectModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InitialDynamicObjectModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_InitialDynamicObjectModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BBC RID: 105404 RVA: 0x005FC194 File Offset: 0x005FA394
			[CallerCount(0)]
			public unsafe virtual void SetModel(InitialDynamicObjectModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InitialDynamicObjectModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_InitialDynamicObjectModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BBD RID: 105405 RVA: 0x000D6F02 File Offset: 0x000D5102
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x040109CE RID: 68046
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_InitialDynamicObjectModel_0;

			// Token: 0x040109CF RID: 68047
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_InitialDynamicObjectModel_0;
		}
	}
}
