using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A80 RID: 2688
	public class DroneV01 : PersistedDataSet
	{
		// Token: 0x0600DA85 RID: 55941 RVA: 0x003A0A28 File Offset: 0x0039EC28
		// Note: this type is marked as 'beforefieldinit'.
		static DroneV01()
		{
			Il2CppClassPointerStore<DroneV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "DroneV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneV01>.NativeClassPtr);
			DroneV01.NativeFieldInfoPtr_RanchDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneV01>.NativeClassPtr, "RanchDrones");
			DroneV01.NativeFieldInfoPtr_ExplorerDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneV01>.NativeClassPtr, "ExplorerDrones");
			DroneV01.NativeFieldInfoPtr_ComponentAcqDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneV01>.NativeClassPtr, "ComponentAcqDrones");
			DroneV01.NativeFieldInfoPtr_Events = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneV01>.NativeClassPtr, "Events");
			DroneV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneV01>.NativeClassPtr, 100689595);
			DroneV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneV01>.NativeClassPtr, 100689596);
			DroneV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneV01>.NativeClassPtr, 100689597);
			DroneV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneV01>.NativeClassPtr, 100689598);
			DroneV01.NativeMethodInfoPtr_Load_Public_Static_DroneV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneV01>.NativeClassPtr, 100689599);
			DroneV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DroneV01_DroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneV01>.NativeClassPtr, 100689600);
			DroneV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneV01>.NativeClassPtr, 100689601);
		}

		// Token: 0x17004545 RID: 17733
		// (get) Token: 0x0600DA86 RID: 55942 RVA: 0x003A0B34 File Offset: 0x0039ED34
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262969, XrefRangeEnd = 262971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004546 RID: 17734
		// (get) Token: 0x0600DA87 RID: 55943 RVA: 0x003A0B78 File Offset: 0x0039ED78
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DA88 RID: 55944 RVA: 0x003A0BC0 File Offset: 0x0039EDC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262971, XrefRangeEnd = 262987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA89 RID: 55945 RVA: 0x003A0C10 File Offset: 0x0039EE10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262987, XrefRangeEnd = 262999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA8A RID: 55946 RVA: 0x003A0C60 File Offset: 0x0039EE60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262999, XrefRangeEnd = 263032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DroneV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneV01.NativeMethodInfoPtr_Load_Public_Static_DroneV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneV01>(intPtr3) : null;
		}

		// Token: 0x0600DA8B RID: 55947 RVA: 0x003A0CA4 File Offset: 0x0039EEA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263032, XrefRangeEnd = 263063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(DroneV01 expected, DroneV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DroneV01_DroneV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA8C RID: 55948 RVA: 0x003A0CEC File Offset: 0x0039EEEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263063, XrefRangeEnd = 263092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA8D RID: 55949 RVA: 0x00074A0F File Offset: 0x00072C0F
		public DroneV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004541 RID: 17729
		// (get) Token: 0x0600DA8E RID: 55950 RVA: 0x003A0D28 File Offset: 0x0039EF28
		// (set) Token: 0x0600DA8F RID: 55951 RVA: 0x00074A18 File Offset: 0x00072C18
		public unsafe List<RanchDroneV01> RanchDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV01.NativeFieldInfoPtr_RanchDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RanchDroneV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV01.NativeFieldInfoPtr_RanchDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004542 RID: 17730
		// (get) Token: 0x0600DA90 RID: 55952 RVA: 0x003A0D58 File Offset: 0x0039EF58
		// (set) Token: 0x0600DA91 RID: 55953 RVA: 0x00074A37 File Offset: 0x00072C37
		public unsafe List<ExplorerDroneV01> ExplorerDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV01.NativeFieldInfoPtr_ExplorerDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ExplorerDroneV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV01.NativeFieldInfoPtr_ExplorerDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004543 RID: 17731
		// (get) Token: 0x0600DA92 RID: 55954 RVA: 0x003A0D88 File Offset: 0x0039EF88
		// (set) Token: 0x0600DA93 RID: 55955 RVA: 0x00074A56 File Offset: 0x00072C56
		public unsafe List<ComponentAcqDroneV01> ComponentAcqDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV01.NativeFieldInfoPtr_ComponentAcqDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ComponentAcqDroneV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV01.NativeFieldInfoPtr_ComponentAcqDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004544 RID: 17732
		// (get) Token: 0x0600DA94 RID: 55956 RVA: 0x003A0DB8 File Offset: 0x0039EFB8
		// (set) Token: 0x0600DA95 RID: 55957 RVA: 0x00074A75 File Offset: 0x00072C75
		public unsafe List<DroneProductivityEventV01> Events
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV01.NativeFieldInfoPtr_Events);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneProductivityEventV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV01.NativeFieldInfoPtr_Events), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008E6A RID: 36458
		private static readonly IntPtr NativeFieldInfoPtr_RanchDrones;

		// Token: 0x04008E6B RID: 36459
		private static readonly IntPtr NativeFieldInfoPtr_ExplorerDrones;

		// Token: 0x04008E6C RID: 36460
		private static readonly IntPtr NativeFieldInfoPtr_ComponentAcqDrones;

		// Token: 0x04008E6D RID: 36461
		private static readonly IntPtr NativeFieldInfoPtr_Events;

		// Token: 0x04008E6E RID: 36462
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008E6F RID: 36463
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008E70 RID: 36464
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008E71 RID: 36465
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008E72 RID: 36466
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_DroneV01_BinaryReader_0;

		// Token: 0x04008E73 RID: 36467
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DroneV01_DroneV01_0;

		// Token: 0x04008E74 RID: 36468
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
