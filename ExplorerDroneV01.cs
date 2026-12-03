using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A85 RID: 2693
	public class ExplorerDroneV01 : PersistedDataSet
	{
		// Token: 0x0600DAD7 RID: 56023 RVA: 0x003A1C5C File Offset: 0x0039FE5C
		// Note: this type is marked as 'beforefieldinit'.
		static ExplorerDroneV01()
		{
			Il2CppClassPointerStore<ExplorerDroneV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ExplorerDroneV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDroneV01>.NativeClassPtr);
			ExplorerDroneV01.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneV01>.NativeClassPtr, "TypeId");
			ExplorerDroneV01.NativeFieldInfoPtr_ActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneV01>.NativeClassPtr, "ActorId");
			ExplorerDroneV01.NativeFieldInfoPtr_StationId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneV01>.NativeClassPtr, "StationId");
			ExplorerDroneV01.NativeFieldInfoPtr_Pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneV01>.NativeClassPtr, "Pos");
			ExplorerDroneV01.NativeFieldInfoPtr_Rot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneV01>.NativeClassPtr, "Rot");
			ExplorerDroneV01.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneV01>.NativeClassPtr, "SceneGroup");
			ExplorerDroneV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneV01>.NativeClassPtr, 100689638);
			ExplorerDroneV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneV01>.NativeClassPtr, 100689639);
			ExplorerDroneV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneV01>.NativeClassPtr, 100689640);
			ExplorerDroneV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneV01>.NativeClassPtr, 100689641);
			ExplorerDroneV01.NativeMethodInfoPtr_Load_Public_Static_ExplorerDroneV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneV01>.NativeClassPtr, 100689642);
			ExplorerDroneV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ExplorerDroneV01_ExplorerDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneV01>.NativeClassPtr, 100689643);
			ExplorerDroneV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneV01>.NativeClassPtr, 100689644);
		}

		// Token: 0x17004562 RID: 17762
		// (get) Token: 0x0600DAD8 RID: 56024 RVA: 0x003A1D90 File Offset: 0x0039FF90
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263498, XrefRangeEnd = 263500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExplorerDroneV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004563 RID: 17763
		// (get) Token: 0x0600DAD9 RID: 56025 RVA: 0x003A1DD4 File Offset: 0x0039FFD4
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExplorerDroneV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DADA RID: 56026 RVA: 0x003A1E1C File Offset: 0x003A001C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263500, XrefRangeEnd = 263511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExplorerDroneV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DADB RID: 56027 RVA: 0x003A1E6C File Offset: 0x003A006C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263511, XrefRangeEnd = 263514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExplorerDroneV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DADC RID: 56028 RVA: 0x003A1EBC File Offset: 0x003A00BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263514, XrefRangeEnd = 263528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExplorerDroneV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneV01.NativeMethodInfoPtr_Load_Public_Static_ExplorerDroneV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExplorerDroneV01>(intPtr3) : null;
		}

		// Token: 0x0600DADD RID: 56029 RVA: 0x003A1F00 File Offset: 0x003A0100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263528, XrefRangeEnd = 263537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(ExplorerDroneV01 expected, ExplorerDroneV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ExplorerDroneV01_ExplorerDroneV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DADE RID: 56030 RVA: 0x003A1F48 File Offset: 0x003A0148
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 263547, RefRangeEnd = 263548, XrefRangeStart = 263537, XrefRangeEnd = 263547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExplorerDroneV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDroneV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DADF RID: 56031 RVA: 0x00074C56 File Offset: 0x00072E56
		public ExplorerDroneV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700455C RID: 17756
		// (get) Token: 0x0600DAE0 RID: 56032 RVA: 0x003A1F84 File Offset: 0x003A0184
		// (set) Token: 0x0600DAE1 RID: 56033 RVA: 0x00074C5F File Offset: 0x00072E5F
		public unsafe int TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneV01.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneV01.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x1700455D RID: 17757
		// (get) Token: 0x0600DAE2 RID: 56034 RVA: 0x003A1FAC File Offset: 0x003A01AC
		// (set) Token: 0x0600DAE3 RID: 56035 RVA: 0x00074C7A File Offset: 0x00072E7A
		public unsafe long ActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneV01.NativeFieldInfoPtr_ActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneV01.NativeFieldInfoPtr_ActorId)) = value;
			}
		}

		// Token: 0x1700455E RID: 17758
		// (get) Token: 0x0600DAE4 RID: 56036 RVA: 0x003A1FD4 File Offset: 0x003A01D4
		// (set) Token: 0x0600DAE5 RID: 56037 RVA: 0x00074C95 File Offset: 0x00072E95
		public unsafe long StationId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneV01.NativeFieldInfoPtr_StationId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneV01.NativeFieldInfoPtr_StationId)) = value;
			}
		}

		// Token: 0x1700455F RID: 17759
		// (get) Token: 0x0600DAE6 RID: 56038 RVA: 0x003A1FFC File Offset: 0x003A01FC
		// (set) Token: 0x0600DAE7 RID: 56039 RVA: 0x00074CB0 File Offset: 0x00072EB0
		public unsafe Vector3V01 Pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneV01.NativeFieldInfoPtr_Pos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneV01.NativeFieldInfoPtr_Pos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004560 RID: 17760
		// (get) Token: 0x0600DAE8 RID: 56040 RVA: 0x003A202C File Offset: 0x003A022C
		// (set) Token: 0x0600DAE9 RID: 56041 RVA: 0x00074CCF File Offset: 0x00072ECF
		public unsafe Vector3V01 Rot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneV01.NativeFieldInfoPtr_Rot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneV01.NativeFieldInfoPtr_Rot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004561 RID: 17761
		// (get) Token: 0x0600DAEA RID: 56042 RVA: 0x003A205C File Offset: 0x003A025C
		// (set) Token: 0x0600DAEB RID: 56043 RVA: 0x00074CEE File Offset: 0x00072EEE
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneV01.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneV01.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x04008EA0 RID: 36512
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x04008EA1 RID: 36513
		private static readonly IntPtr NativeFieldInfoPtr_ActorId;

		// Token: 0x04008EA2 RID: 36514
		private static readonly IntPtr NativeFieldInfoPtr_StationId;

		// Token: 0x04008EA3 RID: 36515
		private static readonly IntPtr NativeFieldInfoPtr_Pos;

		// Token: 0x04008EA4 RID: 36516
		private static readonly IntPtr NativeFieldInfoPtr_Rot;

		// Token: 0x04008EA5 RID: 36517
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x04008EA6 RID: 36518
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008EA7 RID: 36519
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008EA8 RID: 36520
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008EA9 RID: 36521
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008EAA RID: 36522
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_ExplorerDroneV01_BinaryReader_0;

		// Token: 0x04008EAB RID: 36523
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ExplorerDroneV01_ExplorerDroneV01_0;

		// Token: 0x04008EAC RID: 36524
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
