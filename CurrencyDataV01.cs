using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A78 RID: 2680
	public class CurrencyDataV01 : PersistedDataSet
	{
		// Token: 0x0600DA1B RID: 55835 RVA: 0x0039F1C4 File Offset: 0x0039D3C4
		// Note: this type is marked as 'beforefieldinit'.
		static CurrencyDataV01()
		{
			Il2CppClassPointerStore<CurrencyDataV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "CurrencyDataV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CurrencyDataV01>.NativeClassPtr);
			CurrencyDataV01.NativeFieldInfoPtr_PersistenceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CurrencyDataV01>.NativeClassPtr, "PersistenceId");
			CurrencyDataV01.NativeFieldInfoPtr_Amount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CurrencyDataV01>.NativeClassPtr, "Amount");
			CurrencyDataV01.NativeFieldInfoPtr_AmountEverCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CurrencyDataV01>.NativeClassPtr, "AmountEverCollected");
			CurrencyDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyDataV01>.NativeClassPtr, 100689519);
			CurrencyDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyDataV01>.NativeClassPtr, 100689520);
			CurrencyDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyDataV01>.NativeClassPtr, 100689521);
			CurrencyDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyDataV01>.NativeClassPtr, 100689522);
			CurrencyDataV01.NativeMethodInfoPtr_Load_Public_Static_CurrencyDataV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyDataV01>.NativeClassPtr, 100689523);
			CurrencyDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_CurrencyDataV01_CurrencyDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyDataV01>.NativeClassPtr, 100689524);
			CurrencyDataV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyDataV01>.NativeClassPtr, 100689525);
		}

		// Token: 0x17004522 RID: 17698
		// (get) Token: 0x0600DA1C RID: 55836 RVA: 0x0039F2BC File Offset: 0x0039D4BC
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262506, XrefRangeEnd = 262508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CurrencyDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004523 RID: 17699
		// (get) Token: 0x0600DA1D RID: 55837 RVA: 0x0039F300 File Offset: 0x0039D500
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CurrencyDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DA1E RID: 55838 RVA: 0x0039F348 File Offset: 0x0039D548
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CurrencyDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA1F RID: 55839 RVA: 0x0039F398 File Offset: 0x0039D598
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262508, XrefRangeEnd = 262509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CurrencyDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA20 RID: 55840 RVA: 0x0039F3E8 File Offset: 0x0039D5E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262509, XrefRangeEnd = 262514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CurrencyDataV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CurrencyDataV01.NativeMethodInfoPtr_Load_Public_Static_CurrencyDataV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CurrencyDataV01>(intPtr3) : null;
		}

		// Token: 0x0600DA21 RID: 55841 RVA: 0x0039F42C File Offset: 0x0039D62C
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(CurrencyDataV01 expected, CurrencyDataV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CurrencyDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_CurrencyDataV01_CurrencyDataV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA22 RID: 55842 RVA: 0x0039F474 File Offset: 0x0039D674
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CurrencyDataV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CurrencyDataV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CurrencyDataV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA23 RID: 55843 RVA: 0x00074793 File Offset: 0x00072993
		public CurrencyDataV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700451F RID: 17695
		// (get) Token: 0x0600DA24 RID: 55844 RVA: 0x0039F4B0 File Offset: 0x0039D6B0
		// (set) Token: 0x0600DA25 RID: 55845 RVA: 0x0007479C File Offset: 0x0007299C
		public unsafe int PersistenceId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CurrencyDataV01.NativeFieldInfoPtr_PersistenceId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CurrencyDataV01.NativeFieldInfoPtr_PersistenceId)) = value;
			}
		}

		// Token: 0x17004520 RID: 17696
		// (get) Token: 0x0600DA26 RID: 55846 RVA: 0x0039F4D8 File Offset: 0x0039D6D8
		// (set) Token: 0x0600DA27 RID: 55847 RVA: 0x000747B7 File Offset: 0x000729B7
		public unsafe int Amount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CurrencyDataV01.NativeFieldInfoPtr_Amount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CurrencyDataV01.NativeFieldInfoPtr_Amount)) = value;
			}
		}

		// Token: 0x17004521 RID: 17697
		// (get) Token: 0x0600DA28 RID: 55848 RVA: 0x0039F500 File Offset: 0x0039D700
		// (set) Token: 0x0600DA29 RID: 55849 RVA: 0x000747D2 File Offset: 0x000729D2
		public unsafe int AmountEverCollected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CurrencyDataV01.NativeFieldInfoPtr_AmountEverCollected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CurrencyDataV01.NativeFieldInfoPtr_AmountEverCollected)) = value;
			}
		}

		// Token: 0x04008E24 RID: 36388
		private static readonly IntPtr NativeFieldInfoPtr_PersistenceId;

		// Token: 0x04008E25 RID: 36389
		private static readonly IntPtr NativeFieldInfoPtr_Amount;

		// Token: 0x04008E26 RID: 36390
		private static readonly IntPtr NativeFieldInfoPtr_AmountEverCollected;

		// Token: 0x04008E27 RID: 36391
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008E28 RID: 36392
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008E29 RID: 36393
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008E2A RID: 36394
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008E2B RID: 36395
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_CurrencyDataV01_BinaryReader_0;

		// Token: 0x04008E2C RID: 36396
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_CurrencyDataV01_CurrencyDataV01_0;

		// Token: 0x04008E2D RID: 36397
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
