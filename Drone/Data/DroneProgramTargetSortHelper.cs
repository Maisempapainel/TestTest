using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x0200089C RID: 2204
	public class DroneProgramTargetSortHelper : Object
	{
		// Token: 0x0600B2F1 RID: 45809 RVA: 0x00321CB8 File Offset: 0x0031FEB8
		// Note: this type is marked as 'beforefieldinit'.
		static DroneProgramTargetSortHelper()
		{
			Il2CppClassPointerStore<DroneProgramTargetSortHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneProgramTargetSortHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramTargetSortHelper>.NativeClassPtr);
			DroneProgramTargetSortHelper.NativeFieldInfoPtr__sortedOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramTargetSortHelper>.NativeClassPtr, "_sortedOptions");
			DroneProgramTargetSortHelper.NativeFieldInfoPtr__tempSortedOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramTargetSortHelper>.NativeClassPtr, "_tempSortedOptions");
			DroneProgramTargetSortHelper.NativeFieldInfoPtr__cachedSortIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramTargetSortHelper>.NativeClassPtr, "_cachedSortIndices");
			DroneProgramTargetSortHelper.NativeMethodInfoPtr_get_IsEmpty_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetSortHelper>.NativeClassPtr, 100685236);
			DroneProgramTargetSortHelper.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableTypeGroupList_MarketUIConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetSortHelper>.NativeClassPtr, 100685237);
			DroneProgramTargetSortHelper.NativeMethodInfoPtr_TryGetIdentifiableTypeSortIndex_Private_Boolean_IdentifiableType_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetSortHelper>.NativeClassPtr, 100685238);
			DroneProgramTargetSortHelper.NativeMethodInfoPtr_GetCachedItemsOrSort_Public_IReadOnlyList_1_DroneTargetOptionEntry_IReadOnlyList_1_DroneTargetOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetSortHelper>.NativeClassPtr, 100685239);
			DroneProgramTargetSortHelper.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetSortHelper>.NativeClassPtr, 100685240);
		}

		// Token: 0x17003834 RID: 14388
		// (get) Token: 0x0600B2F2 RID: 45810 RVA: 0x00321D88 File Offset: 0x0031FF88
		public unsafe bool IsEmpty
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227219, XrefRangeEnd = 227220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetSortHelper.NativeMethodInfoPtr_get_IsEmpty_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600B2F3 RID: 45811 RVA: 0x00321DC4 File Offset: 0x0031FFC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 227282, RefRangeEnd = 227283, XrefRangeStart = 227220, XrefRangeEnd = 227282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneProgramTargetSortHelper(IdentifiableTypeGroupList targetTypeGroupSortOrder, MarketUIConfiguration marketConfig) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramTargetSortHelper>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetTypeGroupSortOrder);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(marketConfig);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetSortHelper.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableTypeGroupList_MarketUIConfiguration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2F4 RID: 45812 RVA: 0x00321E24 File Offset: 0x00320024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227283, XrefRangeEnd = 227287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetIdentifiableTypeSortIndex(IdentifiableType identifiableType, out int sortIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(identifiableType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &sortIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetSortHelper.NativeMethodInfoPtr_TryGetIdentifiableTypeSortIndex_Private_Boolean_IdentifiableType_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B2F5 RID: 45813 RVA: 0x00321E80 File Offset: 0x00320080
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 227354, RefRangeEnd = 227356, XrefRangeStart = 227287, XrefRangeEnd = 227354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IReadOnlyList<DroneTargetOptionEntry> GetCachedItemsOrSort(IReadOnlyList<DroneTargetOptionEntry> options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetSortHelper.NativeMethodInfoPtr_GetCachedItemsOrSort_Public_IReadOnlyList_1_DroneTargetOptionEntry_IReadOnlyList_1_DroneTargetOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<DroneTargetOptionEntry>>(intPtr3) : null;
		}

		// Token: 0x0600B2F6 RID: 45814 RVA: 0x00321ED0 File Offset: 0x003200D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227356, XrefRangeEnd = 227360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetSortHelper.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2F7 RID: 45815 RVA: 0x0005F951 File Offset: 0x0005DB51
		public DroneProgramTargetSortHelper(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003831 RID: 14385
		// (get) Token: 0x0600B2F8 RID: 45816 RVA: 0x00321F04 File Offset: 0x00320104
		// (set) Token: 0x0600B2F9 RID: 45817 RVA: 0x0005F95A File Offset: 0x0005DB5A
		public unsafe List<DroneTargetOptionEntry> _sortedOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetSortHelper.NativeFieldInfoPtr__sortedOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneTargetOptionEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetSortHelper.NativeFieldInfoPtr__sortedOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003832 RID: 14386
		// (get) Token: 0x0600B2FA RID: 45818 RVA: 0x00321F34 File Offset: 0x00320134
		// (set) Token: 0x0600B2FB RID: 45819 RVA: 0x0005F979 File Offset: 0x0005DB79
		public unsafe List<DroneProgramTargetSortHelper.SortItem> _tempSortedOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetSortHelper.NativeFieldInfoPtr__tempSortedOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneProgramTargetSortHelper.SortItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetSortHelper.NativeFieldInfoPtr__tempSortedOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003833 RID: 14387
		// (get) Token: 0x0600B2FC RID: 45820 RVA: 0x00321F64 File Offset: 0x00320164
		// (set) Token: 0x0600B2FD RID: 45821 RVA: 0x0005F998 File Offset: 0x0005DB98
		public unsafe Dictionary<IdentifiableType, int> _cachedSortIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetSortHelper.NativeFieldInfoPtr__cachedSortIndices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetSortHelper.NativeFieldInfoPtr__cachedSortIndices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04007528 RID: 29992
		private static readonly IntPtr NativeFieldInfoPtr__sortedOptions;

		// Token: 0x04007529 RID: 29993
		private static readonly IntPtr NativeFieldInfoPtr__tempSortedOptions;

		// Token: 0x0400752A RID: 29994
		private static readonly IntPtr NativeFieldInfoPtr__cachedSortIndices;

		// Token: 0x0400752B RID: 29995
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEmpty_Public_get_Boolean_0;

		// Token: 0x0400752C RID: 29996
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IdentifiableTypeGroupList_MarketUIConfiguration_0;

		// Token: 0x0400752D RID: 29997
		private static readonly IntPtr NativeMethodInfoPtr_TryGetIdentifiableTypeSortIndex_Private_Boolean_IdentifiableType_byref_Int32_0;

		// Token: 0x0400752E RID: 29998
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedItemsOrSort_Public_IReadOnlyList_1_DroneTargetOptionEntry_IReadOnlyList_1_DroneTargetOptionEntry_0;

		// Token: 0x0400752F RID: 29999
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x020015A0 RID: 5536
		public class SortItem : Object
		{
			// Token: 0x060176C2 RID: 95938 RVA: 0x0058ABAC File Offset: 0x00588DAC
			// Note: this type is marked as 'beforefieldinit'.
			static SortItem()
			{
				Il2CppClassPointerStore<DroneProgramTargetSortHelper.SortItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneProgramTargetSortHelper>.NativeClassPtr, "SortItem");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramTargetSortHelper.SortItem>.NativeClassPtr);
				DroneProgramTargetSortHelper.SortItem.NativeFieldInfoPtr_Entry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramTargetSortHelper.SortItem>.NativeClassPtr, "Entry");
				DroneProgramTargetSortHelper.SortItem.NativeFieldInfoPtr_SortIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramTargetSortHelper.SortItem>.NativeClassPtr, "SortIndex");
				DroneProgramTargetSortHelper.SortItem.NativeFieldInfoPtr_DisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramTargetSortHelper.SortItem>.NativeClassPtr, "DisplayName");
				DroneProgramTargetSortHelper.SortItem.NativeMethodInfoPtr__ctor_Public_Void_DroneTargetOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetSortHelper.SortItem>.NativeClassPtr, 100685241);
				DroneProgramTargetSortHelper.SortItem.NativeMethodInfoPtr_Compare_Public_Static_Int32_SortItem_SortItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetSortHelper.SortItem>.NativeClassPtr, 100685242);
			}

			// Token: 0x060176C3 RID: 95939 RVA: 0x0058AC3C File Offset: 0x00588E3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227207, XrefRangeEnd = 227218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SortItem(DroneTargetOptionEntry entry) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramTargetSortHelper.SortItem>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetSortHelper.SortItem.NativeMethodInfoPtr__ctor_Public_Void_DroneTargetOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060176C4 RID: 95940 RVA: 0x0058AC88 File Offset: 0x00588E88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227218, XrefRangeEnd = 227219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int Compare(DroneProgramTargetSortHelper.SortItem toMove, DroneProgramTargetSortHelper.SortItem toCompare)
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toMove);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(toCompare);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetSortHelper.SortItem.NativeMethodInfoPtr_Compare_Public_Static_Int32_SortItem_SortItem_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060176C5 RID: 95941 RVA: 0x000C6A90 File Offset: 0x000C4C90
			public SortItem(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700786B RID: 30827
			// (get) Token: 0x060176C6 RID: 95942 RVA: 0x0058ACDC File Offset: 0x00588EDC
			// (set) Token: 0x060176C7 RID: 95943 RVA: 0x000C6A99 File Offset: 0x000C4C99
			public unsafe DroneTargetOptionEntry Entry
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetSortHelper.SortItem.NativeFieldInfoPtr_Entry);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTargetOptionEntry>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetSortHelper.SortItem.NativeFieldInfoPtr_Entry), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700786C RID: 30828
			// (get) Token: 0x060176C8 RID: 95944 RVA: 0x0058AD0C File Offset: 0x00588F0C
			// (set) Token: 0x060176C9 RID: 95945 RVA: 0x000C6AB8 File Offset: 0x000C4CB8
			public unsafe int SortIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetSortHelper.SortItem.NativeFieldInfoPtr_SortIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetSortHelper.SortItem.NativeFieldInfoPtr_SortIndex)) = value;
				}
			}

			// Token: 0x1700786D RID: 30829
			// (get) Token: 0x060176CA RID: 95946 RVA: 0x0058AD34 File Offset: 0x00588F34
			// (set) Token: 0x060176CB RID: 95947 RVA: 0x000C6AD3 File Offset: 0x000C4CD3
			public unsafe string DisplayName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetSortHelper.SortItem.NativeFieldInfoPtr_DisplayName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetSortHelper.SortItem.NativeFieldInfoPtr_DisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400F284 RID: 62084
			private static readonly IntPtr NativeFieldInfoPtr_Entry;

			// Token: 0x0400F285 RID: 62085
			private static readonly IntPtr NativeFieldInfoPtr_SortIndex;

			// Token: 0x0400F286 RID: 62086
			private static readonly IntPtr NativeFieldInfoPtr_DisplayName;

			// Token: 0x0400F287 RID: 62087
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DroneTargetOptionEntry_0;

			// Token: 0x0400F288 RID: 62088
			private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Int32_SortItem_SortItem_0;
		}
	}
}
