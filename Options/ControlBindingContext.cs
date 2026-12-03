using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.Popup;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B2A RID: 2858
	public class ControlBindingContext : ScriptableObject
	{
		// Token: 0x0600EAFA RID: 60154 RVA: 0x003D4698 File Offset: 0x003D2898
		// Note: this type is marked as 'beforefieldinit'.
		static ControlBindingContext()
		{
			Il2CppClassPointerStore<ControlBindingContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "ControlBindingContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ControlBindingContext>.NativeClassPtr);
			ControlBindingContext.NativeFieldInfoPtr__controlRebindTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlBindingContext>.NativeClassPtr, "_controlRebindTimeout");
			ControlBindingContext.NativeFieldInfoPtr__conflictPopupPromptConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlBindingContext>.NativeClassPtr, "_conflictPopupPromptConfig");
			ControlBindingContext.NativeFieldInfoPtr__multipleConflictsPopupPromptConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlBindingContext>.NativeClassPtr, "_multipleConflictsPopupPromptConfig");
			ControlBindingContext.NativeFieldInfoPtr__rebindPopupPromptConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlBindingContext>.NativeClassPtr, "_rebindPopupPromptConfig");
			ControlBindingContext.NativeMethodInfoPtr_get_ControlRebindTimeout_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingContext>.NativeClassPtr, 100692217);
			ControlBindingContext.NativeMethodInfoPtr_get_ConflictPopupPromptConfig_Public_get_PositiveNegativePopupPromptConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingContext>.NativeClassPtr, 100692218);
			ControlBindingContext.NativeMethodInfoPtr_get_MultipleConflictsPopupPromptConfig_Public_get_PositiveNegativePopupPromptConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingContext>.NativeClassPtr, 100692219);
			ControlBindingContext.NativeMethodInfoPtr_get_RebindPopupPromptConfig_Public_get_NegativePopupPromptConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingContext>.NativeClassPtr, 100692220);
			ControlBindingContext.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlBindingContext>.NativeClassPtr, 100692221);
		}

		// Token: 0x17004B9D RID: 19357
		// (get) Token: 0x0600EAFB RID: 60155 RVA: 0x003D477C File Offset: 0x003D297C
		public unsafe float ControlRebindTimeout
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingContext.NativeMethodInfoPtr_get_ControlRebindTimeout_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17004B9E RID: 19358
		// (get) Token: 0x0600EAFC RID: 60156 RVA: 0x003D47B8 File Offset: 0x003D29B8
		public unsafe PositiveNegativePopupPromptConfig ConflictPopupPromptConfig
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingContext.NativeMethodInfoPtr_get_ConflictPopupPromptConfig_Public_get_PositiveNegativePopupPromptConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PositiveNegativePopupPromptConfig>(intPtr3) : null;
			}
		}

		// Token: 0x17004B9F RID: 19359
		// (get) Token: 0x0600EAFD RID: 60157 RVA: 0x003D47F8 File Offset: 0x003D29F8
		public unsafe PositiveNegativePopupPromptConfig MultipleConflictsPopupPromptConfig
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingContext.NativeMethodInfoPtr_get_MultipleConflictsPopupPromptConfig_Public_get_PositiveNegativePopupPromptConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PositiveNegativePopupPromptConfig>(intPtr3) : null;
			}
		}

		// Token: 0x17004BA0 RID: 19360
		// (get) Token: 0x0600EAFE RID: 60158 RVA: 0x003D4838 File Offset: 0x003D2A38
		public unsafe NegativePopupPromptConfig RebindPopupPromptConfig
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingContext.NativeMethodInfoPtr_get_RebindPopupPromptConfig_Public_get_NegativePopupPromptConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NegativePopupPromptConfig>(intPtr3) : null;
			}
		}

		// Token: 0x0600EAFF RID: 60159 RVA: 0x003D4878 File Offset: 0x003D2A78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304383, XrefRangeEnd = 304384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ControlBindingContext() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ControlBindingContext>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlBindingContext.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB00 RID: 60160 RVA: 0x0007E864 File Offset: 0x0007CA64
		public ControlBindingContext(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004B99 RID: 19353
		// (get) Token: 0x0600EB01 RID: 60161 RVA: 0x003D48B4 File Offset: 0x003D2AB4
		// (set) Token: 0x0600EB02 RID: 60162 RVA: 0x0007E86D File Offset: 0x0007CA6D
		public unsafe float _controlRebindTimeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingContext.NativeFieldInfoPtr__controlRebindTimeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingContext.NativeFieldInfoPtr__controlRebindTimeout)) = value;
			}
		}

		// Token: 0x17004B9A RID: 19354
		// (get) Token: 0x0600EB03 RID: 60163 RVA: 0x003D48DC File Offset: 0x003D2ADC
		// (set) Token: 0x0600EB04 RID: 60164 RVA: 0x0007E888 File Offset: 0x0007CA88
		public unsafe PositiveNegativePopupPromptConfig _conflictPopupPromptConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingContext.NativeFieldInfoPtr__conflictPopupPromptConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PositiveNegativePopupPromptConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingContext.NativeFieldInfoPtr__conflictPopupPromptConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004B9B RID: 19355
		// (get) Token: 0x0600EB05 RID: 60165 RVA: 0x003D490C File Offset: 0x003D2B0C
		// (set) Token: 0x0600EB06 RID: 60166 RVA: 0x0007E8A7 File Offset: 0x0007CAA7
		public unsafe PositiveNegativePopupPromptConfig _multipleConflictsPopupPromptConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingContext.NativeFieldInfoPtr__multipleConflictsPopupPromptConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PositiveNegativePopupPromptConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingContext.NativeFieldInfoPtr__multipleConflictsPopupPromptConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004B9C RID: 19356
		// (get) Token: 0x0600EB07 RID: 60167 RVA: 0x003D493C File Offset: 0x003D2B3C
		// (set) Token: 0x0600EB08 RID: 60168 RVA: 0x0007E8C6 File Offset: 0x0007CAC6
		public unsafe NegativePopupPromptConfig _rebindPopupPromptConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingContext.NativeFieldInfoPtr__rebindPopupPromptConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NegativePopupPromptConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlBindingContext.NativeFieldInfoPtr__rebindPopupPromptConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009881 RID: 39041
		private static readonly IntPtr NativeFieldInfoPtr__controlRebindTimeout;

		// Token: 0x04009882 RID: 39042
		private static readonly IntPtr NativeFieldInfoPtr__conflictPopupPromptConfig;

		// Token: 0x04009883 RID: 39043
		private static readonly IntPtr NativeFieldInfoPtr__multipleConflictsPopupPromptConfig;

		// Token: 0x04009884 RID: 39044
		private static readonly IntPtr NativeFieldInfoPtr__rebindPopupPromptConfig;

		// Token: 0x04009885 RID: 39045
		private static readonly IntPtr NativeMethodInfoPtr_get_ControlRebindTimeout_Public_get_Single_0;

		// Token: 0x04009886 RID: 39046
		private static readonly IntPtr NativeMethodInfoPtr_get_ConflictPopupPromptConfig_Public_get_PositiveNegativePopupPromptConfig_0;

		// Token: 0x04009887 RID: 39047
		private static readonly IntPtr NativeMethodInfoPtr_get_MultipleConflictsPopupPromptConfig_Public_get_PositiveNegativePopupPromptConfig_0;

		// Token: 0x04009888 RID: 39048
		private static readonly IntPtr NativeMethodInfoPtr_get_RebindPopupPromptConfig_Public_get_NegativePopupPromptConfig_0;

		// Token: 0x04009889 RID: 39049
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
