using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.UnitPropertySystem;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D03 RID: 3331
	public class AmmoModel : Object
	{
		// Token: 0x06011263 RID: 70243 RVA: 0x00455320 File Offset: 0x00453520
		// Note: this type is marked as 'beforefieldinit'.
		static AmmoModel()
		{
			Il2CppClassPointerStore<AmmoModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "AmmoModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AmmoModel>.NativeClassPtr);
			AmmoModel.NativeFieldInfoPtr_Slots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmmoModel>.NativeClassPtr, "Slots");
			AmmoModel.NativeFieldInfoPtr_AmmoSlotChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmmoModel>.NativeClassPtr, "AmmoSlotChanged");
			AmmoModel.NativeFieldInfoPtr__unitPropertyTracker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmmoModel>.NativeClassPtr, "_unitPropertyTracker");
			AmmoModel.NativeMethodInfoPtr_add_AmmoSlotChanged_Public_add_Void_Action_1_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoModel>.NativeClassPtr, 100696822);
			AmmoModel.NativeMethodInfoPtr_remove_AmmoSlotChanged_Public_rem_Void_Action_1_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoModel>.NativeClassPtr, 100696823);
			AmmoModel.NativeMethodInfoPtr__ctor_Public_Void_UnitPropertyTracker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoModel>.NativeClassPtr, 100696824);
			AmmoModel.NativeMethodInfoPtr_Push_Public_Void_Il2CppReferenceArray_1_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoModel>.NativeClassPtr, 100696825);
			AmmoModel.NativeMethodInfoPtr_OnOnAmmoChanged_Private_Void_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoModel>.NativeClassPtr, 100696826);
			AmmoModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Il2CppReferenceArray_1_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoModel>.NativeClassPtr, 100696827);
			AmmoModel.NativeMethodInfoPtr_Reset_Public_Void_Il2CppReferenceArray_1_AmmoSlotDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoModel>.NativeClassPtr, 100696828);
			AmmoModel.NativeMethodInfoPtr_UpdateMaxCount_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoModel>.NativeClassPtr, 100696829);
			AmmoModel.NativeMethodInfoPtr_IsEmpty_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoModel>.NativeClassPtr, 100696830);
			AmmoModel.NativeMethodInfoPtr_GetCount_Public_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoModel>.NativeClassPtr, 100696831);
		}

		// Token: 0x06011264 RID: 70244 RVA: 0x00455454 File Offset: 0x00453654
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342557, RefRangeEnd = 342558, XrefRangeStart = 342552, XrefRangeEnd = 342557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_AmmoSlotChanged(Action<AmmoSlot> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoModel.NativeMethodInfoPtr_add_AmmoSlotChanged_Public_add_Void_Action_1_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011265 RID: 70245 RVA: 0x00455498 File Offset: 0x00453698
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342563, RefRangeEnd = 342564, XrefRangeStart = 342558, XrefRangeEnd = 342563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_AmmoSlotChanged(Action<AmmoSlot> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoModel.NativeMethodInfoPtr_remove_AmmoSlotChanged_Public_rem_Void_Action_1_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011266 RID: 70246 RVA: 0x004554DC File Offset: 0x004536DC
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 204759, RefRangeEnd = 204784, XrefRangeStart = 204759, XrefRangeEnd = 204784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AmmoModel(UnitPropertyTracker unitPropertyTracker) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AmmoModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(unitPropertyTracker);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoModel.NativeMethodInfoPtr__ctor_Public_Void_UnitPropertyTracker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011267 RID: 70247 RVA: 0x00455528 File Offset: 0x00453728
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 342584, RefRangeEnd = 342592, XrefRangeStart = 342564, XrefRangeEnd = 342584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(Il2CppReferenceArray<AmmoSlot> slots)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(slots);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoModel.NativeMethodInfoPtr_Push_Public_Void_Il2CppReferenceArray_1_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011268 RID: 70248 RVA: 0x0045556C File Offset: 0x0045376C
		[CallerCount(0)]
		public unsafe void OnOnAmmoChanged(AmmoSlot slot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(slot);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoModel.NativeMethodInfoPtr_OnOnAmmoChanged_Private_Void_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011269 RID: 70249 RVA: 0x004555B0 File Offset: 0x004537B0
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 342593, RefRangeEnd = 342602, XrefRangeStart = 342592, XrefRangeEnd = 342593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out Il2CppReferenceArray<AmmoSlot> slots)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AmmoModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Il2CppReferenceArray_1_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			slots = ((intPtr4 == 0) ? null : new Il2CppReferenceArray<AmmoSlot>(intPtr4));
		}

		// Token: 0x0601126A RID: 70250 RVA: 0x00455604 File Offset: 0x00453804
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 342628, RefRangeEnd = 342630, XrefRangeStart = 342602, XrefRangeEnd = 342628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset(Il2CppReferenceArray<AmmoSlotDefinition> ammoSlotDefinitions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(ammoSlotDefinitions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoModel.NativeMethodInfoPtr_Reset_Public_Void_Il2CppReferenceArray_1_AmmoSlotDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601126B RID: 70251 RVA: 0x00455648 File Offset: 0x00453848
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342632, RefRangeEnd = 342633, XrefRangeStart = 342630, XrefRangeEnd = 342632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateMaxCount(int newCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoModel.NativeMethodInfoPtr_UpdateMaxCount_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601126C RID: 70252 RVA: 0x00455688 File Offset: 0x00453888
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 342634, RefRangeEnd = 342637, XrefRangeStart = 342633, XrefRangeEnd = 342634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsEmpty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoModel.NativeMethodInfoPtr_IsEmpty_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601126D RID: 70253 RVA: 0x004556C4 File Offset: 0x004538C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342637, XrefRangeEnd = 342642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCount(IdentifiableType identifiableType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(identifiableType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoModel.NativeMethodInfoPtr_GetCount_Public_Int32_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601126E RID: 70254 RVA: 0x0009367F File Offset: 0x0009187F
		public AmmoModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170058EE RID: 22766
		// (get) Token: 0x0601126F RID: 70255 RVA: 0x00455714 File Offset: 0x00453914
		// (set) Token: 0x06011270 RID: 70256 RVA: 0x00093688 File Offset: 0x00091888
		public unsafe Il2CppReferenceArray<AmmoSlot> Slots
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoModel.NativeFieldInfoPtr_Slots);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AmmoSlot>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoModel.NativeFieldInfoPtr_Slots), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170058EF RID: 22767
		// (get) Token: 0x06011271 RID: 70257 RVA: 0x00455744 File Offset: 0x00453944
		// (set) Token: 0x06011272 RID: 70258 RVA: 0x000936A7 File Offset: 0x000918A7
		public unsafe Action<AmmoSlot> AmmoSlotChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoModel.NativeFieldInfoPtr_AmmoSlotChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<AmmoSlot>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoModel.NativeFieldInfoPtr_AmmoSlotChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170058F0 RID: 22768
		// (get) Token: 0x06011273 RID: 70259 RVA: 0x00455774 File Offset: 0x00453974
		// (set) Token: 0x06011274 RID: 70260 RVA: 0x000936C6 File Offset: 0x000918C6
		public unsafe UnitPropertyTracker _unitPropertyTracker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoModel.NativeFieldInfoPtr__unitPropertyTracker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnitPropertyTracker>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoModel.NativeFieldInfoPtr__unitPropertyTracker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B1F4 RID: 45556
		private static readonly IntPtr NativeFieldInfoPtr_Slots;

		// Token: 0x0400B1F5 RID: 45557
		private static readonly IntPtr NativeFieldInfoPtr_AmmoSlotChanged;

		// Token: 0x0400B1F6 RID: 45558
		private static readonly IntPtr NativeFieldInfoPtr__unitPropertyTracker;

		// Token: 0x0400B1F7 RID: 45559
		private static readonly IntPtr NativeMethodInfoPtr_add_AmmoSlotChanged_Public_add_Void_Action_1_AmmoSlot_0;

		// Token: 0x0400B1F8 RID: 45560
		private static readonly IntPtr NativeMethodInfoPtr_remove_AmmoSlotChanged_Public_rem_Void_Action_1_AmmoSlot_0;

		// Token: 0x0400B1F9 RID: 45561
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UnitPropertyTracker_0;

		// Token: 0x0400B1FA RID: 45562
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Il2CppReferenceArray_1_AmmoSlot_0;

		// Token: 0x0400B1FB RID: 45563
		private static readonly IntPtr NativeMethodInfoPtr_OnOnAmmoChanged_Private_Void_AmmoSlot_0;

		// Token: 0x0400B1FC RID: 45564
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Il2CppReferenceArray_1_AmmoSlot_0;

		// Token: 0x0400B1FD RID: 45565
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_Il2CppReferenceArray_1_AmmoSlotDefinition_0;

		// Token: 0x0400B1FE RID: 45566
		private static readonly IntPtr NativeMethodInfoPtr_UpdateMaxCount_Public_Void_Int32_0;

		// Token: 0x0400B1FF RID: 45567
		private static readonly IntPtr NativeMethodInfoPtr_IsEmpty_Public_Boolean_0;

		// Token: 0x0400B200 RID: 45568
		private static readonly IntPtr NativeMethodInfoPtr_GetCount_Public_Int32_IdentifiableType_0;
	}
}
