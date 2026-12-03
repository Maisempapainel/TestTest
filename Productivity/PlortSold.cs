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
	// Token: 0x02000C47 RID: 3143
	public class PlortSold : Object
	{
		// Token: 0x06010232 RID: 66098 RVA: 0x00421118 File Offset: 0x0041F318
		// Note: this type is marked as 'beforefieldinit'.
		static PlortSold()
		{
			Il2CppClassPointerStore<PlortSold>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone.Productivity", "PlortSold");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlortSold>.NativeClassPtr);
			PlortSold.NativeFieldInfoPtr_StationId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortSold>.NativeClassPtr, "StationId");
			PlortSold.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortSold>.NativeClassPtr, "SceneGroup");
			PlortSold.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortSold>.NativeClassPtr, "WorldTime");
			PlortSold.NativeFieldInfoPtr_PlortType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortSold>.NativeClassPtr, "PlortType");
			PlortSold.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortSold>.NativeClassPtr, "Count");
			PlortSold.NativeMethodInfoPtr__ctor_Public_Void_ILoadReferenceTranslation_PlortSoldData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortSold>.NativeClassPtr, 100695098);
			PlortSold.NativeMethodInfoPtr__ctor_Public_Void_ActorId_SceneGroup_Double_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortSold>.NativeClassPtr, 100695099);
			PlortSold.NativeMethodInfoPtr_Save_Public_Virtual_Final_New_Void_ISaveReferenceTranslation_DroneProductivityEventV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortSold>.NativeClassPtr, 100695100);
			PlortSold.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortSold>.NativeClassPtr, 100695101);
		}

		// Token: 0x06010233 RID: 66099 RVA: 0x004211FC File Offset: 0x0041F3FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325799, RefRangeEnd = 325800, XrefRangeStart = 325791, XrefRangeEnd = 325799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlortSold(ILoadReferenceTranslation lookups, DroneProductivityEventV01.PlortSoldData persisted) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlortSold>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref persisted;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortSold.NativeMethodInfoPtr__ctor_Public_Void_ILoadReferenceTranslation_PlortSoldData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010234 RID: 66100 RVA: 0x00421258 File Offset: 0x0041F458
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 325803, RefRangeEnd = 325805, XrefRangeStart = 325800, XrefRangeEnd = 325803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlortSold(ActorId stationId, SceneGroup sceneGroup, double worldTime, IdentifiableType plortType, int count) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlortSold>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref stationId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(plortType);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortSold.NativeMethodInfoPtr__ctor_Public_Void_ActorId_SceneGroup_Double_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010235 RID: 66101 RVA: 0x004212E0 File Offset: 0x0041F4E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325805, XrefRangeEnd = 325810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Save(ISaveReferenceTranslation lookups, DroneProductivityEventV01 persisted)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(persisted);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortSold.NativeMethodInfoPtr_Save_Public_Virtual_Final_New_Void_ISaveReferenceTranslation_DroneProductivityEventV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010236 RID: 66102 RVA: 0x00421334 File Offset: 0x0041F534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325810, XrefRangeEnd = 325836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlortSold.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06010237 RID: 66103 RVA: 0x0008AA52 File Offset: 0x00088C52
		public PlortSold(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700537D RID: 21373
		// (get) Token: 0x06010238 RID: 66104 RVA: 0x00421378 File Offset: 0x0041F578
		// (set) Token: 0x06010239 RID: 66105 RVA: 0x0008AA5B File Offset: 0x00088C5B
		public unsafe ActorId StationId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortSold.NativeFieldInfoPtr_StationId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortSold.NativeFieldInfoPtr_StationId)) = value;
			}
		}

		// Token: 0x1700537E RID: 21374
		// (get) Token: 0x0601023A RID: 66106 RVA: 0x004213A0 File Offset: 0x0041F5A0
		// (set) Token: 0x0601023B RID: 66107 RVA: 0x0008AA76 File Offset: 0x00088C76
		public unsafe SceneGroup SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortSold.NativeFieldInfoPtr_SceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortSold.NativeFieldInfoPtr_SceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700537F RID: 21375
		// (get) Token: 0x0601023C RID: 66108 RVA: 0x004213D0 File Offset: 0x0041F5D0
		// (set) Token: 0x0601023D RID: 66109 RVA: 0x0008AA95 File Offset: 0x00088C95
		public unsafe double WorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortSold.NativeFieldInfoPtr_WorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortSold.NativeFieldInfoPtr_WorldTime)) = value;
			}
		}

		// Token: 0x17005380 RID: 21376
		// (get) Token: 0x0601023E RID: 66110 RVA: 0x004213F8 File Offset: 0x0041F5F8
		// (set) Token: 0x0601023F RID: 66111 RVA: 0x0008AAB0 File Offset: 0x00088CB0
		public unsafe IdentifiableType PlortType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortSold.NativeFieldInfoPtr_PlortType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortSold.NativeFieldInfoPtr_PlortType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005381 RID: 21377
		// (get) Token: 0x06010240 RID: 66112 RVA: 0x00421428 File Offset: 0x0041F628
		// (set) Token: 0x06010241 RID: 66113 RVA: 0x0008AACF File Offset: 0x00088CCF
		public unsafe int Count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortSold.NativeFieldInfoPtr_Count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortSold.NativeFieldInfoPtr_Count)) = value;
			}
		}

		// Token: 0x0400A7A1 RID: 42913
		private static readonly IntPtr NativeFieldInfoPtr_StationId;

		// Token: 0x0400A7A2 RID: 42914
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x0400A7A3 RID: 42915
		private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

		// Token: 0x0400A7A4 RID: 42916
		private static readonly IntPtr NativeFieldInfoPtr_PlortType;

		// Token: 0x0400A7A5 RID: 42917
		private static readonly IntPtr NativeFieldInfoPtr_Count;

		// Token: 0x0400A7A6 RID: 42918
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ILoadReferenceTranslation_PlortSoldData_0;

		// Token: 0x0400A7A7 RID: 42919
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_SceneGroup_Double_IdentifiableType_Int32_0;

		// Token: 0x0400A7A8 RID: 42920
		private static readonly IntPtr NativeMethodInfoPtr_Save_Public_Virtual_Final_New_Void_ISaveReferenceTranslation_DroneProductivityEventV01_0;

		// Token: 0x0400A7A9 RID: 42921
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
