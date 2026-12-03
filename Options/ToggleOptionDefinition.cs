using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B42 RID: 2882
	public class ToggleOptionDefinition : PresetOptionsItemDefinition
	{
		// Token: 0x0600EC84 RID: 60548 RVA: 0x003D9CAC File Offset: 0x003D7EAC
		// Note: this type is marked as 'beforefieldinit'.
		static ToggleOptionDefinition()
		{
			Il2CppClassPointerStore<ToggleOptionDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "ToggleOptionDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ToggleOptionDefinition>.NativeClassPtr);
			ToggleOptionDefinition.NativeFieldInfoPtr_TargetBool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ToggleOptionDefinition>.NativeClassPtr, "TargetBool");
			ToggleOptionDefinition.NativeFieldInfoPtr__negativeReferenceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ToggleOptionDefinition>.NativeClassPtr, "_negativeReferenceId");
			ToggleOptionDefinition.NativeFieldInfoPtr__positiveReferenceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ToggleOptionDefinition>.NativeClassPtr, "_positiveReferenceId");
			ToggleOptionDefinition.NativeFieldInfoPtr__negativeOption = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ToggleOptionDefinition>.NativeClassPtr, "_negativeOption");
			ToggleOptionDefinition.NativeFieldInfoPtr__positiveOption = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ToggleOptionDefinition>.NativeClassPtr, "_positiveOption");
			ToggleOptionDefinition.NativeFieldInfoPtr__defaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ToggleOptionDefinition>.NativeClassPtr, "_defaultValue");
			ToggleOptionDefinition.NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleOptionDefinition>.NativeClassPtr, 100692474);
			ToggleOptionDefinition.NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleOptionDefinition>.NativeClassPtr, 100692475);
			ToggleOptionDefinition.NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleOptionDefinition>.NativeClassPtr, 100692476);
			ToggleOptionDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleOptionDefinition>.NativeClassPtr, 100692477);
		}

		// Token: 0x0600EC85 RID: 60549 RVA: 0x003D9DA4 File Offset: 0x003D7FA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305829, XrefRangeEnd = 305853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override OptionPresetSet GetOptionsPresets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ToggleOptionDefinition.NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionPresetSet>(intPtr3) : null;
		}

		// Token: 0x0600EC86 RID: 60550 RVA: 0x003D9DF0 File Offset: 0x003D7FF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305853, XrefRangeEnd = 305857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ApplyPresetSelection(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ToggleOptionDefinition.NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC87 RID: 60551 RVA: 0x003D9E3C File Offset: 0x003D803C
		[CallerCount(0)]
		public unsafe override int GetDefaultPresetIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ToggleOptionDefinition.NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EC88 RID: 60552 RVA: 0x003D9E84 File Offset: 0x003D8084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305857, XrefRangeEnd = 305866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ToggleOptionDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ToggleOptionDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToggleOptionDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC89 RID: 60553 RVA: 0x0007F31B File Offset: 0x0007D51B
		public ToggleOptionDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004C23 RID: 19491
		// (get) Token: 0x0600EC8A RID: 60554 RVA: 0x003D9EC0 File Offset: 0x003D80C0
		// (set) Token: 0x0600EC8B RID: 60555 RVA: 0x0007F324 File Offset: 0x0007D524
		public unsafe ScriptedBool TargetBool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToggleOptionDefinition.NativeFieldInfoPtr_TargetBool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToggleOptionDefinition.NativeFieldInfoPtr_TargetBool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004C24 RID: 19492
		// (get) Token: 0x0600EC8C RID: 60556 RVA: 0x003D9EF0 File Offset: 0x003D80F0
		// (set) Token: 0x0600EC8D RID: 60557 RVA: 0x0007F343 File Offset: 0x0007D543
		public unsafe string _negativeReferenceId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToggleOptionDefinition.NativeFieldInfoPtr__negativeReferenceId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToggleOptionDefinition.NativeFieldInfoPtr__negativeReferenceId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004C25 RID: 19493
		// (get) Token: 0x0600EC8E RID: 60558 RVA: 0x003D9F18 File Offset: 0x003D8118
		// (set) Token: 0x0600EC8F RID: 60559 RVA: 0x0007F362 File Offset: 0x0007D562
		public unsafe string _positiveReferenceId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToggleOptionDefinition.NativeFieldInfoPtr__positiveReferenceId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToggleOptionDefinition.NativeFieldInfoPtr__positiveReferenceId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004C26 RID: 19494
		// (get) Token: 0x0600EC90 RID: 60560 RVA: 0x003D9F40 File Offset: 0x003D8140
		// (set) Token: 0x0600EC91 RID: 60561 RVA: 0x0007F381 File Offset: 0x0007D581
		public unsafe LocalizedString _negativeOption
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToggleOptionDefinition.NativeFieldInfoPtr__negativeOption);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToggleOptionDefinition.NativeFieldInfoPtr__negativeOption), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004C27 RID: 19495
		// (get) Token: 0x0600EC92 RID: 60562 RVA: 0x003D9F70 File Offset: 0x003D8170
		// (set) Token: 0x0600EC93 RID: 60563 RVA: 0x0007F3A0 File Offset: 0x0007D5A0
		public unsafe LocalizedString _positiveOption
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToggleOptionDefinition.NativeFieldInfoPtr__positiveOption);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToggleOptionDefinition.NativeFieldInfoPtr__positiveOption), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004C28 RID: 19496
		// (get) Token: 0x0600EC94 RID: 60564 RVA: 0x003D9FA0 File Offset: 0x003D81A0
		// (set) Token: 0x0600EC95 RID: 60565 RVA: 0x0007F3BF File Offset: 0x0007D5BF
		public unsafe bool _defaultValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToggleOptionDefinition.NativeFieldInfoPtr__defaultValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToggleOptionDefinition.NativeFieldInfoPtr__defaultValue)) = value;
			}
		}

		// Token: 0x0400998A RID: 39306
		private static readonly IntPtr NativeFieldInfoPtr_TargetBool;

		// Token: 0x0400998B RID: 39307
		private static readonly IntPtr NativeFieldInfoPtr__negativeReferenceId;

		// Token: 0x0400998C RID: 39308
		private static readonly IntPtr NativeFieldInfoPtr__positiveReferenceId;

		// Token: 0x0400998D RID: 39309
		private static readonly IntPtr NativeFieldInfoPtr__negativeOption;

		// Token: 0x0400998E RID: 39310
		private static readonly IntPtr NativeFieldInfoPtr__positiveOption;

		// Token: 0x0400998F RID: 39311
		private static readonly IntPtr NativeFieldInfoPtr__defaultValue;

		// Token: 0x04009990 RID: 39312
		private static readonly IntPtr NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0;

		// Token: 0x04009991 RID: 39313
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0;

		// Token: 0x04009992 RID: 39314
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0;

		// Token: 0x04009993 RID: 39315
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
