using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D3C RID: 3388
	public class SecretStyleDiscoveriesModel : Object
	{
		// Token: 0x06011809 RID: 71689 RVA: 0x0046BBCC File Offset: 0x00469DCC
		// Note: this type is marked as 'beforefieldinit'.
		static SecretStyleDiscoveriesModel()
		{
			Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "SecretStyleDiscoveriesModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr);
			SecretStyleDiscoveriesModel.NativeFieldInfoPtr_participant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr, "participant");
			SecretStyleDiscoveriesModel.NativeFieldInfoPtr_discoveredSecretStyles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr, "discoveredSecretStyles");
			SecretStyleDiscoveriesModel.NativeFieldInfoPtr_tarrTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr, "tarrTypeGroup");
			SecretStyleDiscoveriesModel.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr, 100697769);
			SecretStyleDiscoveriesModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr, 100697770);
			SecretStyleDiscoveriesModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr, 100697771);
			SecretStyleDiscoveriesModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr, 100697772);
			SecretStyleDiscoveriesModel.NativeMethodInfoPtr_ResetDiscoveries_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr, 100697773);
			SecretStyleDiscoveriesModel.NativeMethodInfoPtr_Undiscover_Public_Void_SlimeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr, 100697774);
			SecretStyleDiscoveriesModel.NativeMethodInfoPtr_Discover_Public_Boolean_SlimeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr, 100697775);
			SecretStyleDiscoveriesModel.NativeMethodInfoPtr_IsDiscovered_Public_Boolean_SlimeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr, 100697776);
			SecretStyleDiscoveriesModel.NativeMethodInfoPtr_GetDiscovered_Public_List_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr, 100697777);
			SecretStyleDiscoveriesModel.NativeMethodInfoPtr_Push_Public_Void_IEnumerable_1_Int32_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr, 100697778);
			SecretStyleDiscoveriesModel.NativeMethodInfoPtr_Pull_Public_SecretStyleDiscoveriesV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr, 100697779);
			SecretStyleDiscoveriesModel.NativeMethodInfoPtr_CanSecretStyleBeDiscovered_Private_Boolean_SlimeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr, 100697780);
		}

		// Token: 0x0601180A RID: 71690 RVA: 0x0046BD28 File Offset: 0x00469F28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351337, RefRangeEnd = 351338, XrefRangeStart = 351324, XrefRangeEnd = 351337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SecretStyleDiscoveriesModel(IdentifiableTypeGroup tarrTypeGroup) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(tarrTypeGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesModel.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601180B RID: 71691 RVA: 0x0046BD74 File Offset: 0x00469F74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(SecretStyleDiscoveriesModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601180C RID: 71692 RVA: 0x0046BDB8 File Offset: 0x00469FB8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 351341, RefRangeEnd = 351344, XrefRangeStart = 351338, XrefRangeEnd = 351341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601180D RID: 71693 RVA: 0x0046BDEC File Offset: 0x00469FEC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 351347, RefRangeEnd = 351350, XrefRangeStart = 351344, XrefRangeEnd = 351347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601180E RID: 71694 RVA: 0x0046BE20 File Offset: 0x0046A020
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351354, RefRangeEnd = 351355, XrefRangeStart = 351350, XrefRangeEnd = 351354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetDiscoveries()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesModel.NativeMethodInfoPtr_ResetDiscoveries_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601180F RID: 71695 RVA: 0x0046BE54 File Offset: 0x0046A054
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351359, RefRangeEnd = 351360, XrefRangeStart = 351355, XrefRangeEnd = 351359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Undiscover(SlimeDefinition slimeDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(slimeDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesModel.NativeMethodInfoPtr_Undiscover_Public_Void_SlimeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011810 RID: 71696 RVA: 0x0046BE98 File Offset: 0x0046A098
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351364, RefRangeEnd = 351365, XrefRangeStart = 351360, XrefRangeEnd = 351364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Discover(SlimeDefinition slimeDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(slimeDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesModel.NativeMethodInfoPtr_Discover_Public_Boolean_SlimeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011811 RID: 71697 RVA: 0x0046BEE8 File Offset: 0x0046A0E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351369, RefRangeEnd = 351370, XrefRangeStart = 351365, XrefRangeEnd = 351369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDiscovered(SlimeDefinition slimeDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(slimeDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesModel.NativeMethodInfoPtr_IsDiscovered_Public_Boolean_SlimeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011812 RID: 71698 RVA: 0x0046BF38 File Offset: 0x0046A138
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351370, XrefRangeEnd = 351373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<IdentifiableType> GetDiscovered()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesModel.NativeMethodInfoPtr_GetDiscovered_Public_List_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr3) : null;
		}

		// Token: 0x06011813 RID: 71699 RVA: 0x0046BF78 File Offset: 0x0046A178
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 351397, RefRangeEnd = 351399, XrefRangeStart = 351373, XrefRangeEnd = 351397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(IEnumerable<int> discovered, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(discovered);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesModel.NativeMethodInfoPtr_Push_Public_Void_IEnumerable_1_Int32_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011814 RID: 71700 RVA: 0x0046BFCC File Offset: 0x0046A1CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351420, RefRangeEnd = 351421, XrefRangeStart = 351399, XrefRangeEnd = 351420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SecretStyleDiscoveriesV01 Pull(ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesModel.NativeMethodInfoPtr_Pull_Public_SecretStyleDiscoveriesV01_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecretStyleDiscoveriesV01>(intPtr3) : null;
		}

		// Token: 0x06011815 RID: 71701 RVA: 0x0046C01C File Offset: 0x0046A21C
		[CallerCount(0)]
		public unsafe bool CanSecretStyleBeDiscovered(SlimeDefinition slimeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(slimeId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesModel.NativeMethodInfoPtr_CanSecretStyleBeDiscovered_Private_Boolean_SlimeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011816 RID: 71702 RVA: 0x00095D03 File Offset: 0x00093F03
		public SecretStyleDiscoveriesModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A58 RID: 23128
		// (get) Token: 0x06011817 RID: 71703 RVA: 0x0046C06C File Offset: 0x0046A26C
		// (set) Token: 0x06011818 RID: 71704 RVA: 0x00095D0C File Offset: 0x00093F0C
		public unsafe SecretStyleDiscoveriesModel.Participant participant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecretStyleDiscoveriesModel.NativeFieldInfoPtr_participant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecretStyleDiscoveriesModel.Participant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecretStyleDiscoveriesModel.NativeFieldInfoPtr_participant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A59 RID: 23129
		// (get) Token: 0x06011819 RID: 71705 RVA: 0x0046C09C File Offset: 0x0046A29C
		// (set) Token: 0x0601181A RID: 71706 RVA: 0x00095D2B File Offset: 0x00093F2B
		public unsafe HashSet<IdentifiableType> discoveredSecretStyles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecretStyleDiscoveriesModel.NativeFieldInfoPtr_discoveredSecretStyles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecretStyleDiscoveriesModel.NativeFieldInfoPtr_discoveredSecretStyles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A5A RID: 23130
		// (get) Token: 0x0601181B RID: 71707 RVA: 0x0046C0CC File Offset: 0x0046A2CC
		// (set) Token: 0x0601181C RID: 71708 RVA: 0x00095D4A File Offset: 0x00093F4A
		public unsafe IdentifiableTypeGroup tarrTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecretStyleDiscoveriesModel.NativeFieldInfoPtr_tarrTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecretStyleDiscoveriesModel.NativeFieldInfoPtr_tarrTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B5EF RID: 46575
		private static readonly IntPtr NativeFieldInfoPtr_participant;

		// Token: 0x0400B5F0 RID: 46576
		private static readonly IntPtr NativeFieldInfoPtr_discoveredSecretStyles;

		// Token: 0x0400B5F1 RID: 46577
		private static readonly IntPtr NativeFieldInfoPtr_tarrTypeGroup;

		// Token: 0x0400B5F2 RID: 46578
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IdentifiableTypeGroup_0;

		// Token: 0x0400B5F3 RID: 46579
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0;

		// Token: 0x0400B5F4 RID: 46580
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B5F5 RID: 46581
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B5F6 RID: 46582
		private static readonly IntPtr NativeMethodInfoPtr_ResetDiscoveries_Public_Void_0;

		// Token: 0x0400B5F7 RID: 46583
		private static readonly IntPtr NativeMethodInfoPtr_Undiscover_Public_Void_SlimeDefinition_0;

		// Token: 0x0400B5F8 RID: 46584
		private static readonly IntPtr NativeMethodInfoPtr_Discover_Public_Boolean_SlimeDefinition_0;

		// Token: 0x0400B5F9 RID: 46585
		private static readonly IntPtr NativeMethodInfoPtr_IsDiscovered_Public_Boolean_SlimeDefinition_0;

		// Token: 0x0400B5FA RID: 46586
		private static readonly IntPtr NativeMethodInfoPtr_GetDiscovered_Public_List_1_IdentifiableType_0;

		// Token: 0x0400B5FB RID: 46587
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_IEnumerable_1_Int32_ILoadReferenceTranslation_0;

		// Token: 0x0400B5FC RID: 46588
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_SecretStyleDiscoveriesV01_ISaveReferenceTranslation_0;

		// Token: 0x0400B5FD RID: 46589
		private static readonly IntPtr NativeMethodInfoPtr_CanSecretStyleBeDiscovered_Private_Boolean_SlimeDefinition_0;

		// Token: 0x0200189E RID: 6302
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019CA1 RID: 105633 RVA: 0x000D75FB File Offset: 0x000D57FB
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<SecretStyleDiscoveriesModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SecretStyleDiscoveriesModel>.NativeClassPtr, "Participant");
				SecretStyleDiscoveriesModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_SecretStyleDiscoveriesModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesModel.Participant>.NativeClassPtr, 100697781);
				SecretStyleDiscoveriesModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_SecretStyleDiscoveriesModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesModel.Participant>.NativeClassPtr, 100697782);
			}

			// Token: 0x06019CA2 RID: 105634 RVA: 0x005FECE4 File Offset: 0x005FCEE4
			[CallerCount(0)]
			public unsafe virtual void InitModel(SecretStyleDiscoveriesModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SecretStyleDiscoveriesModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_SecretStyleDiscoveriesModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CA3 RID: 105635 RVA: 0x005FED34 File Offset: 0x005FCF34
			[CallerCount(0)]
			public unsafe virtual void SetModel(SecretStyleDiscoveriesModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SecretStyleDiscoveriesModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_SecretStyleDiscoveriesModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CA4 RID: 105636 RVA: 0x000D7639 File Offset: 0x000D5839
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A4B RID: 68171
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_SecretStyleDiscoveriesModel_0;

			// Token: 0x04010A4C RID: 68172
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_SecretStyleDiscoveriesModel_0;
		}
	}
}
