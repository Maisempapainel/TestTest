using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.Ranch;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x020000EF RID: 239
	public class SiloStorage : MonoBehaviour
	{
		// Token: 0x06001578 RID: 5496 RVA: 0x00121C98 File Offset: 0x0011FE98
		// Note: this type is marked as 'beforefieldinit'.
		static SiloStorage()
		{
			Il2CppClassPointerStore<SiloStorage>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SiloStorage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr);
			SiloStorage.NativeFieldInfoPtr_AmmoSetReference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, "AmmoSetReference");
			SiloStorage.NativeFieldInfoPtr_AmmoSlotDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, "AmmoSlotDefinitions");
			SiloStorage.NativeFieldInfoPtr_Model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, "Model");
			SiloStorage.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, "Ammo");
			SiloStorage.NativeMethodInfoPtr_get_LocalAmmo_Public_get_AmmoSlotManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665685);
			SiloStorage.NativeMethodInfoPtr_Awake_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665686);
			SiloStorage.NativeMethodInfoPtr_InitAmmo_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665687);
			SiloStorage.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665688);
			SiloStorage.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665689);
			SiloStorage.NativeMethodInfoPtr_GetRelevantAmmo_Public_Virtual_New_AmmoSlotManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665690);
			SiloStorage.NativeMethodInfoPtr_GetSlotIdentifiable_Public_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665691);
			SiloStorage.NativeMethodInfoPtr_GetSlotCount_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665692);
			SiloStorage.NativeMethodInfoPtr_GetSlotMaxCount_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665693);
			SiloStorage.NativeMethodInfoPtr_MaybeAddToAnySlot_Public_Virtual_New_Boolean_AmmoMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665694);
			SiloStorage.NativeMethodInfoPtr_MaybeAddToSpecificSlot_Public_Virtual_New_Boolean_Identifiable_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665695);
			SiloStorage.NativeMethodInfoPtr_MaybeAddAsResource_Public_Virtual_New_Boolean_IdentifiableType_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665696);
			SiloStorage.NativeMethodInfoPtr_OnIdentifiableRemoved_Public_Virtual_New_Void_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665697);
			SiloStorage.NativeMethodInfoPtr_CanAnySlotAccept_Public_Boolean_AmmoMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665698);
			SiloStorage.NativeMethodInfoPtr_CanSpecificSlotAccept_Public_Boolean_AmmoMetadata_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665699);
			SiloStorage.NativeMethodInfoPtr_IsActive_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665700);
			SiloStorage.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr, 100665701);
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06001579 RID: 5497 RVA: 0x00121E6C File Offset: 0x0012006C
		public unsafe AmmoSlotManager LocalAmmo
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorage.NativeMethodInfoPtr_get_LocalAmmo_Public_get_AmmoSlotManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AmmoSlotManager>(intPtr3) : null;
			}
		}

		// Token: 0x0600157A RID: 5498 RVA: 0x00121EAC File Offset: 0x001200AC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 55449, RefRangeEnd = 55454, XrefRangeStart = 55448, XrefRangeEnd = 55449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SiloStorage.NativeMethodInfoPtr_Awake_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600157B RID: 5499 RVA: 0x00121EE8 File Offset: 0x001200E8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 55459, RefRangeEnd = 55463, XrefRangeStart = 55454, XrefRangeEnd = 55459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitAmmo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorage.NativeMethodInfoPtr_InitAmmo_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600157C RID: 5500 RVA: 0x00121F1C File Offset: 0x0012011C
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(LandPlotModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorage.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_LandPlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x00121F60 File Offset: 0x00120160
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55463, XrefRangeEnd = 55469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(LandPlotModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorage.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_LandPlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600157E RID: 5502 RVA: 0x00121FA4 File Offset: 0x001201A4
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual AmmoSlotManager GetRelevantAmmo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SiloStorage.NativeMethodInfoPtr_GetRelevantAmmo_Public_Virtual_New_AmmoSlotManager_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AmmoSlotManager>(intPtr3) : null;
		}

		// Token: 0x0600157F RID: 5503 RVA: 0x00121FF0 File Offset: 0x001201F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 55471, RefRangeEnd = 55472, XrefRangeStart = 55469, XrefRangeEnd = 55471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentifiableType GetSlotIdentifiable(int slotIdx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref slotIdx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorage.NativeMethodInfoPtr_GetSlotIdentifiable_Public_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x0012203C File Offset: 0x0012023C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 55474, RefRangeEnd = 55476, XrefRangeStart = 55472, XrefRangeEnd = 55474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetSlotCount(int slotIdx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref slotIdx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorage.NativeMethodInfoPtr_GetSlotCount_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001581 RID: 5505 RVA: 0x00122088 File Offset: 0x00120288
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 55478, RefRangeEnd = 55480, XrefRangeStart = 55476, XrefRangeEnd = 55478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetSlotMaxCount(int slotIdx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref slotIdx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorage.NativeMethodInfoPtr_GetSlotMaxCount_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x001220D4 File Offset: 0x001202D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 55481, RefRangeEnd = 55482, XrefRangeStart = 55480, XrefRangeEnd = 55481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool MaybeAddToAnySlot(AmmoSlot.AmmoMetadata ammoMetadata)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ammoMetadata));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SiloStorage.NativeMethodInfoPtr_MaybeAddToAnySlot_Public_Virtual_New_Boolean_AmmoMetadata_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x00122134 File Offset: 0x00120334
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 55487, RefRangeEnd = 55491, XrefRangeStart = 55482, XrefRangeEnd = 55487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool MaybeAddToSpecificSlot(Identifiable identifiable, int slotIdx, bool overflow = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(identifiable);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref slotIdx;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SiloStorage.NativeMethodInfoPtr_MaybeAddToSpecificSlot_Public_Virtual_New_Boolean_Identifiable_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x001221A8 File Offset: 0x001203A8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 55493, RefRangeEnd = 55497, XrefRangeStart = 55491, XrefRangeEnd = 55493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool MaybeAddAsResource(IdentifiableType id, int slotIdx, int count, bool overflow = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref slotIdx;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SiloStorage.NativeMethodInfoPtr_MaybeAddAsResource_Public_Virtual_New_Boolean_IdentifiableType_Int32_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x0012222C File Offset: 0x0012042C
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnIdentifiableRemoved(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SiloStorage.NativeMethodInfoPtr_OnIdentifiableRemoved_Public_Virtual_New_Void_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x0012227C File Offset: 0x0012047C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 55498, RefRangeEnd = 55500, XrefRangeStart = 55497, XrefRangeEnd = 55498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanAnySlotAccept(AmmoSlot.AmmoMetadata metadata)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(metadata));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorage.NativeMethodInfoPtr_CanAnySlotAccept_Public_Boolean_AmmoMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x001222D0 File Offset: 0x001204D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 55501, RefRangeEnd = 55503, XrefRangeStart = 55500, XrefRangeEnd = 55501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanSpecificSlotAccept(AmmoSlot.AmmoMetadata metadata, int slotIdx, bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(metadata));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref slotIdx;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorage.NativeMethodInfoPtr_CanSpecificSlotAccept_Public_Boolean_AmmoMetadata_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x00122340 File Offset: 0x00120540
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SiloStorage.NativeMethodInfoPtr_IsActive_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x00122388 File Offset: 0x00120588
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SiloStorage() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SiloStorage>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorage.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x0000D37C File Offset: 0x0000B57C
		public SiloStorage(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x0600158B RID: 5515 RVA: 0x001223C4 File Offset: 0x001205C4
		// (set) Token: 0x0600158C RID: 5516 RVA: 0x0000D385 File Offset: 0x0000B585
		public unsafe PlotAmmoSetDefinition AmmoSetReference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorage.NativeFieldInfoPtr_AmmoSetReference);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlotAmmoSetDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorage.NativeFieldInfoPtr_AmmoSetReference), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x0600158D RID: 5517 RVA: 0x001223F4 File Offset: 0x001205F4
		// (set) Token: 0x0600158E RID: 5518 RVA: 0x0000D3A4 File Offset: 0x0000B5A4
		public unsafe Il2CppReferenceArray<AmmoSlotDefinition> AmmoSlotDefinitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorage.NativeFieldInfoPtr_AmmoSlotDefinitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AmmoSlotDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorage.NativeFieldInfoPtr_AmmoSlotDefinitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x0600158F RID: 5519 RVA: 0x00122424 File Offset: 0x00120624
		// (set) Token: 0x06001590 RID: 5520 RVA: 0x0000D3C3 File Offset: 0x0000B5C3
		public unsafe LandPlotModel Model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorage.NativeFieldInfoPtr_Model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LandPlotModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorage.NativeFieldInfoPtr_Model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06001591 RID: 5521 RVA: 0x00122454 File Offset: 0x00120654
		// (set) Token: 0x06001592 RID: 5522 RVA: 0x0000D3E2 File Offset: 0x0000B5E2
		public unsafe AmmoSlotManager Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorage.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AmmoSlotManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorage.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D8A RID: 3466
		private static readonly IntPtr NativeFieldInfoPtr_AmmoSetReference;

		// Token: 0x04000D8B RID: 3467
		private static readonly IntPtr NativeFieldInfoPtr_AmmoSlotDefinitions;

		// Token: 0x04000D8C RID: 3468
		private static readonly IntPtr NativeFieldInfoPtr_Model;

		// Token: 0x04000D8D RID: 3469
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x04000D8E RID: 3470
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalAmmo_Public_get_AmmoSlotManager_0;

		// Token: 0x04000D8F RID: 3471
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Virtual_New_Void_0;

		// Token: 0x04000D90 RID: 3472
		private static readonly IntPtr NativeMethodInfoPtr_InitAmmo_Protected_Void_0;

		// Token: 0x04000D91 RID: 3473
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_LandPlotModel_0;

		// Token: 0x04000D92 RID: 3474
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_LandPlotModel_0;

		// Token: 0x04000D93 RID: 3475
		private static readonly IntPtr NativeMethodInfoPtr_GetRelevantAmmo_Public_Virtual_New_AmmoSlotManager_0;

		// Token: 0x04000D94 RID: 3476
		private static readonly IntPtr NativeMethodInfoPtr_GetSlotIdentifiable_Public_IdentifiableType_Int32_0;

		// Token: 0x04000D95 RID: 3477
		private static readonly IntPtr NativeMethodInfoPtr_GetSlotCount_Public_Int32_Int32_0;

		// Token: 0x04000D96 RID: 3478
		private static readonly IntPtr NativeMethodInfoPtr_GetSlotMaxCount_Public_Int32_Int32_0;

		// Token: 0x04000D97 RID: 3479
		private static readonly IntPtr NativeMethodInfoPtr_MaybeAddToAnySlot_Public_Virtual_New_Boolean_AmmoMetadata_0;

		// Token: 0x04000D98 RID: 3480
		private static readonly IntPtr NativeMethodInfoPtr_MaybeAddToSpecificSlot_Public_Virtual_New_Boolean_Identifiable_Int32_Boolean_0;

		// Token: 0x04000D99 RID: 3481
		private static readonly IntPtr NativeMethodInfoPtr_MaybeAddAsResource_Public_Virtual_New_Boolean_IdentifiableType_Int32_Int32_Boolean_0;

		// Token: 0x04000D9A RID: 3482
		private static readonly IntPtr NativeMethodInfoPtr_OnIdentifiableRemoved_Public_Virtual_New_Void_IdentifiableType_0;

		// Token: 0x04000D9B RID: 3483
		private static readonly IntPtr NativeMethodInfoPtr_CanAnySlotAccept_Public_Boolean_AmmoMetadata_0;

		// Token: 0x04000D9C RID: 3484
		private static readonly IntPtr NativeMethodInfoPtr_CanSpecificSlotAccept_Public_Boolean_AmmoMetadata_Int32_Boolean_0;

		// Token: 0x04000D9D RID: 3485
		private static readonly IntPtr NativeMethodInfoPtr_IsActive_Public_Virtual_New_Boolean_0;

		// Token: 0x04000D9E RID: 3486
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
