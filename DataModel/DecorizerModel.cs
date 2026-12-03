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
	// Token: 0x02000D0E RID: 3342
	public class DecorizerModel : Object
	{
		// Token: 0x0601131F RID: 70431 RVA: 0x00457DDC File Offset: 0x00455FDC
		// Note: this type is marked as 'beforefieldinit'.
		static DecorizerModel()
		{
			Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "DecorizerModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr);
			DecorizerModel.NativeFieldInfoPtr_decorizerGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, "decorizerGroup");
			DecorizerModel.NativeFieldInfoPtr_participants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, "participants");
			DecorizerModel.NativeFieldInfoPtr_contents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, "contents");
			DecorizerModel.NativeFieldInfoPtr_settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, "settings");
			DecorizerModel.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, 100696938);
			DecorizerModel.NativeMethodInfoPtr_AddParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, 100696939);
			DecorizerModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, 100696940);
			DecorizerModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, 100696941);
			DecorizerModel.NativeMethodInfoPtr_Add_Public_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, 100696942);
			DecorizerModel.NativeMethodInfoPtr_Remove_Public_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, 100696943);
			DecorizerModel.NativeMethodInfoPtr_GetCount_Public_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, 100696944);
			DecorizerModel.NativeMethodInfoPtr_GetSettings_Public_Settings_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, 100696945);
			DecorizerModel.NativeMethodInfoPtr_Push_Public_Void_DecorizerV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, 100696946);
			DecorizerModel.NativeMethodInfoPtr_Pull_Public_Void_byref_DecorizerV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, 100696947);
			DecorizerModel.NativeMethodInfoPtr__Init_b__5_0_Private_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, 100696948);
			DecorizerModel.NativeMethodInfoPtr__NotifyParticipants_b__6_0_Private_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, 100696949);
		}

		// Token: 0x06011320 RID: 70432 RVA: 0x00457F4C File Offset: 0x0045614C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343729, XrefRangeEnd = 343756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecorizerModel(IdentifiableTypeGroup decorizerGroup) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(decorizerGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011321 RID: 70433 RVA: 0x00457F98 File Offset: 0x00456198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343756, XrefRangeEnd = 343762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddParticipant(DecorizerModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.NativeMethodInfoPtr_AddParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011322 RID: 70434 RVA: 0x00457FDC File Offset: 0x004561DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 343772, RefRangeEnd = 343773, XrefRangeStart = 343762, XrefRangeEnd = 343772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011323 RID: 70435 RVA: 0x00458010 File Offset: 0x00456210
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 343783, RefRangeEnd = 343784, XrefRangeStart = 343773, XrefRangeEnd = 343783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011324 RID: 70436 RVA: 0x00458044 File Offset: 0x00456244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343784, XrefRangeEnd = 343786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Add(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.NativeMethodInfoPtr_Add_Public_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011325 RID: 70437 RVA: 0x00458094 File Offset: 0x00456294
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343786, XrefRangeEnd = 343798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Remove(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.NativeMethodInfoPtr_Remove_Public_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011326 RID: 70438 RVA: 0x004580E4 File Offset: 0x004562E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343798, XrefRangeEnd = 343802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCount(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.NativeMethodInfoPtr_GetCount_Public_Int32_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011327 RID: 70439 RVA: 0x00458134 File Offset: 0x00456334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343802, XrefRangeEnd = 343816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecorizerModel.Settings GetSettings(string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.NativeMethodInfoPtr_GetSettings_Public_Settings_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DecorizerModel.Settings>(intPtr3) : null;
		}

		// Token: 0x06011328 RID: 70440 RVA: 0x00458184 File Offset: 0x00456384
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 343867, RefRangeEnd = 343868, XrefRangeStart = 343816, XrefRangeEnd = 343867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(DecorizerV01 persistence, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.NativeMethodInfoPtr_Push_Public_Void_DecorizerV01_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011329 RID: 70441 RVA: 0x004581D8 File Offset: 0x004563D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 343927, RefRangeEnd = 343928, XrefRangeStart = 343868, XrefRangeEnd = 343927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out DecorizerV01 persistence, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.NativeMethodInfoPtr_Pull_Public_Void_byref_DecorizerV01_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			persistence = ((intPtr4 == 0) ? null : new DecorizerV01(intPtr4));
		}

		// Token: 0x0601132A RID: 70442 RVA: 0x0045823C File Offset: 0x0045643C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343928, XrefRangeEnd = 343932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _Init_b__5_0(DecorizerModel.Participant p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.NativeMethodInfoPtr__Init_b__5_0_Private_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601132B RID: 70443 RVA: 0x00458280 File Offset: 0x00456480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343932, XrefRangeEnd = 343936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _NotifyParticipants_b__6_0(DecorizerModel.Participant p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.NativeMethodInfoPtr__NotifyParticipants_b__6_0_Private_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601132C RID: 70444 RVA: 0x00093C2C File Offset: 0x00091E2C
		public DecorizerModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700591F RID: 22815
		// (get) Token: 0x0601132D RID: 70445 RVA: 0x004582C4 File Offset: 0x004564C4
		// (set) Token: 0x0601132E RID: 70446 RVA: 0x00093C35 File Offset: 0x00091E35
		public unsafe IdentifiableTypeGroup decorizerGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerModel.NativeFieldInfoPtr_decorizerGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerModel.NativeFieldInfoPtr_decorizerGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005920 RID: 22816
		// (get) Token: 0x0601132F RID: 70447 RVA: 0x004582F4 File Offset: 0x004564F4
		// (set) Token: 0x06011330 RID: 70448 RVA: 0x00093C54 File Offset: 0x00091E54
		public unsafe List<DecorizerModel.Participant> participants
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerModel.NativeFieldInfoPtr_participants);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DecorizerModel.Participant>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerModel.NativeFieldInfoPtr_participants), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005921 RID: 22817
		// (get) Token: 0x06011331 RID: 70449 RVA: 0x00458324 File Offset: 0x00456524
		// (set) Token: 0x06011332 RID: 70450 RVA: 0x00093C73 File Offset: 0x00091E73
		public unsafe ReferenceCount<IdentifiableType> contents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerModel.NativeFieldInfoPtr_contents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReferenceCount<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerModel.NativeFieldInfoPtr_contents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005922 RID: 22818
		// (get) Token: 0x06011333 RID: 70451 RVA: 0x00458354 File Offset: 0x00456554
		// (set) Token: 0x06011334 RID: 70452 RVA: 0x00093C92 File Offset: 0x00091E92
		public unsafe Dictionary<string, DecorizerModel.Settings> settings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerModel.NativeFieldInfoPtr_settings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, DecorizerModel.Settings>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerModel.NativeFieldInfoPtr_settings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B270 RID: 45680
		private static readonly IntPtr NativeFieldInfoPtr_decorizerGroup;

		// Token: 0x0400B271 RID: 45681
		private static readonly IntPtr NativeFieldInfoPtr_participants;

		// Token: 0x0400B272 RID: 45682
		private static readonly IntPtr NativeFieldInfoPtr_contents;

		// Token: 0x0400B273 RID: 45683
		private static readonly IntPtr NativeFieldInfoPtr_settings;

		// Token: 0x0400B274 RID: 45684
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IdentifiableTypeGroup_0;

		// Token: 0x0400B275 RID: 45685
		private static readonly IntPtr NativeMethodInfoPtr_AddParticipant_Public_Void_Participant_0;

		// Token: 0x0400B276 RID: 45686
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B277 RID: 45687
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B278 RID: 45688
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Boolean_IdentifiableType_0;

		// Token: 0x0400B279 RID: 45689
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Boolean_IdentifiableType_0;

		// Token: 0x0400B27A RID: 45690
		private static readonly IntPtr NativeMethodInfoPtr_GetCount_Public_Int32_IdentifiableType_0;

		// Token: 0x0400B27B RID: 45691
		private static readonly IntPtr NativeMethodInfoPtr_GetSettings_Public_Settings_String_0;

		// Token: 0x0400B27C RID: 45692
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_DecorizerV01_ILoadReferenceTranslation_0;

		// Token: 0x0400B27D RID: 45693
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_DecorizerV01_ISaveReferenceTranslation_0;

		// Token: 0x0400B27E RID: 45694
		private static readonly IntPtr NativeMethodInfoPtr__Init_b__5_0_Private_Void_Participant_0;

		// Token: 0x0400B27F RID: 45695
		private static readonly IntPtr NativeMethodInfoPtr__NotifyParticipants_b__6_0_Private_Void_Participant_0;

		// Token: 0x02001857 RID: 6231
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019A91 RID: 105105 RVA: 0x005F87A0 File Offset: 0x005F69A0
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<DecorizerModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, "Participant");
				DecorizerModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_DecorizerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel.Participant>.NativeClassPtr, 100696950);
				DecorizerModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_DecorizerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel.Participant>.NativeClassPtr, 100696951);
				DecorizerModel.Participant.NativeMethodInfoPtr_OnDecorizerRemoved_Public_Abstract_Virtual_New_Void_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel.Participant>.NativeClassPtr, 100696952);
			}

			// Token: 0x06019A92 RID: 105106 RVA: 0x005F8800 File Offset: 0x005F6A00
			[CallerCount(0)]
			public unsafe virtual void InitModel(DecorizerModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecorizerModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_DecorizerModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A93 RID: 105107 RVA: 0x005F8850 File Offset: 0x005F6A50
			[CallerCount(0)]
			public unsafe virtual void SetModel(DecorizerModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecorizerModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_DecorizerModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A94 RID: 105108 RVA: 0x005F88A0 File Offset: 0x005F6AA0
			[CallerCount(0)]
			public unsafe virtual void OnDecorizerRemoved(IdentifiableType id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecorizerModel.Participant.NativeMethodInfoPtr_OnDecorizerRemoved_Public_Abstract_Virtual_New_Void_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A95 RID: 105109 RVA: 0x000D6621 File Offset: 0x000D4821
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0401092D RID: 67885
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_DecorizerModel_0;

			// Token: 0x0401092E RID: 67886
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_DecorizerModel_0;

			// Token: 0x0401092F RID: 67887
			private static readonly IntPtr NativeMethodInfoPtr_OnDecorizerRemoved_Public_Abstract_Virtual_New_Void_IdentifiableType_0;
		}

		// Token: 0x02001858 RID: 6232
		public class Settings : Object
		{
			// Token: 0x06019A96 RID: 105110 RVA: 0x005F88F0 File Offset: 0x005F6AF0
			// Note: this type is marked as 'beforefieldinit'.
			static Settings()
			{
				Il2CppClassPointerStore<DecorizerModel.Settings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, "Settings");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecorizerModel.Settings>.NativeClassPtr);
				DecorizerModel.Settings.NativeFieldInfoPtr_selected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerModel.Settings>.NativeClassPtr, "selected");
				DecorizerModel.Settings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel.Settings>.NativeClassPtr, 100696953);
			}

			// Token: 0x06019A97 RID: 105111 RVA: 0x005F8944 File Offset: 0x005F6B44
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Settings() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecorizerModel.Settings>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.Settings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A98 RID: 105112 RVA: 0x000D662A File Offset: 0x000D482A
			public Settings(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082DD RID: 33501
			// (get) Token: 0x06019A99 RID: 105113 RVA: 0x005F8980 File Offset: 0x005F6B80
			// (set) Token: 0x06019A9A RID: 105114 RVA: 0x000D6633 File Offset: 0x000D4833
			public unsafe IdentifiableType selected
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerModel.Settings.NativeFieldInfoPtr_selected);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerModel.Settings.NativeFieldInfoPtr_selected), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010930 RID: 67888
			private static readonly IntPtr NativeFieldInfoPtr_selected;

			// Token: 0x04010931 RID: 67889
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02001859 RID: 6233
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.DecorizerModel+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019A9B RID: 105115 RVA: 0x005F89B0 File Offset: 0x005F6BB0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DecorizerModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecorizerModel.__c>.NativeClassPtr);
				DecorizerModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerModel.__c>.NativeClassPtr, "<>9");
				DecorizerModel.__c.NativeFieldInfoPtr___9__14_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerModel.__c>.NativeClassPtr, "<>9__14_1");
				DecorizerModel.__c.NativeFieldInfoPtr___9__15_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerModel.__c>.NativeClassPtr, "<>9__15_1");
				DecorizerModel.__c.NativeFieldInfoPtr___9__15_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerModel.__c>.NativeClassPtr, "<>9__15_2");
				DecorizerModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel.__c>.NativeClassPtr, 100696955);
				DecorizerModel.__c.NativeMethodInfoPtr__Push_b__14_1_Internal_String_KeyValuePair_2_String_DecorizerSettingsV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel.__c>.NativeClassPtr, 100696956);
				DecorizerModel.__c.NativeMethodInfoPtr__Pull_b__15_1_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel.__c>.NativeClassPtr, 100696957);
				DecorizerModel.__c.NativeMethodInfoPtr__Pull_b__15_2_Internal_String_KeyValuePair_2_String_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel.__c>.NativeClassPtr, 100696958);
			}

			// Token: 0x06019A9C RID: 105116 RVA: 0x005F8A7C File Offset: 0x005F6C7C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecorizerModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A9D RID: 105117 RVA: 0x005F8AB8 File Offset: 0x005F6CB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343621, XrefRangeEnd = 343622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _Push_b__14_1(KeyValuePair<string, DecorizerSettingsV01> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.__c.NativeMethodInfoPtr__Push_b__14_1_Internal_String_KeyValuePair_2_String_DecorizerSettingsV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06019A9E RID: 105118 RVA: 0x005F8B08 File Offset: 0x005F6D08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343622, XrefRangeEnd = 343623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Pull_b__15_1(KeyValuePair<IdentifiableType, int> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.__c.NativeMethodInfoPtr__Pull_b__15_1_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019A9F RID: 105119 RVA: 0x005F8B5C File Offset: 0x005F6D5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343623, XrefRangeEnd = 343624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _Pull_b__15_2(KeyValuePair<string, DecorizerModel.Settings> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.__c.NativeMethodInfoPtr__Pull_b__15_2_Internal_String_KeyValuePair_2_String_Settings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06019AA0 RID: 105120 RVA: 0x000D6652 File Offset: 0x000D4852
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082DE RID: 33502
			// (get) Token: 0x06019AA1 RID: 105121 RVA: 0x005F8BAC File Offset: 0x005F6DAC
			// (set) Token: 0x06019AA2 RID: 105122 RVA: 0x000D665B File Offset: 0x000D485B
			public unsafe static DecorizerModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecorizerModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecorizerModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecorizerModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082DF RID: 33503
			// (get) Token: 0x06019AA3 RID: 105123 RVA: 0x005F8BD4 File Offset: 0x005F6DD4
			// (set) Token: 0x06019AA4 RID: 105124 RVA: 0x000D666D File Offset: 0x000D486D
			public unsafe static Func<KeyValuePair<string, DecorizerSettingsV01>, string> __9__14_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecorizerModel.__c.NativeFieldInfoPtr___9__14_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, DecorizerSettingsV01>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecorizerModel.__c.NativeFieldInfoPtr___9__14_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082E0 RID: 33504
			// (get) Token: 0x06019AA5 RID: 105125 RVA: 0x005F8BFC File Offset: 0x005F6DFC
			// (set) Token: 0x06019AA6 RID: 105126 RVA: 0x000D667F File Offset: 0x000D487F
			public unsafe static Func<KeyValuePair<IdentifiableType, int>, int> __9__15_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecorizerModel.__c.NativeFieldInfoPtr___9__15_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, int>, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecorizerModel.__c.NativeFieldInfoPtr___9__15_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082E1 RID: 33505
			// (get) Token: 0x06019AA7 RID: 105127 RVA: 0x005F8C24 File Offset: 0x005F6E24
			// (set) Token: 0x06019AA8 RID: 105128 RVA: 0x000D6691 File Offset: 0x000D4891
			public unsafe static Func<KeyValuePair<string, DecorizerModel.Settings>, string> __9__15_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecorizerModel.__c.NativeFieldInfoPtr___9__15_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, DecorizerModel.Settings>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecorizerModel.__c.NativeFieldInfoPtr___9__15_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010932 RID: 67890
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010933 RID: 67891
			private static readonly IntPtr NativeFieldInfoPtr___9__14_1;

			// Token: 0x04010934 RID: 67892
			private static readonly IntPtr NativeFieldInfoPtr___9__15_1;

			// Token: 0x04010935 RID: 67893
			private static readonly IntPtr NativeFieldInfoPtr___9__15_2;

			// Token: 0x04010936 RID: 67894
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010937 RID: 67895
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__14_1_Internal_String_KeyValuePair_2_String_DecorizerSettingsV01_0;

			// Token: 0x04010938 RID: 67896
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__15_1_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0;

			// Token: 0x04010939 RID: 67897
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__15_2_Internal_String_KeyValuePair_2_String_Settings_0;
		}

		// Token: 0x0200185A RID: 6234
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.DecorizerModel+<>c__DisplayClass14_0")]
		public sealed class __c__DisplayClass14_0 : Object
		{
			// Token: 0x06019AA9 RID: 105129 RVA: 0x005F8C4C File Offset: 0x005F6E4C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass14_0()
			{
				Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass14_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, "<>c__DisplayClass14_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass14_0>.NativeClassPtr);
				DecorizerModel.__c__DisplayClass14_0.NativeFieldInfoPtr_lookups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass14_0>.NativeClassPtr, "lookups");
				DecorizerModel.__c__DisplayClass14_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass14_0>.NativeClassPtr, 100696959);
				DecorizerModel.__c__DisplayClass14_0.NativeMethodInfoPtr__Push_b__0_Internal_KeyValuePair_2_IdentifiableType_Int32_KeyValuePair_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass14_0>.NativeClassPtr, 100696960);
				DecorizerModel.__c__DisplayClass14_0.NativeMethodInfoPtr__Push_b__2_Internal_Settings_KeyValuePair_2_String_DecorizerSettingsV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass14_0>.NativeClassPtr, 100696961);
			}

			// Token: 0x06019AAA RID: 105130 RVA: 0x005F8CC8 File Offset: 0x005F6EC8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass14_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass14_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.__c__DisplayClass14_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AAB RID: 105131 RVA: 0x005F8D04 File Offset: 0x005F6F04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343624, XrefRangeEnd = 343632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe KeyValuePair<IdentifiableType, int> _Push_b__0(KeyValuePair<int, int> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.__c__DisplayClass14_0.NativeMethodInfoPtr__Push_b__0_Internal_KeyValuePair_2_IdentifiableType_Int32_KeyValuePair_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new KeyValuePair<IdentifiableType, int>(pointer);
			}

			// Token: 0x06019AAC RID: 105132 RVA: 0x005F8D54 File Offset: 0x005F6F54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343632, XrefRangeEnd = 343641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DecorizerModel.Settings _Push_b__2(KeyValuePair<string, DecorizerSettingsV01> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.__c__DisplayClass14_0.NativeMethodInfoPtr__Push_b__2_Internal_Settings_KeyValuePair_2_String_DecorizerSettingsV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DecorizerModel.Settings>(intPtr3) : null;
			}

			// Token: 0x06019AAD RID: 105133 RVA: 0x000D66A3 File Offset: 0x000D48A3
			public __c__DisplayClass14_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082E2 RID: 33506
			// (get) Token: 0x06019AAE RID: 105134 RVA: 0x005F8DAC File Offset: 0x005F6FAC
			// (set) Token: 0x06019AAF RID: 105135 RVA: 0x000D66AC File Offset: 0x000D48AC
			public unsafe ILoadReferenceTranslation lookups
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerModel.__c__DisplayClass14_0.NativeFieldInfoPtr_lookups);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILoadReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerModel.__c__DisplayClass14_0.NativeFieldInfoPtr_lookups), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401093A RID: 67898
			private static readonly IntPtr NativeFieldInfoPtr_lookups;

			// Token: 0x0401093B RID: 67899
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401093C RID: 67900
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__0_Internal_KeyValuePair_2_IdentifiableType_Int32_KeyValuePair_2_Int32_Int32_0;

			// Token: 0x0401093D RID: 67901
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__2_Internal_Settings_KeyValuePair_2_String_DecorizerSettingsV01_0;
		}

		// Token: 0x0200185B RID: 6235
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.DecorizerModel+<>c__DisplayClass15_0")]
		public sealed class __c__DisplayClass15_0 : Object
		{
			// Token: 0x06019AB0 RID: 105136 RVA: 0x005F8DDC File Offset: 0x005F6FDC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass15_0()
			{
				Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass15_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, "<>c__DisplayClass15_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass15_0>.NativeClassPtr);
				DecorizerModel.__c__DisplayClass15_0.NativeFieldInfoPtr_lookups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass15_0>.NativeClassPtr, "lookups");
				DecorizerModel.__c__DisplayClass15_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass15_0>.NativeClassPtr, 100696962);
				DecorizerModel.__c__DisplayClass15_0.NativeMethodInfoPtr__Pull_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass15_0>.NativeClassPtr, 100696963);
				DecorizerModel.__c__DisplayClass15_0.NativeMethodInfoPtr__Pull_b__3_Internal_DecorizerSettingsV01_KeyValuePair_2_String_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass15_0>.NativeClassPtr, 100696964);
			}

			// Token: 0x06019AB1 RID: 105137 RVA: 0x005F8E58 File Offset: 0x005F7058
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass15_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass15_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.__c__DisplayClass15_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AB2 RID: 105138 RVA: 0x005F8E94 File Offset: 0x005F7094
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343641, XrefRangeEnd = 343646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Pull_b__0(KeyValuePair<IdentifiableType, int> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.__c__DisplayClass15_0.NativeMethodInfoPtr__Pull_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019AB3 RID: 105139 RVA: 0x005F8EE8 File Offset: 0x005F70E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343646, XrefRangeEnd = 343654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DecorizerSettingsV01 _Pull_b__3(KeyValuePair<string, DecorizerModel.Settings> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.__c__DisplayClass15_0.NativeMethodInfoPtr__Pull_b__3_Internal_DecorizerSettingsV01_KeyValuePair_2_String_Settings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DecorizerSettingsV01>(intPtr3) : null;
			}

			// Token: 0x06019AB4 RID: 105140 RVA: 0x000D66CB File Offset: 0x000D48CB
			public __c__DisplayClass15_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082E3 RID: 33507
			// (get) Token: 0x06019AB5 RID: 105141 RVA: 0x005F8F40 File Offset: 0x005F7140
			// (set) Token: 0x06019AB6 RID: 105142 RVA: 0x000D66D4 File Offset: 0x000D48D4
			public unsafe ISaveReferenceTranslation lookups
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerModel.__c__DisplayClass15_0.NativeFieldInfoPtr_lookups);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISaveReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerModel.__c__DisplayClass15_0.NativeFieldInfoPtr_lookups), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401093E RID: 67902
			private static readonly IntPtr NativeFieldInfoPtr_lookups;

			// Token: 0x0401093F RID: 67903
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010940 RID: 67904
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0;

			// Token: 0x04010941 RID: 67905
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__3_Internal_DecorizerSettingsV01_KeyValuePair_2_String_Settings_0;
		}

		// Token: 0x0200185C RID: 6236
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.DecorizerModel+<>c__DisplayClass9_0")]
		public sealed class __c__DisplayClass9_0 : Object
		{
			// Token: 0x06019AB7 RID: 105143 RVA: 0x005F8F70 File Offset: 0x005F7170
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass9_0()
			{
				Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass9_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecorizerModel>.NativeClassPtr, "<>c__DisplayClass9_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass9_0>.NativeClassPtr);
				DecorizerModel.__c__DisplayClass9_0.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass9_0>.NativeClassPtr, "id");
				DecorizerModel.__c__DisplayClass9_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass9_0>.NativeClassPtr, 100696965);
				DecorizerModel.__c__DisplayClass9_0.NativeMethodInfoPtr__Remove_b__0_Internal_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass9_0>.NativeClassPtr, 100696966);
			}

			// Token: 0x06019AB8 RID: 105144 RVA: 0x005F8FD8 File Offset: 0x005F71D8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass9_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecorizerModel.__c__DisplayClass9_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.__c__DisplayClass9_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AB9 RID: 105145 RVA: 0x005F9014 File Offset: 0x005F7214
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343654, XrefRangeEnd = 343729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Remove_b__0(DecorizerModel.Participant p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerModel.__c__DisplayClass9_0.NativeMethodInfoPtr__Remove_b__0_Internal_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019ABA RID: 105146 RVA: 0x000D66F3 File Offset: 0x000D48F3
			public __c__DisplayClass9_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082E4 RID: 33508
			// (get) Token: 0x06019ABB RID: 105147 RVA: 0x005F9058 File Offset: 0x005F7258
			// (set) Token: 0x06019ABC RID: 105148 RVA: 0x000D66FC File Offset: 0x000D48FC
			public unsafe IdentifiableType id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerModel.__c__DisplayClass9_0.NativeFieldInfoPtr_id);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerModel.__c__DisplayClass9_0.NativeFieldInfoPtr_id), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010942 RID: 67906
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x04010943 RID: 67907
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010944 RID: 67908
			private static readonly IntPtr NativeMethodInfoPtr__Remove_b__0_Internal_Void_Participant_0;
		}
	}
}
