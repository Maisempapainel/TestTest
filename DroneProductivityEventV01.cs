using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A7E RID: 2686
	public class DroneProductivityEventV01 : PersistedDataSet
	{
		// Token: 0x0600DA69 RID: 55913 RVA: 0x003A03E4 File Offset: 0x0039E5E4
		// Note: this type is marked as 'beforefieldinit'.
		static DroneProductivityEventV01()
		{
			Il2CppClassPointerStore<DroneProductivityEventV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "DroneProductivityEventV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProductivityEventV01>.NativeClassPtr);
			DroneProductivityEventV01.NativeFieldInfoPtr_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProductivityEventV01>.NativeClassPtr, "Type");
			DroneProductivityEventV01.NativeFieldInfoPtr_Data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProductivityEventV01>.NativeClassPtr, "Data");
			DroneProductivityEventV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProductivityEventV01>.NativeClassPtr, 100689577);
			DroneProductivityEventV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProductivityEventV01>.NativeClassPtr, 100689578);
			DroneProductivityEventV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProductivityEventV01>.NativeClassPtr, 100689579);
			DroneProductivityEventV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProductivityEventV01>.NativeClassPtr, 100689580);
			DroneProductivityEventV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProductivityEventV01>.NativeClassPtr, 100689581);
		}

		// Token: 0x17004539 RID: 17721
		// (get) Token: 0x0600DA6A RID: 55914 RVA: 0x003A04A0 File Offset: 0x0039E6A0
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262959, XrefRangeEnd = 262961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneProductivityEventV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700453A RID: 17722
		// (get) Token: 0x0600DA6B RID: 55915 RVA: 0x003A04E4 File Offset: 0x0039E6E4
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneProductivityEventV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DA6C RID: 55916 RVA: 0x003A052C File Offset: 0x0039E72C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262961, XrefRangeEnd = 262962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneProductivityEventV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA6D RID: 55917 RVA: 0x003A057C File Offset: 0x0039E77C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262962, XrefRangeEnd = 262964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneProductivityEventV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA6E RID: 55918 RVA: 0x003A05CC File Offset: 0x0039E7CC
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneProductivityEventV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProductivityEventV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProductivityEventV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA6F RID: 55919 RVA: 0x0007495B File Offset: 0x00072B5B
		public DroneProductivityEventV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004537 RID: 17719
		// (get) Token: 0x0600DA70 RID: 55920 RVA: 0x003A0608 File Offset: 0x0039E808
		// (set) Token: 0x0600DA71 RID: 55921 RVA: 0x00074964 File Offset: 0x00072B64
		public unsafe DroneProductivityEventV01.EventType Type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProductivityEventV01.NativeFieldInfoPtr_Type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProductivityEventV01.NativeFieldInfoPtr_Type)) = value;
			}
		}

		// Token: 0x17004538 RID: 17720
		// (get) Token: 0x0600DA72 RID: 55922 RVA: 0x003A0630 File Offset: 0x0039E830
		// (set) Token: 0x0600DA73 RID: 55923 RVA: 0x0007497F File Offset: 0x00072B7F
		public unsafe DroneProductivityEventV01.DataUnion Data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProductivityEventV01.NativeFieldInfoPtr_Data);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProductivityEventV01.NativeFieldInfoPtr_Data)) = value;
			}
		}

		// Token: 0x04008E58 RID: 36440
		private static readonly IntPtr NativeFieldInfoPtr_Type;

		// Token: 0x04008E59 RID: 36441
		private static readonly IntPtr NativeFieldInfoPtr_Data;

		// Token: 0x04008E5A RID: 36442
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008E5B RID: 36443
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008E5C RID: 36444
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008E5D RID: 36445
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008E5E RID: 36446
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200168A RID: 5770
		[OriginalName("Assembly-CSharp.dll", "", "EventType")]
		public enum EventType : byte
		{
			// Token: 0x0400F800 RID: 63488
			PLORT_SOLD = 1,
			// Token: 0x0400F801 RID: 63489
			RESOURCE_COLLECTED
		}

		// Token: 0x0200168B RID: 5771
		[StructLayout(LayoutKind.Explicit)]
		public struct PlortSoldData
		{
			// Token: 0x06017F43 RID: 98115 RVA: 0x005A43AC File Offset: 0x005A25AC
			// Note: this type is marked as 'beforefieldinit'.
			static PlortSoldData()
			{
				Il2CppClassPointerStore<DroneProductivityEventV01.PlortSoldData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneProductivityEventV01>.NativeClassPtr, "PlortSoldData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProductivityEventV01.PlortSoldData>.NativeClassPtr);
				DroneProductivityEventV01.PlortSoldData.NativeFieldInfoPtr_StationId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProductivityEventV01.PlortSoldData>.NativeClassPtr, "StationId");
				DroneProductivityEventV01.PlortSoldData.NativeFieldInfoPtr_SceneGroupId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProductivityEventV01.PlortSoldData>.NativeClassPtr, "SceneGroupId");
				DroneProductivityEventV01.PlortSoldData.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProductivityEventV01.PlortSoldData>.NativeClassPtr, "WorldTime");
				DroneProductivityEventV01.PlortSoldData.NativeFieldInfoPtr_PlortType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProductivityEventV01.PlortSoldData>.NativeClassPtr, "PlortType");
				DroneProductivityEventV01.PlortSoldData.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProductivityEventV01.PlortSoldData>.NativeClassPtr, "Count");
				DroneProductivityEventV01.PlortSoldData.NativeMethodInfoPtr_Read_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProductivityEventV01.PlortSoldData>.NativeClassPtr, 100689582);
				DroneProductivityEventV01.PlortSoldData.NativeMethodInfoPtr_Write_Public_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProductivityEventV01.PlortSoldData>.NativeClassPtr, 100689583);
			}

			// Token: 0x06017F44 RID: 98116 RVA: 0x005A4464 File Offset: 0x005A2664
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 262950, RefRangeEnd = 262953, XrefRangeStart = 262950, XrefRangeEnd = 262950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Read(BinaryReader reader)
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProductivityEventV01.PlortSoldData.NativeMethodInfoPtr_Read_Public_Void_BinaryReader_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F45 RID: 98117 RVA: 0x005A449C File Offset: 0x005A269C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 262954, RefRangeEnd = 262955, XrefRangeStart = 262953, XrefRangeEnd = 262954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Write(BinaryWriter writer)
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProductivityEventV01.PlortSoldData.NativeMethodInfoPtr_Write_Public_Void_BinaryWriter_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F46 RID: 98118 RVA: 0x000CA9CF File Offset: 0x000C8BCF
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DroneProductivityEventV01.PlortSoldData>.NativeClassPtr, ref this));
			}

			// Token: 0x0400F802 RID: 63490
			private static readonly IntPtr NativeFieldInfoPtr_StationId;

			// Token: 0x0400F803 RID: 63491
			private static readonly IntPtr NativeFieldInfoPtr_SceneGroupId;

			// Token: 0x0400F804 RID: 63492
			private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

			// Token: 0x0400F805 RID: 63493
			private static readonly IntPtr NativeFieldInfoPtr_PlortType;

			// Token: 0x0400F806 RID: 63494
			private static readonly IntPtr NativeFieldInfoPtr_Count;

			// Token: 0x0400F807 RID: 63495
			private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Void_BinaryReader_0;

			// Token: 0x0400F808 RID: 63496
			private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Void_BinaryWriter_0;

			// Token: 0x0400F809 RID: 63497
			[FieldOffset(0)]
			public long StationId;

			// Token: 0x0400F80A RID: 63498
			[FieldOffset(8)]
			public int SceneGroupId;

			// Token: 0x0400F80B RID: 63499
			[FieldOffset(16)]
			public double WorldTime;

			// Token: 0x0400F80C RID: 63500
			[FieldOffset(24)]
			public int PlortType;

			// Token: 0x0400F80D RID: 63501
			[FieldOffset(28)]
			public int Count;
		}

		// Token: 0x0200168C RID: 5772
		[StructLayout(LayoutKind.Explicit)]
		public struct ResourceCollectedData
		{
			// Token: 0x06017F47 RID: 98119 RVA: 0x005A44D4 File Offset: 0x005A26D4
			// Note: this type is marked as 'beforefieldinit'.
			static ResourceCollectedData()
			{
				Il2CppClassPointerStore<DroneProductivityEventV01.ResourceCollectedData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneProductivityEventV01>.NativeClassPtr, "ResourceCollectedData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProductivityEventV01.ResourceCollectedData>.NativeClassPtr);
				DroneProductivityEventV01.ResourceCollectedData.NativeFieldInfoPtr_StationId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProductivityEventV01.ResourceCollectedData>.NativeClassPtr, "StationId");
				DroneProductivityEventV01.ResourceCollectedData.NativeFieldInfoPtr_SceneGroupId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProductivityEventV01.ResourceCollectedData>.NativeClassPtr, "SceneGroupId");
				DroneProductivityEventV01.ResourceCollectedData.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProductivityEventV01.ResourceCollectedData>.NativeClassPtr, "WorldTime");
				DroneProductivityEventV01.ResourceCollectedData.NativeFieldInfoPtr_ResourceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProductivityEventV01.ResourceCollectedData>.NativeClassPtr, "ResourceType");
				DroneProductivityEventV01.ResourceCollectedData.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProductivityEventV01.ResourceCollectedData>.NativeClassPtr, "Count");
				DroneProductivityEventV01.ResourceCollectedData.NativeMethodInfoPtr_Read_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProductivityEventV01.ResourceCollectedData>.NativeClassPtr, 100689584);
				DroneProductivityEventV01.ResourceCollectedData.NativeMethodInfoPtr_Write_Public_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProductivityEventV01.ResourceCollectedData>.NativeClassPtr, 100689585);
			}

			// Token: 0x06017F48 RID: 98120 RVA: 0x005A458C File Offset: 0x005A278C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 262950, RefRangeEnd = 262953, XrefRangeStart = 262950, XrefRangeEnd = 262953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Read(BinaryReader reader)
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProductivityEventV01.ResourceCollectedData.NativeMethodInfoPtr_Read_Public_Void_BinaryReader_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F49 RID: 98121 RVA: 0x005A45C4 File Offset: 0x005A27C4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 262954, RefRangeEnd = 262955, XrefRangeStart = 262954, XrefRangeEnd = 262955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Write(BinaryWriter writer)
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProductivityEventV01.ResourceCollectedData.NativeMethodInfoPtr_Write_Public_Void_BinaryWriter_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F4A RID: 98122 RVA: 0x000CA9E1 File Offset: 0x000C8BE1
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DroneProductivityEventV01.ResourceCollectedData>.NativeClassPtr, ref this));
			}

			// Token: 0x0400F80E RID: 63502
			private static readonly IntPtr NativeFieldInfoPtr_StationId;

			// Token: 0x0400F80F RID: 63503
			private static readonly IntPtr NativeFieldInfoPtr_SceneGroupId;

			// Token: 0x0400F810 RID: 63504
			private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

			// Token: 0x0400F811 RID: 63505
			private static readonly IntPtr NativeFieldInfoPtr_ResourceType;

			// Token: 0x0400F812 RID: 63506
			private static readonly IntPtr NativeFieldInfoPtr_Count;

			// Token: 0x0400F813 RID: 63507
			private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Void_BinaryReader_0;

			// Token: 0x0400F814 RID: 63508
			private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Void_BinaryWriter_0;

			// Token: 0x0400F815 RID: 63509
			[FieldOffset(0)]
			public long StationId;

			// Token: 0x0400F816 RID: 63510
			[FieldOffset(8)]
			public int SceneGroupId;

			// Token: 0x0400F817 RID: 63511
			[FieldOffset(16)]
			public double WorldTime;

			// Token: 0x0400F818 RID: 63512
			[FieldOffset(24)]
			public int ResourceType;

			// Token: 0x0400F819 RID: 63513
			[FieldOffset(28)]
			public int Count;
		}

		// Token: 0x0200168D RID: 5773
		[StructLayout(LayoutKind.Explicit)]
		public struct DataUnion
		{
			// Token: 0x06017F4B RID: 98123 RVA: 0x005A45FC File Offset: 0x005A27FC
			// Note: this type is marked as 'beforefieldinit'.
			static DataUnion()
			{
				Il2CppClassPointerStore<DroneProductivityEventV01.DataUnion>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneProductivityEventV01>.NativeClassPtr, "DataUnion");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProductivityEventV01.DataUnion>.NativeClassPtr);
				DroneProductivityEventV01.DataUnion.NativeFieldInfoPtr_PlortSold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProductivityEventV01.DataUnion>.NativeClassPtr, "PlortSold");
				DroneProductivityEventV01.DataUnion.NativeFieldInfoPtr_ResourceCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProductivityEventV01.DataUnion>.NativeClassPtr, "ResourceCollected");
				DroneProductivityEventV01.DataUnion.NativeMethodInfoPtr_Read_Public_Void_EventType_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProductivityEventV01.DataUnion>.NativeClassPtr, 100689586);
				DroneProductivityEventV01.DataUnion.NativeMethodInfoPtr_Write_Public_Void_EventType_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProductivityEventV01.DataUnion>.NativeClassPtr, 100689587);
			}

			// Token: 0x06017F4C RID: 98124 RVA: 0x005A4678 File Offset: 0x005A2878
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262955, XrefRangeEnd = 262957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Read(DroneProductivityEventV01.EventType type, BinaryReader reader)
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref type;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProductivityEventV01.DataUnion.NativeMethodInfoPtr_Read_Public_Void_EventType_BinaryReader_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F4D RID: 98125 RVA: 0x005A46BC File Offset: 0x005A28BC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 262958, RefRangeEnd = 262959, XrefRangeStart = 262957, XrefRangeEnd = 262958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Write(DroneProductivityEventV01.EventType type, BinaryWriter writer)
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref type;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProductivityEventV01.DataUnion.NativeMethodInfoPtr_Write_Public_Void_EventType_BinaryWriter_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F4E RID: 98126 RVA: 0x000CA9F3 File Offset: 0x000C8BF3
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DroneProductivityEventV01.DataUnion>.NativeClassPtr, ref this));
			}

			// Token: 0x0400F81A RID: 63514
			private static readonly IntPtr NativeFieldInfoPtr_PlortSold;

			// Token: 0x0400F81B RID: 63515
			private static readonly IntPtr NativeFieldInfoPtr_ResourceCollected;

			// Token: 0x0400F81C RID: 63516
			private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Void_EventType_BinaryReader_0;

			// Token: 0x0400F81D RID: 63517
			private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Void_EventType_BinaryWriter_0;

			// Token: 0x0400F81E RID: 63518
			[FieldOffset(0)]
			public DroneProductivityEventV01.PlortSoldData PlortSold;

			// Token: 0x0400F81F RID: 63519
			[FieldOffset(0)]
			public DroneProductivityEventV01.ResourceCollectedData ResourceCollected;
		}
	}
}
