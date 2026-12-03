using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A7F RID: 2687
	public class DroneTaskV01 : PersistedDataSet
	{
		// Token: 0x0600DA74 RID: 55924 RVA: 0x003A0658 File Offset: 0x0039E858
		// Note: this type is marked as 'beforefieldinit'.
		static DroneTaskV01()
		{
			Il2CppClassPointerStore<DroneTaskV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "DroneTaskV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneTaskV01>.NativeClassPtr);
			DroneTaskV01.NativeFieldInfoPtr_TargetType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskV01>.NativeClassPtr, "TargetType");
			DroneTaskV01.NativeFieldInfoPtr_TargetIdentTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskV01>.NativeClassPtr, "TargetIdentTypeId");
			DroneTaskV01.NativeFieldInfoPtr_SourceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskV01>.NativeClassPtr, "SourceType");
			DroneTaskV01.NativeFieldInfoPtr_SinkType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskV01>.NativeClassPtr, "SinkType");
			DroneTaskV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskV01>.NativeClassPtr, 100689588);
			DroneTaskV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskV01>.NativeClassPtr, 100689589);
			DroneTaskV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskV01>.NativeClassPtr, 100689590);
			DroneTaskV01.NativeMethodInfoPtr__ctor_Public_Void_DroneTaskTargetType_Int32_DroneTaskSourceType_DroneTaskSinkType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskV01>.NativeClassPtr, 100689591);
			DroneTaskV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskV01>.NativeClassPtr, 100689592);
			DroneTaskV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskV01>.NativeClassPtr, 100689593);
			DroneTaskV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DroneTaskV01_DroneTaskV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskV01>.NativeClassPtr, 100689594);
		}

		// Token: 0x1700453F RID: 17727
		// (get) Token: 0x0600DA75 RID: 55925 RVA: 0x003A0764 File Offset: 0x0039E964
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262964, XrefRangeEnd = 262966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneTaskV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004540 RID: 17728
		// (get) Token: 0x0600DA76 RID: 55926 RVA: 0x003A07A8 File Offset: 0x0039E9A8
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneTaskV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DA77 RID: 55927 RVA: 0x003A07F0 File Offset: 0x0039E9F0
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTaskV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA78 RID: 55928 RVA: 0x003A082C File Offset: 0x0039EA2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 262967, RefRangeEnd = 262968, XrefRangeStart = 262966, XrefRangeEnd = 262967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskV01(DroneTaskTargetType targetType, int targetIdentTypeId, DroneTaskSourceType sourceType, DroneTaskSinkType sinkType) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTaskV01>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref targetType;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref targetIdentTypeId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sinkType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskV01.NativeMethodInfoPtr__ctor_Public_Void_DroneTaskTargetType_Int32_DroneTaskSourceType_DroneTaskSinkType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA79 RID: 55929 RVA: 0x003A08A0 File Offset: 0x0039EAA0
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneTaskV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA7A RID: 55930 RVA: 0x003A08F0 File Offset: 0x0039EAF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262968, XrefRangeEnd = 262969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneTaskV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA7B RID: 55931 RVA: 0x003A0940 File Offset: 0x0039EB40
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(DroneTaskV01 expected, DroneTaskV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DroneTaskV01_DroneTaskV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA7C RID: 55932 RVA: 0x0007499A File Offset: 0x00072B9A
		public DroneTaskV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700453B RID: 17723
		// (get) Token: 0x0600DA7D RID: 55933 RVA: 0x003A0988 File Offset: 0x0039EB88
		// (set) Token: 0x0600DA7E RID: 55934 RVA: 0x000749A3 File Offset: 0x00072BA3
		public unsafe DroneTaskTargetType TargetType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskV01.NativeFieldInfoPtr_TargetType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskV01.NativeFieldInfoPtr_TargetType)) = value;
			}
		}

		// Token: 0x1700453C RID: 17724
		// (get) Token: 0x0600DA7F RID: 55935 RVA: 0x003A09B0 File Offset: 0x0039EBB0
		// (set) Token: 0x0600DA80 RID: 55936 RVA: 0x000749BE File Offset: 0x00072BBE
		public unsafe int TargetIdentTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskV01.NativeFieldInfoPtr_TargetIdentTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskV01.NativeFieldInfoPtr_TargetIdentTypeId)) = value;
			}
		}

		// Token: 0x1700453D RID: 17725
		// (get) Token: 0x0600DA81 RID: 55937 RVA: 0x003A09D8 File Offset: 0x0039EBD8
		// (set) Token: 0x0600DA82 RID: 55938 RVA: 0x000749D9 File Offset: 0x00072BD9
		public unsafe DroneTaskSourceType SourceType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskV01.NativeFieldInfoPtr_SourceType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskV01.NativeFieldInfoPtr_SourceType)) = value;
			}
		}

		// Token: 0x1700453E RID: 17726
		// (get) Token: 0x0600DA83 RID: 55939 RVA: 0x003A0A00 File Offset: 0x0039EC00
		// (set) Token: 0x0600DA84 RID: 55940 RVA: 0x000749F4 File Offset: 0x00072BF4
		public unsafe DroneTaskSinkType SinkType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskV01.NativeFieldInfoPtr_SinkType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskV01.NativeFieldInfoPtr_SinkType)) = value;
			}
		}

		// Token: 0x04008E5F RID: 36447
		private static readonly IntPtr NativeFieldInfoPtr_TargetType;

		// Token: 0x04008E60 RID: 36448
		private static readonly IntPtr NativeFieldInfoPtr_TargetIdentTypeId;

		// Token: 0x04008E61 RID: 36449
		private static readonly IntPtr NativeFieldInfoPtr_SourceType;

		// Token: 0x04008E62 RID: 36450
		private static readonly IntPtr NativeFieldInfoPtr_SinkType;

		// Token: 0x04008E63 RID: 36451
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008E64 RID: 36452
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008E65 RID: 36453
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04008E66 RID: 36454
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DroneTaskTargetType_Int32_DroneTaskSourceType_DroneTaskSinkType_0;

		// Token: 0x04008E67 RID: 36455
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008E68 RID: 36456
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008E69 RID: 36457
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DroneTaskV01_DroneTaskV01_0;
	}
}
