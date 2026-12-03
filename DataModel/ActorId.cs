using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D00 RID: 3328
	[StructLayout(LayoutKind.Explicit)]
	public struct ActorId
	{
		// Token: 0x06011227 RID: 70183 RVA: 0x004543B0 File Offset: 0x004525B0
		// Note: this type is marked as 'beforefieldinit'.
		static ActorId()
		{
			Il2CppClassPointerStore<ActorId>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "ActorId");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActorId>.NativeClassPtr);
			ActorId.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorId>.NativeClassPtr, "Value");
			ActorId.NativeMethodInfoPtr__ctor_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorId>.NativeClassPtr, 100696778);
			ActorId.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorId>.NativeClassPtr, 100696779);
			ActorId.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorId>.NativeClassPtr, 100696780);
			ActorId.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorId>.NativeClassPtr, 100696781);
			ActorId.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_ActorId_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorId>.NativeClassPtr, 100696782);
			ActorId.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_ActorId_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorId>.NativeClassPtr, 100696783);
			ActorId.NativeMethodInfoPtr_ToUnstableString_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorId>.NativeClassPtr, 100696784);
			ActorId.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorId>.NativeClassPtr, 100696785);
			ActorId.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorId>.NativeClassPtr, 100696786);
			ActorId.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorId>.NativeClassPtr, 100696787);
			ActorId.NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_ActorId_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorId>.NativeClassPtr, 100696788);
			ActorId.NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_ActorId_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorId>.NativeClassPtr, 100696789);
			ActorId.NativeMethodInfoPtr_op_LessThanOrEqual_Public_Static_Boolean_ActorId_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorId>.NativeClassPtr, 100696790);
			ActorId.NativeMethodInfoPtr_op_GreaterThanOrEqual_Public_Static_Boolean_ActorId_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorId>.NativeClassPtr, 100696791);
		}

		// Token: 0x06011228 RID: 70184 RVA: 0x0045450C File Offset: 0x0045270C
		[CallerCount(37)]
		[CachedScanResults(RefRangeStart = 100738, RefRangeEnd = 100775, XrefRangeStart = 100738, XrefRangeEnd = 100775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorId(long value)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorId.NativeMethodInfoPtr__ctor_Public_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011229 RID: 70185 RVA: 0x00454540 File Offset: 0x00452740
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 339385, RefRangeEnd = 339395, XrefRangeStart = 339385, XrefRangeEnd = 339385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(ActorId other)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref other;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorId.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ActorId_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601122A RID: 70186 RVA: 0x00454580 File Offset: 0x00452780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 339395, XrefRangeEnd = 339398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorId.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601122B RID: 70187 RVA: 0x004545C4 File Offset: 0x004527C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 339399, RefRangeEnd = 339400, XrefRangeStart = 339398, XrefRangeEnd = 339399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorId.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601122C RID: 70188 RVA: 0x004545F4 File Offset: 0x004527F4
		[CallerCount(2252)]
		[CachedScanResults(RefRangeStart = 339400, RefRangeEnd = 341652, XrefRangeStart = 339400, XrefRangeEnd = 339400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(ActorId left, ActorId right)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref left;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorId.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_ActorId_ActorId_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601122D RID: 70189 RVA: 0x00454640 File Offset: 0x00452840
		[CallerCount(543)]
		[CachedScanResults(RefRangeStart = 341652, RefRangeEnd = 342195, XrefRangeStart = 341652, XrefRangeEnd = 341652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(ActorId left, ActorId right)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref left;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorId.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_ActorId_ActorId_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601122E RID: 70190 RVA: 0x0045468C File Offset: 0x0045288C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 342196, RefRangeEnd = 342206, XrefRangeStart = 342195, XrefRangeEnd = 342196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToUnstableString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorId.NativeMethodInfoPtr_ToUnstableString_Public_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0601122F RID: 70191 RVA: 0x004546B8 File Offset: 0x004528B8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 342196, RefRangeEnd = 342206, XrefRangeStart = 342196, XrefRangeEnd = 342206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorId.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06011230 RID: 70192 RVA: 0x004546E4 File Offset: 0x004528E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342206, XrefRangeEnd = 342207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(ActorId other)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref other;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorId.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_ActorId_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011231 RID: 70193 RVA: 0x00454724 File Offset: 0x00452924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342207, XrefRangeEnd = 342211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object obj)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorId.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011232 RID: 70194 RVA: 0x00454768 File Offset: 0x00452968
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342211, XrefRangeEnd = 342212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator <(ActorId left, ActorId right)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref left;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorId.NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_ActorId_ActorId_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011233 RID: 70195 RVA: 0x004547B4 File Offset: 0x004529B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342212, XrefRangeEnd = 342213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator >(ActorId left, ActorId right)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref left;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorId.NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_ActorId_ActorId_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011234 RID: 70196 RVA: 0x00454800 File Offset: 0x00452A00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342213, XrefRangeEnd = 342214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator <=(ActorId left, ActorId right)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref left;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorId.NativeMethodInfoPtr_op_LessThanOrEqual_Public_Static_Boolean_ActorId_ActorId_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011235 RID: 70197 RVA: 0x0045484C File Offset: 0x00452A4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342214, XrefRangeEnd = 342215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator >=(ActorId left, ActorId right)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref left;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorId.NativeMethodInfoPtr_op_GreaterThanOrEqual_Public_Static_Boolean_ActorId_ActorId_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011236 RID: 70198 RVA: 0x0009355B File Offset: 0x0009175B
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ActorId>.NativeClassPtr, ref this));
		}

		// Token: 0x0400B1C6 RID: 45510
		private static readonly IntPtr NativeFieldInfoPtr_Value;

		// Token: 0x0400B1C7 RID: 45511
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_0;

		// Token: 0x0400B1C8 RID: 45512
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ActorId_0;

		// Token: 0x0400B1C9 RID: 45513
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400B1CA RID: 45514
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400B1CB RID: 45515
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_ActorId_ActorId_0;

		// Token: 0x0400B1CC RID: 45516
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_ActorId_ActorId_0;

		// Token: 0x0400B1CD RID: 45517
		private static readonly IntPtr NativeMethodInfoPtr_ToUnstableString_Public_String_0;

		// Token: 0x0400B1CE RID: 45518
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400B1CF RID: 45519
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_ActorId_0;

		// Token: 0x0400B1D0 RID: 45520
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x0400B1D1 RID: 45521
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_ActorId_ActorId_0;

		// Token: 0x0400B1D2 RID: 45522
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_ActorId_ActorId_0;

		// Token: 0x0400B1D3 RID: 45523
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThanOrEqual_Public_Static_Boolean_ActorId_ActorId_0;

		// Token: 0x0400B1D4 RID: 45524
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThanOrEqual_Public_Static_Boolean_ActorId_ActorId_0;

		// Token: 0x0400B1D5 RID: 45525
		[FieldOffset(0)]
		public readonly long Value;
	}
}
