using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppMonomiPark.SlimeRancher.Drone.Cloud;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x02000892 RID: 2194
	public class DroneCloudInventoryViewModel : Object
	{
		// Token: 0x0600B23B RID: 45627 RVA: 0x0031EE6C File Offset: 0x0031D06C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneCloudInventoryViewModel()
		{
			Il2CppClassPointerStore<DroneCloudInventoryViewModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneCloudInventoryViewModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneCloudInventoryViewModel>.NativeClassPtr);
			DroneCloudInventoryViewModel.NativeFieldInfoPtr__items = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryViewModel>.NativeClassPtr, "_items");
			DroneCloudInventoryViewModel.NativeFieldInfoPtr__cloudModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryViewModel>.NativeClassPtr, "_cloudModel");
			DroneCloudInventoryViewModel.NativeFieldInfoPtr__canManageInventory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryViewModel>.NativeClassPtr, "_canManageInventory");
			DroneCloudInventoryViewModel.NativeMethodInfoPtr_get_Items_Public_get_IReadOnlyList_1_DroneCloudInventoryItemViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryViewModel>.NativeClassPtr, 100685130);
			DroneCloudInventoryViewModel.NativeMethodInfoPtr_get_CanManageInventory_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryViewModel>.NativeClassPtr, 100685131);
			DroneCloudInventoryViewModel.NativeMethodInfoPtr__ctor_Public_Void_DroneCloudModel_IDroneUIDefinitionSource_Boolean_DroneExtractionStateDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryViewModel>.NativeClassPtr, 100685132);
			DroneCloudInventoryViewModel.NativeMethodInfoPtr_MakeSample_Public_Static_DroneCloudInventoryViewModel_IDroneUIDefinitionSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryViewModel>.NativeClassPtr, 100685133);
		}

		// Token: 0x170037F9 RID: 14329
		// (get) Token: 0x0600B23C RID: 45628 RVA: 0x0031EF28 File Offset: 0x0031D128
		public unsafe IReadOnlyList<DroneCloudInventoryItemViewModel> Items
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryViewModel.NativeMethodInfoPtr_get_Items_Public_get_IReadOnlyList_1_DroneCloudInventoryItemViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<DroneCloudInventoryItemViewModel>>(intPtr3) : null;
			}
		}

		// Token: 0x170037FA RID: 14330
		// (get) Token: 0x0600B23D RID: 45629 RVA: 0x0031EF68 File Offset: 0x0031D168
		public unsafe bool CanManageInventory
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryViewModel.NativeMethodInfoPtr_get_CanManageInventory_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600B23E RID: 45630 RVA: 0x0031EFA4 File Offset: 0x0031D1A4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 226655, RefRangeEnd = 226659, XrefRangeStart = 226607, XrefRangeEnd = 226655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneCloudInventoryViewModel(DroneCloudModel cloudModel, IDroneUIDefinitionSource droneDefinitions, bool canManageInventory, IDroneTaskAssignable.DroneExtractionStateDelegate droneExtractionStateChanged) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCloudInventoryViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(cloudModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneDefinitions);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref canManageInventory;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneExtractionStateChanged);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryViewModel.NativeMethodInfoPtr__ctor_Public_Void_DroneCloudModel_IDroneUIDefinitionSource_Boolean_DroneExtractionStateDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B23F RID: 45631 RVA: 0x0031F024 File Offset: 0x0031D224
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 226664, RefRangeEnd = 226666, XrefRangeStart = 226659, XrefRangeEnd = 226664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DroneCloudInventoryViewModel MakeSample(IDroneUIDefinitionSource droneDefinitions, bool canManageInventory)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneDefinitions);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref canManageInventory;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryViewModel.NativeMethodInfoPtr_MakeSample_Public_Static_DroneCloudInventoryViewModel_IDroneUIDefinitionSource_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneCloudInventoryViewModel>(intPtr3) : null;
		}

		// Token: 0x0600B240 RID: 45632 RVA: 0x0005F527 File Offset: 0x0005D727
		public DroneCloudInventoryViewModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170037F6 RID: 14326
		// (get) Token: 0x0600B241 RID: 45633 RVA: 0x0031F078 File Offset: 0x0031D278
		// (set) Token: 0x0600B242 RID: 45634 RVA: 0x0005F530 File Offset: 0x0005D730
		public unsafe List<DroneCloudInventoryItemViewModel> _items
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryViewModel.NativeFieldInfoPtr__items);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneCloudInventoryItemViewModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryViewModel.NativeFieldInfoPtr__items), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037F7 RID: 14327
		// (get) Token: 0x0600B243 RID: 45635 RVA: 0x0031F0A8 File Offset: 0x0031D2A8
		// (set) Token: 0x0600B244 RID: 45636 RVA: 0x0005F54F File Offset: 0x0005D74F
		public unsafe DroneCloudModel _cloudModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryViewModel.NativeFieldInfoPtr__cloudModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryViewModel.NativeFieldInfoPtr__cloudModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037F8 RID: 14328
		// (get) Token: 0x0600B245 RID: 45637 RVA: 0x0031F0D8 File Offset: 0x0031D2D8
		// (set) Token: 0x0600B246 RID: 45638 RVA: 0x0005F56E File Offset: 0x0005D76E
		public unsafe bool _canManageInventory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryViewModel.NativeFieldInfoPtr__canManageInventory);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryViewModel.NativeFieldInfoPtr__canManageInventory)) = value;
			}
		}

		// Token: 0x040074A6 RID: 29862
		private static readonly IntPtr NativeFieldInfoPtr__items;

		// Token: 0x040074A7 RID: 29863
		private static readonly IntPtr NativeFieldInfoPtr__cloudModel;

		// Token: 0x040074A8 RID: 29864
		private static readonly IntPtr NativeFieldInfoPtr__canManageInventory;

		// Token: 0x040074A9 RID: 29865
		private static readonly IntPtr NativeMethodInfoPtr_get_Items_Public_get_IReadOnlyList_1_DroneCloudInventoryItemViewModel_0;

		// Token: 0x040074AA RID: 29866
		private static readonly IntPtr NativeMethodInfoPtr_get_CanManageInventory_Public_get_Boolean_0;

		// Token: 0x040074AB RID: 29867
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DroneCloudModel_IDroneUIDefinitionSource_Boolean_DroneExtractionStateDelegate_0;

		// Token: 0x040074AC RID: 29868
		private static readonly IntPtr NativeMethodInfoPtr_MakeSample_Public_Static_DroneCloudInventoryViewModel_IDroneUIDefinitionSource_Boolean_0;
	}
}
