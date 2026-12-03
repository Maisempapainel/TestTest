using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A75 RID: 2677
	public class CaretakerV01 : PersistedDataSet
	{
		// Token: 0x0600D9D6 RID: 55766 RVA: 0x0039E4A0 File Offset: 0x0039C6A0
		// Note: this type is marked as 'beforefieldinit'.
		static CaretakerV01()
		{
			Il2CppClassPointerStore<CaretakerV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "CaretakerV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaretakerV01>.NativeClassPtr);
			CaretakerV01.NativeFieldInfoPtr_IsFirstCaretakerSpawn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerV01>.NativeClassPtr, "IsFirstCaretakerSpawn");
			CaretakerV01.NativeFieldInfoPtr_IsSecondCaretakerSpawn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerV01>.NativeClassPtr, "IsSecondCaretakerSpawn");
			CaretakerV01.NativeFieldInfoPtr_CurrentSpawnerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerV01>.NativeClassPtr, "CurrentSpawnerId");
			CaretakerV01.NativeFieldInfoPtr_CurrentPoseId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerV01>.NativeClassPtr, "CurrentPoseId");
			CaretakerV01.NativeFieldInfoPtr_CurrPoseExpireTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerV01>.NativeClassPtr, "CurrPoseExpireTime");
			CaretakerV01.NativeMethodInfoPtr_Load_Public_Static_CaretakerV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV01>.NativeClassPtr, 100689492);
			CaretakerV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV01>.NativeClassPtr, 100689493);
			CaretakerV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV01>.NativeClassPtr, 100689494);
			CaretakerV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_CaretakerV01_CaretakerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV01>.NativeClassPtr, 100689495);
			CaretakerV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV01>.NativeClassPtr, 100689496);
		}

		// Token: 0x0600D9D7 RID: 55767 RVA: 0x0039E598 File Offset: 0x0039C798
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 262232, RefRangeEnd = 262233, XrefRangeStart = 262220, XrefRangeEnd = 262232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CaretakerV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerV01.NativeMethodInfoPtr_Load_Public_Static_CaretakerV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CaretakerV01>(intPtr3) : null;
		}

		// Token: 0x0600D9D8 RID: 55768 RVA: 0x0039E5DC File Offset: 0x0039C7DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262233, XrefRangeEnd = 262235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaretakerV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9D9 RID: 55769 RVA: 0x0039E62C File Offset: 0x0039C82C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262235, XrefRangeEnd = 262236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaretakerV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9DA RID: 55770 RVA: 0x0039E67C File Offset: 0x0039C87C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 262244, RefRangeEnd = 262245, XrefRangeStart = 262236, XrefRangeEnd = 262244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(CaretakerV01 expected, CaretakerV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_CaretakerV01_CaretakerV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9DB RID: 55771 RVA: 0x0039E6C4 File Offset: 0x0039C8C4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 262253, RefRangeEnd = 262257, XrefRangeStart = 262245, XrefRangeEnd = 262253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaretakerV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaretakerV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9DC RID: 55772 RVA: 0x00074521 File Offset: 0x00072721
		public CaretakerV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004506 RID: 17670
		// (get) Token: 0x0600D9DD RID: 55773 RVA: 0x0039E700 File Offset: 0x0039C900
		// (set) Token: 0x0600D9DE RID: 55774 RVA: 0x0007452A File Offset: 0x0007272A
		public unsafe bool IsFirstCaretakerSpawn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV01.NativeFieldInfoPtr_IsFirstCaretakerSpawn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV01.NativeFieldInfoPtr_IsFirstCaretakerSpawn)) = value;
			}
		}

		// Token: 0x17004507 RID: 17671
		// (get) Token: 0x0600D9DF RID: 55775 RVA: 0x0039E728 File Offset: 0x0039C928
		// (set) Token: 0x0600D9E0 RID: 55776 RVA: 0x00074545 File Offset: 0x00072745
		public unsafe bool IsSecondCaretakerSpawn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV01.NativeFieldInfoPtr_IsSecondCaretakerSpawn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV01.NativeFieldInfoPtr_IsSecondCaretakerSpawn)) = value;
			}
		}

		// Token: 0x17004508 RID: 17672
		// (get) Token: 0x0600D9E1 RID: 55777 RVA: 0x0039E750 File Offset: 0x0039C950
		// (set) Token: 0x0600D9E2 RID: 55778 RVA: 0x00074560 File Offset: 0x00072760
		public unsafe string CurrentSpawnerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV01.NativeFieldInfoPtr_CurrentSpawnerId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV01.NativeFieldInfoPtr_CurrentSpawnerId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004509 RID: 17673
		// (get) Token: 0x0600D9E3 RID: 55779 RVA: 0x0039E778 File Offset: 0x0039C978
		// (set) Token: 0x0600D9E4 RID: 55780 RVA: 0x0007457F File Offset: 0x0007277F
		public unsafe string CurrentPoseId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV01.NativeFieldInfoPtr_CurrentPoseId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV01.NativeFieldInfoPtr_CurrentPoseId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700450A RID: 17674
		// (get) Token: 0x0600D9E5 RID: 55781 RVA: 0x0039E7A0 File Offset: 0x0039C9A0
		// (set) Token: 0x0600D9E6 RID: 55782 RVA: 0x0007459E File Offset: 0x0007279E
		public unsafe double CurrPoseExpireTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV01.NativeFieldInfoPtr_CurrPoseExpireTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV01.NativeFieldInfoPtr_CurrPoseExpireTime)) = value;
			}
		}

		// Token: 0x04008DFA RID: 36346
		private static readonly IntPtr NativeFieldInfoPtr_IsFirstCaretakerSpawn;

		// Token: 0x04008DFB RID: 36347
		private static readonly IntPtr NativeFieldInfoPtr_IsSecondCaretakerSpawn;

		// Token: 0x04008DFC RID: 36348
		private static readonly IntPtr NativeFieldInfoPtr_CurrentSpawnerId;

		// Token: 0x04008DFD RID: 36349
		private static readonly IntPtr NativeFieldInfoPtr_CurrentPoseId;

		// Token: 0x04008DFE RID: 36350
		private static readonly IntPtr NativeFieldInfoPtr_CurrPoseExpireTime;

		// Token: 0x04008DFF RID: 36351
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_CaretakerV01_BinaryReader_0;

		// Token: 0x04008E00 RID: 36352
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008E01 RID: 36353
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008E02 RID: 36354
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_CaretakerV01_CaretakerV01_0;

		// Token: 0x04008E03 RID: 36355
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
