using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.UI.Drone.Data;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Drone.Cloud
{
	// Token: 0x02000C49 RID: 3145
	public class DroneCloudModel : Object
	{
		// Token: 0x06010252 RID: 66130 RVA: 0x00421788 File Offset: 0x0041F988
		// Note: this type is marked as 'beforefieldinit'.
		static DroneCloudModel()
		{
			Il2CppClassPointerStore<DroneCloudModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone.Cloud", "DroneCloudModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneCloudModel>.NativeClassPtr);
			DroneCloudModel.NativeFieldInfoPtr__amounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudModel>.NativeClassPtr, "_amounts");
			DroneCloudModel.NativeFieldInfoPtr__limit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudModel>.NativeClassPtr, "_limit");
			DroneCloudModel.NativeMethodInfoPtr_GetAmount_Public_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudModel>.NativeClassPtr, 100695106);
			DroneCloudModel.NativeMethodInfoPtr_AddAmount_Public_Void_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudModel>.NativeClassPtr, 100695107);
			DroneCloudModel.NativeMethodInfoPtr_SetAmount_Public_Void_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudModel>.NativeClassPtr, 100695108);
			DroneCloudModel.NativeMethodInfoPtr_IsTypeSupported_Public_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudModel>.NativeClassPtr, 100695109);
			DroneCloudModel.NativeMethodInfoPtr_SetStorableTypes_Public_Void_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudModel>.NativeClassPtr, 100695110);
			DroneCloudModel.NativeMethodInfoPtr_SetLimit_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudModel>.NativeClassPtr, 100695111);
			DroneCloudModel.NativeMethodInfoPtr_MakeSample_Public_Static_DroneCloudModel_IDroneUIDefinitionSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudModel>.NativeClassPtr, 100695112);
			DroneCloudModel.NativeMethodInfoPtr_DebugAddResources_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudModel>.NativeClassPtr, 100695113);
			DroneCloudModel.NativeMethodInfoPtr_Push_Public_Void_DroneCloudV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudModel>.NativeClassPtr, 100695114);
			DroneCloudModel.NativeMethodInfoPtr_Pull_Public_Void_DroneCloudV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudModel>.NativeClassPtr, 100695115);
			DroneCloudModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudModel>.NativeClassPtr, 100695116);
		}

		// Token: 0x06010253 RID: 66131 RVA: 0x004218BC File Offset: 0x0041FABC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 325880, RefRangeEnd = 325884, XrefRangeStart = 325876, XrefRangeEnd = 325880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetAmount(IdentifiableType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudModel.NativeMethodInfoPtr_GetAmount_Public_Int32_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010254 RID: 66132 RVA: 0x0042190C File Offset: 0x0041FB0C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 325909, RefRangeEnd = 325912, XrefRangeStart = 325884, XrefRangeEnd = 325909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddAmount(IdentifiableType type, int amount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref amount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudModel.NativeMethodInfoPtr_AddAmount_Public_Void_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010255 RID: 66133 RVA: 0x0042195C File Offset: 0x0041FB5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 325936, RefRangeEnd = 325938, XrefRangeStart = 325912, XrefRangeEnd = 325936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAmount(IdentifiableType type, int amount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref amount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudModel.NativeMethodInfoPtr_SetAmount_Public_Void_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010256 RID: 66134 RVA: 0x004219AC File Offset: 0x0041FBAC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 325942, RefRangeEnd = 325948, XrefRangeStart = 325938, XrefRangeEnd = 325942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTypeSupported(IdentifiableType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudModel.NativeMethodInfoPtr_IsTypeSupported_Public_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010257 RID: 66135 RVA: 0x004219FC File Offset: 0x0041FBFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 325972, RefRangeEnd = 325974, XrefRangeStart = 325948, XrefRangeEnd = 325972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStorableTypes(IdentifiableTypeGroup storableTypes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(storableTypes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudModel.NativeMethodInfoPtr_SetStorableTypes_Public_Void_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010258 RID: 66136 RVA: 0x00421A40 File Offset: 0x0041FC40
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 68904, RefRangeEnd = 68910, XrefRangeStart = 68904, XrefRangeEnd = 68910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetLimit(int limit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref limit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudModel.NativeMethodInfoPtr_SetLimit_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010259 RID: 66137 RVA: 0x00421A80 File Offset: 0x0041FC80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 326040, RefRangeEnd = 326041, XrefRangeStart = 325974, XrefRangeEnd = 326040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DroneCloudModel MakeSample(IDroneUIDefinitionSource droneUIDefinition)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneUIDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudModel.NativeMethodInfoPtr_MakeSample_Public_Static_DroneCloudModel_IDroneUIDefinitionSource_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneCloudModel>(intPtr3) : null;
		}

		// Token: 0x0601025A RID: 66138 RVA: 0x00421AC4 File Offset: 0x0041FCC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 326041, XrefRangeEnd = 326062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugAddResources(int amount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref amount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudModel.NativeMethodInfoPtr_DebugAddResources_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601025B RID: 66139 RVA: 0x00421B04 File Offset: 0x0041FD04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 326078, RefRangeEnd = 326079, XrefRangeStart = 326062, XrefRangeEnd = 326078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(DroneCloudV01 persistence, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudModel.NativeMethodInfoPtr_Push_Public_Void_DroneCloudV01_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601025C RID: 66140 RVA: 0x00421B58 File Offset: 0x0041FD58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 326107, RefRangeEnd = 326108, XrefRangeStart = 326079, XrefRangeEnd = 326107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(DroneCloudV01 persistence, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudModel.NativeMethodInfoPtr_Pull_Public_Void_DroneCloudV01_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601025D RID: 66141 RVA: 0x00421BAC File Offset: 0x0041FDAC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 326116, RefRangeEnd = 326118, XrefRangeStart = 326108, XrefRangeEnd = 326116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneCloudModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCloudModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601025E RID: 66142 RVA: 0x0008AB82 File Offset: 0x00088D82
		public DroneCloudModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005387 RID: 21383
		// (get) Token: 0x0601025F RID: 66143 RVA: 0x00421BE8 File Offset: 0x0041FDE8
		// (set) Token: 0x06010260 RID: 66144 RVA: 0x0008AB8B File Offset: 0x00088D8B
		public unsafe Dictionary<IdentifiableType, int> _amounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudModel.NativeFieldInfoPtr__amounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudModel.NativeFieldInfoPtr__amounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005388 RID: 21384
		// (get) Token: 0x06010261 RID: 66145 RVA: 0x00421C18 File Offset: 0x0041FE18
		// (set) Token: 0x06010262 RID: 66146 RVA: 0x0008ABAA File Offset: 0x00088DAA
		public unsafe int _limit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudModel.NativeFieldInfoPtr__limit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudModel.NativeFieldInfoPtr__limit)) = value;
			}
		}

		// Token: 0x0400A7B3 RID: 42931
		private static readonly IntPtr NativeFieldInfoPtr__amounts;

		// Token: 0x0400A7B4 RID: 42932
		private static readonly IntPtr NativeFieldInfoPtr__limit;

		// Token: 0x0400A7B5 RID: 42933
		private static readonly IntPtr NativeMethodInfoPtr_GetAmount_Public_Int32_IdentifiableType_0;

		// Token: 0x0400A7B6 RID: 42934
		private static readonly IntPtr NativeMethodInfoPtr_AddAmount_Public_Void_IdentifiableType_Int32_0;

		// Token: 0x0400A7B7 RID: 42935
		private static readonly IntPtr NativeMethodInfoPtr_SetAmount_Public_Void_IdentifiableType_Int32_0;

		// Token: 0x0400A7B8 RID: 42936
		private static readonly IntPtr NativeMethodInfoPtr_IsTypeSupported_Public_Boolean_IdentifiableType_0;

		// Token: 0x0400A7B9 RID: 42937
		private static readonly IntPtr NativeMethodInfoPtr_SetStorableTypes_Public_Void_IdentifiableTypeGroup_0;

		// Token: 0x0400A7BA RID: 42938
		private static readonly IntPtr NativeMethodInfoPtr_SetLimit_Public_Void_Int32_0;

		// Token: 0x0400A7BB RID: 42939
		private static readonly IntPtr NativeMethodInfoPtr_MakeSample_Public_Static_DroneCloudModel_IDroneUIDefinitionSource_0;

		// Token: 0x0400A7BC RID: 42940
		private static readonly IntPtr NativeMethodInfoPtr_DebugAddResources_Public_Void_Int32_0;

		// Token: 0x0400A7BD RID: 42941
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_DroneCloudV01_ILoadReferenceTranslation_0;

		// Token: 0x0400A7BE RID: 42942
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_DroneCloudV01_ISaveReferenceTranslation_0;

		// Token: 0x0400A7BF RID: 42943
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
