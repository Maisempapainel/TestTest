using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.UI.Adapter;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.CommonControls;
using Il2CppSystem;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x0200066B RID: 1643
	public class OptionsControlBindingSelector : ViewHolder<ControlRebindOptionsItemModel>
	{
		// Token: 0x060084BC RID: 33980 RVA: 0x0028452C File Offset: 0x0028272C
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsControlBindingSelector()
		{
			Il2CppClassPointerStore<OptionsControlBindingSelector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "OptionsControlBindingSelector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsControlBindingSelector>.NativeClassPtr);
			OptionsControlBindingSelector.NativeFieldInfoPtr__bindingDisplay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsControlBindingSelector>.NativeClassPtr, "_bindingDisplay");
			OptionsControlBindingSelector.NativeFieldInfoPtr_controlRebindOptionsModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsControlBindingSelector>.NativeClassPtr, "controlRebindOptionsModel");
			OptionsControlBindingSelector.NativeMethodInfoPtr_BindData_Public_Virtual_Void_ControlRebindOptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsControlBindingSelector>.NativeClassPtr, 100679560);
			OptionsControlBindingSelector.NativeMethodInfoPtr_UpdateKeyImage_Private_Void_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsControlBindingSelector>.NativeClassPtr, 100679561);
			OptionsControlBindingSelector.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsControlBindingSelector>.NativeClassPtr, 100679562);
			OptionsControlBindingSelector.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsControlBindingSelector>.NativeClassPtr, 100679563);
			OptionsControlBindingSelector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsControlBindingSelector>.NativeClassPtr, 100679564);
		}

		// Token: 0x060084BD RID: 33981 RVA: 0x002845E8 File Offset: 0x002827E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177296, XrefRangeEnd = 177306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void BindData(ControlRebindOptionsItemModel data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsControlBindingSelector.NativeMethodInfoPtr_BindData_Public_Virtual_Void_ControlRebindOptionsItemModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084BE RID: 33982 RVA: 0x00284638 File Offset: 0x00282838
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177306, XrefRangeEnd = 177307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateKeyImage(InputBinding binding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binding));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsControlBindingSelector.NativeMethodInfoPtr_UpdateKeyImage_Private_Void_InputBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084BF RID: 33983 RVA: 0x00284680 File Offset: 0x00282880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177307, XrefRangeEnd = 177318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsControlBindingSelector.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084C0 RID: 33984 RVA: 0x002846BC File Offset: 0x002828BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177318, XrefRangeEnd = 177347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Activate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsControlBindingSelector.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084C1 RID: 33985 RVA: 0x002846F0 File Offset: 0x002828F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177347, XrefRangeEnd = 177350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsControlBindingSelector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsControlBindingSelector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsControlBindingSelector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084C2 RID: 33986 RVA: 0x000482B8 File Offset: 0x000464B8
		public OptionsControlBindingSelector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17002A27 RID: 10791
		// (get) Token: 0x060084C3 RID: 33987 RVA: 0x0028472C File Offset: 0x0028292C
		// (set) Token: 0x060084C4 RID: 33988 RVA: 0x000482C1 File Offset: 0x000464C1
		public unsafe InputBindingDisplay _bindingDisplay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsControlBindingSelector.NativeFieldInfoPtr__bindingDisplay);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputBindingDisplay>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsControlBindingSelector.NativeFieldInfoPtr__bindingDisplay), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A28 RID: 10792
		// (get) Token: 0x060084C5 RID: 33989 RVA: 0x0028475C File Offset: 0x0028295C
		// (set) Token: 0x060084C6 RID: 33990 RVA: 0x000482E0 File Offset: 0x000464E0
		public unsafe ControlRebindOptionsItemModel controlRebindOptionsModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsControlBindingSelector.NativeFieldInfoPtr_controlRebindOptionsModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ControlRebindOptionsItemModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsControlBindingSelector.NativeFieldInfoPtr_controlRebindOptionsModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040055D1 RID: 21969
		private static readonly IntPtr NativeFieldInfoPtr__bindingDisplay;

		// Token: 0x040055D2 RID: 21970
		private static readonly IntPtr NativeFieldInfoPtr_controlRebindOptionsModel;

		// Token: 0x040055D3 RID: 21971
		private static readonly IntPtr NativeMethodInfoPtr_BindData_Public_Virtual_Void_ControlRebindOptionsItemModel_0;

		// Token: 0x040055D4 RID: 21972
		private static readonly IntPtr NativeMethodInfoPtr_UpdateKeyImage_Private_Void_InputBinding_0;

		// Token: 0x040055D5 RID: 21973
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0;

		// Token: 0x040055D6 RID: 21974
		private static readonly IntPtr NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0;

		// Token: 0x040055D7 RID: 21975
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001479 RID: 5241
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Options.OptionsControlBindingSelector+<>c")]
		[Serializable]
		public new sealed class __c : Object
		{
			// Token: 0x06016C6F RID: 93295 RVA: 0x0056C960 File Offset: 0x0056AB60
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<OptionsControlBindingSelector.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionsControlBindingSelector>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsControlBindingSelector.__c>.NativeClassPtr);
				OptionsControlBindingSelector.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsControlBindingSelector.__c>.NativeClassPtr, "<>9");
				OptionsControlBindingSelector.__c.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsControlBindingSelector.__c>.NativeClassPtr, "<>9__5_0");
				OptionsControlBindingSelector.__c.NativeFieldInfoPtr___9__5_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsControlBindingSelector.__c>.NativeClassPtr, "<>9__5_1");
				OptionsControlBindingSelector.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsControlBindingSelector.__c>.NativeClassPtr, 100679566);
				OptionsControlBindingSelector.__c.NativeMethodInfoPtr__Activate_b__5_0_Internal_Void_RebindingOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsControlBindingSelector.__c>.NativeClassPtr, 100679567);
				OptionsControlBindingSelector.__c.NativeMethodInfoPtr__Activate_b__5_1_Internal_Void_RebindingOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsControlBindingSelector.__c>.NativeClassPtr, 100679568);
			}

			// Token: 0x06016C70 RID: 93296 RVA: 0x0056CA04 File Offset: 0x0056AC04
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsControlBindingSelector.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsControlBindingSelector.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016C71 RID: 93297 RVA: 0x0056CA40 File Offset: 0x0056AC40
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Activate_b__5_0(InputActionRebindingExtensions.RebindingOperation bindingOperation)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bindingOperation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsControlBindingSelector.__c.NativeMethodInfoPtr__Activate_b__5_0_Internal_Void_RebindingOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016C72 RID: 93298 RVA: 0x0056CA84 File Offset: 0x0056AC84
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Activate_b__5_1(InputActionRebindingExtensions.RebindingOperation bindingOperation)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bindingOperation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsControlBindingSelector.__c.NativeMethodInfoPtr__Activate_b__5_1_Internal_Void_RebindingOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016C73 RID: 93299 RVA: 0x000C14AF File Offset: 0x000BF6AF
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170075B8 RID: 30136
			// (get) Token: 0x06016C74 RID: 93300 RVA: 0x0056CAC8 File Offset: 0x0056ACC8
			// (set) Token: 0x06016C75 RID: 93301 RVA: 0x000C14B8 File Offset: 0x000BF6B8
			public unsafe static OptionsControlBindingSelector.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsControlBindingSelector.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsControlBindingSelector.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsControlBindingSelector.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170075B9 RID: 30137
			// (get) Token: 0x06016C76 RID: 93302 RVA: 0x0056CAF0 File Offset: 0x0056ACF0
			// (set) Token: 0x06016C77 RID: 93303 RVA: 0x000C14CA File Offset: 0x000BF6CA
			public unsafe static Action<InputActionRebindingExtensions.RebindingOperation> __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsControlBindingSelector.__c.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputActionRebindingExtensions.RebindingOperation>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsControlBindingSelector.__c.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170075BA RID: 30138
			// (get) Token: 0x06016C78 RID: 93304 RVA: 0x0056CB18 File Offset: 0x0056AD18
			// (set) Token: 0x06016C79 RID: 93305 RVA: 0x000C14DC File Offset: 0x000BF6DC
			public unsafe static Action<InputActionRebindingExtensions.RebindingOperation> __9__5_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsControlBindingSelector.__c.NativeFieldInfoPtr___9__5_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputActionRebindingExtensions.RebindingOperation>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsControlBindingSelector.__c.NativeFieldInfoPtr___9__5_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400ECC9 RID: 60617
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400ECCA RID: 60618
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x0400ECCB RID: 60619
			private static readonly IntPtr NativeFieldInfoPtr___9__5_1;

			// Token: 0x0400ECCC RID: 60620
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400ECCD RID: 60621
			private static readonly IntPtr NativeMethodInfoPtr__Activate_b__5_0_Internal_Void_RebindingOperation_0;

			// Token: 0x0400ECCE RID: 60622
			private static readonly IntPtr NativeMethodInfoPtr__Activate_b__5_1_Internal_Void_RebindingOperation_0;
		}
	}
}
