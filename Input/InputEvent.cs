using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BA4 RID: 2980
	public class InputEvent : ScriptableObjectWithRuntimeData
	{
		// Token: 0x0600F398 RID: 62360 RVA: 0x003F08EC File Offset: 0x003EEAEC
		// Note: this type is marked as 'beforefieldinit'.
		static InputEvent()
		{
			Il2CppClassPointerStore<InputEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "InputEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputEvent>.NativeClassPtr);
			InputEvent.NativeFieldInfoPtr_Started = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, "Started");
			InputEvent.NativeFieldInfoPtr_Performed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, "Performed");
			InputEvent.NativeFieldInfoPtr_Canceled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, "Canceled");
			InputEvent.NativeFieldInfoPtr_PollValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, "PollValue");
			InputEvent.NativeFieldInfoPtr_PollVectorValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, "PollVectorValue");
			InputEvent.NativeFieldInfoPtr_GetActiveValueType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, "GetActiveValueType");
			InputEvent.NativeMethodInfoPtr_add_Started_Public_add_Void_Action_1_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693271);
			InputEvent.NativeMethodInfoPtr_remove_Started_Public_rem_Void_Action_1_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693272);
			InputEvent.NativeMethodInfoPtr_add_Performed_Public_add_Void_Action_1_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693273);
			InputEvent.NativeMethodInfoPtr_remove_Performed_Public_rem_Void_Action_1_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693274);
			InputEvent.NativeMethodInfoPtr_add_Canceled_Public_add_Void_Action_1_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693275);
			InputEvent.NativeMethodInfoPtr_remove_Canceled_Public_rem_Void_Action_1_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693276);
			InputEvent.NativeMethodInfoPtr_ResetRuntimeData_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693277);
			InputEvent.NativeMethodInfoPtr_StartInput_Public_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693278);
			InputEvent.NativeMethodInfoPtr_Perform_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693279);
			InputEvent.NativeMethodInfoPtr_Perform_Public_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693280);
			InputEvent.NativeMethodInfoPtr_Perform_Public_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693281);
			InputEvent.NativeMethodInfoPtr_Cancel_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693282);
			InputEvent.NativeMethodInfoPtr_Cancel_Public_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693283);
			InputEvent.NativeMethodInfoPtr_DefaultPoll_Private_Static_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693284);
			InputEvent.NativeMethodInfoPtr_DefaultVectorPoll_Private_Static_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693285);
			InputEvent.NativeMethodInfoPtr_DefaultTypePoll_Private_Static_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693286);
			InputEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, 100693287);
		}

		// Token: 0x0600F399 RID: 62361 RVA: 0x003F0AE8 File Offset: 0x003EECE8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 311612, RefRangeEnd = 311616, XrefRangeStart = 311607, XrefRangeEnd = 311612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_Started(Action<InputEventData> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_add_Started_Public_add_Void_Action_1_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F39A RID: 62362 RVA: 0x003F0B2C File Offset: 0x003EED2C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 311621, RefRangeEnd = 311626, XrefRangeStart = 311616, XrefRangeEnd = 311621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_Started(Action<InputEventData> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_remove_Started_Public_rem_Void_Action_1_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F39B RID: 62363 RVA: 0x003F0B70 File Offset: 0x003EED70
		[CallerCount(72)]
		[CachedScanResults(RefRangeStart = 311631, RefRangeEnd = 311703, XrefRangeStart = 311626, XrefRangeEnd = 311631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_Performed(Action<InputEventData> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_add_Performed_Public_add_Void_Action_1_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F39C RID: 62364 RVA: 0x003F0BB4 File Offset: 0x003EEDB4
		[CallerCount(85)]
		[CachedScanResults(RefRangeStart = 311708, RefRangeEnd = 311793, XrefRangeStart = 311703, XrefRangeEnd = 311708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_Performed(Action<InputEventData> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_remove_Performed_Public_rem_Void_Action_1_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F39D RID: 62365 RVA: 0x003F0BF8 File Offset: 0x003EEDF8
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 311798, RefRangeEnd = 311825, XrefRangeStart = 311793, XrefRangeEnd = 311798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_Canceled(Action<InputEventData> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_add_Canceled_Public_add_Void_Action_1_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F39E RID: 62366 RVA: 0x003F0C3C File Offset: 0x003EEE3C
		[CallerCount(33)]
		[CachedScanResults(RefRangeStart = 311830, RefRangeEnd = 311863, XrefRangeStart = 311825, XrefRangeEnd = 311830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_Canceled(Action<InputEventData> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_remove_Canceled_Public_rem_Void_Action_1_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F39F RID: 62367 RVA: 0x003F0C80 File Offset: 0x003EEE80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311863, XrefRangeEnd = 311915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ResetRuntimeData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InputEvent.NativeMethodInfoPtr_ResetRuntimeData_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3A0 RID: 62368 RVA: 0x003F0CBC File Offset: 0x003EEEBC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 311915, RefRangeEnd = 311919, XrefRangeStart = 311915, XrefRangeEnd = 311915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartInput(InputEventData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_StartInput_Public_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3A1 RID: 62369 RVA: 0x003F0CFC File Offset: 0x003EEEFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 311919, RefRangeEnd = 311921, XrefRangeStart = 311919, XrefRangeEnd = 311919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Perform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_Perform_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3A2 RID: 62370 RVA: 0x003F0D30 File Offset: 0x003EEF30
		[CallerCount(0)]
		public unsafe void Perform(Vector2 vectorValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref vectorValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_Perform_Public_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3A3 RID: 62371 RVA: 0x003F0D70 File Offset: 0x003EEF70
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 311921, RefRangeEnd = 311926, XrefRangeStart = 311921, XrefRangeEnd = 311921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Perform(InputEventData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_Perform_Public_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3A4 RID: 62372 RVA: 0x003F0DB0 File Offset: 0x003EEFB0
		[CallerCount(0)]
		public unsafe void Cancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_Cancel_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3A5 RID: 62373 RVA: 0x003F0DE4 File Offset: 0x003EEFE4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 311926, RefRangeEnd = 311933, XrefRangeStart = 311926, XrefRangeEnd = 311926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cancel(InputEventData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_Cancel_Public_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3A6 RID: 62374 RVA: 0x003F0E24 File Offset: 0x003EF024
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 42009, RefRangeEnd = 42010, XrefRangeStart = 42009, XrefRangeEnd = 42010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float DefaultPoll()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_DefaultPoll_Private_Static_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F3A7 RID: 62375 RVA: 0x003F0E54 File Offset: 0x003EF054
		[CallerCount(36)]
		[CachedScanResults(RefRangeStart = 311935, RefRangeEnd = 311971, XrefRangeStart = 311933, XrefRangeEnd = 311935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 DefaultVectorPoll()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_DefaultVectorPoll_Private_Static_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F3A8 RID: 62376 RVA: 0x003F0E84 File Offset: 0x003EF084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311971, XrefRangeEnd = 311975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type DefaultTypePoll()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr_DefaultTypePoll_Private_Static_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x0600F3A9 RID: 62377 RVA: 0x003F0EB8 File Offset: 0x003EF0B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311975, XrefRangeEnd = 312042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InputEvent() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3AA RID: 62378 RVA: 0x00082E2C File Offset: 0x0008102C
		public InputEvent(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E78 RID: 20088
		// (get) Token: 0x0600F3AB RID: 62379 RVA: 0x003F0EF4 File Offset: 0x003EF0F4
		// (set) Token: 0x0600F3AC RID: 62380 RVA: 0x00082E35 File Offset: 0x00081035
		public unsafe Action<InputEventData> Started
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEvent.NativeFieldInfoPtr_Started);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputEventData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEvent.NativeFieldInfoPtr_Started), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E79 RID: 20089
		// (get) Token: 0x0600F3AD RID: 62381 RVA: 0x003F0F24 File Offset: 0x003EF124
		// (set) Token: 0x0600F3AE RID: 62382 RVA: 0x00082E54 File Offset: 0x00081054
		public unsafe Action<InputEventData> Performed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEvent.NativeFieldInfoPtr_Performed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputEventData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEvent.NativeFieldInfoPtr_Performed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E7A RID: 20090
		// (get) Token: 0x0600F3AF RID: 62383 RVA: 0x003F0F54 File Offset: 0x003EF154
		// (set) Token: 0x0600F3B0 RID: 62384 RVA: 0x00082E73 File Offset: 0x00081073
		public unsafe Action<InputEventData> Canceled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEvent.NativeFieldInfoPtr_Canceled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputEventData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEvent.NativeFieldInfoPtr_Canceled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E7B RID: 20091
		// (get) Token: 0x0600F3B1 RID: 62385 RVA: 0x003F0F84 File Offset: 0x003EF184
		// (set) Token: 0x0600F3B2 RID: 62386 RVA: 0x00082E92 File Offset: 0x00081092
		public unsafe Func<float> PollValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEvent.NativeFieldInfoPtr_PollValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEvent.NativeFieldInfoPtr_PollValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E7C RID: 20092
		// (get) Token: 0x0600F3B3 RID: 62387 RVA: 0x003F0FB4 File Offset: 0x003EF1B4
		// (set) Token: 0x0600F3B4 RID: 62388 RVA: 0x00082EB1 File Offset: 0x000810B1
		public unsafe Func<Vector2> PollVectorValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEvent.NativeFieldInfoPtr_PollVectorValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Vector2>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEvent.NativeFieldInfoPtr_PollVectorValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E7D RID: 20093
		// (get) Token: 0x0600F3B5 RID: 62389 RVA: 0x003F0FE4 File Offset: 0x003EF1E4
		// (set) Token: 0x0600F3B6 RID: 62390 RVA: 0x00082ED0 File Offset: 0x000810D0
		public unsafe Func<Type> GetActiveValueType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEvent.NativeFieldInfoPtr_GetActiveValueType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEvent.NativeFieldInfoPtr_GetActiveValueType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009E22 RID: 40482
		private static readonly IntPtr NativeFieldInfoPtr_Started;

		// Token: 0x04009E23 RID: 40483
		private static readonly IntPtr NativeFieldInfoPtr_Performed;

		// Token: 0x04009E24 RID: 40484
		private static readonly IntPtr NativeFieldInfoPtr_Canceled;

		// Token: 0x04009E25 RID: 40485
		private static readonly IntPtr NativeFieldInfoPtr_PollValue;

		// Token: 0x04009E26 RID: 40486
		private static readonly IntPtr NativeFieldInfoPtr_PollVectorValue;

		// Token: 0x04009E27 RID: 40487
		private static readonly IntPtr NativeFieldInfoPtr_GetActiveValueType;

		// Token: 0x04009E28 RID: 40488
		private static readonly IntPtr NativeMethodInfoPtr_add_Started_Public_add_Void_Action_1_InputEventData_0;

		// Token: 0x04009E29 RID: 40489
		private static readonly IntPtr NativeMethodInfoPtr_remove_Started_Public_rem_Void_Action_1_InputEventData_0;

		// Token: 0x04009E2A RID: 40490
		private static readonly IntPtr NativeMethodInfoPtr_add_Performed_Public_add_Void_Action_1_InputEventData_0;

		// Token: 0x04009E2B RID: 40491
		private static readonly IntPtr NativeMethodInfoPtr_remove_Performed_Public_rem_Void_Action_1_InputEventData_0;

		// Token: 0x04009E2C RID: 40492
		private static readonly IntPtr NativeMethodInfoPtr_add_Canceled_Public_add_Void_Action_1_InputEventData_0;

		// Token: 0x04009E2D RID: 40493
		private static readonly IntPtr NativeMethodInfoPtr_remove_Canceled_Public_rem_Void_Action_1_InputEventData_0;

		// Token: 0x04009E2E RID: 40494
		private static readonly IntPtr NativeMethodInfoPtr_ResetRuntimeData_Protected_Virtual_Void_0;

		// Token: 0x04009E2F RID: 40495
		private static readonly IntPtr NativeMethodInfoPtr_StartInput_Public_Void_InputEventData_0;

		// Token: 0x04009E30 RID: 40496
		private static readonly IntPtr NativeMethodInfoPtr_Perform_Public_Void_0;

		// Token: 0x04009E31 RID: 40497
		private static readonly IntPtr NativeMethodInfoPtr_Perform_Public_Void_Vector2_0;

		// Token: 0x04009E32 RID: 40498
		private static readonly IntPtr NativeMethodInfoPtr_Perform_Public_Void_InputEventData_0;

		// Token: 0x04009E33 RID: 40499
		private static readonly IntPtr NativeMethodInfoPtr_Cancel_Public_Void_0;

		// Token: 0x04009E34 RID: 40500
		private static readonly IntPtr NativeMethodInfoPtr_Cancel_Public_Void_InputEventData_0;

		// Token: 0x04009E35 RID: 40501
		private static readonly IntPtr NativeMethodInfoPtr_DefaultPoll_Private_Static_Single_0;

		// Token: 0x04009E36 RID: 40502
		private static readonly IntPtr NativeMethodInfoPtr_DefaultVectorPoll_Private_Static_Vector2_0;

		// Token: 0x04009E37 RID: 40503
		private static readonly IntPtr NativeMethodInfoPtr_DefaultTypePoll_Private_Static_Type_0;

		// Token: 0x04009E38 RID: 40504
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200175F RID: 5983
		[ObfuscatedName("MonomiPark.SlimeRancher.Input.InputEvent+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x060191BE RID: 102846 RVA: 0x005DEB40 File Offset: 0x005DCD40
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InputEvent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr);
				InputEvent.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr, "<>9");
				InputEvent.__c.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr, "<>9__12_0");
				InputEvent.__c.NativeFieldInfoPtr___9__12_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr, "<>9__12_1");
				InputEvent.__c.NativeFieldInfoPtr___9__12_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr, "<>9__12_2");
				InputEvent.__c.NativeFieldInfoPtr___9__22_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr, "<>9__22_0");
				InputEvent.__c.NativeFieldInfoPtr___9__22_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr, "<>9__22_1");
				InputEvent.__c.NativeFieldInfoPtr___9__22_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr, "<>9__22_2");
				InputEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr, 100693289);
				InputEvent.__c.NativeMethodInfoPtr__ResetRuntimeData_b__12_0_Internal_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr, 100693290);
				InputEvent.__c.NativeMethodInfoPtr__ResetRuntimeData_b__12_1_Internal_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr, 100693291);
				InputEvent.__c.NativeMethodInfoPtr__ResetRuntimeData_b__12_2_Internal_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr, 100693292);
				InputEvent.__c.NativeMethodInfoPtr___ctor_b__22_0_Internal_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr, 100693293);
				InputEvent.__c.NativeMethodInfoPtr___ctor_b__22_1_Internal_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr, 100693294);
				InputEvent.__c.NativeMethodInfoPtr___ctor_b__22_2_Internal_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr, 100693295);
			}

			// Token: 0x060191BF RID: 102847 RVA: 0x005DEC84 File Offset: 0x005DCE84
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputEvent.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191C0 RID: 102848 RVA: 0x005DECC0 File Offset: 0x005DCEC0
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ResetRuntimeData_b__12_0(InputEventData <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <p0>;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.__c.NativeMethodInfoPtr__ResetRuntimeData_b__12_0_Internal_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191C1 RID: 102849 RVA: 0x005DED00 File Offset: 0x005DCF00
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ResetRuntimeData_b__12_1(InputEventData <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <p0>;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.__c.NativeMethodInfoPtr__ResetRuntimeData_b__12_1_Internal_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191C2 RID: 102850 RVA: 0x005DED40 File Offset: 0x005DCF40
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ResetRuntimeData_b__12_2(InputEventData <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <p0>;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.__c.NativeMethodInfoPtr__ResetRuntimeData_b__12_2_Internal_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191C3 RID: 102851 RVA: 0x005DED80 File Offset: 0x005DCF80
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__22_0(InputEventData <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <p0>;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.__c.NativeMethodInfoPtr___ctor_b__22_0_Internal_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191C4 RID: 102852 RVA: 0x005DEDC0 File Offset: 0x005DCFC0
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__22_1(InputEventData <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <p0>;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.__c.NativeMethodInfoPtr___ctor_b__22_1_Internal_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191C5 RID: 102853 RVA: 0x005DEE00 File Offset: 0x005DD000
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__22_2(InputEventData <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <p0>;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEvent.__c.NativeMethodInfoPtr___ctor_b__22_2_Internal_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191C6 RID: 102854 RVA: 0x000D204F File Offset: 0x000D024F
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008089 RID: 32905
			// (get) Token: 0x060191C7 RID: 102855 RVA: 0x005DEE40 File Offset: 0x005DD040
			// (set) Token: 0x060191C8 RID: 102856 RVA: 0x000D2058 File Offset: 0x000D0258
			public unsafe static InputEvent.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(InputEvent.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(InputEvent.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700808A RID: 32906
			// (get) Token: 0x060191C9 RID: 102857 RVA: 0x005DEE68 File Offset: 0x005DD068
			// (set) Token: 0x060191CA RID: 102858 RVA: 0x000D206A File Offset: 0x000D026A
			public unsafe static Action<InputEventData> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(InputEvent.__c.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputEventData>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(InputEvent.__c.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700808B RID: 32907
			// (get) Token: 0x060191CB RID: 102859 RVA: 0x005DEE90 File Offset: 0x005DD090
			// (set) Token: 0x060191CC RID: 102860 RVA: 0x000D207C File Offset: 0x000D027C
			public unsafe static Action<InputEventData> __9__12_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(InputEvent.__c.NativeFieldInfoPtr___9__12_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputEventData>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(InputEvent.__c.NativeFieldInfoPtr___9__12_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700808C RID: 32908
			// (get) Token: 0x060191CD RID: 102861 RVA: 0x005DEEB8 File Offset: 0x005DD0B8
			// (set) Token: 0x060191CE RID: 102862 RVA: 0x000D208E File Offset: 0x000D028E
			public unsafe static Action<InputEventData> __9__12_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(InputEvent.__c.NativeFieldInfoPtr___9__12_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputEventData>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(InputEvent.__c.NativeFieldInfoPtr___9__12_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700808D RID: 32909
			// (get) Token: 0x060191CF RID: 102863 RVA: 0x005DEEE0 File Offset: 0x005DD0E0
			// (set) Token: 0x060191D0 RID: 102864 RVA: 0x000D20A0 File Offset: 0x000D02A0
			public unsafe static Action<InputEventData> __9__22_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(InputEvent.__c.NativeFieldInfoPtr___9__22_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputEventData>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(InputEvent.__c.NativeFieldInfoPtr___9__22_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700808E RID: 32910
			// (get) Token: 0x060191D1 RID: 102865 RVA: 0x005DEF08 File Offset: 0x005DD108
			// (set) Token: 0x060191D2 RID: 102866 RVA: 0x000D20B2 File Offset: 0x000D02B2
			public unsafe static Action<InputEventData> __9__22_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(InputEvent.__c.NativeFieldInfoPtr___9__22_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputEventData>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(InputEvent.__c.NativeFieldInfoPtr___9__22_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700808F RID: 32911
			// (get) Token: 0x060191D3 RID: 102867 RVA: 0x005DEF30 File Offset: 0x005DD130
			// (set) Token: 0x060191D4 RID: 102868 RVA: 0x000D20C4 File Offset: 0x000D02C4
			public unsafe static Action<InputEventData> __9__22_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(InputEvent.__c.NativeFieldInfoPtr___9__22_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputEventData>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(InputEvent.__c.NativeFieldInfoPtr___9__22_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040103A4 RID: 66468
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040103A5 RID: 66469
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x040103A6 RID: 66470
			private static readonly IntPtr NativeFieldInfoPtr___9__12_1;

			// Token: 0x040103A7 RID: 66471
			private static readonly IntPtr NativeFieldInfoPtr___9__12_2;

			// Token: 0x040103A8 RID: 66472
			private static readonly IntPtr NativeFieldInfoPtr___9__22_0;

			// Token: 0x040103A9 RID: 66473
			private static readonly IntPtr NativeFieldInfoPtr___9__22_1;

			// Token: 0x040103AA RID: 66474
			private static readonly IntPtr NativeFieldInfoPtr___9__22_2;

			// Token: 0x040103AB RID: 66475
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040103AC RID: 66476
			private static readonly IntPtr NativeMethodInfoPtr__ResetRuntimeData_b__12_0_Internal_Void_InputEventData_0;

			// Token: 0x040103AD RID: 66477
			private static readonly IntPtr NativeMethodInfoPtr__ResetRuntimeData_b__12_1_Internal_Void_InputEventData_0;

			// Token: 0x040103AE RID: 66478
			private static readonly IntPtr NativeMethodInfoPtr__ResetRuntimeData_b__12_2_Internal_Void_InputEventData_0;

			// Token: 0x040103AF RID: 66479
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__22_0_Internal_Void_InputEventData_0;

			// Token: 0x040103B0 RID: 66480
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__22_1_Internal_Void_InputEventData_0;

			// Token: 0x040103B1 RID: 66481
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__22_2_Internal_Void_InputEventData_0;
		}
	}
}
