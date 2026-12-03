using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Options;
using Il2CppMonomiPark.SlimeRancher.UI.Adapter;
using Il2CppMonomiPark.SlimeRancher.UI.ButtonBehavior;
using Il2CppSystem;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.SmartFormat.PersistentVariables;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x02000674 RID: 1652
	public class ScriptedFloatOptionsControl : ViewHolder<ScriptedFloatOptionDefinition.Model>
	{
		// Token: 0x060085C7 RID: 34247 RVA: 0x00287834 File Offset: 0x00285A34
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptedFloatOptionsControl()
		{
			Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "ScriptedFloatOptionsControl");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr);
			ScriptedFloatOptionsControl.NativeFieldInfoPtr__onNextCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, "_onNextCue");
			ScriptedFloatOptionsControl.NativeFieldInfoPtr__previousButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, "_previousButton");
			ScriptedFloatOptionsControl.NativeFieldInfoPtr__nextButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, "_nextButton");
			ScriptedFloatOptionsControl.NativeFieldInfoPtr__displayString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, "_displayString");
			ScriptedFloatOptionsControl.NativeFieldInfoPtr__data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, "_data");
			ScriptedFloatOptionsControl.NativeFieldInfoPtr__displayVariable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, "_displayVariable");
			ScriptedFloatOptionsControl.NativeFieldInfoPtr_ShouldBeSelected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, "ShouldBeSelected");
			ScriptedFloatOptionsControl.NativeMethodInfoPtr_add_ShouldBeSelected_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, 100679675);
			ScriptedFloatOptionsControl.NativeMethodInfoPtr_remove_ShouldBeSelected_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, 100679676);
			ScriptedFloatOptionsControl.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, 100679677);
			ScriptedFloatOptionsControl.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, 100679678);
			ScriptedFloatOptionsControl.NativeMethodInfoPtr_OnNextPressed_Private_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, 100679679);
			ScriptedFloatOptionsControl.NativeMethodInfoPtr_OnPrevPressed_Private_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, 100679680);
			ScriptedFloatOptionsControl.NativeMethodInfoPtr_OnNextClicked_Private_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, 100679681);
			ScriptedFloatOptionsControl.NativeMethodInfoPtr_OnPrevClicked_Private_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, 100679682);
			ScriptedFloatOptionsControl.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, 100679683);
			ScriptedFloatOptionsControl.NativeMethodInfoPtr_Previous_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, 100679684);
			ScriptedFloatOptionsControl.NativeMethodInfoPtr_BindData_Public_Virtual_Void_Model_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, 100679685);
			ScriptedFloatOptionsControl.NativeMethodInfoPtr_Unregister_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, 100679686);
			ScriptedFloatOptionsControl.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, 100679687);
			ScriptedFloatOptionsControl.NativeMethodInfoPtr_OnSelectedValueChanged_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, 100679688);
			ScriptedFloatOptionsControl.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr, 100679689);
		}

		// Token: 0x060085C8 RID: 34248 RVA: 0x00287A1C File Offset: 0x00285C1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178741, XrefRangeEnd = 178745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_ShouldBeSelected(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionsControl.NativeMethodInfoPtr_add_ShouldBeSelected_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060085C9 RID: 34249 RVA: 0x00287A60 File Offset: 0x00285C60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178745, XrefRangeEnd = 178749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_ShouldBeSelected(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionsControl.NativeMethodInfoPtr_remove_ShouldBeSelected_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060085CA RID: 34250 RVA: 0x00287AA4 File Offset: 0x00285CA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178749, XrefRangeEnd = 178775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionsControl.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060085CB RID: 34251 RVA: 0x00287AD8 File Offset: 0x00285CD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178775, XrefRangeEnd = 178801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionsControl.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060085CC RID: 34252 RVA: 0x00287B0C File Offset: 0x00285D0C
		[CallerCount(0)]
		public unsafe void OnNextPressed(BaseEventData obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionsControl.NativeMethodInfoPtr_OnNextPressed_Private_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060085CD RID: 34253 RVA: 0x00287B50 File Offset: 0x00285D50
		[CallerCount(0)]
		public unsafe void OnPrevPressed(BaseEventData obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionsControl.NativeMethodInfoPtr_OnPrevPressed_Private_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060085CE RID: 34254 RVA: 0x00287B94 File Offset: 0x00285D94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178801, XrefRangeEnd = 178803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnNextClicked(BaseEventData obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionsControl.NativeMethodInfoPtr_OnNextClicked_Private_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060085CF RID: 34255 RVA: 0x00287BD8 File Offset: 0x00285DD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178803, XrefRangeEnd = 178805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPrevClicked(BaseEventData obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionsControl.NativeMethodInfoPtr_OnPrevClicked_Private_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060085D0 RID: 34256 RVA: 0x00287C1C File Offset: 0x00285E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Next()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionsControl.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060085D1 RID: 34257 RVA: 0x00287C50 File Offset: 0x00285E50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Previous()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionsControl.NativeMethodInfoPtr_Previous_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060085D2 RID: 34258 RVA: 0x00287C84 File Offset: 0x00285E84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178805, XrefRangeEnd = 178832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void BindData(ScriptedFloatOptionDefinition.Model data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedFloatOptionsControl.NativeMethodInfoPtr_BindData_Public_Virtual_Void_Model_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060085D3 RID: 34259 RVA: 0x00287CD4 File Offset: 0x00285ED4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 178839, RefRangeEnd = 178841, XrefRangeStart = 178832, XrefRangeEnd = 178839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Unregister()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionsControl.NativeMethodInfoPtr_Unregister_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060085D4 RID: 34260 RVA: 0x00287D08 File Offset: 0x00285F08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178841, XrefRangeEnd = 178845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedFloatOptionsControl.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060085D5 RID: 34261 RVA: 0x00287D44 File Offset: 0x00285F44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178845, XrefRangeEnd = 178853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSelectedValueChanged(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionsControl.NativeMethodInfoPtr_OnSelectedValueChanged_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060085D6 RID: 34262 RVA: 0x00287D84 File Offset: 0x00285F84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178853, XrefRangeEnd = 178856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptedFloatOptionsControl() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptedFloatOptionsControl>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionsControl.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060085D7 RID: 34263 RVA: 0x00048D08 File Offset: 0x00046F08
		public ScriptedFloatOptionsControl(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17002A7D RID: 10877
		// (get) Token: 0x060085D8 RID: 34264 RVA: 0x00287DC0 File Offset: 0x00285FC0
		// (set) Token: 0x060085D9 RID: 34265 RVA: 0x00048D11 File Offset: 0x00046F11
		public unsafe SECTR_AudioCue _onNextCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionsControl.NativeFieldInfoPtr__onNextCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionsControl.NativeFieldInfoPtr__onNextCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A7E RID: 10878
		// (get) Token: 0x060085DA RID: 34266 RVA: 0x00287DF0 File Offset: 0x00285FF0
		// (set) Token: 0x060085DB RID: 34267 RVA: 0x00048D30 File Offset: 0x00046F30
		public unsafe SRButton _previousButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionsControl.NativeFieldInfoPtr__previousButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SRButton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionsControl.NativeFieldInfoPtr__previousButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A7F RID: 10879
		// (get) Token: 0x060085DC RID: 34268 RVA: 0x00287E20 File Offset: 0x00286020
		// (set) Token: 0x060085DD RID: 34269 RVA: 0x00048D4F File Offset: 0x00046F4F
		public unsafe SRButton _nextButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionsControl.NativeFieldInfoPtr__nextButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SRButton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionsControl.NativeFieldInfoPtr__nextButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A80 RID: 10880
		// (get) Token: 0x060085DE RID: 34270 RVA: 0x00287E50 File Offset: 0x00286050
		// (set) Token: 0x060085DF RID: 34271 RVA: 0x00048D6E File Offset: 0x00046F6E
		public unsafe LocalizeStringEvent _displayString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionsControl.NativeFieldInfoPtr__displayString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionsControl.NativeFieldInfoPtr__displayString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A81 RID: 10881
		// (get) Token: 0x060085E0 RID: 34272 RVA: 0x00287E80 File Offset: 0x00286080
		// (set) Token: 0x060085E1 RID: 34273 RVA: 0x00048D8D File Offset: 0x00046F8D
		public unsafe ScriptedFloatOptionDefinition.Model _data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionsControl.NativeFieldInfoPtr__data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloatOptionDefinition.Model>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionsControl.NativeFieldInfoPtr__data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A82 RID: 10882
		// (get) Token: 0x060085E2 RID: 34274 RVA: 0x00287EB0 File Offset: 0x002860B0
		// (set) Token: 0x060085E3 RID: 34275 RVA: 0x00048DAC File Offset: 0x00046FAC
		public unsafe IntVariable _displayVariable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionsControl.NativeFieldInfoPtr__displayVariable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IntVariable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionsControl.NativeFieldInfoPtr__displayVariable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A83 RID: 10883
		// (get) Token: 0x060085E4 RID: 34276 RVA: 0x00287EE0 File Offset: 0x002860E0
		// (set) Token: 0x060085E5 RID: 34277 RVA: 0x00048DCB File Offset: 0x00046FCB
		public unsafe Action ShouldBeSelected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionsControl.NativeFieldInfoPtr_ShouldBeSelected);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionsControl.NativeFieldInfoPtr_ShouldBeSelected), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005679 RID: 22137
		private static readonly IntPtr NativeFieldInfoPtr__onNextCue;

		// Token: 0x0400567A RID: 22138
		private static readonly IntPtr NativeFieldInfoPtr__previousButton;

		// Token: 0x0400567B RID: 22139
		private static readonly IntPtr NativeFieldInfoPtr__nextButton;

		// Token: 0x0400567C RID: 22140
		private static readonly IntPtr NativeFieldInfoPtr__displayString;

		// Token: 0x0400567D RID: 22141
		private static readonly IntPtr NativeFieldInfoPtr__data;

		// Token: 0x0400567E RID: 22142
		private static readonly IntPtr NativeFieldInfoPtr__displayVariable;

		// Token: 0x0400567F RID: 22143
		private static readonly IntPtr NativeFieldInfoPtr_ShouldBeSelected;

		// Token: 0x04005680 RID: 22144
		private static readonly IntPtr NativeMethodInfoPtr_add_ShouldBeSelected_Public_Virtual_Final_New_add_Void_Action_0;

		// Token: 0x04005681 RID: 22145
		private static readonly IntPtr NativeMethodInfoPtr_remove_ShouldBeSelected_Public_Virtual_Final_New_rem_Void_Action_0;

		// Token: 0x04005682 RID: 22146
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04005683 RID: 22147
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04005684 RID: 22148
		private static readonly IntPtr NativeMethodInfoPtr_OnNextPressed_Private_Void_BaseEventData_0;

		// Token: 0x04005685 RID: 22149
		private static readonly IntPtr NativeMethodInfoPtr_OnPrevPressed_Private_Void_BaseEventData_0;

		// Token: 0x04005686 RID: 22150
		private static readonly IntPtr NativeMethodInfoPtr_OnNextClicked_Private_Void_BaseEventData_0;

		// Token: 0x04005687 RID: 22151
		private static readonly IntPtr NativeMethodInfoPtr_OnPrevClicked_Private_Void_BaseEventData_0;

		// Token: 0x04005688 RID: 22152
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Void_0;

		// Token: 0x04005689 RID: 22153
		private static readonly IntPtr NativeMethodInfoPtr_Previous_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400568A RID: 22154
		private static readonly IntPtr NativeMethodInfoPtr_BindData_Public_Virtual_Void_Model_0;

		// Token: 0x0400568B RID: 22155
		private static readonly IntPtr NativeMethodInfoPtr_Unregister_Private_Void_0;

		// Token: 0x0400568C RID: 22156
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0;

		// Token: 0x0400568D RID: 22157
		private static readonly IntPtr NativeMethodInfoPtr_OnSelectedValueChanged_Private_Void_Int32_0;

		// Token: 0x0400568E RID: 22158
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
