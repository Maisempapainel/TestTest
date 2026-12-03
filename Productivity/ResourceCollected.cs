using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.Drone.Productivity
{
	// Token: 0x02000C48 RID: 3144
	public class ResourceCollected : Object
	{
		// Token: 0x06010242 RID: 66114 RVA: 0x00421450 File Offset: 0x0041F650
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceCollected()
		{
			Il2CppClassPointerStore<ResourceCollected>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone.Productivity", "ResourceCollected");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceCollected>.NativeClassPtr);
			ResourceCollected.NativeFieldInfoPtr_StationId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollected>.NativeClassPtr, "StationId");
			ResourceCollected.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollected>.NativeClassPtr, "SceneGroup");
			ResourceCollected.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollected>.NativeClassPtr, "WorldTime");
			ResourceCollected.NativeFieldInfoPtr_ResourceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollected>.NativeClassPtr, "ResourceType");
			ResourceCollected.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollected>.NativeClassPtr, "Count");
			ResourceCollected.NativeMethodInfoPtr__ctor_Public_Void_ILoadReferenceTranslation_ResourceCollectedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollected>.NativeClassPtr, 100695102);
			ResourceCollected.NativeMethodInfoPtr__ctor_Public_Void_ActorId_SceneGroup_Double_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollected>.NativeClassPtr, 100695103);
			ResourceCollected.NativeMethodInfoPtr_Save_Public_Virtual_Final_New_Void_ISaveReferenceTranslation_DroneProductivityEventV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollected>.NativeClassPtr, 100695104);
			ResourceCollected.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollected>.NativeClassPtr, 100695105);
		}

		// Token: 0x06010243 RID: 66115 RVA: 0x00421534 File Offset: 0x0041F734
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325844, RefRangeEnd = 325845, XrefRangeStart = 325836, XrefRangeEnd = 325844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceCollected(ILoadReferenceTranslation lookups, DroneProductivityEventV01.ResourceCollectedData persisted) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceCollected>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref persisted;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollected.NativeMethodInfoPtr__ctor_Public_Void_ILoadReferenceTranslation_ResourceCollectedData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010244 RID: 66116 RVA: 0x00421590 File Offset: 0x0041F790
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 325803, RefRangeEnd = 325805, XrefRangeStart = 325803, XrefRangeEnd = 325805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceCollected(ActorId stationId, SceneGroup sceneGroup, double worldTime, IdentifiableType resourceType, int count) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceCollected>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref stationId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resourceType);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollected.NativeMethodInfoPtr__ctor_Public_Void_ActorId_SceneGroup_Double_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010245 RID: 66117 RVA: 0x00421618 File Offset: 0x0041F818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325845, XrefRangeEnd = 325850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Save(ISaveReferenceTranslation lookups, DroneProductivityEventV01 persisted)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(persisted);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollected.NativeMethodInfoPtr_Save_Public_Virtual_Final_New_Void_ISaveReferenceTranslation_DroneProductivityEventV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010246 RID: 66118 RVA: 0x0042166C File Offset: 0x0041F86C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325850, XrefRangeEnd = 325876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceCollected.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06010247 RID: 66119 RVA: 0x0008AAEA File Offset: 0x00088CEA
		public ResourceCollected(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005382 RID: 21378
		// (get) Token: 0x06010248 RID: 66120 RVA: 0x004216B0 File Offset: 0x0041F8B0
		// (set) Token: 0x06010249 RID: 66121 RVA: 0x0008AAF3 File Offset: 0x00088CF3
		public unsafe ActorId StationId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollected.NativeFieldInfoPtr_StationId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollected.NativeFieldInfoPtr_StationId)) = value;
			}
		}

		// Token: 0x17005383 RID: 21379
		// (get) Token: 0x0601024A RID: 66122 RVA: 0x004216D8 File Offset: 0x0041F8D8
		// (set) Token: 0x0601024B RID: 66123 RVA: 0x0008AB0E File Offset: 0x00088D0E
		public unsafe SceneGroup SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollected.NativeFieldInfoPtr_SceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollected.NativeFieldInfoPtr_SceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005384 RID: 21380
		// (get) Token: 0x0601024C RID: 66124 RVA: 0x00421708 File Offset: 0x0041F908
		// (set) Token: 0x0601024D RID: 66125 RVA: 0x0008AB2D File Offset: 0x00088D2D
		public unsafe double WorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollected.NativeFieldInfoPtr_WorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollected.NativeFieldInfoPtr_WorldTime)) = value;
			}
		}

		// Token: 0x17005385 RID: 21381
		// (get) Token: 0x0601024E RID: 66126 RVA: 0x00421730 File Offset: 0x0041F930
		// (set) Token: 0x0601024F RID: 66127 RVA: 0x0008AB48 File Offset: 0x00088D48
		public unsafe IdentifiableType ResourceType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollected.NativeFieldInfoPtr_ResourceType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollected.NativeFieldInfoPtr_ResourceType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005386 RID: 21382
		// (get) Token: 0x06010250 RID: 66128 RVA: 0x00421760 File Offset: 0x0041F960
		// (set) Token: 0x06010251 RID: 66129 RVA: 0x0008AB67 File Offset: 0x00088D67
		public unsafe int Count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollected.NativeFieldInfoPtr_Count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollected.NativeFieldInfoPtr_Count)) = value;
			}
		}

		// Token: 0x0400A7AA RID: 42922
		private static readonly IntPtr NativeFieldInfoPtr_StationId;

		// Token: 0x0400A7AB RID: 42923
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x0400A7AC RID: 42924
		private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

		// Token: 0x0400A7AD RID: 42925
		private static readonly IntPtr NativeFieldInfoPtr_ResourceType;

		// Token: 0x0400A7AE RID: 42926
		private static readonly IntPtr NativeFieldInfoPtr_Count;

		// Token: 0x0400A7AF RID: 42927
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ILoadReferenceTranslation_ResourceCollectedData_0;

		// Token: 0x0400A7B0 RID: 42928
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_SceneGroup_Double_IdentifiableType_Int32_0;

		// Token: 0x0400A7B1 RID: 42929
		private static readonly IntPtr NativeMethodInfoPtr_Save_Public_Virtual_Final_New_Void_ISaveReferenceTranslation_DroneProductivityEventV01_0;

		// Token: 0x0400A7B2 RID: 42930
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
