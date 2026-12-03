using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem.Collections.Generic;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B2C RID: 2860
	public class ControlBindingOptionsDefinition : OptionsItemDefinition
	{
		// Token: 0x0600EB09 RID: 60169 RVA: 0x003D496C File Offset: 0x003D2B6C
		// Note: this type is marked as 'beforefieldinit'.
		static ControlBindingOptionsDefinition()
		{
			Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "ControlBindingOptionsDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr);
			ControlBindingOptionsDefinition.NativeFieldInfoPtr__controlScheme = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, "_controlScheme");
			ControlBindingOptionsDefinition.NativeFieldInfoPtr__actions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, "_actions");
			ControlBindingOptionsDefinition.NativeFieldInfoPtr__permittedDeviceTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, "_permittedDeviceTypes");
			ControlBindingOptionsDefinition.NativeFieldInfoPtr__bindingTags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, "_bindingTags");
			ControlBindingOptionsDefinition.NativeFieldInfoPtr__context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, "_context");
			ControlBindingOptionsDefinition.NativeFieldInfoPtr__compositeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, "_compositeName");
			ControlBindingOptionsDefinition.NativeFieldInfoPtr__compositePartName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, "_compositePartName");
			ControlBindingOptionsDefinition.NativeFieldInfoPtr__overlapListMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, "_overlapListMode");
			ControlBindingOptionsDefinition.NativeFieldInfoPtr__bindingTagOverlapList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, "_bindingTagOverlapList");
			ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_Actions_Public_get_Il2CppReferenceArray_1_InputActionReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, 100692222);
			ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_Context_Public_get_ControlBindingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, 100692223);
			ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_CompositeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, 100692224);
			ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_CompositePartName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, 100692225);
			ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_ControlScheme_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, 100692226);
			ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_PermittedDeviceTypes_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, 100692227);
			ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_BindingTags_Public_get_IReadOnlyList_1_ControlBindingTag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, 100692228);
			ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_BindingTagOverlapList_Public_get_IReadOnlyList_1_ControlBindingTag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, 100692229);
			ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_OverlapListMode_Public_get_BindingListMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, 100692230);
			ControlBindingOptionsDefinition.NativeMethodInfoPtr_CreateOptionItemModel_Public_Virtual_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, 100692231);
			ControlBindingOptionsDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr, 100692232);
		}

		// Token: 0x17004BAA RID: 19370
		// (get) Token: 0x0600EB0A RID: 60170 RVA: 0x003D4B2C File Offset: 0x003D2D2C
		public unsafe Il2CppReferenceArray<InputActionReference> Actions
		{
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 46166, RefRangeEnd = 46211, XrefRangeStart = 46166, XrefRangeEnd = 46211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_Actions_Public_get_Il2CppReferenceArray_1_InputActionReference_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InputActionReference>>(intPtr3) : null;
			}
		}

		// Token: 0x17004BAB RID: 19371
		// (get) Token: 0x0600EB0B RID: 60171 RVA: 0x003D4B6C File Offset: 0x003D2D6C
		public unsafe ControlBindingContext Context
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_Context_Public_get_ControlBindingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ControlBindingContext>(intPtr3) : null;
			}
		}

		// Token: 0x17004BAC RID: 19372
		// (get) Token: 0x0600EB0C RID: 60172 RVA: 0x003D4BAC File Offset: 0x003D2DAC
		public unsafe string CompositeName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_CompositeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004BAD RID: 19373
		// (get) Token: 0x0600EB0D RID: 60173 RVA: 0x003D4BE4 File Offset: 0x003D2DE4
		public unsafe string CompositePartName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_CompositePartName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004BAE RID: 19374
		// (get) Token: 0x0600EB0E RID: 60174 RVA: 0x003D4C1C File Offset: 0x003D2E1C
		public unsafe string ControlScheme
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 38553, RefRangeEnd = 38554, XrefRangeStart = 38553, XrefRangeEnd = 38554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_ControlScheme_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004BAF RID: 19375
		// (get) Token: 0x0600EB0F RID: 60175 RVA: 0x003D4C54 File Offset: 0x003D2E54
		public unsafe Il2CppStringArray PermittedDeviceTypes
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 46212, RefRangeEnd = 46229, XrefRangeStart = 46212, XrefRangeEnd = 46229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_PermittedDeviceTypes_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x17004BB0 RID: 19376
		// (get) Token: 0x0600EB10 RID: 60176 RVA: 0x003D4C94 File Offset: 0x003D2E94
		public unsafe IReadOnlyList<ControlBindingTag> BindingTags
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 46230, RefRangeEnd = 46231, XrefRangeStart = 46230, XrefRangeEnd = 46231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_BindingTags_Public_get_IReadOnlyList_1_ControlBindingTag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<ControlBindingTag>>(intPtr3) : null;
			}
		}

		// Token: 0x17004BB1 RID: 19377
		// (get) Token: 0x0600EB11 RID: 60177 RVA: 0x003D4CD4 File Offset: 0x003D2ED4
		public unsafe IReadOnlyList<ControlBindingTag> BindingTagOverlapList
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_BindingTagOverlapList_Public_get_IReadOnlyList_1_ControlBindingTag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<ControlBindingTag>>(intPtr3) : null;
			}
		}

		// Token: 0x17004BB2 RID: 19378
		// (get) Token: 0x0600EB12 RID: 60178 RVA: 0x003D4D14 File Offset: 0x003D2F14
		public unsafe BindingListMode OverlapListMode
		{
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 103214, RefRangeEnd = 103233, XrefRangeStart = 103214, XrefRangeEnd = 103233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingOptionsDefinition.NativeMethodInfoPtr_get_OverlapListMode_Public_get_BindingListMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600EB13 RID: 60179 RVA: 0x003D4D50 File Offset: 0x003D2F50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304384, XrefRangeEnd = 304388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override OptionsItemModel CreateOptionItemModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ControlBindingOptionsDefinition.NativeMethodInfoPtr_CreateOptionItemModel_Public_Virtual_OptionsItemModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionsItemModel>(intPtr3) : null;
		}

		// Token: 0x0600EB14 RID: 60180 RVA: 0x003D4D9C File Offset: 0x003D2F9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304388, XrefRangeEnd = 304396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ControlBindingOptionsDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ControlBindingOptionsDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingOptionsDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB15 RID: 60181 RVA: 0x0007E8E5 File Offset: 0x0007CAE5
		public ControlBindingOptionsDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004BA1 RID: 19361
		// (get) Token: 0x0600EB16 RID: 60182 RVA: 0x003D4DD8 File Offset: 0x003D2FD8
		// (set) Token: 0x0600EB17 RID: 60183 RVA: 0x0007E8EE File Offset: 0x0007CAEE
		public unsafe string _controlScheme
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__controlScheme);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__controlScheme), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004BA2 RID: 19362
		// (get) Token: 0x0600EB18 RID: 60184 RVA: 0x003D4E00 File Offset: 0x003D3000
		// (set) Token: 0x0600EB19 RID: 60185 RVA: 0x0007E90D File Offset: 0x0007CB0D
		public unsafe Il2CppReferenceArray<InputActionReference> _actions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__actions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InputActionReference>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__actions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BA3 RID: 19363
		// (get) Token: 0x0600EB1A RID: 60186 RVA: 0x003D4E30 File Offset: 0x003D3030
		// (set) Token: 0x0600EB1B RID: 60187 RVA: 0x0007E92C File Offset: 0x0007CB2C
		public unsafe Il2CppStringArray _permittedDeviceTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__permittedDeviceTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__permittedDeviceTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BA4 RID: 19364
		// (get) Token: 0x0600EB1C RID: 60188 RVA: 0x003D4E60 File Offset: 0x003D3060
		// (set) Token: 0x0600EB1D RID: 60189 RVA: 0x0007E94B File Offset: 0x0007CB4B
		public unsafe Il2CppReferenceArray<ControlBindingTag> _bindingTags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__bindingTags);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ControlBindingTag>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__bindingTags), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BA5 RID: 19365
		// (get) Token: 0x0600EB1E RID: 60190 RVA: 0x003D4E90 File Offset: 0x003D3090
		// (set) Token: 0x0600EB1F RID: 60191 RVA: 0x0007E96A File Offset: 0x0007CB6A
		public unsafe ControlBindingContext _context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__context);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ControlBindingContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__context), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BA6 RID: 19366
		// (get) Token: 0x0600EB20 RID: 60192 RVA: 0x003D4EC0 File Offset: 0x003D30C0
		// (set) Token: 0x0600EB21 RID: 60193 RVA: 0x0007E989 File Offset: 0x0007CB89
		public unsafe string _compositeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__compositeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__compositeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004BA7 RID: 19367
		// (get) Token: 0x0600EB22 RID: 60194 RVA: 0x003D4EE8 File Offset: 0x003D30E8
		// (set) Token: 0x0600EB23 RID: 60195 RVA: 0x0007E9A8 File Offset: 0x0007CBA8
		public unsafe string _compositePartName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__compositePartName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__compositePartName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004BA8 RID: 19368
		// (get) Token: 0x0600EB24 RID: 60196 RVA: 0x003D4F10 File Offset: 0x003D3110
		// (set) Token: 0x0600EB25 RID: 60197 RVA: 0x0007E9C7 File Offset: 0x0007CBC7
		public unsafe BindingListMode _overlapListMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__overlapListMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__overlapListMode)) = value;
			}
		}

		// Token: 0x17004BA9 RID: 19369
		// (get) Token: 0x0600EB26 RID: 60198 RVA: 0x003D4F38 File Offset: 0x003D3138
		// (set) Token: 0x0600EB27 RID: 60199 RVA: 0x0007E9E2 File Offset: 0x0007CBE2
		public unsafe Il2CppReferenceArray<ControlBindingTag> _bindingTagOverlapList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__bindingTagOverlapList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ControlBindingTag>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingOptionsDefinition.NativeFieldInfoPtr__bindingTagOverlapList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400988D RID: 39053
		private static readonly IntPtr NativeFieldInfoPtr__controlScheme;

		// Token: 0x0400988E RID: 39054
		private static readonly IntPtr NativeFieldInfoPtr__actions;

		// Token: 0x0400988F RID: 39055
		private static readonly IntPtr NativeFieldInfoPtr__permittedDeviceTypes;

		// Token: 0x04009890 RID: 39056
		private static readonly IntPtr NativeFieldInfoPtr__bindingTags;

		// Token: 0x04009891 RID: 39057
		private static readonly IntPtr NativeFieldInfoPtr__context;

		// Token: 0x04009892 RID: 39058
		private static readonly IntPtr NativeFieldInfoPtr__compositeName;

		// Token: 0x04009893 RID: 39059
		private static readonly IntPtr NativeFieldInfoPtr__compositePartName;

		// Token: 0x04009894 RID: 39060
		private static readonly IntPtr NativeFieldInfoPtr__overlapListMode;

		// Token: 0x04009895 RID: 39061
		private static readonly IntPtr NativeFieldInfoPtr__bindingTagOverlapList;

		// Token: 0x04009896 RID: 39062
		private static readonly IntPtr NativeMethodInfoPtr_get_Actions_Public_get_Il2CppReferenceArray_1_InputActionReference_0;

		// Token: 0x04009897 RID: 39063
		private static readonly IntPtr NativeMethodInfoPtr_get_Context_Public_get_ControlBindingContext_0;

		// Token: 0x04009898 RID: 39064
		private static readonly IntPtr NativeMethodInfoPtr_get_CompositeName_Public_get_String_0;

		// Token: 0x04009899 RID: 39065
		private static readonly IntPtr NativeMethodInfoPtr_get_CompositePartName_Public_get_String_0;

		// Token: 0x0400989A RID: 39066
		private static readonly IntPtr NativeMethodInfoPtr_get_ControlScheme_Public_get_String_0;

		// Token: 0x0400989B RID: 39067
		private static readonly IntPtr NativeMethodInfoPtr_get_PermittedDeviceTypes_Public_get_Il2CppStringArray_0;

		// Token: 0x0400989C RID: 39068
		private static readonly IntPtr NativeMethodInfoPtr_get_BindingTags_Public_get_IReadOnlyList_1_ControlBindingTag_0;

		// Token: 0x0400989D RID: 39069
		private static readonly IntPtr NativeMethodInfoPtr_get_BindingTagOverlapList_Public_get_IReadOnlyList_1_ControlBindingTag_0;

		// Token: 0x0400989E RID: 39070
		private static readonly IntPtr NativeMethodInfoPtr_get_OverlapListMode_Public_get_BindingListMode_0;

		// Token: 0x0400989F RID: 39071
		private static readonly IntPtr NativeMethodInfoPtr_CreateOptionItemModel_Public_Virtual_OptionsItemModel_0;

		// Token: 0x040098A0 RID: 39072
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
