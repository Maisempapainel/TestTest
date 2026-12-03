using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BE0 RID: 3040
	[Serializable]
	public class DiscoverableResourceDataStore : Il2CppSystem.Object
	{
		// Token: 0x0600F7B8 RID: 63416 RVA: 0x003FD9D8 File Offset: 0x003FBBD8
		// Note: this type is marked as 'beforefieldinit'.
		static DiscoverableResourceDataStore()
		{
			Il2CppClassPointerStore<DiscoverableResourceDataStore>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DiscoverableResourceDataStore");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DiscoverableResourceDataStore>.NativeClassPtr);
			DiscoverableResourceDataStore.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscoverableResourceDataStore>.NativeClassPtr, "SceneGroup");
			DiscoverableResourceDataStore.NativeFieldInfoPtr__resourceData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscoverableResourceDataStore>.NativeClassPtr, "_resourceData");
			DiscoverableResourceDataStore.NativeFieldInfoPtr__resourceBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscoverableResourceDataStore>.NativeClassPtr, "_resourceBounds");
			DiscoverableResourceDataStore.NativeFieldInfoPtr__searchMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscoverableResourceDataStore>.NativeClassPtr, "_searchMarker");
			DiscoverableResourceDataStore.NativeMethodInfoPtr_get_ResourceCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscoverableResourceDataStore>.NativeClassPtr, 100693728);
			DiscoverableResourceDataStore.NativeMethodInfoPtr_UpdateResourceData_Public_Int32_Int32_byref_DiscoverableResourceData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscoverableResourceDataStore>.NativeClassPtr, 100693729);
			DiscoverableResourceDataStore.NativeMethodInfoPtr_FindAllNearbyResources_Public_Void_List_1_DiscoverableResourceData_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscoverableResourceDataStore>.NativeClassPtr, 100693730);
			DiscoverableResourceDataStore.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscoverableResourceDataStore>.NativeClassPtr, 100693731);
			DiscoverableResourceDataStore.NativeMethodInfoPtr_HasData_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscoverableResourceDataStore>.NativeClassPtr, 100693732);
			DiscoverableResourceDataStore.NativeMethodInfoPtr_SetAllDiscoverableResourceData_Public_Void_List_1_DiscoverableResourceData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscoverableResourceDataStore>.NativeClassPtr, 100693733);
			DiscoverableResourceDataStore.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscoverableResourceDataStore>.NativeClassPtr, 100693734);
		}

		// Token: 0x17004FD4 RID: 20436
		// (get) Token: 0x0600F7B9 RID: 63417 RVA: 0x003FDAE4 File Offset: 0x003FBCE4
		public unsafe int ResourceCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscoverableResourceDataStore.NativeMethodInfoPtr_get_ResourceCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600F7BA RID: 63418 RVA: 0x003FDB20 File Offset: 0x003FBD20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315505, XrefRangeEnd = 315509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int UpdateResourceData(int index, ref DiscoverableResourceData updatedData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(updatedData));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscoverableResourceDataStore.NativeMethodInfoPtr_UpdateResourceData_Public_Int32_Int32_byref_DiscoverableResourceData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F7BB RID: 63419 RVA: 0x003FDB84 File Offset: 0x003FBD84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 315529, RefRangeEnd = 315531, XrefRangeStart = 315509, XrefRangeEnd = 315529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FindAllNearbyResources(List<DiscoverableResourceData> foundResources, Vector3 location, float distance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(foundResources);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref location;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscoverableResourceDataStore.NativeMethodInfoPtr_FindAllNearbyResources_Public_Void_List_1_DiscoverableResourceData_Vector3_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7BC RID: 63420 RVA: 0x003FDBE4 File Offset: 0x003FBDE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315531, XrefRangeEnd = 315532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscoverableResourceDataStore.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7BD RID: 63421 RVA: 0x003FDC18 File Offset: 0x003FBE18
		[CallerCount(0)]
		public unsafe bool HasData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscoverableResourceDataStore.NativeMethodInfoPtr_HasData_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F7BE RID: 63422 RVA: 0x003FDC54 File Offset: 0x003FBE54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315532, XrefRangeEnd = 315539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAllDiscoverableResourceData(List<DiscoverableResourceData> data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscoverableResourceDataStore.NativeMethodInfoPtr_SetAllDiscoverableResourceData_Public_Void_List_1_DiscoverableResourceData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7BF RID: 63423 RVA: 0x003FDC98 File Offset: 0x003FBE98
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DiscoverableResourceDataStore() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DiscoverableResourceDataStore>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscoverableResourceDataStore.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7C0 RID: 63424 RVA: 0x000850C5 File Offset: 0x000832C5
		public DiscoverableResourceDataStore(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004FD0 RID: 20432
		// (get) Token: 0x0600F7C1 RID: 63425 RVA: 0x003FDCD4 File Offset: 0x003FBED4
		// (set) Token: 0x0600F7C2 RID: 63426 RVA: 0x000850CE File Offset: 0x000832CE
		public unsafe SceneGroup SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceDataStore.NativeFieldInfoPtr_SceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceDataStore.NativeFieldInfoPtr_SceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FD1 RID: 20433
		// (get) Token: 0x0600F7C3 RID: 63427 RVA: 0x003FDD04 File Offset: 0x003FBF04
		// (set) Token: 0x0600F7C4 RID: 63428 RVA: 0x000850ED File Offset: 0x000832ED
		public unsafe Il2CppReferenceArray<DiscoverableResourceData> _resourceData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceDataStore.NativeFieldInfoPtr__resourceData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DiscoverableResourceData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceDataStore.NativeFieldInfoPtr__resourceData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FD2 RID: 20434
		// (get) Token: 0x0600F7C5 RID: 63429 RVA: 0x003FDD34 File Offset: 0x003FBF34
		// (set) Token: 0x0600F7C6 RID: 63430 RVA: 0x0008510C File Offset: 0x0008330C
		public unsafe Bounds _resourceBounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceDataStore.NativeFieldInfoPtr__resourceBounds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceDataStore.NativeFieldInfoPtr__resourceBounds)) = value;
			}
		}

		// Token: 0x17004FD3 RID: 20435
		// (get) Token: 0x0600F7C7 RID: 63431 RVA: 0x003FDD5C File Offset: 0x003FBF5C
		// (set) Token: 0x0600F7C8 RID: 63432 RVA: 0x00085127 File Offset: 0x00083327
		public unsafe static ProfilerMarker _searchMarker
		{
			get
			{
				ProfilerMarker result;
				IL2CPP.il2cpp_field_static_get_value(DiscoverableResourceDataStore.NativeFieldInfoPtr__searchMarker, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DiscoverableResourceDataStore.NativeFieldInfoPtr__searchMarker, (void*)(&value));
			}
		}

		// Token: 0x0400A0BE RID: 41150
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x0400A0BF RID: 41151
		private static readonly IntPtr NativeFieldInfoPtr__resourceData;

		// Token: 0x0400A0C0 RID: 41152
		private static readonly IntPtr NativeFieldInfoPtr__resourceBounds;

		// Token: 0x0400A0C1 RID: 41153
		private static readonly IntPtr NativeFieldInfoPtr__searchMarker;

		// Token: 0x0400A0C2 RID: 41154
		private static readonly IntPtr NativeMethodInfoPtr_get_ResourceCount_Public_get_Int32_0;

		// Token: 0x0400A0C3 RID: 41155
		private static readonly IntPtr NativeMethodInfoPtr_UpdateResourceData_Public_Int32_Int32_byref_DiscoverableResourceData_0;

		// Token: 0x0400A0C4 RID: 41156
		private static readonly IntPtr NativeMethodInfoPtr_FindAllNearbyResources_Public_Void_List_1_DiscoverableResourceData_Vector3_Single_0;

		// Token: 0x0400A0C5 RID: 41157
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x0400A0C6 RID: 41158
		private static readonly IntPtr NativeMethodInfoPtr_HasData_Public_Boolean_0;

		// Token: 0x0400A0C7 RID: 41159
		private static readonly IntPtr NativeMethodInfoPtr_SetAllDiscoverableResourceData_Public_Void_List_1_DiscoverableResourceData_0;

		// Token: 0x0400A0C8 RID: 41160
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
