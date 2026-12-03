using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2Cpp
{
	// Token: 0x0200009A RID: 154
	public class IdentifiableTypeGroupRuntimeObject : Object
	{
		// Token: 0x06000E9B RID: 3739 RVA: 0x0010C55C File Offset: 0x0010A75C
		// Note: this type is marked as 'beforefieldinit'.
		static IdentifiableTypeGroupRuntimeObject()
		{
			Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "IdentifiableTypeGroupRuntimeObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr);
			IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr_MemberAdded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, "MemberAdded");
			IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr_MembersCleared = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, "MembersCleared");
			IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr__memberTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, "_memberTypes");
			IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr__memberGroups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, "_memberGroups");
			IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr__allowedCategories = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, "_allowedCategories");
			IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr__memberIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, "_memberIndices");
			IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_add_MemberAdded_Public_add_Void_Action_2_IdentifiableTypeGroupRuntimeObject_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, 100664972);
			IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_remove_MemberAdded_Public_rem_Void_Action_2_IdentifiableTypeGroupRuntimeObject_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, 100664973);
			IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_add_MembersCleared_Public_add_Void_Action_1_IdentifiableTypeGroupRuntimeObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, 100664974);
			IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_remove_MembersCleared_Public_rem_Void_Action_1_IdentifiableTypeGroupRuntimeObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, 100664975);
			IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, 100664976);
			IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, 100664977);
			IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_MakeDynamic_Public_Static_IdentifiableTypeGroupRuntimeObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, 100664978);
			IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_IsMember_Public_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, 100664979);
			IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_CountAllMembers_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, 100664980);
			IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_FindMemberIndex_Public_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, 100664981);
			IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_GetAllMembers_Public_IEnumerable_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, 100664982);
			IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_AddMember_Public_Void_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, 100664983);
			IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_ClearMembers_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, 100664984);
			IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_AddMemberByCategory_Public_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, 100664985);
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x0010C71C File Offset: 0x0010A91C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48250, XrefRangeEnd = 48255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_MemberAdded(Action<IdentifiableTypeGroupRuntimeObject, IdentifiableType> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_add_MemberAdded_Public_add_Void_Action_2_IdentifiableTypeGroupRuntimeObject_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x0010C760 File Offset: 0x0010A960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48255, XrefRangeEnd = 48260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_MemberAdded(Action<IdentifiableTypeGroupRuntimeObject, IdentifiableType> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_remove_MemberAdded_Public_rem_Void_Action_2_IdentifiableTypeGroupRuntimeObject_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x0010C7A4 File Offset: 0x0010A9A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48260, XrefRangeEnd = 48265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_MembersCleared(Action<IdentifiableTypeGroupRuntimeObject> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_add_MembersCleared_Public_add_Void_Action_1_IdentifiableTypeGroupRuntimeObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x0010C7E8 File Offset: 0x0010A9E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48265, XrefRangeEnd = 48270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_MembersCleared(Action<IdentifiableTypeGroupRuntimeObject> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_remove_MembersCleared_Public_rem_Void_Action_1_IdentifiableTypeGroupRuntimeObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x0010C82C File Offset: 0x0010AA2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48270, XrefRangeEnd = 48299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentifiableTypeGroupRuntimeObject() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x0010C868 File Offset: 0x0010AA68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 48363, RefRangeEnd = 48364, XrefRangeStart = 48299, XrefRangeEnd = 48363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentifiableTypeGroupRuntimeObject(IdentifiableTypeGroup baseGroup) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x0010C8B4 File Offset: 0x0010AAB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 48396, RefRangeEnd = 48397, XrefRangeStart = 48364, XrefRangeEnd = 48396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IdentifiableTypeGroupRuntimeObject MakeDynamic()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_MakeDynamic_Public_Static_IdentifiableTypeGroupRuntimeObject_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroupRuntimeObject>(intPtr3) : null;
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x0010C8E8 File Offset: 0x0010AAE8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 48408, RefRangeEnd = 48418, XrefRangeStart = 48397, XrefRangeEnd = 48408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsMember(IdentifiableType identType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(identType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_IsMember_Public_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x0010C938 File Offset: 0x0010AB38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 48436, RefRangeEnd = 48438, XrefRangeStart = 48418, XrefRangeEnd = 48436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CountAllMembers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_CountAllMembers_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x0010C974 File Offset: 0x0010AB74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 48456, RefRangeEnd = 48458, XrefRangeStart = 48438, XrefRangeEnd = 48456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindMemberIndex(IdentifiableType identType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(identType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_FindMemberIndex_Public_Int32_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x0010C9C4 File Offset: 0x0010ABC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48458, XrefRangeEnd = 48464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<IdentifiableType> GetAllMembers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_GetAllMembers_Public_IEnumerable_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IdentifiableType>>(intPtr3) : null;
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x0010CA04 File Offset: 0x0010AC04
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 48476, RefRangeEnd = 48480, XrefRangeStart = 48464, XrefRangeEnd = 48476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddMember(IdentifiableType newMember)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(newMember);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_AddMember_Public_Void_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x0010CA48 File Offset: 0x0010AC48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 48485, RefRangeEnd = 48486, XrefRangeStart = 48480, XrefRangeEnd = 48485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearMembers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_ClearMembers_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x0010CA7C File Offset: 0x0010AC7C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 48529, RefRangeEnd = 48532, XrefRangeStart = 48486, XrefRangeEnd = 48529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddMemberByCategory(IdentifiableType newMember)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(newMember);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.NativeMethodInfoPtr_AddMemberByCategory_Public_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x0000996C File Offset: 0x00007B6C
		public IdentifiableTypeGroupRuntimeObject(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x0010CACC File Offset: 0x0010ACCC
		// (set) Token: 0x06000EAC RID: 3756 RVA: 0x00009975 File Offset: 0x00007B75
		public unsafe Action<IdentifiableTypeGroupRuntimeObject, IdentifiableType> MemberAdded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr_MemberAdded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IdentifiableTypeGroupRuntimeObject, IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr_MemberAdded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x0010CAFC File Offset: 0x0010ACFC
		// (set) Token: 0x06000EAE RID: 3758 RVA: 0x00009994 File Offset: 0x00007B94
		public unsafe Action<IdentifiableTypeGroupRuntimeObject> MembersCleared
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr_MembersCleared);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IdentifiableTypeGroupRuntimeObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr_MembersCleared), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x0010CB2C File Offset: 0x0010AD2C
		// (set) Token: 0x06000EB0 RID: 3760 RVA: 0x000099B3 File Offset: 0x00007BB3
		public unsafe List<IdentifiableType> _memberTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr__memberTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr__memberTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06000EB1 RID: 3761 RVA: 0x0010CB5C File Offset: 0x0010AD5C
		// (set) Token: 0x06000EB2 RID: 3762 RVA: 0x000099D2 File Offset: 0x00007BD2
		public unsafe List<IdentifiableTypeGroup> _memberGroups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr__memberGroups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableTypeGroup>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr__memberGroups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x0010CB8C File Offset: 0x0010AD8C
		// (set) Token: 0x06000EB4 RID: 3764 RVA: 0x000099F1 File Offset: 0x00007BF1
		public unsafe List<IdentifiableCategory> _allowedCategories
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr__allowedCategories);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableCategory>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr__allowedCategories), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x0010CBBC File Offset: 0x0010ADBC
		// (set) Token: 0x06000EB6 RID: 3766 RVA: 0x00009A10 File Offset: 0x00007C10
		public unsafe Dictionary<IdentifiableType, int> _memberIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr__memberIndices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject.NativeFieldInfoPtr__memberIndices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400093A RID: 2362
		private static readonly IntPtr NativeFieldInfoPtr_MemberAdded;

		// Token: 0x0400093B RID: 2363
		private static readonly IntPtr NativeFieldInfoPtr_MembersCleared;

		// Token: 0x0400093C RID: 2364
		private static readonly IntPtr NativeFieldInfoPtr__memberTypes;

		// Token: 0x0400093D RID: 2365
		private static readonly IntPtr NativeFieldInfoPtr__memberGroups;

		// Token: 0x0400093E RID: 2366
		private static readonly IntPtr NativeFieldInfoPtr__allowedCategories;

		// Token: 0x0400093F RID: 2367
		private static readonly IntPtr NativeFieldInfoPtr__memberIndices;

		// Token: 0x04000940 RID: 2368
		private static readonly IntPtr NativeMethodInfoPtr_add_MemberAdded_Public_add_Void_Action_2_IdentifiableTypeGroupRuntimeObject_IdentifiableType_0;

		// Token: 0x04000941 RID: 2369
		private static readonly IntPtr NativeMethodInfoPtr_remove_MemberAdded_Public_rem_Void_Action_2_IdentifiableTypeGroupRuntimeObject_IdentifiableType_0;

		// Token: 0x04000942 RID: 2370
		private static readonly IntPtr NativeMethodInfoPtr_add_MembersCleared_Public_add_Void_Action_1_IdentifiableTypeGroupRuntimeObject_0;

		// Token: 0x04000943 RID: 2371
		private static readonly IntPtr NativeMethodInfoPtr_remove_MembersCleared_Public_rem_Void_Action_1_IdentifiableTypeGroupRuntimeObject_0;

		// Token: 0x04000944 RID: 2372
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000945 RID: 2373
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IdentifiableTypeGroup_0;

		// Token: 0x04000946 RID: 2374
		private static readonly IntPtr NativeMethodInfoPtr_MakeDynamic_Public_Static_IdentifiableTypeGroupRuntimeObject_0;

		// Token: 0x04000947 RID: 2375
		private static readonly IntPtr NativeMethodInfoPtr_IsMember_Public_Boolean_IdentifiableType_0;

		// Token: 0x04000948 RID: 2376
		private static readonly IntPtr NativeMethodInfoPtr_CountAllMembers_Public_Int32_0;

		// Token: 0x04000949 RID: 2377
		private static readonly IntPtr NativeMethodInfoPtr_FindMemberIndex_Public_Int32_IdentifiableType_0;

		// Token: 0x0400094A RID: 2378
		private static readonly IntPtr NativeMethodInfoPtr_GetAllMembers_Public_IEnumerable_1_IdentifiableType_0;

		// Token: 0x0400094B RID: 2379
		private static readonly IntPtr NativeMethodInfoPtr_AddMember_Public_Void_IdentifiableType_0;

		// Token: 0x0400094C RID: 2380
		private static readonly IntPtr NativeMethodInfoPtr_ClearMembers_Public_Void_0;

		// Token: 0x0400094D RID: 2381
		private static readonly IntPtr NativeMethodInfoPtr_AddMemberByCategory_Public_Boolean_IdentifiableType_0;

		// Token: 0x02000F5B RID: 3931
		[ObfuscatedName("IdentifiableTypeGroupRuntimeObject+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601405F RID: 82015 RVA: 0x004E5934 File Offset: 0x004E3B34
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c>.NativeClassPtr);
				IdentifiableTypeGroupRuntimeObject.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c>.NativeClassPtr, "<>9");
				IdentifiableTypeGroupRuntimeObject.__c.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c>.NativeClassPtr, "<>9__11_0");
				IdentifiableTypeGroupRuntimeObject.__c.NativeFieldInfoPtr___9__11_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c>.NativeClassPtr, "<>9__11_1");
				IdentifiableTypeGroupRuntimeObject.__c.NativeFieldInfoPtr___9__11_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c>.NativeClassPtr, "<>9__11_2");
				IdentifiableTypeGroupRuntimeObject.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c>.NativeClassPtr, 100664987);
				IdentifiableTypeGroupRuntimeObject.__c.NativeMethodInfoPtr___ctor_b__11_0_Internal_ValueTuple_2_IdentifiableType_Int32_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c>.NativeClassPtr, 100664988);
				IdentifiableTypeGroupRuntimeObject.__c.NativeMethodInfoPtr___ctor_b__11_1_Internal_IdentifiableType_ValueTuple_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c>.NativeClassPtr, 100664989);
				IdentifiableTypeGroupRuntimeObject.__c.NativeMethodInfoPtr___ctor_b__11_2_Internal_Int32_ValueTuple_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c>.NativeClassPtr, 100664990);
			}

			// Token: 0x06014060 RID: 82016 RVA: 0x004E5A00 File Offset: 0x004E3C00
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014061 RID: 82017 RVA: 0x004E5A3C File Offset: 0x004E3C3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48165, XrefRangeEnd = 48168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValueTuple<IdentifiableType, int> __ctor_b__11_0(IdentifiableType entry, int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.__c.NativeMethodInfoPtr___ctor_b__11_0_Internal_ValueTuple_2_IdentifiableType_Int32_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new ValueTuple<IdentifiableType, int>(pointer);
			}

			// Token: 0x06014062 RID: 82018 RVA: 0x004E5A94 File Offset: 0x004E3C94
			[CallerCount(0)]
			public unsafe IdentifiableType __ctor_b__11_1(ValueTuple<IdentifiableType, int> key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.__c.NativeMethodInfoPtr___ctor_b__11_1_Internal_IdentifiableType_ValueTuple_2_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
			}

			// Token: 0x06014063 RID: 82019 RVA: 0x004E5AEC File Offset: 0x004E3CEC
			[CallerCount(0)]
			public unsafe int __ctor_b__11_2(ValueTuple<IdentifiableType, int> value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.__c.NativeMethodInfoPtr___ctor_b__11_2_Internal_Int32_ValueTuple_2_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06014064 RID: 82020 RVA: 0x000AC605 File Offset: 0x000AA805
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006796 RID: 26518
			// (get) Token: 0x06014065 RID: 82021 RVA: 0x004E5B40 File Offset: 0x004E3D40
			// (set) Token: 0x06014066 RID: 82022 RVA: 0x000AC60E File Offset: 0x000AA80E
			public unsafe static IdentifiableTypeGroupRuntimeObject.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(IdentifiableTypeGroupRuntimeObject.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroupRuntimeObject.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(IdentifiableTypeGroupRuntimeObject.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006797 RID: 26519
			// (get) Token: 0x06014067 RID: 82023 RVA: 0x004E5B68 File Offset: 0x004E3D68
			// (set) Token: 0x06014068 RID: 82024 RVA: 0x000AC620 File Offset: 0x000AA820
			public unsafe static Func<IdentifiableType, int, ValueTuple<IdentifiableType, int>> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(IdentifiableTypeGroupRuntimeObject.__c.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IdentifiableType, int, ValueTuple<IdentifiableType, int>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(IdentifiableTypeGroupRuntimeObject.__c.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006798 RID: 26520
			// (get) Token: 0x06014069 RID: 82025 RVA: 0x004E5B90 File Offset: 0x004E3D90
			// (set) Token: 0x0601406A RID: 82026 RVA: 0x000AC632 File Offset: 0x000AA832
			public unsafe static Func<ValueTuple<IdentifiableType, int>, IdentifiableType> __9__11_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(IdentifiableTypeGroupRuntimeObject.__c.NativeFieldInfoPtr___9__11_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ValueTuple<IdentifiableType, int>, IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(IdentifiableTypeGroupRuntimeObject.__c.NativeFieldInfoPtr___9__11_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006799 RID: 26521
			// (get) Token: 0x0601406B RID: 82027 RVA: 0x004E5BB8 File Offset: 0x004E3DB8
			// (set) Token: 0x0601406C RID: 82028 RVA: 0x000AC644 File Offset: 0x000AA844
			public unsafe static Func<ValueTuple<IdentifiableType, int>, int> __9__11_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(IdentifiableTypeGroupRuntimeObject.__c.NativeFieldInfoPtr___9__11_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ValueTuple<IdentifiableType, int>, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(IdentifiableTypeGroupRuntimeObject.__c.NativeFieldInfoPtr___9__11_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CEE7 RID: 52967
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400CEE8 RID: 52968
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x0400CEE9 RID: 52969
			private static readonly IntPtr NativeFieldInfoPtr___9__11_1;

			// Token: 0x0400CEEA RID: 52970
			private static readonly IntPtr NativeFieldInfoPtr___9__11_2;

			// Token: 0x0400CEEB RID: 52971
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400CEEC RID: 52972
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__11_0_Internal_ValueTuple_2_IdentifiableType_Int32_IdentifiableType_Int32_0;

			// Token: 0x0400CEED RID: 52973
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__11_1_Internal_IdentifiableType_ValueTuple_2_IdentifiableType_Int32_0;

			// Token: 0x0400CEEE RID: 52974
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__11_2_Internal_Int32_ValueTuple_2_IdentifiableType_Int32_0;
		}

		// Token: 0x02000F5C RID: 3932
		[ObfuscatedName("IdentifiableTypeGroupRuntimeObject+<>c__DisplayClass13_0")]
		public sealed class __c__DisplayClass13_0 : Object
		{
			// Token: 0x0601406D RID: 82029 RVA: 0x004E5BE0 File Offset: 0x004E3DE0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass13_0()
			{
				Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c__DisplayClass13_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, "<>c__DisplayClass13_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c__DisplayClass13_0>.NativeClassPtr);
				IdentifiableTypeGroupRuntimeObject.__c__DisplayClass13_0.NativeFieldInfoPtr_identType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c__DisplayClass13_0>.NativeClassPtr, "identType");
				IdentifiableTypeGroupRuntimeObject.__c__DisplayClass13_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c__DisplayClass13_0>.NativeClassPtr, 100664991);
				IdentifiableTypeGroupRuntimeObject.__c__DisplayClass13_0.NativeMethodInfoPtr__IsMember_b__0_Internal_Boolean_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c__DisplayClass13_0>.NativeClassPtr, 100664992);
			}

			// Token: 0x0601406E RID: 82030 RVA: 0x004E5C48 File Offset: 0x004E3E48
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass13_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject.__c__DisplayClass13_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.__c__DisplayClass13_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601406F RID: 82031 RVA: 0x004E5C84 File Offset: 0x004E3E84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48168, XrefRangeEnd = 48170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _IsMember_b__0(IdentifiableTypeGroup group)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject.__c__DisplayClass13_0.NativeMethodInfoPtr__IsMember_b__0_Internal_Boolean_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06014070 RID: 82032 RVA: 0x000AC656 File Offset: 0x000AA856
			public __c__DisplayClass13_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700679A RID: 26522
			// (get) Token: 0x06014071 RID: 82033 RVA: 0x004E5CD4 File Offset: 0x004E3ED4
			// (set) Token: 0x06014072 RID: 82034 RVA: 0x000AC65F File Offset: 0x000AA85F
			public unsafe IdentifiableType identType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject.__c__DisplayClass13_0.NativeFieldInfoPtr_identType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject.__c__DisplayClass13_0.NativeFieldInfoPtr_identType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CEEF RID: 52975
			private static readonly IntPtr NativeFieldInfoPtr_identType;

			// Token: 0x0400CEF0 RID: 52976
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400CEF1 RID: 52977
			private static readonly IntPtr NativeMethodInfoPtr__IsMember_b__0_Internal_Boolean_IdentifiableTypeGroup_0;
		}

		// Token: 0x02000F5D RID: 3933
		[ObfuscatedName("IdentifiableTypeGroupRuntimeObject+<GetAllMembers>d__16")]
		public sealed class _GetAllMembers_d__16 : Object
		{
			// Token: 0x06014073 RID: 82035 RVA: 0x004E5D04 File Offset: 0x004E3F04
			// Note: this type is marked as 'beforefieldinit'.
			static _GetAllMembers_d__16()
			{
				Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject>.NativeClassPtr, "<GetAllMembers>d__16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr);
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, "<>1__state");
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, "<>2__current");
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, "<>l__initialThreadId");
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, "<>4__this");
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, "<>7__wrap1");
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, "<>7__wrap2");
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___7__wrap3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, "<>7__wrap3");
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, 100664993);
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, 100664994);
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, 100664995);
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, 100664996);
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr___m__Finally2_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, 100664997);
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr___m__Finally3_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, 100664998);
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_IdentifiableType__get_Current_Private_Virtual_Final_New_get_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, 100664999);
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, 100665000);
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, 100665001);
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_IdentifiableType__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, 100665002);
				IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr, 100665003);
			}

			// Token: 0x06014074 RID: 82036 RVA: 0x004E5E98 File Offset: 0x004E4098
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetAllMembers_d__16(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014075 RID: 82037 RVA: 0x004E5EE0 File Offset: 0x004E40E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48170, XrefRangeEnd = 48188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014076 RID: 82038 RVA: 0x004E5F14 File Offset: 0x004E4114
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48188, XrefRangeEnd = 48234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06014077 RID: 82039 RVA: 0x004E5F50 File Offset: 0x004E4150
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48234, XrefRangeEnd = 48237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014078 RID: 82040 RVA: 0x004E5F84 File Offset: 0x004E4184
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48237, XrefRangeEnd = 48240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr___m__Finally2_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014079 RID: 82041 RVA: 0x004E5FB8 File Offset: 0x004E41B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48240, XrefRangeEnd = 48243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally3()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr___m__Finally3_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170067A2 RID: 26530
			// (get) Token: 0x0601407A RID: 82042 RVA: 0x004E5FEC File Offset: 0x004E41EC
			public unsafe IdentifiableType Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_IdentifiableType__get_Current_Private_Virtual_Final_New_get_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
				}
			}

			// Token: 0x0601407B RID: 82043 RVA: 0x004E602C File Offset: 0x004E422C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48243, XrefRangeEnd = 48248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170067A3 RID: 26531
			// (get) Token: 0x0601407C RID: 82044 RVA: 0x004E6060 File Offset: 0x004E4260
			public unsafe Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0601407D RID: 82045 RVA: 0x004E60A0 File Offset: 0x004E42A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48248, XrefRangeEnd = 48250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<IdentifiableType> System_Collections_Generic_IEnumerable_IdentifiableType__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_IdentifiableType__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<IdentifiableType>>(intPtr3) : null;
			}

			// Token: 0x0601407E RID: 82046 RVA: 0x004E60E0 File Offset: 0x004E42E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x0601407F RID: 82047 RVA: 0x000AC67E File Offset: 0x000AA87E
			public _GetAllMembers_d__16(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700679B RID: 26523
			// (get) Token: 0x06014080 RID: 82048 RVA: 0x004E6120 File Offset: 0x004E4320
			// (set) Token: 0x06014081 RID: 82049 RVA: 0x000AC687 File Offset: 0x000AA887
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x1700679C RID: 26524
			// (get) Token: 0x06014082 RID: 82050 RVA: 0x004E6148 File Offset: 0x004E4348
			// (set) Token: 0x06014083 RID: 82051 RVA: 0x000AC6A2 File Offset: 0x000AA8A2
			public unsafe IdentifiableType __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700679D RID: 26525
			// (get) Token: 0x06014084 RID: 82052 RVA: 0x004E6178 File Offset: 0x004E4378
			// (set) Token: 0x06014085 RID: 82053 RVA: 0x000AC6C1 File Offset: 0x000AA8C1
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x1700679E RID: 26526
			// (get) Token: 0x06014086 RID: 82054 RVA: 0x004E61A0 File Offset: 0x004E43A0
			// (set) Token: 0x06014087 RID: 82055 RVA: 0x000AC6DC File Offset: 0x000AA8DC
			public unsafe IdentifiableTypeGroupRuntimeObject __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroupRuntimeObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700679F RID: 26527
			// (get) Token: 0x06014088 RID: 82056 RVA: 0x004E61D0 File Offset: 0x004E43D0
			// (set) Token: 0x06014089 RID: 82057 RVA: 0x000AC6FB File Offset: 0x000AA8FB
			public List<IdentifiableType>.Enumerator __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___7__wrap1);
					return new List<IdentifiableType>.Enumerator(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<List<IdentifiableType>.Enumerator>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___7__wrap1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<List<IdentifiableType>.Enumerator>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170067A0 RID: 26528
			// (get) Token: 0x0601408A RID: 82058 RVA: 0x004E6200 File Offset: 0x004E4400
			// (set) Token: 0x0601408B RID: 82059 RVA: 0x000AC729 File Offset: 0x000AA929
			public List<IdentifiableTypeGroup>.Enumerator __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___7__wrap2);
					return new List<IdentifiableTypeGroup>.Enumerator(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<List<IdentifiableTypeGroup>.Enumerator>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___7__wrap2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<List<IdentifiableTypeGroup>.Enumerator>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170067A1 RID: 26529
			// (get) Token: 0x0601408C RID: 82060 RVA: 0x004E6230 File Offset: 0x004E4430
			// (set) Token: 0x0601408D RID: 82061 RVA: 0x000AC757 File Offset: 0x000AA957
			public unsafe IEnumerator<IdentifiableType> __7__wrap3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___7__wrap3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroupRuntimeObject._GetAllMembers_d__16.NativeFieldInfoPtr___7__wrap3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CEF2 RID: 52978
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400CEF3 RID: 52979
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400CEF4 RID: 52980
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x0400CEF5 RID: 52981
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400CEF6 RID: 52982
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x0400CEF7 RID: 52983
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x0400CEF8 RID: 52984
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap3;

			// Token: 0x0400CEF9 RID: 52985
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400CEFA RID: 52986
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400CEFB RID: 52987
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400CEFC RID: 52988
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x0400CEFD RID: 52989
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally2_Private_Void_0;

			// Token: 0x0400CEFE RID: 52990
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally3_Private_Void_0;

			// Token: 0x0400CEFF RID: 52991
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_IdentifiableType__get_Current_Private_Virtual_Final_New_get_IdentifiableType_0;

			// Token: 0x0400CF00 RID: 52992
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400CF01 RID: 52993
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400CF02 RID: 52994
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_IdentifiableType__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_IdentifiableType_0;

			// Token: 0x0400CF03 RID: 52995
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
