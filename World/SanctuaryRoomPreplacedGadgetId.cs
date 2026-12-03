using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000445 RID: 1093
	[Serializable]
	public sealed class SanctuaryRoomPreplacedGadgetId : ValueType
	{
		// Token: 0x06005EDA RID: 24282 RVA: 0x0020BE48 File Offset: 0x0020A048
		// Note: this type is marked as 'beforefieldinit'.
		static SanctuaryRoomPreplacedGadgetId()
		{
			Il2CppClassPointerStore<SanctuaryRoomPreplacedGadgetId>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "SanctuaryRoomPreplacedGadgetId");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadgetId>.NativeClassPtr);
			SanctuaryRoomPreplacedGadgetId.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadgetId>.NativeClassPtr, "_value");
			SanctuaryRoomPreplacedGadgetId.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadgetId>.NativeClassPtr, 100675543);
			SanctuaryRoomPreplacedGadgetId.NativeMethodInfoPtr_get_Value_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadgetId>.NativeClassPtr, 100675544);
			SanctuaryRoomPreplacedGadgetId.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadgetId>.NativeClassPtr, 100675545);
			SanctuaryRoomPreplacedGadgetId.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SanctuaryRoomPreplacedGadgetId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadgetId>.NativeClassPtr, 100675546);
			SanctuaryRoomPreplacedGadgetId.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadgetId>.NativeClassPtr, 100675547);
			SanctuaryRoomPreplacedGadgetId.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadgetId>.NativeClassPtr, 100675548);
			SanctuaryRoomPreplacedGadgetId.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SanctuaryRoomPreplacedGadgetId_SanctuaryRoomPreplacedGadgetId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadgetId>.NativeClassPtr, 100675549);
			SanctuaryRoomPreplacedGadgetId.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SanctuaryRoomPreplacedGadgetId_SanctuaryRoomPreplacedGadgetId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadgetId>.NativeClassPtr, 100675550);
		}

		// Token: 0x06005EDB RID: 24283 RVA: 0x0020BF2C File Offset: 0x0020A12C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 99017, RefRangeEnd = 99022, XrefRangeStart = 99017, XrefRangeEnd = 99022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SanctuaryRoomPreplacedGadgetId(string value) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadgetId>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomPreplacedGadgetId.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001E71 RID: 7793
		// (get) Token: 0x06005EDC RID: 24284 RVA: 0x0020BF7C File Offset: 0x0020A17C
		public unsafe string Value
		{
			[CallerCount(120)]
			[CachedScanResults(RefRangeStart = 29622, RefRangeEnd = 29742, XrefRangeStart = 29622, XrefRangeEnd = 29742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomPreplacedGadgetId.NativeMethodInfoPtr_get_Value_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005EDD RID: 24285 RVA: 0x0020BFB8 File Offset: 0x0020A1B8
		[CallerCount(120)]
		[CachedScanResults(RefRangeStart = 29622, RefRangeEnd = 29742, XrefRangeStart = 29622, XrefRangeEnd = 29742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomPreplacedGadgetId.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005EDE RID: 24286 RVA: 0x0020BFF4 File Offset: 0x0020A1F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141111, XrefRangeEnd = 141112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(SanctuaryRoomPreplacedGadgetId other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomPreplacedGadgetId.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SanctuaryRoomPreplacedGadgetId_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005EDF RID: 24287 RVA: 0x0020C04C File Offset: 0x0020A24C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141112, XrefRangeEnd = 141116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomPreplacedGadgetId.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005EE0 RID: 24288 RVA: 0x0020C0A0 File Offset: 0x0020A2A0
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomPreplacedGadgetId.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005EE1 RID: 24289 RVA: 0x0020C0E4 File Offset: 0x0020A2E4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 141117, RefRangeEnd = 141121, XrefRangeStart = 141116, XrefRangeEnd = 141117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(SanctuaryRoomPreplacedGadgetId left, SanctuaryRoomPreplacedGadgetId right)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(left));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(right));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomPreplacedGadgetId.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SanctuaryRoomPreplacedGadgetId_SanctuaryRoomPreplacedGadgetId_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005EE2 RID: 24290 RVA: 0x0020C144 File Offset: 0x0020A344
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 141122, RefRangeEnd = 141124, XrefRangeStart = 141121, XrefRangeEnd = 141122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(SanctuaryRoomPreplacedGadgetId left, SanctuaryRoomPreplacedGadgetId right)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(left));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(right));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomPreplacedGadgetId.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SanctuaryRoomPreplacedGadgetId_SanctuaryRoomPreplacedGadgetId_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005EE3 RID: 24291 RVA: 0x00033A56 File Offset: 0x00031C56
		public SanctuaryRoomPreplacedGadgetId(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x06005EE4 RID: 24292 RVA: 0x00033A5F File Offset: 0x00031C5F
		public SanctuaryRoomPreplacedGadgetId() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SanctuaryRoomPreplacedGadgetId>.NativeClassPtr))
		{
		}

		// Token: 0x17001E70 RID: 7792
		// (get) Token: 0x06005EE5 RID: 24293 RVA: 0x0020C1A4 File Offset: 0x0020A3A4
		// (set) Token: 0x06005EE6 RID: 24294 RVA: 0x00033A71 File Offset: 0x00031C71
		public unsafe string _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomPreplacedGadgetId.NativeFieldInfoPtr__value);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomPreplacedGadgetId.NativeFieldInfoPtr__value), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003E03 RID: 15875
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x04003E04 RID: 15876
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04003E05 RID: 15877
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_String_0;

		// Token: 0x04003E06 RID: 15878
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04003E07 RID: 15879
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SanctuaryRoomPreplacedGadgetId_0;

		// Token: 0x04003E08 RID: 15880
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04003E09 RID: 15881
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04003E0A RID: 15882
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SanctuaryRoomPreplacedGadgetId_SanctuaryRoomPreplacedGadgetId_0;

		// Token: 0x04003E0B RID: 15883
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SanctuaryRoomPreplacedGadgetId_SanctuaryRoomPreplacedGadgetId_0;
	}
}
