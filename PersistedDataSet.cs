using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AAC RID: 2732
	public class PersistedDataSet : Il2CppSystem.Object
	{
		// Token: 0x0600DF20 RID: 57120 RVA: 0x003AF32C File Offset: 0x003AD52C
		// Note: this type is marked as 'beforefieldinit'.
		static PersistedDataSet()
		{
			Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PersistedDataSet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr);
			PersistedDataSet.NativeFieldInfoPtr_SECTION_SEPARATOR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "SECTION_SEPARATOR");
			PersistedDataSet.NativeFieldInfoPtr_ELEMENT_SEPARATOR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "ELEMENT_SEPARATOR");
			PersistedDataSet.NativeFieldInfoPtr_DATA_PAYLOAD_BEGIN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "DATA_PAYLOAD_BEGIN");
			PersistedDataSet.NativeFieldInfoPtr_DATA_PAYLOAD_END = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "DATA_PAYLOAD_END");
			PersistedDataSet.NativeMethodInfoPtr_get_Identifier_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690025);
			PersistedDataSet.NativeMethodInfoPtr_get_Version_Public_Virtual_New_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690026);
			PersistedDataSet.NativeMethodInfoPtr_Load_Public_Virtual_Final_New_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690027);
			PersistedDataSet.NativeMethodInfoPtr_TryLoadAtEnd_Public_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690028);
			PersistedDataSet.NativeMethodInfoPtr_Load_Public_Virtual_New_Void_Stream_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690029);
			PersistedDataSet.NativeMethodInfoPtr_IsValidHeader_Protected_Virtual_New_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690030);
			PersistedDataSet.NativeMethodInfoPtr_LoadData_Protected_Abstract_Virtual_New_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690031);
			PersistedDataSet.NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690032);
			PersistedDataSet.NativeMethodInfoPtr_WriteHeader_Protected_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690033);
			PersistedDataSet.NativeMethodInfoPtr_WriteData_Protected_Abstract_Virtual_New_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690034);
			PersistedDataSet.NativeMethodInfoPtr_ReadSectionSeparator_Protected_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690035);
			PersistedDataSet.NativeMethodInfoPtr_ReadElementSeparator_Protected_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690036);
			PersistedDataSet.NativeMethodInfoPtr_ReadDataPayloadBegin_Protected_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690037);
			PersistedDataSet.NativeMethodInfoPtr_ReadDataPayloadEnd_Protected_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690038);
			PersistedDataSet.NativeMethodInfoPtr_WriteDataPayloadBegin_Protected_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690039);
			PersistedDataSet.NativeMethodInfoPtr_WriteDataPayloadEnd_Protected_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690040);
			PersistedDataSet.NativeMethodInfoPtr_WriteElementSeparator_Protected_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690041);
			PersistedDataSet.NativeMethodInfoPtr_WriteSectionSeparator_Protected_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690042);
			PersistedDataSet.NativeMethodInfoPtr_DebugCheckDataPayloadEndNext_Protected_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690043);
			PersistedDataSet.NativeMethodInfoPtr_DebugCheckOurHeaderIdentifierNext_Protected_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690044);
			PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690045);
			PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_Void_BinaryReader_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690046);
			PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690047);
			PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Int64_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690048);
			PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Single_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690049);
			PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Double_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690050);
			PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690051);
			PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_BinaryReader_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690052);
			PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_Void_BinaryReader_Func_2_BinaryReader_T_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690053);
			PersistedDataSet.NativeMethodInfoPtr_LoadDictionary_Protected_Dictionary_2_TKey_TValue_BinaryReader_Func_2_BinaryReader_TKey_Func_2_BinaryReader_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690054);
			PersistedDataSet.NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690055);
			PersistedDataSet.NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690056);
			PersistedDataSet.NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690057);
			PersistedDataSet.NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690058);
			PersistedDataSet.NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690059);
			PersistedDataSet.NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690060);
			PersistedDataSet.NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Action_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690061);
			PersistedDataSet.NativeMethodInfoPtr_WriteDictionary_Protected_Void_BinaryWriter_Dictionary_2_TKey_TValue_Action_2_BinaryWriter_TKey_Action_2_BinaryWriter_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690062);
			PersistedDataSet.NativeMethodInfoPtr_WriteNullable_Protected_Static_Void_BinaryWriter_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690063);
			PersistedDataSet.NativeMethodInfoPtr_LoadNullable_Protected_Static_Void_BinaryReader_byref_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690064);
			PersistedDataSet.NativeMethodInfoPtr_WriteNullable_Protected_Static_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690065);
			PersistedDataSet.NativeMethodInfoPtr_LoadNullable_Protected_Static_Void_BinaryReader_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690066);
			PersistedDataSet.NativeMethodInfoPtr_WriteNullable_Protected_Void_BinaryWriter_Nullable_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690067);
			PersistedDataSet.NativeMethodInfoPtr_WriteNullable_Protected_Void_BinaryWriter_Nullable_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690068);
			PersistedDataSet.NativeMethodInfoPtr_LoadNullable_Protected_Void_BinaryReader_byref_Nullable_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690069);
			PersistedDataSet.NativeMethodInfoPtr_LoadNullable_Protected_Void_BinaryReader_byref_Nullable_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690070);
			PersistedDataSet.NativeMethodInfoPtr_LoadPersistable_Protected_Static_T_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690071);
			PersistedDataSet.NativeMethodInfoPtr_WritePersistable_Protected_Static_Void_BinaryWriter_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690072);
			PersistedDataSet.NativeMethodInfoPtr_UpgradeFrom_Protected_Static_Dictionary_2_String_T_Dictionary_2_Vector3V01_T_Dictionary_2_Vector3_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690073);
			PersistedDataSet.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, 100690074);
		}

		// Token: 0x17004706 RID: 18182
		// (get) Token: 0x0600DF21 RID: 57121 RVA: 0x003AF794 File Offset: 0x003AD994
		public unsafe virtual string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270079, XrefRangeEnd = 270081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PersistedDataSet.NativeMethodInfoPtr_get_Identifier_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004707 RID: 18183
		// (get) Token: 0x0600DF22 RID: 57122 RVA: 0x003AF7D8 File Offset: 0x003AD9D8
		public unsafe virtual uint Version
		{
			[CallerCount(354)]
			[CachedScanResults(RefRangeStart = 44584, RefRangeEnd = 44938, XrefRangeStart = 44584, XrefRangeEnd = 44938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PersistedDataSet.NativeMethodInfoPtr_get_Version_Public_Virtual_New_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DF23 RID: 57123 RVA: 0x003AF820 File Offset: 0x003ADA20
		[CallerCount(232)]
		[CachedScanResults(RefRangeStart = 270081, RefRangeEnd = 270313, XrefRangeStart = 270081, XrefRangeEnd = 270081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Load(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_Load_Public_Virtual_Final_New_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF24 RID: 57124 RVA: 0x003AF864 File Offset: 0x003ADA64
		[CallerCount(232)]
		[CachedScanResults(RefRangeStart = 270081, RefRangeEnd = 270313, XrefRangeStart = 270081, XrefRangeEnd = 270313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryLoadAtEnd(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_TryLoadAtEnd_Public_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF25 RID: 57125 RVA: 0x003AF8A8 File Offset: 0x003ADAA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270313, XrefRangeEnd = 270318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Load(Stream stream, bool skipPayloadEnd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipPayloadEnd;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PersistedDataSet.NativeMethodInfoPtr_Load_Public_Virtual_New_Void_Stream_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF26 RID: 57126 RVA: 0x003AF904 File Offset: 0x003ADB04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270318, XrefRangeEnd = 270319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsValidHeader(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PersistedDataSet.NativeMethodInfoPtr_IsValidHeader_Protected_Virtual_New_Boolean_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600DF27 RID: 57127 RVA: 0x003AF95C File Offset: 0x003ADB5C
		[CallerCount(0)]
		public unsafe virtual void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PersistedDataSet.NativeMethodInfoPtr_LoadData_Protected_Abstract_Virtual_New_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF28 RID: 57128 RVA: 0x003AF9AC File Offset: 0x003ADBAC
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 270325, RefRangeEnd = 270775, XrefRangeStart = 270319, XrefRangeEnd = 270325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Write(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF29 RID: 57129 RVA: 0x003AF9F0 File Offset: 0x003ADBF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270775, XrefRangeEnd = 270776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteHeader(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_WriteHeader_Protected_Void_BinaryWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF2A RID: 57130 RVA: 0x003AFA34 File Offset: 0x003ADC34
		[CallerCount(0)]
		public unsafe virtual void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PersistedDataSet.NativeMethodInfoPtr_WriteData_Protected_Abstract_Virtual_New_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF2B RID: 57131 RVA: 0x003AFA84 File Offset: 0x003ADC84
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 270776, RefRangeEnd = 270794, XrefRangeStart = 270776, XrefRangeEnd = 270776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadSectionSeparator(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_ReadSectionSeparator_Protected_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF2C RID: 57132 RVA: 0x003AFAC8 File Offset: 0x003ADCC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 270794, RefRangeEnd = 270796, XrefRangeStart = 270794, XrefRangeEnd = 270794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadElementSeparator(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_ReadElementSeparator_Protected_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF2D RID: 57133 RVA: 0x003AFB0C File Offset: 0x003ADD0C
		[CallerCount(0)]
		public unsafe void ReadDataPayloadBegin(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_ReadDataPayloadBegin_Protected_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF2E RID: 57134 RVA: 0x003AFB50 File Offset: 0x003ADD50
		[CallerCount(0)]
		public unsafe void ReadDataPayloadEnd(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_ReadDataPayloadEnd_Protected_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF2F RID: 57135 RVA: 0x003AFB94 File Offset: 0x003ADD94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270796, XrefRangeEnd = 270797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteDataPayloadBegin(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_WriteDataPayloadBegin_Protected_Void_BinaryWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF30 RID: 57136 RVA: 0x003AFBD8 File Offset: 0x003ADDD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270797, XrefRangeEnd = 270798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteDataPayloadEnd(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_WriteDataPayloadEnd_Protected_Void_BinaryWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF31 RID: 57137 RVA: 0x003AFC1C File Offset: 0x003ADE1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 270799, RefRangeEnd = 270800, XrefRangeStart = 270798, XrefRangeEnd = 270799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteElementSeparator(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_WriteElementSeparator_Protected_Void_BinaryWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF32 RID: 57138 RVA: 0x003AFC60 File Offset: 0x003ADE60
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 270801, RefRangeEnd = 270819, XrefRangeStart = 270800, XrefRangeEnd = 270801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteSectionSeparator(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_WriteSectionSeparator_Protected_Void_BinaryWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF33 RID: 57139 RVA: 0x003AFCA4 File Offset: 0x003ADEA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270819, XrefRangeEnd = 270823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DebugCheckDataPayloadEndNext(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_DebugCheckDataPayloadEndNext_Protected_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600DF34 RID: 57140 RVA: 0x003AFCF4 File Offset: 0x003ADEF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270823, XrefRangeEnd = 270828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DebugCheckOurHeaderIdentifierNext(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_DebugCheckOurHeaderIdentifierNext_Protected_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600DF35 RID: 57141 RVA: 0x003AFD44 File Offset: 0x003ADF44
		[CallerCount(71)]
		[CachedScanResults(RefRangeStart = 270851, RefRangeEnd = 270922, XrefRangeStart = 270828, XrefRangeEnd = 270851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<T> LoadList<T>(BinaryReader reader) where T : new()
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_LoadList_Protected_Static_List_1_T_BinaryReader_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr3) : null;
		}

		// Token: 0x0600DF36 RID: 57142 RVA: 0x003AFD88 File Offset: 0x003ADF88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270922, XrefRangeEnd = 270936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadList<T>(BinaryReader reader, List<T> outResults) where T : new()
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outResults);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_LoadList_Protected_Static_Void_BinaryReader_List_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF37 RID: 57143 RVA: 0x003AFDD0 File Offset: 0x003ADFD0
		[CallerCount(83)]
		[CachedScanResults(RefRangeStart = 270951, RefRangeEnd = 271034, XrefRangeStart = 270936, XrefRangeEnd = 270951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<T> LoadList<T>(BinaryReader reader, Func<int, T> transform)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Int32_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr3) : null;
		}

		// Token: 0x0600DF38 RID: 57144 RVA: 0x003AFE28 File Offset: 0x003AE028
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 271051, RefRangeEnd = 271053, XrefRangeStart = 271034, XrefRangeEnd = 271051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<T> LoadList<T>(BinaryReader reader, Func<long, T> transform)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Int64_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr3) : null;
		}

		// Token: 0x0600DF39 RID: 57145 RVA: 0x003AFE80 File Offset: 0x003AE080
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<T> LoadList<T>(BinaryReader reader, Func<float, T> transform)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Single_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr3) : null;
		}

		// Token: 0x0600DF3A RID: 57146 RVA: 0x003AFED8 File Offset: 0x003AE0D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 271068, RefRangeEnd = 271069, XrefRangeStart = 271053, XrefRangeEnd = 271068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<T> LoadList<T>(BinaryReader reader, Func<double, T> transform)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Double_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr3) : null;
		}

		// Token: 0x0600DF3B RID: 57147 RVA: 0x003AFF30 File Offset: 0x003AE130
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 271084, RefRangeEnd = 271112, XrefRangeStart = 271069, XrefRangeEnd = 271084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<T> LoadList<T>(BinaryReader reader, Func<string, T> transform)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_String_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr3) : null;
		}

		// Token: 0x0600DF3C RID: 57148 RVA: 0x003AFF88 File Offset: 0x003AE188
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 271119, RefRangeEnd = 271124, XrefRangeStart = 271112, XrefRangeEnd = 271119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<T> LoadList<T>(BinaryReader reader, Func<BinaryReader, T> readFunction)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(readFunction);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_BinaryReader_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr3) : null;
		}

		// Token: 0x0600DF3D RID: 57149 RVA: 0x003AFFE0 File Offset: 0x003AE1E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271124, XrefRangeEnd = 271127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadList<T>(BinaryReader reader, Func<BinaryReader, T> readFunction, List<T> items)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(readFunction);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(items);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_LoadList_Protected_Static_Void_BinaryReader_Func_2_BinaryReader_T_List_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF3E RID: 57150 RVA: 0x003B003C File Offset: 0x003AE23C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 271133, RefRangeEnd = 271153, XrefRangeStart = 271127, XrefRangeEnd = 271133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dictionary<TKey, TValue> LoadDictionary<TKey, TValue>(BinaryReader reader, Func<BinaryReader, TKey> keyLoad, Func<BinaryReader, TValue> valueLoad)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keyLoad);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(valueLoad);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_LoadDictionary_Protected_Dictionary_2_TKey_TValue_BinaryReader_Func_2_BinaryReader_TKey_Func_2_BinaryReader_TValue_0<TKey, TValue>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<TKey, TValue>>(intPtr3) : null;
		}

		// Token: 0x0600DF3F RID: 57151 RVA: 0x003B00B0 File Offset: 0x003AE2B0
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 271170, RefRangeEnd = 271247, XrefRangeStart = 271153, XrefRangeEnd = 271170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteList<T>(BinaryWriter writer, List<T> items)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(items);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF40 RID: 57152 RVA: 0x003B00F8 File Offset: 0x003AE2F8
		[CallerCount(92)]
		[CachedScanResults(RefRangeStart = 271265, RefRangeEnd = 271357, XrefRangeStart = 271247, XrefRangeEnd = 271265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteList<T>(BinaryWriter writer, List<T> items, Func<T, int> transform)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(items);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF41 RID: 57153 RVA: 0x003B0154 File Offset: 0x003AE354
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 271375, RefRangeEnd = 271377, XrefRangeStart = 271357, XrefRangeEnd = 271375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteList<T>(BinaryWriter writer, List<T> items, Func<T, long> transform)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(items);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Int64_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF42 RID: 57154 RVA: 0x003B01B0 File Offset: 0x003AE3B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271377, XrefRangeEnd = 271399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteList<T>(BinaryWriter writer, List<T> items, Func<T, float> transform)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(items);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Single_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF43 RID: 57155 RVA: 0x003B020C File Offset: 0x003AE40C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 271427, RefRangeEnd = 271433, XrefRangeStart = 271399, XrefRangeEnd = 271427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteList<T>(BinaryWriter writer, List<T> items, Func<T, double> transform)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(items);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Double_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF44 RID: 57156 RVA: 0x003B0268 File Offset: 0x003AE468
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 271444, RefRangeEnd = 271472, XrefRangeStart = 271433, XrefRangeEnd = 271444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteList<T>(BinaryWriter writer, List<T> items, Func<T, string> transform)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(items);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF45 RID: 57157 RVA: 0x003B02C4 File Offset: 0x003AE4C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 271479, RefRangeEnd = 271480, XrefRangeStart = 271472, XrefRangeEnd = 271479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteList<T>(BinaryWriter writer, List<T> items, Action<T> writeFunction)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(items);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(writeFunction);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Action_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF46 RID: 57158 RVA: 0x003B0320 File Offset: 0x003AE520
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 271489, RefRangeEnd = 271510, XrefRangeStart = 271480, XrefRangeEnd = 271489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteDictionary<TKey, TValue>(BinaryWriter writer, Dictionary<TKey, TValue> dict, Action<BinaryWriter, TKey> keyAction, Action<BinaryWriter, TValue> valueAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dict);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keyAction);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(valueAction);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_WriteDictionary_Protected_Void_BinaryWriter_Dictionary_2_TKey_TValue_Action_2_BinaryWriter_TKey_Action_2_BinaryWriter_TValue_0<TKey, TValue>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF47 RID: 57159 RVA: 0x003B039C File Offset: 0x003AE59C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271510, XrefRangeEnd = 271514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteNullable(BinaryWriter writer, Nullable<int> value)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_WriteNullable_Protected_Static_Void_BinaryWriter_Nullable_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF48 RID: 57160 RVA: 0x003B03EC File Offset: 0x003AE5EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271514, XrefRangeEnd = 271517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadNullable(BinaryReader reader, out Nullable<int> value)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_LoadNullable_Protected_Static_Void_BinaryReader_byref_Nullable_1_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			value = ((intPtr4 == 0) ? null : new Nullable<int>(intPtr4));
		}

		// Token: 0x0600DF49 RID: 57161 RVA: 0x003B0444 File Offset: 0x003AE644
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 271517, RefRangeEnd = 271522, XrefRangeStart = 271517, XrefRangeEnd = 271517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteNullable(BinaryWriter writer, string value)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_WriteNullable_Protected_Static_Void_BinaryWriter_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF4A RID: 57162 RVA: 0x003B048C File Offset: 0x003AE68C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 271525, RefRangeEnd = 271530, XrefRangeStart = 271522, XrefRangeEnd = 271525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadNullable(BinaryReader reader, out string value)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_LoadNullable_Protected_Static_Void_BinaryReader_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			value = IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600DF4B RID: 57163 RVA: 0x003B04DC File Offset: 0x003AE6DC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 271534, RefRangeEnd = 271545, XrefRangeStart = 271530, XrefRangeEnd = 271534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteNullable(BinaryWriter writer, Nullable<double> nullable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(nullable));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_WriteNullable_Protected_Void_BinaryWriter_Nullable_1_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF4C RID: 57164 RVA: 0x003B0538 File Offset: 0x003AE738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271545, XrefRangeEnd = 271549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteNullable(BinaryWriter writer, Nullable<float> nullable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(nullable));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_WriteNullable_Protected_Void_BinaryWriter_Nullable_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF4D RID: 57165 RVA: 0x003B0594 File Offset: 0x003AE794
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 271550, RefRangeEnd = 271561, XrefRangeStart = 271549, XrefRangeEnd = 271550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadNullable(BinaryReader reader, out Nullable<double> nullable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_LoadNullable_Protected_Void_BinaryReader_byref_Nullable_1_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			nullable = ((intPtr4 == 0) ? null : new Nullable<double>(intPtr4));
		}

		// Token: 0x0600DF4E RID: 57166 RVA: 0x003B05F8 File Offset: 0x003AE7F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271561, XrefRangeEnd = 271562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadNullable(BinaryReader reader, out Nullable<float> nullable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr_LoadNullable_Protected_Void_BinaryReader_byref_Nullable_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			nullable = ((intPtr4 == 0) ? null : new Nullable<float>(intPtr4));
		}

		// Token: 0x0600DF4F RID: 57167 RVA: 0x003B065C File Offset: 0x003AE85C
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 271564, RefRangeEnd = 271585, XrefRangeStart = 271562, XrefRangeEnd = 271564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T LoadPersistable<T>(BinaryReader reader) where T : class, new()
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_LoadPersistable_Protected_Static_T_BinaryReader_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x0600DF50 RID: 57168 RVA: 0x003B069C File Offset: 0x003AE89C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 271588, RefRangeEnd = 271608, XrefRangeStart = 271585, XrefRangeEnd = 271588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WritePersistable<T>(BinaryWriter writer, T instance) where T : class
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr* ptr2 = ptr + checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr);
			T ptr4;
			if (!typeof(T).IsValueType)
			{
				T t = instance;
				if (!(t is string))
				{
					ref T ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase);
					if (ref ptr3 != null)
					{
						ptr4 = ref ptr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
						{
							ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
						}
					}
				}
				else
				{
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(t as string);
				}
			}
			else
			{
				ptr4 = ref instance;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_WritePersistable_Protected_Static_Void_BinaryWriter_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF51 RID: 57169 RVA: 0x003B0730 File Offset: 0x003AE930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271608, XrefRangeEnd = 271646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<string, T> UpgradeFrom<T>(Dictionary<Vector3V01, T> legacy, Dictionary<Vector3, string> mapping)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacy);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mapping);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.MethodInfoStoreGeneric_UpgradeFrom_Protected_Static_Dictionary_2_String_T_Dictionary_2_Vector3V01_T_Dictionary_2_Vector3_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, T>>(intPtr3) : null;
		}

		// Token: 0x0600DF52 RID: 57170 RVA: 0x003B0788 File Offset: 0x003AE988
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PersistedDataSet() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF53 RID: 57171 RVA: 0x000776C3 File Offset: 0x000758C3
		public PersistedDataSet(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004702 RID: 18178
		// (get) Token: 0x0600DF54 RID: 57172 RVA: 0x003B07C4 File Offset: 0x003AE9C4
		// (set) Token: 0x0600DF55 RID: 57173 RVA: 0x000776CC File Offset: 0x000758CC
		public unsafe static short SECTION_SEPARATOR
		{
			get
			{
				short result;
				IL2CPP.il2cpp_field_static_get_value(PersistedDataSet.NativeFieldInfoPtr_SECTION_SEPARATOR, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PersistedDataSet.NativeFieldInfoPtr_SECTION_SEPARATOR, (void*)(&value));
			}
		}

		// Token: 0x17004703 RID: 18179
		// (get) Token: 0x0600DF56 RID: 57174 RVA: 0x003B07E0 File Offset: 0x003AE9E0
		// (set) Token: 0x0600DF57 RID: 57175 RVA: 0x000776DA File Offset: 0x000758DA
		public unsafe static short ELEMENT_SEPARATOR
		{
			get
			{
				short result;
				IL2CPP.il2cpp_field_static_get_value(PersistedDataSet.NativeFieldInfoPtr_ELEMENT_SEPARATOR, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PersistedDataSet.NativeFieldInfoPtr_ELEMENT_SEPARATOR, (void*)(&value));
			}
		}

		// Token: 0x17004704 RID: 18180
		// (get) Token: 0x0600DF58 RID: 57176 RVA: 0x003B07FC File Offset: 0x003AE9FC
		// (set) Token: 0x0600DF59 RID: 57177 RVA: 0x000776E8 File Offset: 0x000758E8
		public unsafe static short DATA_PAYLOAD_BEGIN
		{
			get
			{
				short result;
				IL2CPP.il2cpp_field_static_get_value(PersistedDataSet.NativeFieldInfoPtr_DATA_PAYLOAD_BEGIN, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PersistedDataSet.NativeFieldInfoPtr_DATA_PAYLOAD_BEGIN, (void*)(&value));
			}
		}

		// Token: 0x17004705 RID: 18181
		// (get) Token: 0x0600DF5A RID: 57178 RVA: 0x003B0818 File Offset: 0x003AEA18
		// (set) Token: 0x0600DF5B RID: 57179 RVA: 0x000776F6 File Offset: 0x000758F6
		public unsafe static short DATA_PAYLOAD_END
		{
			get
			{
				short result;
				IL2CPP.il2cpp_field_static_get_value(PersistedDataSet.NativeFieldInfoPtr_DATA_PAYLOAD_END, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PersistedDataSet.NativeFieldInfoPtr_DATA_PAYLOAD_END, (void*)(&value));
			}
		}

		// Token: 0x0400913E RID: 37182
		private static readonly IntPtr NativeFieldInfoPtr_SECTION_SEPARATOR;

		// Token: 0x0400913F RID: 37183
		private static readonly IntPtr NativeFieldInfoPtr_ELEMENT_SEPARATOR;

		// Token: 0x04009140 RID: 37184
		private static readonly IntPtr NativeFieldInfoPtr_DATA_PAYLOAD_BEGIN;

		// Token: 0x04009141 RID: 37185
		private static readonly IntPtr NativeFieldInfoPtr_DATA_PAYLOAD_END;

		// Token: 0x04009142 RID: 37186
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_New_get_String_0;

		// Token: 0x04009143 RID: 37187
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_New_get_UInt32_0;

		// Token: 0x04009144 RID: 37188
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Virtual_Final_New_Void_Stream_0;

		// Token: 0x04009145 RID: 37189
		private static readonly IntPtr NativeMethodInfoPtr_TryLoadAtEnd_Public_Void_Stream_0;

		// Token: 0x04009146 RID: 37190
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Virtual_New_Void_Stream_Boolean_0;

		// Token: 0x04009147 RID: 37191
		private static readonly IntPtr NativeMethodInfoPtr_IsValidHeader_Protected_Virtual_New_Boolean_BinaryReader_0;

		// Token: 0x04009148 RID: 37192
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Abstract_Virtual_New_Void_BinaryReader_0;

		// Token: 0x04009149 RID: 37193
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void_Stream_0;

		// Token: 0x0400914A RID: 37194
		private static readonly IntPtr NativeMethodInfoPtr_WriteHeader_Protected_Void_BinaryWriter_0;

		// Token: 0x0400914B RID: 37195
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Abstract_Virtual_New_Void_BinaryWriter_0;

		// Token: 0x0400914C RID: 37196
		private static readonly IntPtr NativeMethodInfoPtr_ReadSectionSeparator_Protected_Void_BinaryReader_0;

		// Token: 0x0400914D RID: 37197
		private static readonly IntPtr NativeMethodInfoPtr_ReadElementSeparator_Protected_Void_BinaryReader_0;

		// Token: 0x0400914E RID: 37198
		private static readonly IntPtr NativeMethodInfoPtr_ReadDataPayloadBegin_Protected_Void_BinaryReader_0;

		// Token: 0x0400914F RID: 37199
		private static readonly IntPtr NativeMethodInfoPtr_ReadDataPayloadEnd_Protected_Void_BinaryReader_0;

		// Token: 0x04009150 RID: 37200
		private static readonly IntPtr NativeMethodInfoPtr_WriteDataPayloadBegin_Protected_Void_BinaryWriter_0;

		// Token: 0x04009151 RID: 37201
		private static readonly IntPtr NativeMethodInfoPtr_WriteDataPayloadEnd_Protected_Void_BinaryWriter_0;

		// Token: 0x04009152 RID: 37202
		private static readonly IntPtr NativeMethodInfoPtr_WriteElementSeparator_Protected_Void_BinaryWriter_0;

		// Token: 0x04009153 RID: 37203
		private static readonly IntPtr NativeMethodInfoPtr_WriteSectionSeparator_Protected_Void_BinaryWriter_0;

		// Token: 0x04009154 RID: 37204
		private static readonly IntPtr NativeMethodInfoPtr_DebugCheckDataPayloadEndNext_Protected_Boolean_BinaryReader_0;

		// Token: 0x04009155 RID: 37205
		private static readonly IntPtr NativeMethodInfoPtr_DebugCheckOurHeaderIdentifierNext_Protected_Boolean_BinaryReader_0;

		// Token: 0x04009156 RID: 37206
		private static readonly IntPtr NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_0;

		// Token: 0x04009157 RID: 37207
		private static readonly IntPtr NativeMethodInfoPtr_LoadList_Protected_Static_Void_BinaryReader_List_1_T_0;

		// Token: 0x04009158 RID: 37208
		private static readonly IntPtr NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Int32_T_0;

		// Token: 0x04009159 RID: 37209
		private static readonly IntPtr NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Int64_T_0;

		// Token: 0x0400915A RID: 37210
		private static readonly IntPtr NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Single_T_0;

		// Token: 0x0400915B RID: 37211
		private static readonly IntPtr NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Double_T_0;

		// Token: 0x0400915C RID: 37212
		private static readonly IntPtr NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_String_T_0;

		// Token: 0x0400915D RID: 37213
		private static readonly IntPtr NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_BinaryReader_T_0;

		// Token: 0x0400915E RID: 37214
		private static readonly IntPtr NativeMethodInfoPtr_LoadList_Protected_Static_Void_BinaryReader_Func_2_BinaryReader_T_List_1_T_0;

		// Token: 0x0400915F RID: 37215
		private static readonly IntPtr NativeMethodInfoPtr_LoadDictionary_Protected_Dictionary_2_TKey_TValue_BinaryReader_Func_2_BinaryReader_TKey_Func_2_BinaryReader_TValue_0;

		// Token: 0x04009160 RID: 37216
		private static readonly IntPtr NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_0;

		// Token: 0x04009161 RID: 37217
		private static readonly IntPtr NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Int32_0;

		// Token: 0x04009162 RID: 37218
		private static readonly IntPtr NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Int64_0;

		// Token: 0x04009163 RID: 37219
		private static readonly IntPtr NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Single_0;

		// Token: 0x04009164 RID: 37220
		private static readonly IntPtr NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Double_0;

		// Token: 0x04009165 RID: 37221
		private static readonly IntPtr NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_String_0;

		// Token: 0x04009166 RID: 37222
		private static readonly IntPtr NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Action_1_T_0;

		// Token: 0x04009167 RID: 37223
		private static readonly IntPtr NativeMethodInfoPtr_WriteDictionary_Protected_Void_BinaryWriter_Dictionary_2_TKey_TValue_Action_2_BinaryWriter_TKey_Action_2_BinaryWriter_TValue_0;

		// Token: 0x04009168 RID: 37224
		private static readonly IntPtr NativeMethodInfoPtr_WriteNullable_Protected_Static_Void_BinaryWriter_Nullable_1_Int32_0;

		// Token: 0x04009169 RID: 37225
		private static readonly IntPtr NativeMethodInfoPtr_LoadNullable_Protected_Static_Void_BinaryReader_byref_Nullable_1_Int32_0;

		// Token: 0x0400916A RID: 37226
		private static readonly IntPtr NativeMethodInfoPtr_WriteNullable_Protected_Static_Void_BinaryWriter_String_0;

		// Token: 0x0400916B RID: 37227
		private static readonly IntPtr NativeMethodInfoPtr_LoadNullable_Protected_Static_Void_BinaryReader_byref_String_0;

		// Token: 0x0400916C RID: 37228
		private static readonly IntPtr NativeMethodInfoPtr_WriteNullable_Protected_Void_BinaryWriter_Nullable_1_Double_0;

		// Token: 0x0400916D RID: 37229
		private static readonly IntPtr NativeMethodInfoPtr_WriteNullable_Protected_Void_BinaryWriter_Nullable_1_Single_0;

		// Token: 0x0400916E RID: 37230
		private static readonly IntPtr NativeMethodInfoPtr_LoadNullable_Protected_Void_BinaryReader_byref_Nullable_1_Double_0;

		// Token: 0x0400916F RID: 37231
		private static readonly IntPtr NativeMethodInfoPtr_LoadNullable_Protected_Void_BinaryReader_byref_Nullable_1_Single_0;

		// Token: 0x04009170 RID: 37232
		private static readonly IntPtr NativeMethodInfoPtr_LoadPersistable_Protected_Static_T_BinaryReader_0;

		// Token: 0x04009171 RID: 37233
		private static readonly IntPtr NativeMethodInfoPtr_WritePersistable_Protected_Static_Void_BinaryWriter_T_0;

		// Token: 0x04009172 RID: 37234
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Static_Dictionary_2_String_T_Dictionary_2_Vector3V01_T_Dictionary_2_Vector3_String_0;

		// Token: 0x04009173 RID: 37235
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x020016A7 RID: 5799
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PersistedDataSet+<>c__26`1")]
		[Serializable]
		public sealed class __c__26<T> : Il2CppSystem.Object where T : new()
		{
			// Token: 0x06018047 RID: 98375 RVA: 0x005A70A4 File Offset: 0x005A52A4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__26()
			{
				Il2CppClassPointerStore<PersistedDataSet.__c__26<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "<>c__26`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataSet.__c__26<T>>.NativeClassPtr);
				PersistedDataSet.__c__26<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__26<T>>.NativeClassPtr, "<>9");
				PersistedDataSet.__c__26<T>.NativeFieldInfoPtr___9__26_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__26<T>>.NativeClassPtr, "<>9__26_0");
				PersistedDataSet.__c__26<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__26<T>>.NativeClassPtr, 100690076);
				PersistedDataSet.__c__26<T>.NativeMethodInfoPtr__LoadList_b__26_0_Internal_T_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__26<T>>.NativeClassPtr, 100690077);
			}

			// Token: 0x06018048 RID: 98376 RVA: 0x005A715C File Offset: 0x005A535C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__26() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataSet.__c__26<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__26<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018049 RID: 98377 RVA: 0x005A7198 File Offset: 0x005A5398
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270035, XrefRangeEnd = 270039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T _LoadList_b__26_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__26<T>.NativeMethodInfoPtr__LoadList_b__26_0_Internal_T_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}

			// Token: 0x0601804A RID: 98378 RVA: 0x000CB158 File Offset: 0x000C9358
			public __c__26(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B1F RID: 31519
			// (get) Token: 0x0601804B RID: 98379 RVA: 0x005A71E4 File Offset: 0x005A53E4
			// (set) Token: 0x0601804C RID: 98380 RVA: 0x000CB161 File Offset: 0x000C9361
			public unsafe static PersistedDataSet.__c__26<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PersistedDataSet.__c__26<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PersistedDataSet.__c__26<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PersistedDataSet.__c__26<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B20 RID: 31520
			// (get) Token: 0x0601804D RID: 98381 RVA: 0x005A720C File Offset: 0x005A540C
			// (set) Token: 0x0601804E RID: 98382 RVA: 0x000CB173 File Offset: 0x000C9373
			public unsafe static Func<BinaryReader, T> __9__26_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PersistedDataSet.__c__26<T>.NativeFieldInfoPtr___9__26_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PersistedDataSet.__c__26<T>.NativeFieldInfoPtr___9__26_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8A0 RID: 63648
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F8A1 RID: 63649
			private static readonly IntPtr NativeFieldInfoPtr___9__26_0;

			// Token: 0x0400F8A2 RID: 63650
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8A3 RID: 63651
			private static readonly IntPtr NativeMethodInfoPtr__LoadList_b__26_0_Internal_T_BinaryReader_0;
		}

		// Token: 0x020016A8 RID: 5800
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PersistedDataSet+<>c__27`1")]
		[Serializable]
		public sealed class __c__27<T> : Il2CppSystem.Object where T : new()
		{
			// Token: 0x0601804F RID: 98383 RVA: 0x005A7234 File Offset: 0x005A5434
			// Note: this type is marked as 'beforefieldinit'.
			static __c__27()
			{
				Il2CppClassPointerStore<PersistedDataSet.__c__27<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "<>c__27`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataSet.__c__27<T>>.NativeClassPtr);
				PersistedDataSet.__c__27<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__27<T>>.NativeClassPtr, "<>9");
				PersistedDataSet.__c__27<T>.NativeFieldInfoPtr___9__27_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__27<T>>.NativeClassPtr, "<>9__27_0");
				PersistedDataSet.__c__27<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__27<T>>.NativeClassPtr, 100690079);
				PersistedDataSet.__c__27<T>.NativeMethodInfoPtr__LoadList_b__27_0_Internal_T_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__27<T>>.NativeClassPtr, 100690080);
			}

			// Token: 0x06018050 RID: 98384 RVA: 0x005A72EC File Offset: 0x005A54EC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__27() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataSet.__c__27<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__27<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018051 RID: 98385 RVA: 0x005A7328 File Offset: 0x005A5528
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270039, XrefRangeEnd = 270050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T _LoadList_b__27_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__27<T>.NativeMethodInfoPtr__LoadList_b__27_0_Internal_T_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}

			// Token: 0x06018052 RID: 98386 RVA: 0x000CB185 File Offset: 0x000C9385
			public __c__27(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B21 RID: 31521
			// (get) Token: 0x06018053 RID: 98387 RVA: 0x005A7374 File Offset: 0x005A5574
			// (set) Token: 0x06018054 RID: 98388 RVA: 0x000CB18E File Offset: 0x000C938E
			public unsafe static PersistedDataSet.__c__27<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PersistedDataSet.__c__27<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PersistedDataSet.__c__27<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PersistedDataSet.__c__27<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B22 RID: 31522
			// (get) Token: 0x06018055 RID: 98389 RVA: 0x005A739C File Offset: 0x005A559C
			// (set) Token: 0x06018056 RID: 98390 RVA: 0x000CB1A0 File Offset: 0x000C93A0
			public unsafe static Func<BinaryReader, T> __9__27_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PersistedDataSet.__c__27<T>.NativeFieldInfoPtr___9__27_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PersistedDataSet.__c__27<T>.NativeFieldInfoPtr___9__27_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8A4 RID: 63652
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F8A5 RID: 63653
			private static readonly IntPtr NativeFieldInfoPtr___9__27_0;

			// Token: 0x0400F8A6 RID: 63654
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8A7 RID: 63655
			private static readonly IntPtr NativeMethodInfoPtr__LoadList_b__27_0_Internal_T_BinaryReader_0;
		}

		// Token: 0x020016A9 RID: 5801
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PersistedDataSet+<>c__DisplayClass28_0`1")]
		public sealed class __c__DisplayClass28_0<T> : Il2CppSystem.Object
		{
			// Token: 0x06018057 RID: 98391 RVA: 0x005A73C4 File Offset: 0x005A55C4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass28_0()
			{
				Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass28_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "<>c__DisplayClass28_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass28_0<T>>.NativeClassPtr);
				PersistedDataSet.__c__DisplayClass28_0<T>.NativeFieldInfoPtr_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass28_0<T>>.NativeClassPtr, "transform");
				PersistedDataSet.__c__DisplayClass28_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass28_0<T>>.NativeClassPtr, 100690081);
				PersistedDataSet.__c__DisplayClass28_0<T>.NativeMethodInfoPtr__LoadList_b__0_Internal_T_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass28_0<T>>.NativeClassPtr, 100690082);
			}

			// Token: 0x06018058 RID: 98392 RVA: 0x005A7468 File Offset: 0x005A5668
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass28_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass28_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass28_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018059 RID: 98393 RVA: 0x005A74A4 File Offset: 0x005A56A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270050, XrefRangeEnd = 270053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T _LoadList_b__0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass28_0<T>.NativeMethodInfoPtr__LoadList_b__0_Internal_T_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}

			// Token: 0x0601805A RID: 98394 RVA: 0x000CB1B2 File Offset: 0x000C93B2
			public __c__DisplayClass28_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B23 RID: 31523
			// (get) Token: 0x0601805B RID: 98395 RVA: 0x005A74F0 File Offset: 0x005A56F0
			// (set) Token: 0x0601805C RID: 98396 RVA: 0x000CB1BB File Offset: 0x000C93BB
			public unsafe Func<int, T> transform
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass28_0<T>.NativeFieldInfoPtr_transform);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass28_0<T>.NativeFieldInfoPtr_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8A8 RID: 63656
			private static readonly IntPtr NativeFieldInfoPtr_transform;

			// Token: 0x0400F8A9 RID: 63657
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8AA RID: 63658
			private static readonly IntPtr NativeMethodInfoPtr__LoadList_b__0_Internal_T_BinaryReader_0;
		}

		// Token: 0x020016AA RID: 5802
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PersistedDataSet+<>c__DisplayClass29_0`1")]
		public sealed class __c__DisplayClass29_0<T> : Il2CppSystem.Object
		{
			// Token: 0x0601805D RID: 98397 RVA: 0x005A7520 File Offset: 0x005A5720
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass29_0()
			{
				Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass29_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "<>c__DisplayClass29_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass29_0<T>>.NativeClassPtr);
				PersistedDataSet.__c__DisplayClass29_0<T>.NativeFieldInfoPtr_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass29_0<T>>.NativeClassPtr, "transform");
				PersistedDataSet.__c__DisplayClass29_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass29_0<T>>.NativeClassPtr, 100690083);
				PersistedDataSet.__c__DisplayClass29_0<T>.NativeMethodInfoPtr__LoadList_b__0_Internal_T_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass29_0<T>>.NativeClassPtr, 100690084);
			}

			// Token: 0x0601805E RID: 98398 RVA: 0x005A75C4 File Offset: 0x005A57C4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass29_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass29_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass29_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601805F RID: 98399 RVA: 0x005A7600 File Offset: 0x005A5800
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270053, XrefRangeEnd = 270054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T _LoadList_b__0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass29_0<T>.NativeMethodInfoPtr__LoadList_b__0_Internal_T_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}

			// Token: 0x06018060 RID: 98400 RVA: 0x000CB1DA File Offset: 0x000C93DA
			public __c__DisplayClass29_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B24 RID: 31524
			// (get) Token: 0x06018061 RID: 98401 RVA: 0x005A764C File Offset: 0x005A584C
			// (set) Token: 0x06018062 RID: 98402 RVA: 0x000CB1E3 File Offset: 0x000C93E3
			public unsafe Func<long, T> transform
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass29_0<T>.NativeFieldInfoPtr_transform);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<long, T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass29_0<T>.NativeFieldInfoPtr_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8AB RID: 63659
			private static readonly IntPtr NativeFieldInfoPtr_transform;

			// Token: 0x0400F8AC RID: 63660
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8AD RID: 63661
			private static readonly IntPtr NativeMethodInfoPtr__LoadList_b__0_Internal_T_BinaryReader_0;
		}

		// Token: 0x020016AB RID: 5803
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PersistedDataSet+<>c__DisplayClass30_0`1")]
		public sealed class __c__DisplayClass30_0<T> : Il2CppSystem.Object
		{
			// Token: 0x06018063 RID: 98403 RVA: 0x005A767C File Offset: 0x005A587C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass30_0()
			{
				Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass30_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "<>c__DisplayClass30_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass30_0<T>>.NativeClassPtr);
				PersistedDataSet.__c__DisplayClass30_0<T>.NativeFieldInfoPtr_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass30_0<T>>.NativeClassPtr, "transform");
				PersistedDataSet.__c__DisplayClass30_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass30_0<T>>.NativeClassPtr, 100690085);
				PersistedDataSet.__c__DisplayClass30_0<T>.NativeMethodInfoPtr__LoadList_b__0_Internal_T_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass30_0<T>>.NativeClassPtr, 100690086);
			}

			// Token: 0x06018064 RID: 98404 RVA: 0x005A7720 File Offset: 0x005A5920
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass30_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass30_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass30_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018065 RID: 98405 RVA: 0x005A775C File Offset: 0x005A595C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270054, XrefRangeEnd = 270056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T _LoadList_b__0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass30_0<T>.NativeMethodInfoPtr__LoadList_b__0_Internal_T_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}

			// Token: 0x06018066 RID: 98406 RVA: 0x000CB202 File Offset: 0x000C9402
			public __c__DisplayClass30_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B25 RID: 31525
			// (get) Token: 0x06018067 RID: 98407 RVA: 0x005A77A8 File Offset: 0x005A59A8
			// (set) Token: 0x06018068 RID: 98408 RVA: 0x000CB20B File Offset: 0x000C940B
			public unsafe Func<float, T> transform
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass30_0<T>.NativeFieldInfoPtr_transform);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass30_0<T>.NativeFieldInfoPtr_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8AE RID: 63662
			private static readonly IntPtr NativeFieldInfoPtr_transform;

			// Token: 0x0400F8AF RID: 63663
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8B0 RID: 63664
			private static readonly IntPtr NativeMethodInfoPtr__LoadList_b__0_Internal_T_BinaryReader_0;
		}

		// Token: 0x020016AC RID: 5804
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PersistedDataSet+<>c__DisplayClass31_0`1")]
		public sealed class __c__DisplayClass31_0<T> : Il2CppSystem.Object
		{
			// Token: 0x06018069 RID: 98409 RVA: 0x005A77D8 File Offset: 0x005A59D8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass31_0()
			{
				Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass31_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "<>c__DisplayClass31_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass31_0<T>>.NativeClassPtr);
				PersistedDataSet.__c__DisplayClass31_0<T>.NativeFieldInfoPtr_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass31_0<T>>.NativeClassPtr, "transform");
				PersistedDataSet.__c__DisplayClass31_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass31_0<T>>.NativeClassPtr, 100690087);
				PersistedDataSet.__c__DisplayClass31_0<T>.NativeMethodInfoPtr__LoadList_b__0_Internal_T_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass31_0<T>>.NativeClassPtr, 100690088);
			}

			// Token: 0x0601806A RID: 98410 RVA: 0x005A787C File Offset: 0x005A5A7C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass31_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass31_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass31_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601806B RID: 98411 RVA: 0x005A78B8 File Offset: 0x005A5AB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270056, XrefRangeEnd = 270059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T _LoadList_b__0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass31_0<T>.NativeMethodInfoPtr__LoadList_b__0_Internal_T_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}

			// Token: 0x0601806C RID: 98412 RVA: 0x000CB22A File Offset: 0x000C942A
			public __c__DisplayClass31_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B26 RID: 31526
			// (get) Token: 0x0601806D RID: 98413 RVA: 0x005A7904 File Offset: 0x005A5B04
			// (set) Token: 0x0601806E RID: 98414 RVA: 0x000CB233 File Offset: 0x000C9433
			public unsafe Func<double, T> transform
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass31_0<T>.NativeFieldInfoPtr_transform);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<double, T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass31_0<T>.NativeFieldInfoPtr_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8B1 RID: 63665
			private static readonly IntPtr NativeFieldInfoPtr_transform;

			// Token: 0x0400F8B2 RID: 63666
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8B3 RID: 63667
			private static readonly IntPtr NativeMethodInfoPtr__LoadList_b__0_Internal_T_BinaryReader_0;
		}

		// Token: 0x020016AD RID: 5805
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PersistedDataSet+<>c__DisplayClass32_0`1")]
		public sealed class __c__DisplayClass32_0<T> : Il2CppSystem.Object
		{
			// Token: 0x0601806F RID: 98415 RVA: 0x005A7934 File Offset: 0x005A5B34
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass32_0()
			{
				Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass32_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "<>c__DisplayClass32_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass32_0<T>>.NativeClassPtr);
				PersistedDataSet.__c__DisplayClass32_0<T>.NativeFieldInfoPtr_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass32_0<T>>.NativeClassPtr, "transform");
				PersistedDataSet.__c__DisplayClass32_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass32_0<T>>.NativeClassPtr, 100690089);
				PersistedDataSet.__c__DisplayClass32_0<T>.NativeMethodInfoPtr__LoadList_b__0_Internal_T_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass32_0<T>>.NativeClassPtr, 100690090);
			}

			// Token: 0x06018070 RID: 98416 RVA: 0x005A79D8 File Offset: 0x005A5BD8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass32_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass32_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass32_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018071 RID: 98417 RVA: 0x005A7A14 File Offset: 0x005A5C14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270059, XrefRangeEnd = 270062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T _LoadList_b__0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass32_0<T>.NativeMethodInfoPtr__LoadList_b__0_Internal_T_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}

			// Token: 0x06018072 RID: 98418 RVA: 0x000CB252 File Offset: 0x000C9452
			public __c__DisplayClass32_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B27 RID: 31527
			// (get) Token: 0x06018073 RID: 98419 RVA: 0x005A7A60 File Offset: 0x005A5C60
			// (set) Token: 0x06018074 RID: 98420 RVA: 0x000CB25B File Offset: 0x000C945B
			public unsafe Func<string, T> transform
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass32_0<T>.NativeFieldInfoPtr_transform);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass32_0<T>.NativeFieldInfoPtr_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8B4 RID: 63668
			private static readonly IntPtr NativeFieldInfoPtr_transform;

			// Token: 0x0400F8B5 RID: 63669
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8B6 RID: 63670
			private static readonly IntPtr NativeMethodInfoPtr__LoadList_b__0_Internal_T_BinaryReader_0;
		}

		// Token: 0x020016AE RID: 5806
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PersistedDataSet+<>c__DisplayClass36_0`1")]
		public sealed class __c__DisplayClass36_0<T> : Il2CppSystem.Object
		{
			// Token: 0x06018075 RID: 98421 RVA: 0x005A7A90 File Offset: 0x005A5C90
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass36_0()
			{
				Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass36_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "<>c__DisplayClass36_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass36_0<T>>.NativeClassPtr);
				PersistedDataSet.__c__DisplayClass36_0<T>.NativeFieldInfoPtr_writer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass36_0<T>>.NativeClassPtr, "writer");
				PersistedDataSet.__c__DisplayClass36_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass36_0<T>>.NativeClassPtr, 100690091);
				PersistedDataSet.__c__DisplayClass36_0<T>.NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass36_0<T>>.NativeClassPtr, 100690092);
			}

			// Token: 0x06018076 RID: 98422 RVA: 0x005A7B34 File Offset: 0x005A5D34
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass36_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass36_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass36_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018077 RID: 98423 RVA: 0x005A7B70 File Offset: 0x005A5D70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270062, XrefRangeEnd = 270067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteList_b__0(T it)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				T ptr4;
				if (!typeof(T).IsValueType)
				{
					T t = it;
					if (!(t is string))
					{
						ref T ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase);
						if (ref ptr3 != null)
						{
							ptr4 = ref ptr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
							{
								ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
							}
						}
					}
					else
					{
						ptr4 = IL2CPP.ManagedStringToIl2Cpp(t as string);
					}
				}
				else
				{
					ptr4 = ref it;
				}
				*ptr2 = ref ptr4;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass36_0<T>.NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018078 RID: 98424 RVA: 0x000CB27A File Offset: 0x000C947A
			public __c__DisplayClass36_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B28 RID: 31528
			// (get) Token: 0x06018079 RID: 98425 RVA: 0x005A7C00 File Offset: 0x005A5E00
			// (set) Token: 0x0601807A RID: 98426 RVA: 0x000CB283 File Offset: 0x000C9483
			public unsafe BinaryWriter writer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass36_0<T>.NativeFieldInfoPtr_writer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryWriter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass36_0<T>.NativeFieldInfoPtr_writer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8B7 RID: 63671
			private static readonly IntPtr NativeFieldInfoPtr_writer;

			// Token: 0x0400F8B8 RID: 63672
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8B9 RID: 63673
			private static readonly IntPtr NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0;
		}

		// Token: 0x020016AF RID: 5807
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PersistedDataSet+<>c__DisplayClass37_0`1")]
		public sealed class __c__DisplayClass37_0<T> : Il2CppSystem.Object
		{
			// Token: 0x0601807B RID: 98427 RVA: 0x005A7C30 File Offset: 0x005A5E30
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass37_0()
			{
				Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass37_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "<>c__DisplayClass37_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass37_0<T>>.NativeClassPtr);
				PersistedDataSet.__c__DisplayClass37_0<T>.NativeFieldInfoPtr_writer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass37_0<T>>.NativeClassPtr, "writer");
				PersistedDataSet.__c__DisplayClass37_0<T>.NativeFieldInfoPtr_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass37_0<T>>.NativeClassPtr, "transform");
				PersistedDataSet.__c__DisplayClass37_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass37_0<T>>.NativeClassPtr, 100690093);
				PersistedDataSet.__c__DisplayClass37_0<T>.NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass37_0<T>>.NativeClassPtr, 100690094);
			}

			// Token: 0x0601807C RID: 98428 RVA: 0x005A7CE8 File Offset: 0x005A5EE8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass37_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass37_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass37_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601807D RID: 98429 RVA: 0x005A7D24 File Offset: 0x005A5F24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270067, XrefRangeEnd = 270070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteList_b__0(T it)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				T ptr4;
				if (!typeof(T).IsValueType)
				{
					T t = it;
					if (!(t is string))
					{
						ref T ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase);
						if (ref ptr3 != null)
						{
							ptr4 = ref ptr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
							{
								ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
							}
						}
					}
					else
					{
						ptr4 = IL2CPP.ManagedStringToIl2Cpp(t as string);
					}
				}
				else
				{
					ptr4 = ref it;
				}
				*ptr2 = ref ptr4;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass37_0<T>.NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601807E RID: 98430 RVA: 0x000CB2A2 File Offset: 0x000C94A2
			public __c__DisplayClass37_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B29 RID: 31529
			// (get) Token: 0x0601807F RID: 98431 RVA: 0x005A7DB4 File Offset: 0x005A5FB4
			// (set) Token: 0x06018080 RID: 98432 RVA: 0x000CB2AB File Offset: 0x000C94AB
			public unsafe BinaryWriter writer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass37_0<T>.NativeFieldInfoPtr_writer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryWriter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass37_0<T>.NativeFieldInfoPtr_writer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B2A RID: 31530
			// (get) Token: 0x06018081 RID: 98433 RVA: 0x005A7DE4 File Offset: 0x005A5FE4
			// (set) Token: 0x06018082 RID: 98434 RVA: 0x000CB2CA File Offset: 0x000C94CA
			public unsafe Func<T, int> transform
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass37_0<T>.NativeFieldInfoPtr_transform);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass37_0<T>.NativeFieldInfoPtr_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8BA RID: 63674
			private static readonly IntPtr NativeFieldInfoPtr_writer;

			// Token: 0x0400F8BB RID: 63675
			private static readonly IntPtr NativeFieldInfoPtr_transform;

			// Token: 0x0400F8BC RID: 63676
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8BD RID: 63677
			private static readonly IntPtr NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0;
		}

		// Token: 0x020016B0 RID: 5808
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PersistedDataSet+<>c__DisplayClass38_0`1")]
		public sealed class __c__DisplayClass38_0<T> : Il2CppSystem.Object
		{
			// Token: 0x06018083 RID: 98435 RVA: 0x005A7E14 File Offset: 0x005A6014
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass38_0()
			{
				Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass38_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "<>c__DisplayClass38_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass38_0<T>>.NativeClassPtr);
				PersistedDataSet.__c__DisplayClass38_0<T>.NativeFieldInfoPtr_writer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass38_0<T>>.NativeClassPtr, "writer");
				PersistedDataSet.__c__DisplayClass38_0<T>.NativeFieldInfoPtr_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass38_0<T>>.NativeClassPtr, "transform");
				PersistedDataSet.__c__DisplayClass38_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass38_0<T>>.NativeClassPtr, 100690095);
				PersistedDataSet.__c__DisplayClass38_0<T>.NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass38_0<T>>.NativeClassPtr, 100690096);
			}

			// Token: 0x06018084 RID: 98436 RVA: 0x005A7ECC File Offset: 0x005A60CC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass38_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass38_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass38_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018085 RID: 98437 RVA: 0x005A7F08 File Offset: 0x005A6108
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270070, XrefRangeEnd = 270071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteList_b__0(T it)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				T ptr4;
				if (!typeof(T).IsValueType)
				{
					T t = it;
					if (!(t is string))
					{
						ref T ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase);
						if (ref ptr3 != null)
						{
							ptr4 = ref ptr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
							{
								ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
							}
						}
					}
					else
					{
						ptr4 = IL2CPP.ManagedStringToIl2Cpp(t as string);
					}
				}
				else
				{
					ptr4 = ref it;
				}
				*ptr2 = ref ptr4;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass38_0<T>.NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018086 RID: 98438 RVA: 0x000CB2E9 File Offset: 0x000C94E9
			public __c__DisplayClass38_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B2B RID: 31531
			// (get) Token: 0x06018087 RID: 98439 RVA: 0x005A7F98 File Offset: 0x005A6198
			// (set) Token: 0x06018088 RID: 98440 RVA: 0x000CB2F2 File Offset: 0x000C94F2
			public unsafe BinaryWriter writer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass38_0<T>.NativeFieldInfoPtr_writer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryWriter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass38_0<T>.NativeFieldInfoPtr_writer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B2C RID: 31532
			// (get) Token: 0x06018089 RID: 98441 RVA: 0x005A7FC8 File Offset: 0x005A61C8
			// (set) Token: 0x0601808A RID: 98442 RVA: 0x000CB311 File Offset: 0x000C9511
			public unsafe Func<T, long> transform
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass38_0<T>.NativeFieldInfoPtr_transform);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, long>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass38_0<T>.NativeFieldInfoPtr_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8BE RID: 63678
			private static readonly IntPtr NativeFieldInfoPtr_writer;

			// Token: 0x0400F8BF RID: 63679
			private static readonly IntPtr NativeFieldInfoPtr_transform;

			// Token: 0x0400F8C0 RID: 63680
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8C1 RID: 63681
			private static readonly IntPtr NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0;
		}

		// Token: 0x020016B1 RID: 5809
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PersistedDataSet+<>c__DisplayClass39_0`1")]
		public sealed class __c__DisplayClass39_0<T> : Il2CppSystem.Object
		{
			// Token: 0x0601808B RID: 98443 RVA: 0x005A7FF8 File Offset: 0x005A61F8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass39_0()
			{
				Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass39_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "<>c__DisplayClass39_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass39_0<T>>.NativeClassPtr);
				PersistedDataSet.__c__DisplayClass39_0<T>.NativeFieldInfoPtr_writer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass39_0<T>>.NativeClassPtr, "writer");
				PersistedDataSet.__c__DisplayClass39_0<T>.NativeFieldInfoPtr_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass39_0<T>>.NativeClassPtr, "transform");
				PersistedDataSet.__c__DisplayClass39_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass39_0<T>>.NativeClassPtr, 100690097);
				PersistedDataSet.__c__DisplayClass39_0<T>.NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass39_0<T>>.NativeClassPtr, 100690098);
			}

			// Token: 0x0601808C RID: 98444 RVA: 0x005A80B0 File Offset: 0x005A62B0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass39_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass39_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass39_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601808D RID: 98445 RVA: 0x005A80EC File Offset: 0x005A62EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270071, XrefRangeEnd = 270073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteList_b__0(T it)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				T ptr4;
				if (!typeof(T).IsValueType)
				{
					T t = it;
					if (!(t is string))
					{
						ref T ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase);
						if (ref ptr3 != null)
						{
							ptr4 = ref ptr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
							{
								ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
							}
						}
					}
					else
					{
						ptr4 = IL2CPP.ManagedStringToIl2Cpp(t as string);
					}
				}
				else
				{
					ptr4 = ref it;
				}
				*ptr2 = ref ptr4;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass39_0<T>.NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601808E RID: 98446 RVA: 0x000CB330 File Offset: 0x000C9530
			public __c__DisplayClass39_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B2D RID: 31533
			// (get) Token: 0x0601808F RID: 98447 RVA: 0x005A817C File Offset: 0x005A637C
			// (set) Token: 0x06018090 RID: 98448 RVA: 0x000CB339 File Offset: 0x000C9539
			public unsafe BinaryWriter writer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass39_0<T>.NativeFieldInfoPtr_writer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryWriter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass39_0<T>.NativeFieldInfoPtr_writer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B2E RID: 31534
			// (get) Token: 0x06018091 RID: 98449 RVA: 0x005A81AC File Offset: 0x005A63AC
			// (set) Token: 0x06018092 RID: 98450 RVA: 0x000CB358 File Offset: 0x000C9558
			public unsafe Func<T, float> transform
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass39_0<T>.NativeFieldInfoPtr_transform);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass39_0<T>.NativeFieldInfoPtr_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8C2 RID: 63682
			private static readonly IntPtr NativeFieldInfoPtr_writer;

			// Token: 0x0400F8C3 RID: 63683
			private static readonly IntPtr NativeFieldInfoPtr_transform;

			// Token: 0x0400F8C4 RID: 63684
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8C5 RID: 63685
			private static readonly IntPtr NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0;
		}

		// Token: 0x020016B2 RID: 5810
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PersistedDataSet+<>c__DisplayClass40_0`1")]
		public sealed class __c__DisplayClass40_0<T> : Il2CppSystem.Object
		{
			// Token: 0x06018093 RID: 98451 RVA: 0x005A81DC File Offset: 0x005A63DC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass40_0()
			{
				Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass40_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "<>c__DisplayClass40_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass40_0<T>>.NativeClassPtr);
				PersistedDataSet.__c__DisplayClass40_0<T>.NativeFieldInfoPtr_writer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass40_0<T>>.NativeClassPtr, "writer");
				PersistedDataSet.__c__DisplayClass40_0<T>.NativeFieldInfoPtr_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass40_0<T>>.NativeClassPtr, "transform");
				PersistedDataSet.__c__DisplayClass40_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass40_0<T>>.NativeClassPtr, 100690099);
				PersistedDataSet.__c__DisplayClass40_0<T>.NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass40_0<T>>.NativeClassPtr, 100690100);
			}

			// Token: 0x06018094 RID: 98452 RVA: 0x005A8294 File Offset: 0x005A6494
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass40_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass40_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass40_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018095 RID: 98453 RVA: 0x005A82D0 File Offset: 0x005A64D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270073, XrefRangeEnd = 270076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteList_b__0(T it)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				T ptr4;
				if (!typeof(T).IsValueType)
				{
					T t = it;
					if (!(t is string))
					{
						ref T ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase);
						if (ref ptr3 != null)
						{
							ptr4 = ref ptr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
							{
								ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
							}
						}
					}
					else
					{
						ptr4 = IL2CPP.ManagedStringToIl2Cpp(t as string);
					}
				}
				else
				{
					ptr4 = ref it;
				}
				*ptr2 = ref ptr4;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass40_0<T>.NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018096 RID: 98454 RVA: 0x000CB377 File Offset: 0x000C9577
			public __c__DisplayClass40_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B2F RID: 31535
			// (get) Token: 0x06018097 RID: 98455 RVA: 0x005A8360 File Offset: 0x005A6560
			// (set) Token: 0x06018098 RID: 98456 RVA: 0x000CB380 File Offset: 0x000C9580
			public unsafe BinaryWriter writer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass40_0<T>.NativeFieldInfoPtr_writer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryWriter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass40_0<T>.NativeFieldInfoPtr_writer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B30 RID: 31536
			// (get) Token: 0x06018099 RID: 98457 RVA: 0x005A8390 File Offset: 0x005A6590
			// (set) Token: 0x0601809A RID: 98458 RVA: 0x000CB39F File Offset: 0x000C959F
			public unsafe Func<T, double> transform
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass40_0<T>.NativeFieldInfoPtr_transform);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, double>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass40_0<T>.NativeFieldInfoPtr_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8C6 RID: 63686
			private static readonly IntPtr NativeFieldInfoPtr_writer;

			// Token: 0x0400F8C7 RID: 63687
			private static readonly IntPtr NativeFieldInfoPtr_transform;

			// Token: 0x0400F8C8 RID: 63688
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8C9 RID: 63689
			private static readonly IntPtr NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0;
		}

		// Token: 0x020016B3 RID: 5811
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PersistedDataSet+<>c__DisplayClass41_0`1")]
		public sealed class __c__DisplayClass41_0<T> : Il2CppSystem.Object
		{
			// Token: 0x0601809B RID: 98459 RVA: 0x005A83C0 File Offset: 0x005A65C0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass41_0()
			{
				Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass41_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "<>c__DisplayClass41_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass41_0<T>>.NativeClassPtr);
				PersistedDataSet.__c__DisplayClass41_0<T>.NativeFieldInfoPtr_writer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass41_0<T>>.NativeClassPtr, "writer");
				PersistedDataSet.__c__DisplayClass41_0<T>.NativeFieldInfoPtr_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass41_0<T>>.NativeClassPtr, "transform");
				PersistedDataSet.__c__DisplayClass41_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass41_0<T>>.NativeClassPtr, 100690101);
				PersistedDataSet.__c__DisplayClass41_0<T>.NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass41_0<T>>.NativeClassPtr, 100690102);
			}

			// Token: 0x0601809C RID: 98460 RVA: 0x005A8478 File Offset: 0x005A6678
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass41_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass41_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass41_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601809D RID: 98461 RVA: 0x005A84B4 File Offset: 0x005A66B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270076, XrefRangeEnd = 270077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteList_b__0(T it)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				T ptr4;
				if (!typeof(T).IsValueType)
				{
					T t = it;
					if (!(t is string))
					{
						ref T ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase);
						if (ref ptr3 != null)
						{
							ptr4 = ref ptr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
							{
								ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
							}
						}
					}
					else
					{
						ptr4 = IL2CPP.ManagedStringToIl2Cpp(t as string);
					}
				}
				else
				{
					ptr4 = ref it;
				}
				*ptr2 = ref ptr4;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass41_0<T>.NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601809E RID: 98462 RVA: 0x000CB3BE File Offset: 0x000C95BE
			public __c__DisplayClass41_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B31 RID: 31537
			// (get) Token: 0x0601809F RID: 98463 RVA: 0x005A8544 File Offset: 0x005A6744
			// (set) Token: 0x060180A0 RID: 98464 RVA: 0x000CB3C7 File Offset: 0x000C95C7
			public unsafe BinaryWriter writer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass41_0<T>.NativeFieldInfoPtr_writer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryWriter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass41_0<T>.NativeFieldInfoPtr_writer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B32 RID: 31538
			// (get) Token: 0x060180A1 RID: 98465 RVA: 0x005A8574 File Offset: 0x005A6774
			// (set) Token: 0x060180A2 RID: 98466 RVA: 0x000CB3E6 File Offset: 0x000C95E6
			public unsafe Func<T, string> transform
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass41_0<T>.NativeFieldInfoPtr_transform);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass41_0<T>.NativeFieldInfoPtr_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8CA RID: 63690
			private static readonly IntPtr NativeFieldInfoPtr_writer;

			// Token: 0x0400F8CB RID: 63691
			private static readonly IntPtr NativeFieldInfoPtr_transform;

			// Token: 0x0400F8CC RID: 63692
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8CD RID: 63693
			private static readonly IntPtr NativeMethodInfoPtr__WriteList_b__0_Internal_Void_T_0;
		}

		// Token: 0x020016B4 RID: 5812
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PersistedDataSet+<>c__DisplayClass54_0`1")]
		public sealed class __c__DisplayClass54_0<T> : Il2CppSystem.Object
		{
			// Token: 0x060180A3 RID: 98467 RVA: 0x005A85A4 File Offset: 0x005A67A4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass54_0()
			{
				Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass54_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr, "<>c__DisplayClass54_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass54_0<T>>.NativeClassPtr);
				PersistedDataSet.__c__DisplayClass54_0<T>.NativeFieldInfoPtr_pair = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass54_0<T>>.NativeClassPtr, "pair");
				PersistedDataSet.__c__DisplayClass54_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass54_0<T>>.NativeClassPtr, 100690103);
				PersistedDataSet.__c__DisplayClass54_0<T>.NativeMethodInfoPtr__UpgradeFrom_b__0_Internal_Boolean_KeyValuePair_2_Vector3_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass54_0<T>>.NativeClassPtr, 100690104);
			}

			// Token: 0x060180A4 RID: 98468 RVA: 0x005A8648 File Offset: 0x005A6848
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass54_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataSet.__c__DisplayClass54_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass54_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060180A5 RID: 98469 RVA: 0x005A8684 File Offset: 0x005A6884
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270077, XrefRangeEnd = 270079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _UpgradeFrom_b__0(KeyValuePair<Vector3, string> mp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(mp));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataSet.__c__DisplayClass54_0<T>.NativeMethodInfoPtr__UpgradeFrom_b__0_Internal_Boolean_KeyValuePair_2_Vector3_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180A6 RID: 98470 RVA: 0x000CB405 File Offset: 0x000C9605
			public __c__DisplayClass54_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B33 RID: 31539
			// (get) Token: 0x060180A7 RID: 98471 RVA: 0x005A86D8 File Offset: 0x005A68D8
			// (set) Token: 0x060180A8 RID: 98472 RVA: 0x000CB40E File Offset: 0x000C960E
			public KeyValuePair<Vector3V01, T> pair
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass54_0<T>.NativeFieldInfoPtr_pair);
					return new KeyValuePair<Vector3V01, T>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<KeyValuePair<Vector3V01, T>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistedDataSet.__c__DisplayClass54_0<T>.NativeFieldInfoPtr_pair), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<KeyValuePair<Vector3V01, T>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400F8CE RID: 63694
			private static readonly IntPtr NativeFieldInfoPtr_pair;

			// Token: 0x0400F8CF RID: 63695
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8D0 RID: 63696
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeFrom_b__0_Internal_Boolean_KeyValuePair_2_Vector3_String_0;
		}

		// Token: 0x020016B5 RID: 5813
		private sealed class MethodInfoStoreGeneric_LoadList_Protected_Static_List_1_T_BinaryReader_0<T>
		{
			// Token: 0x0400F8D1 RID: 63697
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016B6 RID: 5814
		private sealed class MethodInfoStoreGeneric_LoadList_Protected_Static_Void_BinaryReader_List_1_T_0<T>
		{
			// Token: 0x0400F8D2 RID: 63698
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_Void_BinaryReader_List_1_T_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016B7 RID: 5815
		private sealed class MethodInfoStoreGeneric_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Int32_T_0<T>
		{
			// Token: 0x0400F8D3 RID: 63699
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Int32_T_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016B8 RID: 5816
		private sealed class MethodInfoStoreGeneric_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Int64_T_0<T>
		{
			// Token: 0x0400F8D4 RID: 63700
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Int64_T_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016B9 RID: 5817
		private sealed class MethodInfoStoreGeneric_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Single_T_0<T>
		{
			// Token: 0x0400F8D5 RID: 63701
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Single_T_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016BA RID: 5818
		private sealed class MethodInfoStoreGeneric_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Double_T_0<T>
		{
			// Token: 0x0400F8D6 RID: 63702
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_Double_T_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016BB RID: 5819
		private sealed class MethodInfoStoreGeneric_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_String_T_0<T>
		{
			// Token: 0x0400F8D7 RID: 63703
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_String_T_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016BC RID: 5820
		private sealed class MethodInfoStoreGeneric_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_BinaryReader_T_0<T>
		{
			// Token: 0x0400F8D8 RID: 63704
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_List_1_T_BinaryReader_Func_2_BinaryReader_T_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016BD RID: 5821
		private sealed class MethodInfoStoreGeneric_LoadList_Protected_Static_Void_BinaryReader_Func_2_BinaryReader_T_List_1_T_0<T>
		{
			// Token: 0x0400F8D9 RID: 63705
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_LoadList_Protected_Static_Void_BinaryReader_Func_2_BinaryReader_T_List_1_T_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016BE RID: 5822
		private sealed class MethodInfoStoreGeneric_LoadDictionary_Protected_Dictionary_2_TKey_TValue_BinaryReader_Func_2_BinaryReader_TKey_Func_2_BinaryReader_TValue_0<TKey, TValue>
		{
			// Token: 0x0400F8DA RID: 63706
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_LoadDictionary_Protected_Dictionary_2_TKey_TValue_BinaryReader_Func_2_BinaryReader_TKey_Func_2_BinaryReader_TValue_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016BF RID: 5823
		private sealed class MethodInfoStoreGeneric_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_0<T>
		{
			// Token: 0x0400F8DB RID: 63707
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016C0 RID: 5824
		private sealed class MethodInfoStoreGeneric_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Int32_0<T>
		{
			// Token: 0x0400F8DC RID: 63708
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Int32_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016C1 RID: 5825
		private sealed class MethodInfoStoreGeneric_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Int64_0<T>
		{
			// Token: 0x0400F8DD RID: 63709
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Int64_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016C2 RID: 5826
		private sealed class MethodInfoStoreGeneric_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Single_0<T>
		{
			// Token: 0x0400F8DE RID: 63710
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Single_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016C3 RID: 5827
		private sealed class MethodInfoStoreGeneric_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Double_0<T>
		{
			// Token: 0x0400F8DF RID: 63711
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_Double_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016C4 RID: 5828
		private sealed class MethodInfoStoreGeneric_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_String_0<T>
		{
			// Token: 0x0400F8E0 RID: 63712
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Func_2_T_String_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016C5 RID: 5829
		private sealed class MethodInfoStoreGeneric_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Action_1_T_0<T>
		{
			// Token: 0x0400F8E1 RID: 63713
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_WriteList_Protected_Static_Void_BinaryWriter_List_1_T_Action_1_T_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016C6 RID: 5830
		private sealed class MethodInfoStoreGeneric_WriteDictionary_Protected_Void_BinaryWriter_Dictionary_2_TKey_TValue_Action_2_BinaryWriter_TKey_Action_2_BinaryWriter_TValue_0<TKey, TValue>
		{
			// Token: 0x0400F8E2 RID: 63714
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_WriteDictionary_Protected_Void_BinaryWriter_Dictionary_2_TKey_TValue_Action_2_BinaryWriter_TKey_Action_2_BinaryWriter_TValue_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016C7 RID: 5831
		private sealed class MethodInfoStoreGeneric_LoadPersistable_Protected_Static_T_BinaryReader_0<T>
		{
			// Token: 0x0400F8E3 RID: 63715
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_LoadPersistable_Protected_Static_T_BinaryReader_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016C8 RID: 5832
		private sealed class MethodInfoStoreGeneric_WritePersistable_Protected_Static_Void_BinaryWriter_T_0<T>
		{
			// Token: 0x0400F8E4 RID: 63716
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_WritePersistable_Protected_Static_Void_BinaryWriter_T_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020016C9 RID: 5833
		private sealed class MethodInfoStoreGeneric_UpgradeFrom_Protected_Static_Dictionary_2_String_T_Dictionary_2_Vector3V01_T_Dictionary_2_Vector3_String_0<T>
		{
			// Token: 0x0400F8E5 RID: 63717
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PersistedDataSet.NativeMethodInfoPtr_UpgradeFrom_Protected_Static_Dictionary_2_String_T_Dictionary_2_Vector3V01_T_Dictionary_2_Vector3_String_0, Il2CppClassPointerStore<PersistedDataSet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}
	}
}
