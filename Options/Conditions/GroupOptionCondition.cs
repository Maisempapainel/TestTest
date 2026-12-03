using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Event.Query;

namespace Il2CppMonomiPark.SlimeRancher.Options.Conditions
{
	// Token: 0x02000B43 RID: 2883
	public class GroupOptionCondition : OptionConditionAsset
	{
		// Token: 0x0600EC96 RID: 60566 RVA: 0x003D9FC8 File Offset: 0x003D81C8
		// Note: this type is marked as 'beforefieldinit'.
		static GroupOptionCondition()
		{
			Il2CppClassPointerStore<GroupOptionCondition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options.Conditions", "GroupOptionCondition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GroupOptionCondition>.NativeClassPtr);
			GroupOptionCondition.NativeFieldInfoPtr__operation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GroupOptionCondition>.NativeClassPtr, "_operation");
			GroupOptionCondition.NativeFieldInfoPtr__conditions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GroupOptionCondition>.NativeClassPtr, "_conditions");
			GroupOptionCondition.NativeMethodInfoPtr_IsSatisfied_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroupOptionCondition>.NativeClassPtr, 100692478);
			GroupOptionCondition.NativeMethodInfoPtr_IsSubConditionSatisfied_Private_Static_Boolean_IOptionCondition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroupOptionCondition>.NativeClassPtr, 100692479);
			GroupOptionCondition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroupOptionCondition>.NativeClassPtr, 100692480);
		}

		// Token: 0x0600EC97 RID: 60567 RVA: 0x003DA05C File Offset: 0x003D825C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305866, XrefRangeEnd = 305876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsSatisfied()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GroupOptionCondition.NativeMethodInfoPtr_IsSatisfied_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EC98 RID: 60568 RVA: 0x003DA0A4 File Offset: 0x003D82A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305876, XrefRangeEnd = 305880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSubConditionSatisfied(IOptionCondition condition)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(condition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GroupOptionCondition.NativeMethodInfoPtr_IsSubConditionSatisfied_Private_Static_Boolean_IOptionCondition_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EC99 RID: 60569 RVA: 0x003DA0E8 File Offset: 0x003D82E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305880, XrefRangeEnd = 305885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GroupOptionCondition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GroupOptionCondition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GroupOptionCondition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC9A RID: 60570 RVA: 0x0007F3DA File Offset: 0x0007D5DA
		public GroupOptionCondition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004C29 RID: 19497
		// (get) Token: 0x0600EC9B RID: 60571 RVA: 0x003DA124 File Offset: 0x003D8324
		// (set) Token: 0x0600EC9C RID: 60572 RVA: 0x0007F3E3 File Offset: 0x0007D5E3
		public unsafe CompositeQueryComponent.BoolOperation _operation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GroupOptionCondition.NativeFieldInfoPtr__operation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GroupOptionCondition.NativeFieldInfoPtr__operation)) = value;
			}
		}

		// Token: 0x17004C2A RID: 19498
		// (get) Token: 0x0600EC9D RID: 60573 RVA: 0x003DA14C File Offset: 0x003D834C
		// (set) Token: 0x0600EC9E RID: 60574 RVA: 0x0007F3FE File Offset: 0x0007D5FE
		public unsafe Il2CppReferenceArray<OptionConditionAsset> _conditions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GroupOptionCondition.NativeFieldInfoPtr__conditions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<OptionConditionAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GroupOptionCondition.NativeFieldInfoPtr__conditions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009994 RID: 39316
		private static readonly IntPtr NativeFieldInfoPtr__operation;

		// Token: 0x04009995 RID: 39317
		private static readonly IntPtr NativeFieldInfoPtr__conditions;

		// Token: 0x04009996 RID: 39318
		private static readonly IntPtr NativeMethodInfoPtr_IsSatisfied_Public_Virtual_Boolean_0;

		// Token: 0x04009997 RID: 39319
		private static readonly IntPtr NativeMethodInfoPtr_IsSubConditionSatisfied_Private_Static_Boolean_IOptionCondition_0;

		// Token: 0x04009998 RID: 39320
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
