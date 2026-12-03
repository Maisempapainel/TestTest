using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200042B RID: 1067
	public class AreaDirector : ScriptableObjectWithRuntimeData
	{
		// Token: 0x06005BD9 RID: 23513 RVA: 0x00203910 File Offset: 0x00201B10
		// Note: this type is marked as 'beforefieldinit'.
		static AreaDirector()
		{
			Il2CppClassPointerStore<AreaDirector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "AreaDirector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AreaDirector>.NativeClassPtr);
			AreaDirector.NativeFieldInfoPtr__eventDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AreaDirector>.NativeClassPtr, "_eventDirector");
			AreaDirector.NativeFieldInfoPtr__entryEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AreaDirector>.NativeClassPtr, "_entryEvent");
			AreaDirector.NativeFieldInfoPtr__exitEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AreaDirector>.NativeClassPtr, "_exitEvent");
			AreaDirector.NativeFieldInfoPtr__areaState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AreaDirector>.NativeClassPtr, "_areaState");
			AreaDirector.NativeMethodInfoPtr_GetAreaState_Public_Boolean_AreaDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AreaDirector>.NativeClassPtr, 100675322);
			AreaDirector.NativeMethodInfoPtr_SetAreaState_Public_Void_AreaDefinition_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AreaDirector>.NativeClassPtr, 100675323);
			AreaDirector.NativeMethodInfoPtr_BuildAreaEvent_Public_IGameEvent_AreaDefinition_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AreaDirector>.NativeClassPtr, 100675324);
			AreaDirector.NativeMethodInfoPtr_InitForLevel_Public_Void_OnSessionChanged_Delegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AreaDirector>.NativeClassPtr, 100675325);
			AreaDirector.NativeMethodInfoPtr_ResetRuntimeData_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AreaDirector>.NativeClassPtr, 100675326);
			AreaDirector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AreaDirector>.NativeClassPtr, 100675327);
		}

		// Token: 0x06005BDA RID: 23514 RVA: 0x00203A08 File Offset: 0x00201C08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 138162, RefRangeEnd = 138164, XrefRangeStart = 138158, XrefRangeEnd = 138162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetAreaState(AreaDefinition area)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(area);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AreaDirector.NativeMethodInfoPtr_GetAreaState_Public_Boolean_AreaDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005BDB RID: 23515 RVA: 0x00203A58 File Offset: 0x00201C58
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 138175, RefRangeEnd = 138178, XrefRangeStart = 138164, XrefRangeEnd = 138175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAreaState(AreaDefinition area, bool inArea)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(area);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inArea;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AreaDirector.NativeMethodInfoPtr_SetAreaState_Public_Void_AreaDefinition_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BDC RID: 23516 RVA: 0x00203AA8 File Offset: 0x00201CA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 138183, RefRangeEnd = 138185, XrefRangeStart = 138178, XrefRangeEnd = 138183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IGameEvent BuildAreaEvent(AreaDefinition area, bool inArea)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(area);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inArea;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AreaDirector.NativeMethodInfoPtr_BuildAreaEvent_Public_IGameEvent_AreaDefinition_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IGameEvent>(intPtr3) : null;
		}

		// Token: 0x06005BDD RID: 23517 RVA: 0x00203B08 File Offset: 0x00201D08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138194, RefRangeEnd = 138195, XrefRangeStart = 138185, XrefRangeEnd = 138194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitForLevel(SceneContext.OnSessionChanged_Delegate onSessionEnd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(onSessionEnd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AreaDirector.NativeMethodInfoPtr_InitForLevel_Public_Void_OnSessionChanged_Delegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BDE RID: 23518 RVA: 0x00203B4C File Offset: 0x00201D4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138195, XrefRangeEnd = 138199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ResetRuntimeData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AreaDirector.NativeMethodInfoPtr_ResetRuntimeData_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BDF RID: 23519 RVA: 0x00203B88 File Offset: 0x00201D88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138199, XrefRangeEnd = 138207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AreaDirector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AreaDirector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AreaDirector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BE0 RID: 23520 RVA: 0x00031D24 File Offset: 0x0002FF24
		public AreaDirector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001D5F RID: 7519
		// (get) Token: 0x06005BE1 RID: 23521 RVA: 0x00203BC4 File Offset: 0x00201DC4
		// (set) Token: 0x06005BE2 RID: 23522 RVA: 0x00031D2D File Offset: 0x0002FF2D
		public unsafe EventDirector _eventDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AreaDirector.NativeFieldInfoPtr__eventDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AreaDirector.NativeFieldInfoPtr__eventDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D60 RID: 7520
		// (get) Token: 0x06005BE3 RID: 23523 RVA: 0x00203BF4 File Offset: 0x00201DF4
		// (set) Token: 0x06005BE4 RID: 23524 RVA: 0x00031D4C File Offset: 0x0002FF4C
		public unsafe AreaEventProducer _entryEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AreaDirector.NativeFieldInfoPtr__entryEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AreaEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AreaDirector.NativeFieldInfoPtr__entryEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D61 RID: 7521
		// (get) Token: 0x06005BE5 RID: 23525 RVA: 0x00203C24 File Offset: 0x00201E24
		// (set) Token: 0x06005BE6 RID: 23526 RVA: 0x00031D6B File Offset: 0x0002FF6B
		public unsafe AreaEventProducer _exitEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AreaDirector.NativeFieldInfoPtr__exitEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AreaEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AreaDirector.NativeFieldInfoPtr__exitEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D62 RID: 7522
		// (get) Token: 0x06005BE7 RID: 23527 RVA: 0x00203C54 File Offset: 0x00201E54
		// (set) Token: 0x06005BE8 RID: 23528 RVA: 0x00031D8A File Offset: 0x0002FF8A
		public unsafe Dictionary<AreaDefinition, bool> _areaState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AreaDirector.NativeFieldInfoPtr__areaState);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<AreaDefinition, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AreaDirector.NativeFieldInfoPtr__areaState), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003C40 RID: 15424
		private static readonly IntPtr NativeFieldInfoPtr__eventDirector;

		// Token: 0x04003C41 RID: 15425
		private static readonly IntPtr NativeFieldInfoPtr__entryEvent;

		// Token: 0x04003C42 RID: 15426
		private static readonly IntPtr NativeFieldInfoPtr__exitEvent;

		// Token: 0x04003C43 RID: 15427
		private static readonly IntPtr NativeFieldInfoPtr__areaState;

		// Token: 0x04003C44 RID: 15428
		private static readonly IntPtr NativeMethodInfoPtr_GetAreaState_Public_Boolean_AreaDefinition_0;

		// Token: 0x04003C45 RID: 15429
		private static readonly IntPtr NativeMethodInfoPtr_SetAreaState_Public_Void_AreaDefinition_Boolean_0;

		// Token: 0x04003C46 RID: 15430
		private static readonly IntPtr NativeMethodInfoPtr_BuildAreaEvent_Public_IGameEvent_AreaDefinition_Boolean_0;

		// Token: 0x04003C47 RID: 15431
		private static readonly IntPtr NativeMethodInfoPtr_InitForLevel_Public_Void_OnSessionChanged_Delegate_0;

		// Token: 0x04003C48 RID: 15432
		private static readonly IntPtr NativeMethodInfoPtr_ResetRuntimeData_Protected_Virtual_Void_0;

		// Token: 0x04003C49 RID: 15433
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
