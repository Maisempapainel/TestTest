using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.UI;

namespace Il2Cpp
{
	// Token: 0x0200010D RID: 269
	public class SRToggleGroup : ToggleGroup
	{
		// Token: 0x06001742 RID: 5954 RVA: 0x001277E4 File Offset: 0x001259E4
		// Note: this type is marked as 'beforefieldinit'.
		static SRToggleGroup()
		{
			Il2CppClassPointerStore<SRToggleGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SRToggleGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SRToggleGroup>.NativeClassPtr);
			SRToggleGroup.NativeFieldInfoPtr_slime1992_previousEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SRToggleGroup>.NativeClassPtr, "slime1992_previousEnabled");
			SRToggleGroup.NativeFieldInfoPtr_slime1992_requiresHotfix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SRToggleGroup>.NativeClassPtr, "slime1992_requiresHotfix");
			SRToggleGroup.NativeMethodInfoPtr_Awake_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SRToggleGroup>.NativeClassPtr, 100665938);
			SRToggleGroup.NativeMethodInfoPtr_OnToggleEnable_Public_Void_SRToggle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SRToggleGroup>.NativeClassPtr, 100665939);
			SRToggleGroup.NativeMethodInfoPtr_OnToggleWillDisable_Public_Void_SRToggle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SRToggleGroup>.NativeClassPtr, 100665940);
			SRToggleGroup.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SRToggleGroup>.NativeClassPtr, 100665941);
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x0012788C File Offset: 0x00125A8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59523, XrefRangeEnd = 59524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SRToggleGroup.NativeMethodInfoPtr_Awake_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x001278C8 File Offset: 0x00125AC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 59530, RefRangeEnd = 59532, XrefRangeStart = 59524, XrefRangeEnd = 59530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnToggleEnable(SRToggle instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SRToggleGroup.NativeMethodInfoPtr_OnToggleEnable_Public_Void_SRToggle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001745 RID: 5957 RVA: 0x0012790C File Offset: 0x00125B0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59532, XrefRangeEnd = 59538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnToggleWillDisable(SRToggle instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SRToggleGroup.NativeMethodInfoPtr_OnToggleWillDisable_Public_Void_SRToggle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001746 RID: 5958 RVA: 0x00127950 File Offset: 0x00125B50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59538, XrefRangeEnd = 59539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SRToggleGroup() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SRToggleGroup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SRToggleGroup.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x0000E12F File Offset: 0x0000C32F
		public SRToggleGroup(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001748 RID: 5960 RVA: 0x0012798C File Offset: 0x00125B8C
		// (set) Token: 0x06001749 RID: 5961 RVA: 0x0000E138 File Offset: 0x0000C338
		public unsafe SRToggle slime1992_previousEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SRToggleGroup.NativeFieldInfoPtr_slime1992_previousEnabled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SRToggle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SRToggleGroup.NativeFieldInfoPtr_slime1992_previousEnabled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x0600174A RID: 5962 RVA: 0x001279BC File Offset: 0x00125BBC
		// (set) Token: 0x0600174B RID: 5963 RVA: 0x0000E157 File Offset: 0x0000C357
		public unsafe bool slime1992_requiresHotfix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SRToggleGroup.NativeFieldInfoPtr_slime1992_requiresHotfix);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SRToggleGroup.NativeFieldInfoPtr_slime1992_requiresHotfix)) = value;
			}
		}

		// Token: 0x04000EAC RID: 3756
		private static readonly IntPtr NativeFieldInfoPtr_slime1992_previousEnabled;

		// Token: 0x04000EAD RID: 3757
		private static readonly IntPtr NativeFieldInfoPtr_slime1992_requiresHotfix;

		// Token: 0x04000EAE RID: 3758
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Protected_Virtual_Void_0;

		// Token: 0x04000EAF RID: 3759
		private static readonly IntPtr NativeMethodInfoPtr_OnToggleEnable_Public_Void_SRToggle_0;

		// Token: 0x04000EB0 RID: 3760
		private static readonly IntPtr NativeMethodInfoPtr_OnToggleWillDisable_Public_Void_SRToggle_0;

		// Token: 0x04000EB1 RID: 3761
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
