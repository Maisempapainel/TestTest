using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D43 RID: 3395
	public class SnareModel : GadgetModel
	{
		// Token: 0x06011884 RID: 71812 RVA: 0x0046D718 File Offset: 0x0046B918
		// Note: this type is marked as 'beforefieldinit'.
		static SnareModel()
		{
			Il2CppClassPointerStore<SnareModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "SnareModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SnareModel>.NativeClassPtr);
			SnareModel.NativeFieldInfoPtr_baitTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, "baitTypeId");
			SnareModel.NativeFieldInfoPtr_gordoTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, "gordoTypeId");
			SnareModel.NativeFieldInfoPtr_gordoEatenCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, "gordoEatenCount");
			SnareModel.NativeFieldInfoPtr_fashions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, "fashions");
			SnareModel.NativeFieldInfoPtr_gordoTargetCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, "gordoTargetCount");
			SnareModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, 100697834);
			SnareModel.NativeMethodInfoPtr_Push_Public_Void_Int32_Int32_Int32_List_1_Int32_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, 100697835);
			SnareModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Int32_byref_Int32_byref_Int32_byref_List_1_Int32_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, 100697836);
			SnareModel.NativeMethodInfoPtr_AddNewParticipants_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, 100697837);
			SnareModel.NativeMethodInfoPtr_HasSnaredGordo_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, 100697838);
			SnareModel.NativeMethodInfoPtr_IsBaited_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, 100697839);
			SnareModel.NativeMethodInfoPtr_SnareGordo_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, 100697840);
			SnareModel.NativeMethodInfoPtr_SnareGordo_Private_Void_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, 100697841);
			SnareModel.NativeMethodInfoPtr_GetGordoIdForBait_Private_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, 100697842);
		}

		// Token: 0x06011885 RID: 71813 RVA: 0x0046D860 File Offset: 0x0046BA60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352056, RefRangeEnd = 352057, XrefRangeStart = 352048, XrefRangeEnd = 352056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SnareModel(ActorId actorId, IdentifiableType identType, SceneGroup sceneGroup, Vector3 pos, bool isPrePlaced) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SnareModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrePlaced;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnareModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011886 RID: 71814 RVA: 0x0046D8E8 File Offset: 0x0046BAE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 352057, XrefRangeEnd = 352103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(int baitTypeId, int gordoTypeId, int gordoEatenCount, List<int> fashions, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref baitTypeId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gordoTypeId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gordoEatenCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fashions);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnareModel.NativeMethodInfoPtr_Push_Public_Void_Int32_Int32_Int32_List_1_Int32_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011887 RID: 71815 RVA: 0x0046D968 File Offset: 0x0046BB68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 352103, XrefRangeEnd = 352123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out int baitTypeId, out int gordoTypeId, out int gordoEatenCount, out List<int> fashions, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &baitTypeId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &gordoTypeId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &gordoEatenCount;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SnareModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Int32_byref_Int32_byref_Int32_byref_List_1_Int32_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			fashions = ((intPtr4 == 0) ? null : new List<int>(intPtr4));
		}

		// Token: 0x06011888 RID: 71816 RVA: 0x0046D9F8 File Offset: 0x0046BBF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352138, RefRangeEnd = 352139, XrefRangeStart = 352123, XrefRangeEnd = 352138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddNewParticipants(GameObject newObjectRoot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(newObjectRoot);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnareModel.NativeMethodInfoPtr_AddNewParticipants_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011889 RID: 71817 RVA: 0x0046DA3C File Offset: 0x0046BC3C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 352143, RefRangeEnd = 352146, XrefRangeStart = 352139, XrefRangeEnd = 352143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasSnaredGordo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnareModel.NativeMethodInfoPtr_HasSnaredGordo_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601188A RID: 71818 RVA: 0x0046DA78 File Offset: 0x0046BC78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352150, RefRangeEnd = 352151, XrefRangeStart = 352146, XrefRangeEnd = 352150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsBaited()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnareModel.NativeMethodInfoPtr_IsBaited_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601188B RID: 71819 RVA: 0x0046DAB4 File Offset: 0x0046BCB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352161, RefRangeEnd = 352162, XrefRangeStart = 352151, XrefRangeEnd = 352161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SnareGordo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnareModel.NativeMethodInfoPtr_SnareGordo_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601188C RID: 71820 RVA: 0x0046DAF0 File Offset: 0x0046BCF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352179, RefRangeEnd = 352180, XrefRangeStart = 352162, XrefRangeEnd = 352179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SnareGordo(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnareModel.NativeMethodInfoPtr_SnareGordo_Private_Void_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601188D RID: 71821 RVA: 0x0046DB34 File Offset: 0x0046BD34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352341, RefRangeEnd = 352342, XrefRangeStart = 352180, XrefRangeEnd = 352341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentifiableType GetGordoIdForBait()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnareModel.NativeMethodInfoPtr_GetGordoIdForBait_Private_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
		}

		// Token: 0x0601188E RID: 71822 RVA: 0x000960BB File Offset: 0x000942BB
		public SnareModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A7C RID: 23164
		// (get) Token: 0x0601188F RID: 71823 RVA: 0x0046DB74 File Offset: 0x0046BD74
		// (set) Token: 0x06011890 RID: 71824 RVA: 0x000960C4 File Offset: 0x000942C4
		public unsafe IdentifiableType baitTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnareModel.NativeFieldInfoPtr_baitTypeId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnareModel.NativeFieldInfoPtr_baitTypeId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A7D RID: 23165
		// (get) Token: 0x06011891 RID: 71825 RVA: 0x0046DBA4 File Offset: 0x0046BDA4
		// (set) Token: 0x06011892 RID: 71826 RVA: 0x000960E3 File Offset: 0x000942E3
		public unsafe IdentifiableType gordoTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnareModel.NativeFieldInfoPtr_gordoTypeId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnareModel.NativeFieldInfoPtr_gordoTypeId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A7E RID: 23166
		// (get) Token: 0x06011893 RID: 71827 RVA: 0x0046DBD4 File Offset: 0x0046BDD4
		// (set) Token: 0x06011894 RID: 71828 RVA: 0x00096102 File Offset: 0x00094302
		public unsafe int gordoEatenCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnareModel.NativeFieldInfoPtr_gordoEatenCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnareModel.NativeFieldInfoPtr_gordoEatenCount)) = value;
			}
		}

		// Token: 0x17005A7F RID: 23167
		// (get) Token: 0x06011895 RID: 71829 RVA: 0x0046DBFC File Offset: 0x0046BDFC
		// (set) Token: 0x06011896 RID: 71830 RVA: 0x0009611D File Offset: 0x0009431D
		public unsafe List<IdentifiableType> fashions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnareModel.NativeFieldInfoPtr_fashions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnareModel.NativeFieldInfoPtr_fashions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A80 RID: 23168
		// (get) Token: 0x06011897 RID: 71831 RVA: 0x0046DC2C File Offset: 0x0046BE2C
		// (set) Token: 0x06011898 RID: 71832 RVA: 0x0009613C File Offset: 0x0009433C
		public unsafe int gordoTargetCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnareModel.NativeFieldInfoPtr_gordoTargetCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnareModel.NativeFieldInfoPtr_gordoTargetCount)) = value;
			}
		}

		// Token: 0x0400B63E RID: 46654
		private static readonly IntPtr NativeFieldInfoPtr_baitTypeId;

		// Token: 0x0400B63F RID: 46655
		private static readonly IntPtr NativeFieldInfoPtr_gordoTypeId;

		// Token: 0x0400B640 RID: 46656
		private static readonly IntPtr NativeFieldInfoPtr_gordoEatenCount;

		// Token: 0x0400B641 RID: 46657
		private static readonly IntPtr NativeFieldInfoPtr_fashions;

		// Token: 0x0400B642 RID: 46658
		private static readonly IntPtr NativeFieldInfoPtr_gordoTargetCount;

		// Token: 0x0400B643 RID: 46659
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0;

		// Token: 0x0400B644 RID: 46660
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Int32_Int32_Int32_List_1_Int32_ILoadReferenceTranslation_0;

		// Token: 0x0400B645 RID: 46661
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Int32_byref_Int32_byref_Int32_byref_List_1_Int32_ISaveReferenceTranslation_0;

		// Token: 0x0400B646 RID: 46662
		private static readonly IntPtr NativeMethodInfoPtr_AddNewParticipants_Public_Void_GameObject_0;

		// Token: 0x0400B647 RID: 46663
		private static readonly IntPtr NativeMethodInfoPtr_HasSnaredGordo_Public_Boolean_0;

		// Token: 0x0400B648 RID: 46664
		private static readonly IntPtr NativeMethodInfoPtr_IsBaited_Public_Boolean_0;

		// Token: 0x0400B649 RID: 46665
		private static readonly IntPtr NativeMethodInfoPtr_SnareGordo_Public_Boolean_0;

		// Token: 0x0400B64A RID: 46666
		private static readonly IntPtr NativeMethodInfoPtr_SnareGordo_Private_Void_IdentifiableType_0;

		// Token: 0x0400B64B RID: 46667
		private static readonly IntPtr NativeMethodInfoPtr_GetGordoIdForBait_Private_IdentifiableType_0;

		// Token: 0x020018A3 RID: 6307
		public new class Participant : Il2CppObjectBase
		{
			// Token: 0x06019CCB RID: 105675 RVA: 0x000D7764 File Offset: 0x000D5964
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<SnareModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, "Participant");
				SnareModel.Participant.NativeMethodInfoPtr_SetSnaredGordo_Public_Abstract_Virtual_New_Void_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnareModel.Participant>.NativeClassPtr, 100697843);
			}

			// Token: 0x06019CCC RID: 105676 RVA: 0x005FF404 File Offset: 0x005FD604
			[CallerCount(0)]
			public unsafe virtual void SetSnaredGordo(IdentifiableType gordoType)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(gordoType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SnareModel.Participant.NativeMethodInfoPtr_SetSnaredGordo_Public_Abstract_Virtual_New_Void_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CCD RID: 105677 RVA: 0x000D778E File Offset: 0x000D598E
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A61 RID: 68193
			private static readonly IntPtr NativeMethodInfoPtr_SetSnaredGordo_Public_Abstract_Virtual_New_Void_IdentifiableType_0;
		}

		// Token: 0x020018A4 RID: 6308
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.SnareModel+<>c")]
		[Serializable]
		public new sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019CCE RID: 105678 RVA: 0x005FF454 File Offset: 0x005FD654
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<SnareModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SnareModel.__c>.NativeClassPtr);
				SnareModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnareModel.__c>.NativeClassPtr, "<>9");
				SnareModel.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnareModel.__c>.NativeClassPtr, "<>9__7_1");
				SnareModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnareModel.__c>.NativeClassPtr, 100697845);
				SnareModel.__c.NativeMethodInfoPtr__Push_b__7_1_Internal_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnareModel.__c>.NativeClassPtr, 100697846);
			}

			// Token: 0x06019CCF RID: 105679 RVA: 0x005FF4D0 File Offset: 0x005FD6D0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SnareModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnareModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CD0 RID: 105680 RVA: 0x005FF50C File Offset: 0x005FD70C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 352040, XrefRangeEnd = 352044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _Push_b__7_1(IdentifiableType f)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnareModel.__c.NativeMethodInfoPtr__Push_b__7_1_Internal_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019CD1 RID: 105681 RVA: 0x000D7797 File Offset: 0x000D5997
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008345 RID: 33605
			// (get) Token: 0x06019CD2 RID: 105682 RVA: 0x005FF55C File Offset: 0x005FD75C
			// (set) Token: 0x06019CD3 RID: 105683 RVA: 0x000D77A0 File Offset: 0x000D59A0
			public unsafe static SnareModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SnareModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SnareModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SnareModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008346 RID: 33606
			// (get) Token: 0x06019CD4 RID: 105684 RVA: 0x005FF584 File Offset: 0x005FD784
			// (set) Token: 0x06019CD5 RID: 105685 RVA: 0x000D77B2 File Offset: 0x000D59B2
			public unsafe static Func<IdentifiableType, bool> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SnareModel.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IdentifiableType, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SnareModel.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010A62 RID: 68194
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010A63 RID: 68195
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x04010A64 RID: 68196
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010A65 RID: 68197
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__7_1_Internal_Boolean_IdentifiableType_0;
		}

		// Token: 0x020018A5 RID: 6309
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.SnareModel+<>c__DisplayClass7_0")]
		public sealed class __c__DisplayClass7_0 : Il2CppSystem.Object
		{
			// Token: 0x06019CD6 RID: 105686 RVA: 0x005FF5AC File Offset: 0x005FD7AC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass7_0()
			{
				Il2CppClassPointerStore<SnareModel.__c__DisplayClass7_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SnareModel>.NativeClassPtr, "<>c__DisplayClass7_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SnareModel.__c__DisplayClass7_0>.NativeClassPtr);
				SnareModel.__c__DisplayClass7_0.NativeFieldInfoPtr_lookups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnareModel.__c__DisplayClass7_0>.NativeClassPtr, "lookups");
				SnareModel.__c__DisplayClass7_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnareModel.__c__DisplayClass7_0>.NativeClassPtr, 100697847);
				SnareModel.__c__DisplayClass7_0.NativeMethodInfoPtr__Push_b__0_Internal_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnareModel.__c__DisplayClass7_0>.NativeClassPtr, 100697848);
			}

			// Token: 0x06019CD7 RID: 105687 RVA: 0x005FF614 File Offset: 0x005FD814
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass7_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SnareModel.__c__DisplayClass7_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnareModel.__c__DisplayClass7_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CD8 RID: 105688 RVA: 0x005FF650 File Offset: 0x005FD850
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 352044, XrefRangeEnd = 352048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IdentifiableType _Push_b__0(int fashionId)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref fashionId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnareModel.__c__DisplayClass7_0.NativeMethodInfoPtr__Push_b__0_Internal_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
			}

			// Token: 0x06019CD9 RID: 105689 RVA: 0x000D77C4 File Offset: 0x000D59C4
			public __c__DisplayClass7_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008347 RID: 33607
			// (get) Token: 0x06019CDA RID: 105690 RVA: 0x005FF69C File Offset: 0x005FD89C
			// (set) Token: 0x06019CDB RID: 105691 RVA: 0x000D77CD File Offset: 0x000D59CD
			public unsafe ILoadReferenceTranslation lookups
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnareModel.__c__DisplayClass7_0.NativeFieldInfoPtr_lookups);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILoadReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnareModel.__c__DisplayClass7_0.NativeFieldInfoPtr_lookups), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010A66 RID: 68198
			private static readonly IntPtr NativeFieldInfoPtr_lookups;

			// Token: 0x04010A67 RID: 68199
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010A68 RID: 68200
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__0_Internal_IdentifiableType_Int32_0;
		}
	}
}
