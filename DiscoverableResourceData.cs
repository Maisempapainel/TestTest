using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BDF RID: 3039
	[Serializable]
	public sealed class DiscoverableResourceData : ValueType
	{
		// Token: 0x0600F79F RID: 63391 RVA: 0x003FD504 File Offset: 0x003FB704
		// Note: this type is marked as 'beforefieldinit'.
		static DiscoverableResourceData()
		{
			Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DiscoverableResourceData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr);
			DiscoverableResourceData.NativeFieldInfoPtr_INITIAL_RESOURCE_COUNT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr, "INITIAL_RESOURCE_COUNT");
			DiscoverableResourceData.NativeFieldInfoPtr__id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr, "_id");
			DiscoverableResourceData.NativeFieldInfoPtr__location = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr, "_location");
			DiscoverableResourceData.NativeFieldInfoPtr__offsetLocation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr, "_offsetLocation");
			DiscoverableResourceData.NativeFieldInfoPtr__identifiableTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr, "_identifiableTypes");
			DiscoverableResourceData.NativeFieldInfoPtr__identifiableTypeIDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr, "_identifiableTypeIDs");
			DiscoverableResourceData.NativeFieldInfoPtr__initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr, "_initialized");
			DiscoverableResourceData.NativeMethodInfoPtr_get_ID_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr, 100693720);
			DiscoverableResourceData.NativeMethodInfoPtr_get_Location_Public_get_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr, 100693721);
			DiscoverableResourceData.NativeMethodInfoPtr_get_OffsetLocation_Public_get_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr, 100693722);
			DiscoverableResourceData.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_Vector3_List_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr, 100693723);
			DiscoverableResourceData.NativeMethodInfoPtr_IsValid_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr, 100693724);
			DiscoverableResourceData.NativeMethodInfoPtr_LookupTypesByID_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr, 100693725);
			DiscoverableResourceData.NativeMethodInfoPtr_GatherUniqueResourceTypes_Public_Void_List_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr, 100693726);
			DiscoverableResourceData.NativeMethodInfoPtr_GatherResourceTypeCounts_Public_Void_Dictionary_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr, 100693727);
		}

		// Token: 0x17004FCD RID: 20429
		// (get) Token: 0x0600F7A0 RID: 63392 RVA: 0x003FD660 File Offset: 0x003FB860
		public unsafe string ID
		{
			[CallerCount(120)]
			[CachedScanResults(RefRangeStart = 29622, RefRangeEnd = 29742, XrefRangeStart = 29622, XrefRangeEnd = 29742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscoverableResourceData.NativeMethodInfoPtr_get_ID_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004FCE RID: 20430
		// (get) Token: 0x0600F7A1 RID: 63393 RVA: 0x003FD69C File Offset: 0x003FB89C
		public unsafe float3 Location
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscoverableResourceData.NativeMethodInfoPtr_get_Location_Public_get_float3_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17004FCF RID: 20431
		// (get) Token: 0x0600F7A2 RID: 63394 RVA: 0x003FD6E0 File Offset: 0x003FB8E0
		public unsafe float3 OffsetLocation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscoverableResourceData.NativeMethodInfoPtr_get_OffsetLocation_Public_get_float3_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600F7A3 RID: 63395 RVA: 0x003FD724 File Offset: 0x003FB924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315426, XrefRangeEnd = 315465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DiscoverableResourceData(string id, Vector3 location, Vector3 offsetLocation, List<IdentifiableType> resourceTypes) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref location;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offsetLocation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resourceTypes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscoverableResourceData.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_Vector3_List_1_IdentifiableType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7A4 RID: 63396 RVA: 0x003FD7A4 File Offset: 0x003FB9A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315465, XrefRangeEnd = 315467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscoverableResourceData.NativeMethodInfoPtr_IsValid_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F7A5 RID: 63397 RVA: 0x003FD7E8 File Offset: 0x003FB9E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 315474, RefRangeEnd = 315477, XrefRangeStart = 315467, XrefRangeEnd = 315474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool LookupTypesByID()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscoverableResourceData.NativeMethodInfoPtr_LookupTypesByID_Private_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F7A6 RID: 63398 RVA: 0x003FD82C File Offset: 0x003FBA2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 315486, RefRangeEnd = 315487, XrefRangeStart = 315477, XrefRangeEnd = 315486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GatherUniqueResourceTypes(List<IdentifiableType> resourceTypes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(resourceTypes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscoverableResourceData.NativeMethodInfoPtr_GatherUniqueResourceTypes_Public_Void_List_1_IdentifiableType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7A7 RID: 63399 RVA: 0x003FD874 File Offset: 0x003FBA74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 315504, RefRangeEnd = 315505, XrefRangeStart = 315487, XrefRangeEnd = 315504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GatherResourceTypeCounts(Dictionary<IdentifiableType, int> resourceCounts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(resourceCounts);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscoverableResourceData.NativeMethodInfoPtr_GatherResourceTypeCounts_Public_Void_Dictionary_2_IdentifiableType_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7A8 RID: 63400 RVA: 0x00084FEE File Offset: 0x000831EE
		public DiscoverableResourceData(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0600F7A9 RID: 63401 RVA: 0x00084FF7 File Offset: 0x000831F7
		public DiscoverableResourceData() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DiscoverableResourceData>.NativeClassPtr))
		{
		}

		// Token: 0x17004FC6 RID: 20422
		// (get) Token: 0x0600F7AA RID: 63402 RVA: 0x003FD8BC File Offset: 0x003FBABC
		// (set) Token: 0x0600F7AB RID: 63403 RVA: 0x00085009 File Offset: 0x00083209
		public unsafe static int INITIAL_RESOURCE_COUNT
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(DiscoverableResourceData.NativeFieldInfoPtr_INITIAL_RESOURCE_COUNT, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DiscoverableResourceData.NativeFieldInfoPtr_INITIAL_RESOURCE_COUNT, (void*)(&value));
			}
		}

		// Token: 0x17004FC7 RID: 20423
		// (get) Token: 0x0600F7AC RID: 63404 RVA: 0x003FD8D8 File Offset: 0x003FBAD8
		// (set) Token: 0x0600F7AD RID: 63405 RVA: 0x00085017 File Offset: 0x00083217
		public unsafe string _id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceData.NativeFieldInfoPtr__id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceData.NativeFieldInfoPtr__id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004FC8 RID: 20424
		// (get) Token: 0x0600F7AE RID: 63406 RVA: 0x003FD900 File Offset: 0x003FBB00
		// (set) Token: 0x0600F7AF RID: 63407 RVA: 0x00085036 File Offset: 0x00083236
		public unsafe float3 _location
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceData.NativeFieldInfoPtr__location);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceData.NativeFieldInfoPtr__location)) = value;
			}
		}

		// Token: 0x17004FC9 RID: 20425
		// (get) Token: 0x0600F7B0 RID: 63408 RVA: 0x003FD928 File Offset: 0x003FBB28
		// (set) Token: 0x0600F7B1 RID: 63409 RVA: 0x00085051 File Offset: 0x00083251
		public unsafe float3 _offsetLocation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceData.NativeFieldInfoPtr__offsetLocation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceData.NativeFieldInfoPtr__offsetLocation)) = value;
			}
		}

		// Token: 0x17004FCA RID: 20426
		// (get) Token: 0x0600F7B2 RID: 63410 RVA: 0x003FD950 File Offset: 0x003FBB50
		// (set) Token: 0x0600F7B3 RID: 63411 RVA: 0x0008506C File Offset: 0x0008326C
		public unsafe List<IdentifiableType> _identifiableTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceData.NativeFieldInfoPtr__identifiableTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceData.NativeFieldInfoPtr__identifiableTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FCB RID: 20427
		// (get) Token: 0x0600F7B4 RID: 63412 RVA: 0x003FD980 File Offset: 0x003FBB80
		// (set) Token: 0x0600F7B5 RID: 63413 RVA: 0x0008508B File Offset: 0x0008328B
		public unsafe List<string> _identifiableTypeIDs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceData.NativeFieldInfoPtr__identifiableTypeIDs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceData.NativeFieldInfoPtr__identifiableTypeIDs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FCC RID: 20428
		// (get) Token: 0x0600F7B6 RID: 63414 RVA: 0x003FD9B0 File Offset: 0x003FBBB0
		// (set) Token: 0x0600F7B7 RID: 63415 RVA: 0x000850AA File Offset: 0x000832AA
		public unsafe bool _initialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceData.NativeFieldInfoPtr__initialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResourceData.NativeFieldInfoPtr__initialized)) = value;
			}
		}

		// Token: 0x0400A0AF RID: 41135
		private static readonly IntPtr NativeFieldInfoPtr_INITIAL_RESOURCE_COUNT;

		// Token: 0x0400A0B0 RID: 41136
		private static readonly IntPtr NativeFieldInfoPtr__id;

		// Token: 0x0400A0B1 RID: 41137
		private static readonly IntPtr NativeFieldInfoPtr__location;

		// Token: 0x0400A0B2 RID: 41138
		private static readonly IntPtr NativeFieldInfoPtr__offsetLocation;

		// Token: 0x0400A0B3 RID: 41139
		private static readonly IntPtr NativeFieldInfoPtr__identifiableTypes;

		// Token: 0x0400A0B4 RID: 41140
		private static readonly IntPtr NativeFieldInfoPtr__identifiableTypeIDs;

		// Token: 0x0400A0B5 RID: 41141
		private static readonly IntPtr NativeFieldInfoPtr__initialized;

		// Token: 0x0400A0B6 RID: 41142
		private static readonly IntPtr NativeMethodInfoPtr_get_ID_Public_get_String_0;

		// Token: 0x0400A0B7 RID: 41143
		private static readonly IntPtr NativeMethodInfoPtr_get_Location_Public_get_float3_0;

		// Token: 0x0400A0B8 RID: 41144
		private static readonly IntPtr NativeMethodInfoPtr_get_OffsetLocation_Public_get_float3_0;

		// Token: 0x0400A0B9 RID: 41145
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_Vector3_List_1_IdentifiableType_0;

		// Token: 0x0400A0BA RID: 41146
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Boolean_0;

		// Token: 0x0400A0BB RID: 41147
		private static readonly IntPtr NativeMethodInfoPtr_LookupTypesByID_Private_Boolean_0;

		// Token: 0x0400A0BC RID: 41148
		private static readonly IntPtr NativeMethodInfoPtr_GatherUniqueResourceTypes_Public_Void_List_1_IdentifiableType_0;

		// Token: 0x0400A0BD RID: 41149
		private static readonly IntPtr NativeMethodInfoPtr_GatherResourceTypeCounts_Public_Void_Dictionary_2_IdentifiableType_Int32_0;
	}
}
