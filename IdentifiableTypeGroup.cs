using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher;
using Il2CppMonomiPark.SlimeRancher.Util;
using Il2CppMonomiPark.SlimeRancher.Validation;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2Cpp
{
	// Token: 0x02000099 RID: 153
	public class IdentifiableTypeGroup : ScriptableObjectWithGuid
	{
		// Token: 0x06000E7C RID: 3708 RVA: 0x0010BE40 File Offset: 0x0010A040
		// Note: this type is marked as 'beforefieldinit'.
		static IdentifiableTypeGroup()
		{
			Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "IdentifiableTypeGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr);
			IdentifiableTypeGroup.NativeFieldInfoPtr__memberTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, "_memberTypes");
			IdentifiableTypeGroup.NativeFieldInfoPtr__memberGroups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, "_memberGroups");
			IdentifiableTypeGroup.NativeFieldInfoPtr__localizedName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, "_localizedName");
			IdentifiableTypeGroup.NativeFieldInfoPtr__icon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, "_icon");
			IdentifiableTypeGroup.NativeFieldInfoPtr__isFood = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, "_isFood");
			IdentifiableTypeGroup.NativeFieldInfoPtr_AllowedCategories = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, "AllowedCategories");
			IdentifiableTypeGroup.NativeFieldInfoPtr__runtimeObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, "_runtimeObject");
			IdentifiableTypeGroup.NativeMethodInfoPtr_get_LocalizedName_Public_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, 100664948);
			IdentifiableTypeGroup.NativeMethodInfoPtr_get_Icon_Public_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, 100664949);
			IdentifiableTypeGroup.NativeMethodInfoPtr_get_IsFood_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, 100664950);
			IdentifiableTypeGroup.NativeMethodInfoPtr_get_MemberGroups_Public_get_List_1_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, 100664951);
			IdentifiableTypeGroup.NativeMethodInfoPtr_get_ImmediateMemberTypes_Public_get_List_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, 100664952);
			IdentifiableTypeGroup.NativeMethodInfoPtr_IsMember_Public_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, 100664953);
			IdentifiableTypeGroup.NativeMethodInfoPtr_FindMemberIndex_Public_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, 100664954);
			IdentifiableTypeGroup.NativeMethodInfoPtr_GetAllMembers_Public_IEnumerable_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, 100664955);
			IdentifiableTypeGroup.NativeMethodInfoPtr_GetRuntimeObject_Public_IdentifiableTypeGroupRuntimeObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, 100664956);
			IdentifiableTypeGroup.NativeMethodInfoPtr_GetBaseMembers_Public_IEnumerable_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, 100664957);
			IdentifiableTypeGroup.NativeMethodInfoPtr_IsBaseMember_Public_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, 100664958);
			IdentifiableTypeGroup.NativeMethodInfoPtr_Validate_Public_Virtual_Final_New_Void_IValidatableIssueReporter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, 100664959);
			IdentifiableTypeGroup.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_IFullArtAndIconSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, 100664960);
			IdentifiableTypeGroup.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, 100664961);
			IdentifiableTypeGroup.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, 100664962);
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x0010C028 File Offset: 0x0010A228
		public unsafe LocalizedString LocalizedName
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.NativeMethodInfoPtr_get_LocalizedName_Public_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000E7E RID: 3710 RVA: 0x0010C068 File Offset: 0x0010A268
		public unsafe Sprite Icon
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.NativeMethodInfoPtr_get_Icon_Public_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x0010C0A8 File Offset: 0x0010A2A8
		public unsafe bool IsFood
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.NativeMethodInfoPtr_get_IsFood_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000E80 RID: 3712 RVA: 0x0010C0E4 File Offset: 0x0010A2E4
		public unsafe List<IdentifiableTypeGroup> MemberGroups
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.NativeMethodInfoPtr_get_MemberGroups_Public_get_List_1_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IdentifiableTypeGroup>>(intPtr3) : null;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x0010C124 File Offset: 0x0010A324
		public unsafe List<IdentifiableType> ImmediateMemberTypes
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.NativeMethodInfoPtr_get_ImmediateMemberTypes_Public_get_List_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr3) : null;
			}
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x0010C164 File Offset: 0x0010A364
		[CallerCount(91)]
		[CachedScanResults(RefRangeStart = 47902, RefRangeEnd = 47993, XrefRangeStart = 47900, XrefRangeEnd = 47902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsMember(IdentifiableType identType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(identType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.NativeMethodInfoPtr_IsMember_Public_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x0010C1B4 File Offset: 0x0010A3B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 47993, XrefRangeEnd = 47995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindMemberIndex(IdentifiableType identType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(identType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.NativeMethodInfoPtr_FindMemberIndex_Public_Int32_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x0010C204 File Offset: 0x0010A404
		[CallerCount(43)]
		[CachedScanResults(RefRangeStart = 48008, RefRangeEnd = 48051, XrefRangeStart = 47995, XrefRangeEnd = 48008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<IdentifiableType> GetAllMembers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.NativeMethodInfoPtr_GetAllMembers_Public_IEnumerable_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IdentifiableType>>(intPtr3) : null;
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x0010C244 File Offset: 0x0010A444
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 48068, RefRangeEnd = 48081, XrefRangeStart = 48051, XrefRangeEnd = 48068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentifiableTypeGroupRuntimeObject GetRuntimeObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.NativeMethodInfoPtr_GetRuntimeObject_Public_IdentifiableTypeGroupRuntimeObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroupRuntimeObject>(intPtr3) : null;
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x0010C284 File Offset: 0x0010A484
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 48138, RefRangeEnd = 48139, XrefRangeStart = 48081, XrefRangeEnd = 48138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<IdentifiableType> GetBaseMembers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.NativeMethodInfoPtr_GetBaseMembers_Public_IEnumerable_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IdentifiableType>>(intPtr3) : null;
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x0010C2C4 File Offset: 0x0010A4C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48139, XrefRangeEnd = 48150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsBaseMember(IdentifiableType identType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(identType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.NativeMethodInfoPtr_IsBaseMember_Public_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x0010C314 File Offset: 0x0010A514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48150, XrefRangeEnd = 48160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Validate(IValidatableIssueReporter issues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(issues);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.NativeMethodInfoPtr_Validate_Public_Virtual_Final_New_Void_IValidatableIssueReporter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x0010C358 File Offset: 0x0010A558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48160, XrefRangeEnd = 48165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<IFullArtAndIconSource> GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_IFullArtAndIconSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<IFullArtAndIconSource>>(intPtr3) : null;
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x0010C398 File Offset: 0x0010A598
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x0010C3D8 File Offset: 0x0010A5D8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 39376, RefRangeEnd = 39380, XrefRangeStart = 39376, XrefRangeEnd = 39380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentifiableTypeGroup() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x0000988E File Offset: 0x00007A8E
		public IdentifiableTypeGroup(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000E8D RID: 3725 RVA: 0x0010C414 File Offset: 0x0010A614
		// (set) Token: 0x06000E8E RID: 3726 RVA: 0x00009897 File Offset: 0x00007A97
		public unsafe List<IdentifiableType> _memberTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup.NativeFieldInfoPtr__memberTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup.NativeFieldInfoPtr__memberTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000E8F RID: 3727 RVA: 0x0010C444 File Offset: 0x0010A644
		// (set) Token: 0x06000E90 RID: 3728 RVA: 0x000098B6 File Offset: 0x00007AB6
		public unsafe List<IdentifiableTypeGroup> _memberGroups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup.NativeFieldInfoPtr__memberGroups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableTypeGroup>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup.NativeFieldInfoPtr__memberGroups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x0010C474 File Offset: 0x0010A674
		// (set) Token: 0x06000E92 RID: 3730 RVA: 0x000098D5 File Offset: 0x00007AD5
		public unsafe LocalizedString _localizedName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup.NativeFieldInfoPtr__localizedName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup.NativeFieldInfoPtr__localizedName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000E93 RID: 3731 RVA: 0x0010C4A4 File Offset: 0x0010A6A4
		// (set) Token: 0x06000E94 RID: 3732 RVA: 0x000098F4 File Offset: 0x00007AF4
		public unsafe Sprite _icon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup.NativeFieldInfoPtr__icon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup.NativeFieldInfoPtr__icon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06000E95 RID: 3733 RVA: 0x0010C4D4 File Offset: 0x0010A6D4
		// (set) Token: 0x06000E96 RID: 3734 RVA: 0x00009913 File Offset: 0x00007B13
		public unsafe bool _isFood
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup.NativeFieldInfoPtr__isFood);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup.NativeFieldInfoPtr__isFood)) = value;
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06000E97 RID: 3735 RVA: 0x0010C4FC File Offset: 0x0010A6FC
		// (set) Token: 0x06000E98 RID: 3736 RVA: 0x0000992E File Offset: 0x00007B2E
		public unsafe List<IdentifiableCategory> AllowedCategories
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup.NativeFieldInfoPtr_AllowedCategories);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableCategory>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup.NativeFieldInfoPtr_AllowedCategories), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000E99 RID: 3737 RVA: 0x0010C52C File Offset: 0x0010A72C
		// (set) Token: 0x06000E9A RID: 3738 RVA: 0x0000994D File Offset: 0x00007B4D
		public unsafe IdentifiableTypeGroupRuntimeObject _runtimeObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup.NativeFieldInfoPtr__runtimeObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroupRuntimeObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup.NativeFieldInfoPtr__runtimeObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000924 RID: 2340
		private static readonly IntPtr NativeFieldInfoPtr__memberTypes;

		// Token: 0x04000925 RID: 2341
		private static readonly IntPtr NativeFieldInfoPtr__memberGroups;

		// Token: 0x04000926 RID: 2342
		private static readonly IntPtr NativeFieldInfoPtr__localizedName;

		// Token: 0x04000927 RID: 2343
		private static readonly IntPtr NativeFieldInfoPtr__icon;

		// Token: 0x04000928 RID: 2344
		private static readonly IntPtr NativeFieldInfoPtr__isFood;

		// Token: 0x04000929 RID: 2345
		private static readonly IntPtr NativeFieldInfoPtr_AllowedCategories;

		// Token: 0x0400092A RID: 2346
		private static readonly IntPtr NativeFieldInfoPtr__runtimeObject;

		// Token: 0x0400092B RID: 2347
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalizedName_Public_get_LocalizedString_0;

		// Token: 0x0400092C RID: 2348
		private static readonly IntPtr NativeMethodInfoPtr_get_Icon_Public_get_Sprite_0;

		// Token: 0x0400092D RID: 2349
		private static readonly IntPtr NativeMethodInfoPtr_get_IsFood_Public_get_Boolean_0;

		// Token: 0x0400092E RID: 2350
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberGroups_Public_get_List_1_IdentifiableTypeGroup_0;

		// Token: 0x0400092F RID: 2351
		private static readonly IntPtr NativeMethodInfoPtr_get_ImmediateMemberTypes_Public_get_List_1_IdentifiableType_0;

		// Token: 0x04000930 RID: 2352
		private static readonly IntPtr NativeMethodInfoPtr_IsMember_Public_Boolean_IdentifiableType_0;

		// Token: 0x04000931 RID: 2353
		private static readonly IntPtr NativeMethodInfoPtr_FindMemberIndex_Public_Int32_IdentifiableType_0;

		// Token: 0x04000932 RID: 2354
		private static readonly IntPtr NativeMethodInfoPtr_GetAllMembers_Public_IEnumerable_1_IdentifiableType_0;

		// Token: 0x04000933 RID: 2355
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeObject_Public_IdentifiableTypeGroupRuntimeObject_0;

		// Token: 0x04000934 RID: 2356
		private static readonly IntPtr NativeMethodInfoPtr_GetBaseMembers_Public_IEnumerable_1_IdentifiableType_0;

		// Token: 0x04000935 RID: 2357
		private static readonly IntPtr NativeMethodInfoPtr_IsBaseMember_Public_Boolean_IdentifiableType_0;

		// Token: 0x04000936 RID: 2358
		private static readonly IntPtr NativeMethodInfoPtr_Validate_Public_Virtual_Final_New_Void_IValidatableIssueReporter_0;

		// Token: 0x04000937 RID: 2359
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_IFullArtAndIconSource_0;

		// Token: 0x04000938 RID: 2360
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x04000939 RID: 2361
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000F59 RID: 3929
		[ObfuscatedName("IdentifiableTypeGroup+<>c__DisplayClass22_0")]
		public sealed class __c__DisplayClass22_0 : Il2CppSystem.Object
		{
			// Token: 0x06014048 RID: 81992 RVA: 0x004E54B0 File Offset: 0x004E36B0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass22_0()
			{
				Il2CppClassPointerStore<IdentifiableTypeGroup.__c__DisplayClass22_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, "<>c__DisplayClass22_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IdentifiableTypeGroup.__c__DisplayClass22_0>.NativeClassPtr);
				IdentifiableTypeGroup.__c__DisplayClass22_0.NativeFieldInfoPtr_identType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroup.__c__DisplayClass22_0>.NativeClassPtr, "identType");
				IdentifiableTypeGroup.__c__DisplayClass22_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup.__c__DisplayClass22_0>.NativeClassPtr, 100664963);
				IdentifiableTypeGroup.__c__DisplayClass22_0.NativeMethodInfoPtr__IsBaseMember_b__0_Internal_Boolean_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup.__c__DisplayClass22_0>.NativeClassPtr, 100664964);
			}

			// Token: 0x06014049 RID: 81993 RVA: 0x004E5518 File Offset: 0x004E3718
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass22_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdentifiableTypeGroup.__c__DisplayClass22_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.__c__DisplayClass22_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601404A RID: 81994 RVA: 0x004E5554 File Offset: 0x004E3754
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 47856, XrefRangeEnd = 47867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _IsBaseMember_b__0(IdentifiableTypeGroup group)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup.__c__DisplayClass22_0.NativeMethodInfoPtr__IsBaseMember_b__0_Internal_Boolean_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601404B RID: 81995 RVA: 0x000AC55C File Offset: 0x000AA75C
			public __c__DisplayClass22_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700678F RID: 26511
			// (get) Token: 0x0601404C RID: 81996 RVA: 0x004E55A4 File Offset: 0x004E37A4
			// (set) Token: 0x0601404D RID: 81997 RVA: 0x000AC565 File Offset: 0x000AA765
			public unsafe IdentifiableType identType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup.__c__DisplayClass22_0.NativeFieldInfoPtr_identType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup.__c__DisplayClass22_0.NativeFieldInfoPtr_identType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CED9 RID: 52953
			private static readonly IntPtr NativeFieldInfoPtr_identType;

			// Token: 0x0400CEDA RID: 52954
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400CEDB RID: 52955
			private static readonly IntPtr NativeMethodInfoPtr__IsBaseMember_b__0_Internal_Boolean_IdentifiableTypeGroup_0;
		}

		// Token: 0x02000F5A RID: 3930
		[ObfuscatedName("IdentifiableTypeGroup+<GetEnumerator>d__24")]
		public sealed class _GetEnumerator_d__24 : Il2CppSystem.Object
		{
			// Token: 0x0601404E RID: 81998 RVA: 0x004E55D4 File Offset: 0x004E37D4
			// Note: this type is marked as 'beforefieldinit'.
			static _GetEnumerator_d__24()
			{
				Il2CppClassPointerStore<IdentifiableTypeGroup._GetEnumerator_d__24>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IdentifiableTypeGroup>.NativeClassPtr, "<GetEnumerator>d__24");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IdentifiableTypeGroup._GetEnumerator_d__24>.NativeClassPtr);
				IdentifiableTypeGroup._GetEnumerator_d__24.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroup._GetEnumerator_d__24>.NativeClassPtr, "<>1__state");
				IdentifiableTypeGroup._GetEnumerator_d__24.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroup._GetEnumerator_d__24>.NativeClassPtr, "<>2__current");
				IdentifiableTypeGroup._GetEnumerator_d__24.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroup._GetEnumerator_d__24>.NativeClassPtr, "<>4__this");
				IdentifiableTypeGroup._GetEnumerator_d__24.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableTypeGroup._GetEnumerator_d__24>.NativeClassPtr, "<>7__wrap1");
				IdentifiableTypeGroup._GetEnumerator_d__24.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup._GetEnumerator_d__24>.NativeClassPtr, 100664965);
				IdentifiableTypeGroup._GetEnumerator_d__24.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup._GetEnumerator_d__24>.NativeClassPtr, 100664966);
				IdentifiableTypeGroup._GetEnumerator_d__24.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup._GetEnumerator_d__24>.NativeClassPtr, 100664967);
				IdentifiableTypeGroup._GetEnumerator_d__24.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup._GetEnumerator_d__24>.NativeClassPtr, 100664968);
				IdentifiableTypeGroup._GetEnumerator_d__24.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_IFullArtAndIconSource__get_Current_Private_Virtual_Final_New_get_IFullArtAndIconSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup._GetEnumerator_d__24>.NativeClassPtr, 100664969);
				IdentifiableTypeGroup._GetEnumerator_d__24.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup._GetEnumerator_d__24>.NativeClassPtr, 100664970);
				IdentifiableTypeGroup._GetEnumerator_d__24.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableTypeGroup._GetEnumerator_d__24>.NativeClassPtr, 100664971);
			}

			// Token: 0x0601404F RID: 81999 RVA: 0x004E56DC File Offset: 0x004E38DC
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 8867, RefRangeEnd = 8909, XrefRangeStart = 8867, XrefRangeEnd = 8909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetEnumerator_d__24(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdentifiableTypeGroup._GetEnumerator_d__24>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup._GetEnumerator_d__24.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014050 RID: 82000 RVA: 0x004E5724 File Offset: 0x004E3924
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 47867, XrefRangeEnd = 47872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup._GetEnumerator_d__24.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014051 RID: 82001 RVA: 0x004E5758 File Offset: 0x004E3958
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 47872, XrefRangeEnd = 47892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup._GetEnumerator_d__24.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06014052 RID: 82002 RVA: 0x004E5794 File Offset: 0x004E3994
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 47892, XrefRangeEnd = 47895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup._GetEnumerator_d__24.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17006794 RID: 26516
			// (get) Token: 0x06014053 RID: 82003 RVA: 0x004E57C8 File Offset: 0x004E39C8
			public unsafe IFullArtAndIconSource Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup._GetEnumerator_d__24.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_IFullArtAndIconSource__get_Current_Private_Virtual_Final_New_get_IFullArtAndIconSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IFullArtAndIconSource>(intPtr3) : null;
				}
			}

			// Token: 0x06014054 RID: 82004 RVA: 0x004E5808 File Offset: 0x004E3A08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 47895, XrefRangeEnd = 47900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup._GetEnumerator_d__24.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17006795 RID: 26517
			// (get) Token: 0x06014055 RID: 82005 RVA: 0x004E583C File Offset: 0x004E3A3C
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableTypeGroup._GetEnumerator_d__24.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06014056 RID: 82006 RVA: 0x000AC584 File Offset: 0x000AA784
			public _GetEnumerator_d__24(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006790 RID: 26512
			// (get) Token: 0x06014057 RID: 82007 RVA: 0x004E587C File Offset: 0x004E3A7C
			// (set) Token: 0x06014058 RID: 82008 RVA: 0x000AC58D File Offset: 0x000AA78D
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup._GetEnumerator_d__24.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup._GetEnumerator_d__24.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x17006791 RID: 26513
			// (get) Token: 0x06014059 RID: 82009 RVA: 0x004E58A4 File Offset: 0x004E3AA4
			// (set) Token: 0x0601405A RID: 82010 RVA: 0x000AC5A8 File Offset: 0x000AA7A8
			public unsafe IFullArtAndIconSource __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup._GetEnumerator_d__24.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IFullArtAndIconSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup._GetEnumerator_d__24.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006792 RID: 26514
			// (get) Token: 0x0601405B RID: 82011 RVA: 0x004E58D4 File Offset: 0x004E3AD4
			// (set) Token: 0x0601405C RID: 82012 RVA: 0x000AC5C7 File Offset: 0x000AA7C7
			public unsafe IdentifiableTypeGroup __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup._GetEnumerator_d__24.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup._GetEnumerator_d__24.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006793 RID: 26515
			// (get) Token: 0x0601405D RID: 82013 RVA: 0x004E5904 File Offset: 0x004E3B04
			// (set) Token: 0x0601405E RID: 82014 RVA: 0x000AC5E6 File Offset: 0x000AA7E6
			public unsafe IEnumerator<IdentifiableType> __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup._GetEnumerator_d__24.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableTypeGroup._GetEnumerator_d__24.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CEDC RID: 52956
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400CEDD RID: 52957
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400CEDE RID: 52958
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400CEDF RID: 52959
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x0400CEE0 RID: 52960
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400CEE1 RID: 52961
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400CEE2 RID: 52962
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400CEE3 RID: 52963
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x0400CEE4 RID: 52964
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_IFullArtAndIconSource__get_Current_Private_Virtual_Final_New_get_IFullArtAndIconSource_0;

			// Token: 0x0400CEE5 RID: 52965
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400CEE6 RID: 52966
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
