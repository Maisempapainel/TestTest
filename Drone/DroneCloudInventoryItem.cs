using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.Drone.Data;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x0200087A RID: 2170
	public class DroneCloudInventoryItem : MonoBehaviour
	{
		// Token: 0x0600AF86 RID: 44934 RVA: 0x00316C4C File Offset: 0x00314E4C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneCloudInventoryItem()
		{
			Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneCloudInventoryItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr);
			DroneCloudInventoryItem.NativeFieldInfoPtr__icon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, "_icon");
			DroneCloudInventoryItem.NativeFieldInfoPtr__countLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, "_countLabel");
			DroneCloudInventoryItem.NativeFieldInfoPtr__hiddenSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, "_hiddenSprite");
			DroneCloudInventoryItem.NativeFieldInfoPtr__unknownItemMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, "_unknownItemMaterial");
			DroneCloudInventoryItem.NativeFieldInfoPtr__unknownItemAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, "_unknownItemAlpha");
			DroneCloudInventoryItem.NativeFieldInfoPtr__itemUnlockedCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, "_itemUnlockedCue");
			DroneCloudInventoryItem.NativeFieldInfoPtr__onItemUnlocked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, "_onItemUnlocked");
			DroneCloudInventoryItem.NativeFieldInfoPtr__styleNewUnknownItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, "_styleNewUnknownItem");
			DroneCloudInventoryItem.NativeFieldInfoPtr__styleKnownItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, "_styleKnownItem");
			DroneCloudInventoryItem.NativeFieldInfoPtr__wasUnknown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, "_wasUnknown");
			DroneCloudInventoryItem.NativeFieldInfoPtr__data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, "_data");
			DroneCloudInventoryItem.NativeMethodInfoPtr_SetData_Public_Void_DroneCloudInventoryItemViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, 100684903);
			DroneCloudInventoryItem.NativeMethodInfoPtr_HandleItemStateChanged_Private_Void_DroneCloudInventoryItemViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, 100684904);
			DroneCloudInventoryItem.NativeMethodInfoPtr_HandleItemStateChangedWithoutEvent_Private_Void_DroneCloudInventoryItemViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, 100684905);
			DroneCloudInventoryItem.NativeMethodInfoPtr_HandleItemStateChangedImpl_Private_Void_DroneCloudInventoryItemViewModel_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, 100684906);
			DroneCloudInventoryItem.NativeMethodInfoPtr_CheckIfUnknownItem_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, 100684907);
			DroneCloudInventoryItem.NativeMethodInfoPtr_UpdateCountLabel_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, 100684908);
			DroneCloudInventoryItem.NativeMethodInfoPtr_HandleItemCountChanged_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, 100684909);
			DroneCloudInventoryItem.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Drone_Data_DroneCloudInventoryItemViewModel__BindItem_Private_Virtual_Final_New_Void_Int32_DroneCloudInventoryItemViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, 100684910);
			DroneCloudInventoryItem.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Drone_Data_DroneCloudInventoryItemViewModel__UnbindItem_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, 100684911);
			DroneCloudInventoryItem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr, 100684912);
		}

		// Token: 0x0600AF87 RID: 44935 RVA: 0x00316E20 File Offset: 0x00315020
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 224124, RefRangeEnd = 224125, XrefRangeStart = 224093, XrefRangeEnd = 224124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetData(DroneCloudInventoryItemViewModel data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItem.NativeMethodInfoPtr_SetData_Public_Void_DroneCloudInventoryItemViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AF88 RID: 44936 RVA: 0x00316E64 File Offset: 0x00315064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224125, XrefRangeEnd = 224134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleItemStateChanged(DroneCloudInventoryItemViewModel data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItem.NativeMethodInfoPtr_HandleItemStateChanged_Private_Void_DroneCloudInventoryItemViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AF89 RID: 44937 RVA: 0x00316EA8 File Offset: 0x003150A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224134, XrefRangeEnd = 224137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleItemStateChangedWithoutEvent(DroneCloudInventoryItemViewModel data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItem.NativeMethodInfoPtr_HandleItemStateChangedWithoutEvent_Private_Void_DroneCloudInventoryItemViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AF8A RID: 44938 RVA: 0x00316EEC File Offset: 0x003150EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 224146, RefRangeEnd = 224149, XrefRangeStart = 224137, XrefRangeEnd = 224146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleItemStateChangedImpl(DroneCloudInventoryItemViewModel data, bool isUnknown)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isUnknown;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItem.NativeMethodInfoPtr_HandleItemStateChangedImpl_Private_Void_DroneCloudInventoryItemViewModel_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AF8B RID: 44939 RVA: 0x00316F3C File Offset: 0x0031513C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224149, XrefRangeEnd = 224150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckIfUnknownItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItem.NativeMethodInfoPtr_CheckIfUnknownItem_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600AF8C RID: 44940 RVA: 0x00316F78 File Offset: 0x00315178
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 224153, RefRangeEnd = 224155, XrefRangeStart = 224150, XrefRangeEnd = 224153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCountLabel(bool isUnknown)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref isUnknown;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItem.NativeMethodInfoPtr_UpdateCountLabel_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AF8D RID: 44941 RVA: 0x00316FB8 File Offset: 0x003151B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224155, XrefRangeEnd = 224158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleItemCountChanged(int oldCount, int newCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref oldCount;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItem.NativeMethodInfoPtr_HandleItemCountChanged_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AF8E RID: 44942 RVA: 0x00317004 File Offset: 0x00315204
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224158, XrefRangeEnd = 224159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Drone_Data_DroneCloudInventoryItemViewModel__BindItem(int index, DroneCloudInventoryItemViewModel data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItem.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Drone_Data_DroneCloudInventoryItemViewModel__BindItem_Private_Virtual_Final_New_Void_Int32_DroneCloudInventoryItemViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AF8F RID: 44943 RVA: 0x00317054 File Offset: 0x00315254
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224159, XrefRangeEnd = 224175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Drone_Data_DroneCloudInventoryItemViewModel__UnbindItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItem.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Drone_Data_DroneCloudInventoryItemViewModel__UnbindItem_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AF90 RID: 44944 RVA: 0x00317088 File Offset: 0x00315288
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224175, XrefRangeEnd = 224189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneCloudInventoryItem() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCloudInventoryItem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AF91 RID: 44945 RVA: 0x0005D849 File Offset: 0x0005BA49
		public DroneCloudInventoryItem(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003713 RID: 14099
		// (get) Token: 0x0600AF92 RID: 44946 RVA: 0x003170C4 File Offset: 0x003152C4
		// (set) Token: 0x0600AF93 RID: 44947 RVA: 0x0005D852 File Offset: 0x0005BA52
		public unsafe Image _icon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__icon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__icon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003714 RID: 14100
		// (get) Token: 0x0600AF94 RID: 44948 RVA: 0x003170F4 File Offset: 0x003152F4
		// (set) Token: 0x0600AF95 RID: 44949 RVA: 0x0005D871 File Offset: 0x0005BA71
		public unsafe TMP_Text _countLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__countLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__countLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003715 RID: 14101
		// (get) Token: 0x0600AF96 RID: 44950 RVA: 0x00317124 File Offset: 0x00315324
		// (set) Token: 0x0600AF97 RID: 44951 RVA: 0x0005D890 File Offset: 0x0005BA90
		public unsafe Sprite _hiddenSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__hiddenSprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__hiddenSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003716 RID: 14102
		// (get) Token: 0x0600AF98 RID: 44952 RVA: 0x00317154 File Offset: 0x00315354
		// (set) Token: 0x0600AF99 RID: 44953 RVA: 0x0005D8AF File Offset: 0x0005BAAF
		public unsafe Material _unknownItemMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__unknownItemMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__unknownItemMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003717 RID: 14103
		// (get) Token: 0x0600AF9A RID: 44954 RVA: 0x00317184 File Offset: 0x00315384
		// (set) Token: 0x0600AF9B RID: 44955 RVA: 0x0005D8CE File Offset: 0x0005BACE
		public unsafe float _unknownItemAlpha
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__unknownItemAlpha);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__unknownItemAlpha)) = value;
			}
		}

		// Token: 0x17003718 RID: 14104
		// (get) Token: 0x0600AF9C RID: 44956 RVA: 0x003171AC File Offset: 0x003153AC
		// (set) Token: 0x0600AF9D RID: 44957 RVA: 0x0005D8E9 File Offset: 0x0005BAE9
		public unsafe SECTR_AudioCue _itemUnlockedCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__itemUnlockedCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__itemUnlockedCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003719 RID: 14105
		// (get) Token: 0x0600AF9E RID: 44958 RVA: 0x003171DC File Offset: 0x003153DC
		// (set) Token: 0x0600AF9F RID: 44959 RVA: 0x0005D908 File Offset: 0x0005BB08
		public unsafe UnityEvent _onItemUnlocked
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__onItemUnlocked);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__onItemUnlocked), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700371A RID: 14106
		// (get) Token: 0x0600AFA0 RID: 44960 RVA: 0x0031720C File Offset: 0x0031540C
		// (set) Token: 0x0600AFA1 RID: 44961 RVA: 0x0005D927 File Offset: 0x0005BB27
		public unsafe UnityEvent _styleNewUnknownItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__styleNewUnknownItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__styleNewUnknownItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700371B RID: 14107
		// (get) Token: 0x0600AFA2 RID: 44962 RVA: 0x0031723C File Offset: 0x0031543C
		// (set) Token: 0x0600AFA3 RID: 44963 RVA: 0x0005D946 File Offset: 0x0005BB46
		public unsafe UnityEvent _styleKnownItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__styleKnownItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__styleKnownItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700371C RID: 14108
		// (get) Token: 0x0600AFA4 RID: 44964 RVA: 0x0031726C File Offset: 0x0031546C
		// (set) Token: 0x0600AFA5 RID: 44965 RVA: 0x0005D965 File Offset: 0x0005BB65
		public unsafe bool _wasUnknown
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__wasUnknown);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__wasUnknown)) = value;
			}
		}

		// Token: 0x1700371D RID: 14109
		// (get) Token: 0x0600AFA6 RID: 44966 RVA: 0x00317294 File Offset: 0x00315494
		// (set) Token: 0x0600AFA7 RID: 44967 RVA: 0x0005D980 File Offset: 0x0005BB80
		public unsafe DroneCloudInventoryItemViewModel _data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudInventoryItemViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItem.NativeFieldInfoPtr__data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040072F5 RID: 29429
		private static readonly IntPtr NativeFieldInfoPtr__icon;

		// Token: 0x040072F6 RID: 29430
		private static readonly IntPtr NativeFieldInfoPtr__countLabel;

		// Token: 0x040072F7 RID: 29431
		private static readonly IntPtr NativeFieldInfoPtr__hiddenSprite;

		// Token: 0x040072F8 RID: 29432
		private static readonly IntPtr NativeFieldInfoPtr__unknownItemMaterial;

		// Token: 0x040072F9 RID: 29433
		private static readonly IntPtr NativeFieldInfoPtr__unknownItemAlpha;

		// Token: 0x040072FA RID: 29434
		private static readonly IntPtr NativeFieldInfoPtr__itemUnlockedCue;

		// Token: 0x040072FB RID: 29435
		private static readonly IntPtr NativeFieldInfoPtr__onItemUnlocked;

		// Token: 0x040072FC RID: 29436
		private static readonly IntPtr NativeFieldInfoPtr__styleNewUnknownItem;

		// Token: 0x040072FD RID: 29437
		private static readonly IntPtr NativeFieldInfoPtr__styleKnownItem;

		// Token: 0x040072FE RID: 29438
		private static readonly IntPtr NativeFieldInfoPtr__wasUnknown;

		// Token: 0x040072FF RID: 29439
		private static readonly IntPtr NativeFieldInfoPtr__data;

		// Token: 0x04007300 RID: 29440
		private static readonly IntPtr NativeMethodInfoPtr_SetData_Public_Void_DroneCloudInventoryItemViewModel_0;

		// Token: 0x04007301 RID: 29441
		private static readonly IntPtr NativeMethodInfoPtr_HandleItemStateChanged_Private_Void_DroneCloudInventoryItemViewModel_0;

		// Token: 0x04007302 RID: 29442
		private static readonly IntPtr NativeMethodInfoPtr_HandleItemStateChangedWithoutEvent_Private_Void_DroneCloudInventoryItemViewModel_0;

		// Token: 0x04007303 RID: 29443
		private static readonly IntPtr NativeMethodInfoPtr_HandleItemStateChangedImpl_Private_Void_DroneCloudInventoryItemViewModel_Boolean_0;

		// Token: 0x04007304 RID: 29444
		private static readonly IntPtr NativeMethodInfoPtr_CheckIfUnknownItem_Private_Boolean_0;

		// Token: 0x04007305 RID: 29445
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCountLabel_Private_Void_Boolean_0;

		// Token: 0x04007306 RID: 29446
		private static readonly IntPtr NativeMethodInfoPtr_HandleItemCountChanged_Private_Void_Int32_Int32_0;

		// Token: 0x04007307 RID: 29447
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Drone_Data_DroneCloudInventoryItemViewModel__BindItem_Private_Virtual_Final_New_Void_Int32_DroneCloudInventoryItemViewModel_0;

		// Token: 0x04007308 RID: 29448
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Drone_Data_DroneCloudInventoryItemViewModel__UnbindItem_Private_Virtual_Final_New_Void_0;

		// Token: 0x04007309 RID: 29449
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
