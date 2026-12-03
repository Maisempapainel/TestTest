using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.Drone.Data;
using Il2CppMonomiPark.SlimeRancher.UI.Framework;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.CommonControls;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Interaction.Focus;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x02000883 RID: 2179
	public class DroneListMenu : MonoBehaviour
	{
		// Token: 0x0600B04E RID: 45134 RVA: 0x00319154 File Offset: 0x00317354
		// Note: this type is marked as 'beforefieldinit'.
		static DroneListMenu()
		{
			Il2CppClassPointerStore<DroneListMenu>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneListMenu");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneListMenu>.NativeClassPtr);
			DroneListMenu.NativeFieldInfoPtr__pageSwitcher = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListMenu>.NativeClassPtr, "_pageSwitcher");
			DroneListMenu.NativeFieldInfoPtr__focusTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListMenu>.NativeClassPtr, "_focusTarget");
			DroneListMenu.NativeFieldInfoPtr__list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListMenu>.NativeClassPtr, "_list");
			DroneListMenu.NativeMethodInfoPtr_SetViewModel_Public_Void_DroneListViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListMenu>.NativeClassPtr, 100684969);
			DroneListMenu.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListMenu>.NativeClassPtr, 100684970);
		}

		// Token: 0x0600B04F RID: 45135 RVA: 0x003191E8 File Offset: 0x003173E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224849, XrefRangeEnd = 224860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetViewModel(DroneListViewModel viewModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(viewModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListMenu.NativeMethodInfoPtr_SetViewModel_Public_Void_DroneListViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B050 RID: 45136 RVA: 0x0031922C File Offset: 0x0031742C
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneListMenu() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneListMenu>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListMenu.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B051 RID: 45137 RVA: 0x0005E094 File Offset: 0x0005C294
		public DroneListMenu(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003755 RID: 14165
		// (get) Token: 0x0600B052 RID: 45138 RVA: 0x00319268 File Offset: 0x00317468
		// (set) Token: 0x0600B053 RID: 45139 RVA: 0x0005E09D File Offset: 0x0005C29D
		public unsafe ViewSwitcher _pageSwitcher
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListMenu.NativeFieldInfoPtr__pageSwitcher);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewSwitcher>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListMenu.NativeFieldInfoPtr__pageSwitcher), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003756 RID: 14166
		// (get) Token: 0x0600B054 RID: 45140 RVA: 0x00319298 File Offset: 0x00317498
		// (set) Token: 0x0600B055 RID: 45141 RVA: 0x0005E0BC File Offset: 0x0005C2BC
		public unsafe FocusTarget _focusTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListMenu.NativeFieldInfoPtr__focusTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FocusTarget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListMenu.NativeFieldInfoPtr__focusTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003757 RID: 14167
		// (get) Token: 0x0600B056 RID: 45142 RVA: 0x003192C8 File Offset: 0x003174C8
		// (set) Token: 0x0600B057 RID: 45143 RVA: 0x0005E0DB File Offset: 0x0005C2DB
		public unsafe ComponentInterface<IDataListView> _list
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListMenu.NativeFieldInfoPtr__list);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentInterface<IDataListView>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListMenu.NativeFieldInfoPtr__list), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04007370 RID: 29552
		private static readonly IntPtr NativeFieldInfoPtr__pageSwitcher;

		// Token: 0x04007371 RID: 29553
		private static readonly IntPtr NativeFieldInfoPtr__focusTarget;

		// Token: 0x04007372 RID: 29554
		private static readonly IntPtr NativeFieldInfoPtr__list;

		// Token: 0x04007373 RID: 29555
		private static readonly IntPtr NativeMethodInfoPtr_SetViewModel_Public_Void_DroneListViewModel_0;

		// Token: 0x04007374 RID: 29556
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
