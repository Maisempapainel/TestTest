using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.Popup;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B2F RID: 2863
	public class IOptionsItemModel : Il2CppObjectBase
	{
		// Token: 0x0600EB35 RID: 60213 RVA: 0x003D5244 File Offset: 0x003D3444
		// Note: this type is marked as 'beforefieldinit'.
		static IOptionsItemModel()
		{
			Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "IOptionsItemModel");
			IOptionsItemModel.NativeMethodInfoPtr_get_Label_Public_Abstract_Virtual_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692240);
			IOptionsItemModel.NativeMethodInfoPtr_get_DetailsText_Public_Abstract_Virtual_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692241);
			IOptionsItemModel.NativeMethodInfoPtr_get_Indent_Public_Abstract_Virtual_New_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692242);
			IOptionsItemModel.NativeMethodInfoPtr_CreateOptionsControl_Public_Abstract_Virtual_New_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692243);
			IOptionsItemModel.NativeMethodInfoPtr_Initialize_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692244);
			IOptionsItemModel.NativeMethodInfoPtr_GetDetails_Public_Abstract_Virtual_New_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692245);
			IOptionsItemModel.NativeMethodInfoPtr_HasUnsavedSelection_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692246);
			IOptionsItemModel.NativeMethodInfoPtr_DiscardSelectedValue_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692247);
			IOptionsItemModel.NativeMethodInfoPtr_HandleApplyError_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692248);
			IOptionsItemModel.NativeMethodInfoPtr_SaveSelectedValue_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692249);
			IOptionsItemModel.NativeMethodInfoPtr_ApplyTemporaryValue_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692250);
			IOptionsItemModel.NativeMethodInfoPtr_ApplySelectedValue_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692251);
			IOptionsItemModel.NativeMethodInfoPtr_get_RequireConfirmation_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692252);
			IOptionsItemModel.NativeMethodInfoPtr_get_ConfirmationPopupConfig_Public_Abstract_Virtual_New_get_PositiveNegativePopupPromptConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692253);
			IOptionsItemModel.NativeMethodInfoPtr_get_ShowTutorialDisclaimer_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692254);
			IOptionsItemModel.NativeMethodInfoPtr_Reset_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692255);
			IOptionsItemModel.NativeMethodInfoPtr_ShouldEnable_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692256);
			IOptionsItemModel.NativeMethodInfoPtr_ShouldDisplay_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionsItemModel>.NativeClassPtr, 100692257);
		}

		// Token: 0x17004BB7 RID: 19383
		// (get) Token: 0x0600EB36 RID: 60214 RVA: 0x003D53D4 File Offset: 0x003D35D4
		public unsafe virtual LocalizedString Label
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_get_Label_Public_Abstract_Virtual_New_get_LocalizedString_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x17004BB8 RID: 19384
		// (get) Token: 0x0600EB37 RID: 60215 RVA: 0x003D5420 File Offset: 0x003D3620
		public unsafe virtual LocalizedString DetailsText
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_get_DetailsText_Public_Abstract_Virtual_New_get_LocalizedString_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x17004BB9 RID: 19385
		// (get) Token: 0x0600EB38 RID: 60216 RVA: 0x003D546C File Offset: 0x003D366C
		public unsafe virtual uint Indent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_get_Indent_Public_Abstract_Virtual_New_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600EB39 RID: 60217 RVA: 0x003D54B4 File Offset: 0x003D36B4
		[CallerCount(0)]
		public unsafe virtual GameObject CreateOptionsControl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_CreateOptionsControl_Public_Abstract_Virtual_New_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x0600EB3A RID: 60218 RVA: 0x003D5500 File Offset: 0x003D3700
		[CallerCount(0)]
		public unsafe virtual void Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_Initialize_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB3B RID: 60219 RVA: 0x003D553C File Offset: 0x003D373C
		[CallerCount(0)]
		public unsafe virtual GameObject GetDetails()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_GetDetails_Public_Abstract_Virtual_New_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x0600EB3C RID: 60220 RVA: 0x003D5588 File Offset: 0x003D3788
		[CallerCount(0)]
		public unsafe virtual bool HasUnsavedSelection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_HasUnsavedSelection_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EB3D RID: 60221 RVA: 0x003D55D0 File Offset: 0x003D37D0
		[CallerCount(0)]
		public unsafe virtual void DiscardSelectedValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_DiscardSelectedValue_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB3E RID: 60222 RVA: 0x003D560C File Offset: 0x003D380C
		[CallerCount(0)]
		public unsafe virtual void HandleApplyError()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_HandleApplyError_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB3F RID: 60223 RVA: 0x003D5648 File Offset: 0x003D3848
		[CallerCount(0)]
		public unsafe virtual void SaveSelectedValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_SaveSelectedValue_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB40 RID: 60224 RVA: 0x003D5684 File Offset: 0x003D3884
		[CallerCount(0)]
		public unsafe virtual void ApplyTemporaryValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_ApplyTemporaryValue_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB41 RID: 60225 RVA: 0x003D56C0 File Offset: 0x003D38C0
		[CallerCount(0)]
		public unsafe virtual void ApplySelectedValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_ApplySelectedValue_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17004BBA RID: 19386
		// (get) Token: 0x0600EB42 RID: 60226 RVA: 0x003D56FC File Offset: 0x003D38FC
		public unsafe virtual bool RequireConfirmation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_get_RequireConfirmation_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17004BBB RID: 19387
		// (get) Token: 0x0600EB43 RID: 60227 RVA: 0x003D5744 File Offset: 0x003D3944
		public unsafe virtual PositiveNegativePopupPromptConfig ConfirmationPopupConfig
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_get_ConfirmationPopupConfig_Public_Abstract_Virtual_New_get_PositiveNegativePopupPromptConfig_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PositiveNegativePopupPromptConfig>(intPtr3) : null;
			}
		}

		// Token: 0x17004BBC RID: 19388
		// (get) Token: 0x0600EB44 RID: 60228 RVA: 0x003D5790 File Offset: 0x003D3990
		public unsafe virtual bool ShowTutorialDisclaimer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_get_ShowTutorialDisclaimer_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600EB45 RID: 60229 RVA: 0x003D57D8 File Offset: 0x003D39D8
		[CallerCount(0)]
		public unsafe virtual void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_Reset_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB46 RID: 60230 RVA: 0x003D5814 File Offset: 0x003D3A14
		[CallerCount(0)]
		public unsafe virtual bool ShouldEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_ShouldEnable_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EB47 RID: 60231 RVA: 0x003D585C File Offset: 0x003D3A5C
		[CallerCount(0)]
		public unsafe virtual bool ShouldDisplay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionsItemModel.NativeMethodInfoPtr_ShouldDisplay_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EB48 RID: 60232 RVA: 0x0007EA32 File Offset: 0x0007CC32
		public IOptionsItemModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040098A9 RID: 39081
		private static readonly IntPtr NativeMethodInfoPtr_get_Label_Public_Abstract_Virtual_New_get_LocalizedString_0;

		// Token: 0x040098AA RID: 39082
		private static readonly IntPtr NativeMethodInfoPtr_get_DetailsText_Public_Abstract_Virtual_New_get_LocalizedString_0;

		// Token: 0x040098AB RID: 39083
		private static readonly IntPtr NativeMethodInfoPtr_get_Indent_Public_Abstract_Virtual_New_get_UInt32_0;

		// Token: 0x040098AC RID: 39084
		private static readonly IntPtr NativeMethodInfoPtr_CreateOptionsControl_Public_Abstract_Virtual_New_GameObject_0;

		// Token: 0x040098AD RID: 39085
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040098AE RID: 39086
		private static readonly IntPtr NativeMethodInfoPtr_GetDetails_Public_Abstract_Virtual_New_GameObject_0;

		// Token: 0x040098AF RID: 39087
		private static readonly IntPtr NativeMethodInfoPtr_HasUnsavedSelection_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040098B0 RID: 39088
		private static readonly IntPtr NativeMethodInfoPtr_DiscardSelectedValue_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040098B1 RID: 39089
		private static readonly IntPtr NativeMethodInfoPtr_HandleApplyError_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040098B2 RID: 39090
		private static readonly IntPtr NativeMethodInfoPtr_SaveSelectedValue_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040098B3 RID: 39091
		private static readonly IntPtr NativeMethodInfoPtr_ApplyTemporaryValue_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040098B4 RID: 39092
		private static readonly IntPtr NativeMethodInfoPtr_ApplySelectedValue_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040098B5 RID: 39093
		private static readonly IntPtr NativeMethodInfoPtr_get_RequireConfirmation_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x040098B6 RID: 39094
		private static readonly IntPtr NativeMethodInfoPtr_get_ConfirmationPopupConfig_Public_Abstract_Virtual_New_get_PositiveNegativePopupPromptConfig_0;

		// Token: 0x040098B7 RID: 39095
		private static readonly IntPtr NativeMethodInfoPtr_get_ShowTutorialDisclaimer_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x040098B8 RID: 39096
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040098B9 RID: 39097
		private static readonly IntPtr NativeMethodInfoPtr_ShouldEnable_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040098BA RID: 39098
		private static readonly IntPtr NativeMethodInfoPtr_ShouldDisplay_Public_Abstract_Virtual_New_Boolean_0;
	}
}
