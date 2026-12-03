using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Options;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x0200066A RID: 1642
	public class OptionsAdapterView : OneAxisButtonAdapterView<IOptionsItemModel, OptionsItemViewHolder>
	{
		// Token: 0x060084AF RID: 33967 RVA: 0x002841C8 File Offset: 0x002823C8
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsAdapterView()
		{
			Il2CppClassPointerStore<OptionsAdapterView>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "OptionsAdapterView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsAdapterView>.NativeClassPtr);
			OptionsAdapterView.NativeFieldInfoPtr_currentSelection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsAdapterView>.NativeClassPtr, "currentSelection");
			OptionsAdapterView.NativeMethodInfoPtr_OnItemSelected_Protected_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAdapterView>.NativeClassPtr, 100679551);
			OptionsAdapterView.NativeMethodInfoPtr_OnItemPreDeselected_Protected_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAdapterView>.NativeClassPtr, 100679552);
			OptionsAdapterView.NativeMethodInfoPtr_NextSetting_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAdapterView>.NativeClassPtr, 100679553);
			OptionsAdapterView.NativeMethodInfoPtr_PreviousSetting_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAdapterView>.NativeClassPtr, 100679554);
			OptionsAdapterView.NativeMethodInfoPtr_ActivateSetting_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAdapterView>.NativeClassPtr, 100679555);
			OptionsAdapterView.NativeMethodInfoPtr_Play_Private_Void_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAdapterView>.NativeClassPtr, 100679556);
			OptionsAdapterView.NativeMethodInfoPtr_RefreshEnabled_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAdapterView>.NativeClassPtr, 100679557);
			OptionsAdapterView.NativeMethodInfoPtr_IsItemAvailable_Protected_Virtual_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAdapterView>.NativeClassPtr, 100679558);
			OptionsAdapterView.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAdapterView>.NativeClassPtr, 100679559);
		}

		// Token: 0x060084B0 RID: 33968 RVA: 0x002842C0 File Offset: 0x002824C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177227, XrefRangeEnd = 177235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnItemSelected(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsAdapterView.NativeMethodInfoPtr_OnItemSelected_Protected_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084B1 RID: 33969 RVA: 0x0028430C File Offset: 0x0028250C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177235, XrefRangeEnd = 177239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnItemPreDeselected(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsAdapterView.NativeMethodInfoPtr_OnItemPreDeselected_Protected_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084B2 RID: 33970 RVA: 0x00284358 File Offset: 0x00282558
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 177246, RefRangeEnd = 177247, XrefRangeStart = 177239, XrefRangeEnd = 177246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NextSetting()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAdapterView.NativeMethodInfoPtr_NextSetting_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084B3 RID: 33971 RVA: 0x0028438C File Offset: 0x0028258C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 177254, RefRangeEnd = 177255, XrefRangeStart = 177247, XrefRangeEnd = 177254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PreviousSetting()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAdapterView.NativeMethodInfoPtr_PreviousSetting_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084B4 RID: 33972 RVA: 0x002843C0 File Offset: 0x002825C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177255, XrefRangeEnd = 177262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ActivateSetting()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAdapterView.NativeMethodInfoPtr_ActivateSetting_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084B5 RID: 33973 RVA: 0x002843F4 File Offset: 0x002825F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177262, XrefRangeEnd = 177269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Play(SECTR_AudioCue cue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(cue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAdapterView.NativeMethodInfoPtr_Play_Private_Void_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084B6 RID: 33974 RVA: 0x00284438 File Offset: 0x00282638
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 177287, RefRangeEnd = 177289, XrefRangeStart = 177269, XrefRangeEnd = 177287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshEnabled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAdapterView.NativeMethodInfoPtr_RefreshEnabled_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084B7 RID: 33975 RVA: 0x0028446C File Offset: 0x0028266C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177289, XrefRangeEnd = 177293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsItemAvailable(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsAdapterView.NativeMethodInfoPtr_IsItemAvailable_Protected_Virtual_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060084B8 RID: 33976 RVA: 0x002844C0 File Offset: 0x002826C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177293, XrefRangeEnd = 177296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsAdapterView() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsAdapterView>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAdapterView.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084B9 RID: 33977 RVA: 0x00048290 File Offset: 0x00046490
		public OptionsAdapterView(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17002A26 RID: 10790
		// (get) Token: 0x060084BA RID: 33978 RVA: 0x002844FC File Offset: 0x002826FC
		// (set) Token: 0x060084BB RID: 33979 RVA: 0x00048299 File Offset: 0x00046499
		public unsafe OptionsItemViewHolder currentSelection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAdapterView.NativeFieldInfoPtr_currentSelection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsItemViewHolder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAdapterView.NativeFieldInfoPtr_currentSelection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040055C7 RID: 21959
		private static readonly IntPtr NativeFieldInfoPtr_currentSelection;

		// Token: 0x040055C8 RID: 21960
		private static readonly IntPtr NativeMethodInfoPtr_OnItemSelected_Protected_Virtual_Void_Int32_0;

		// Token: 0x040055C9 RID: 21961
		private static readonly IntPtr NativeMethodInfoPtr_OnItemPreDeselected_Protected_Virtual_Void_Int32_0;

		// Token: 0x040055CA RID: 21962
		private static readonly IntPtr NativeMethodInfoPtr_NextSetting_Public_Void_0;

		// Token: 0x040055CB RID: 21963
		private static readonly IntPtr NativeMethodInfoPtr_PreviousSetting_Public_Void_0;

		// Token: 0x040055CC RID: 21964
		private static readonly IntPtr NativeMethodInfoPtr_ActivateSetting_Public_Void_0;

		// Token: 0x040055CD RID: 21965
		private static readonly IntPtr NativeMethodInfoPtr_Play_Private_Void_SECTR_AudioCue_0;

		// Token: 0x040055CE RID: 21966
		private static readonly IntPtr NativeMethodInfoPtr_RefreshEnabled_Public_Void_0;

		// Token: 0x040055CF RID: 21967
		private static readonly IntPtr NativeMethodInfoPtr_IsItemAvailable_Protected_Virtual_Boolean_Int32_0;

		// Token: 0x040055D0 RID: 21968
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
