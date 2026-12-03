using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AF5 RID: 2805
	public class Vector3V01 : PersistedDataSet
	{
		// Token: 0x0600E67F RID: 59007 RVA: 0x003C675C File Offset: 0x003C495C
		// Note: this type is marked as 'beforefieldinit'.
		static Vector3V01()
		{
			Il2CppClassPointerStore<Vector3V01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "Vector3V01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr);
			Vector3V01.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr, "Value");
			Vector3V01.NativeFieldInfoPtr_ROT_APPROX_TOLERANCE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr, "ROT_APPROX_TOLERANCE");
			Vector3V01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr, 100691038);
			Vector3V01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr, 100691039);
			Vector3V01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr, 100691040);
			Vector3V01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr, 100691041);
			Vector3V01.NativeMethodInfoPtr_Load_Public_Static_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr, 100691042);
			Vector3V01.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr, 100691043);
			Vector3V01.NativeMethodInfoPtr_Equals_Public_Boolean_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr, 100691044);
			Vector3V01.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr, 100691045);
			Vector3V01.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr, 100691046);
			Vector3V01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_Vector3V01_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr, 100691047);
			Vector3V01.NativeMethodInfoPtr_AssertAreApproximatelyEqual_Public_Static_Void_Vector3V01_Vector3V01_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr, 100691048);
			Vector3V01.NativeMethodInfoPtr_AssertAreApproximatelyEqual_Internal_Static_Void_Vector3V01_Vector3V01_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr, 100691049);
			Vector3V01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr, 100691050);
		}

		// Token: 0x170049CA RID: 18890
		// (get) Token: 0x0600E680 RID: 59008 RVA: 0x003C68B8 File Offset: 0x003C4AB8
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289087, XrefRangeEnd = 289089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Vector3V01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170049CB RID: 18891
		// (get) Token: 0x0600E681 RID: 59009 RVA: 0x003C68FC File Offset: 0x003C4AFC
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Vector3V01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E682 RID: 59010 RVA: 0x003C6944 File Offset: 0x003C4B44
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Vector3V01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E683 RID: 59011 RVA: 0x003C6994 File Offset: 0x003C4B94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289089, XrefRangeEnd = 289090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Vector3V01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E684 RID: 59012 RVA: 0x003C69E4 File Offset: 0x003C4BE4
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 289095, RefRangeEnd = 289123, XrefRangeStart = 289090, XrefRangeEnd = 289095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3V01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3V01.NativeMethodInfoPtr_Load_Public_Static_Vector3V01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
		}

		// Token: 0x0600E685 RID: 59013 RVA: 0x003C6A28 File Offset: 0x003C4C28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289123, XrefRangeEnd = 289125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Il2CppSystem.Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Vector3V01.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600E686 RID: 59014 RVA: 0x003C6A80 File Offset: 0x003C4C80
		[CallerCount(0)]
		public unsafe bool Equals(Vector3V01 v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(v);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3V01.NativeMethodInfoPtr_Equals_Public_Boolean_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600E687 RID: 59015 RVA: 0x003C6AD0 File Offset: 0x003C4CD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289125, XrefRangeEnd = 289128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Vector3V01.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600E688 RID: 59016 RVA: 0x003C6B18 File Offset: 0x003C4D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289128, XrefRangeEnd = 289129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Vector3V01.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600E689 RID: 59017 RVA: 0x003C6B5C File Offset: 0x003C4D5C
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(Vector3V01 expected, Vector3V01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3V01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_Vector3V01_Vector3V01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E68A RID: 59018 RVA: 0x003C6BA4 File Offset: 0x003C4DA4
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreApproximatelyEqual(Vector3V01 expected, Vector3V01 actual, float tolerance)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tolerance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3V01.NativeMethodInfoPtr_AssertAreApproximatelyEqual_Public_Static_Void_Vector3V01_Vector3V01_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E68B RID: 59019 RVA: 0x003C6BFC File Offset: 0x003C4DFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289129, XrefRangeEnd = 289134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreApproximatelyEqual(Vector3V01 rot1, Vector3V01 rot2, Il2CppSystem.Object rOtApproxTolerance)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(rot1);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rot2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rOtApproxTolerance);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3V01.NativeMethodInfoPtr_AssertAreApproximatelyEqual_Internal_Static_Void_Vector3V01_Vector3V01_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E68C RID: 59020 RVA: 0x003C6C58 File Offset: 0x003C4E58
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3V01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Vector3V01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vector3V01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E68D RID: 59021 RVA: 0x0007BCEA File Offset: 0x00079EEA
		public Vector3V01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049C8 RID: 18888
		// (get) Token: 0x0600E68E RID: 59022 RVA: 0x003C6C94 File Offset: 0x003C4E94
		// (set) Token: 0x0600E68F RID: 59023 RVA: 0x0007BCF3 File Offset: 0x00079EF3
		public unsafe Vector3 Value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Vector3V01.NativeFieldInfoPtr_Value);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Vector3V01.NativeFieldInfoPtr_Value)) = value;
			}
		}

		// Token: 0x170049C9 RID: 18889
		// (get) Token: 0x0600E690 RID: 59024 RVA: 0x003C6CBC File Offset: 0x003C4EBC
		// (set) Token: 0x0600E691 RID: 59025 RVA: 0x0007BD0E File Offset: 0x00079F0E
		public unsafe static float ROT_APPROX_TOLERANCE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(Vector3V01.NativeFieldInfoPtr_ROT_APPROX_TOLERANCE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Vector3V01.NativeFieldInfoPtr_ROT_APPROX_TOLERANCE, (void*)(&value));
			}
		}

		// Token: 0x040095C8 RID: 38344
		private static readonly IntPtr NativeFieldInfoPtr_Value;

		// Token: 0x040095C9 RID: 38345
		private static readonly IntPtr NativeFieldInfoPtr_ROT_APPROX_TOLERANCE;

		// Token: 0x040095CA RID: 38346
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040095CB RID: 38347
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040095CC RID: 38348
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040095CD RID: 38349
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040095CE RID: 38350
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_Vector3V01_BinaryReader_0;

		// Token: 0x040095CF RID: 38351
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040095D0 RID: 38352
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Boolean_Vector3V01_0;

		// Token: 0x040095D1 RID: 38353
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040095D2 RID: 38354
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040095D3 RID: 38355
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_Vector3V01_Vector3V01_0;

		// Token: 0x040095D4 RID: 38356
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreApproximatelyEqual_Public_Static_Void_Vector3V01_Vector3V01_Single_0;

		// Token: 0x040095D5 RID: 38357
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreApproximatelyEqual_Internal_Static_Void_Vector3V01_Vector3V01_Object_0;

		// Token: 0x040095D6 RID: 38358
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
