using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A89 RID: 2697
	public class GamePersistedDataSet : PersistedDataSet
	{
		// Token: 0x0600DB03 RID: 56067 RVA: 0x003A26C0 File Offset: 0x003A08C0
		// Note: this type is marked as 'beforefieldinit'.
		static GamePersistedDataSet()
		{
			Il2CppClassPointerStore<GamePersistedDataSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "GamePersistedDataSet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GamePersistedDataSet>.NativeClassPtr);
			GamePersistedDataSet.NativeFieldInfoPtr__isLoadSummary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamePersistedDataSet>.NativeClassPtr, "_isLoadSummary");
			GamePersistedDataSet.NativeMethodInfoPtr_LoadSummary_Public_Virtual_Final_New_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamePersistedDataSet>.NativeClassPtr, 100689658);
			GamePersistedDataSet.NativeMethodInfoPtr_LoadData_Protected_Virtual_Final_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamePersistedDataSet>.NativeClassPtr, 100689659);
			GamePersistedDataSet.NativeMethodInfoPtr_WriteData_Protected_Virtual_Final_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamePersistedDataSet>.NativeClassPtr, 100689660);
			GamePersistedDataSet.NativeMethodInfoPtr_LoadSummaryData_Protected_Abstract_Virtual_New_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamePersistedDataSet>.NativeClassPtr, 100689661);
			GamePersistedDataSet.NativeMethodInfoPtr_LoadGameData_Protected_Abstract_Virtual_New_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamePersistedDataSet>.NativeClassPtr, 100689662);
			GamePersistedDataSet.NativeMethodInfoPtr_WriteSummaryData_Protected_Abstract_Virtual_New_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamePersistedDataSet>.NativeClassPtr, 100689663);
			GamePersistedDataSet.NativeMethodInfoPtr_WriteGameData_Protected_Abstract_Virtual_New_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamePersistedDataSet>.NativeClassPtr, 100689664);
			GamePersistedDataSet.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamePersistedDataSet>.NativeClassPtr, 100689665);
		}

		// Token: 0x0600DB04 RID: 56068 RVA: 0x003A27A4 File Offset: 0x003A09A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 263565, RefRangeEnd = 263566, XrefRangeStart = 263565, XrefRangeEnd = 263565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void LoadSummary(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamePersistedDataSet.NativeMethodInfoPtr_LoadSummary_Public_Virtual_Final_New_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB05 RID: 56069 RVA: 0x003A27E8 File Offset: 0x003A09E8
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamePersistedDataSet.NativeMethodInfoPtr_LoadData_Protected_Virtual_Final_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB06 RID: 56070 RVA: 0x003A282C File Offset: 0x003A0A2C
		[CallerCount(0)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamePersistedDataSet.NativeMethodInfoPtr_WriteData_Protected_Virtual_Final_Void_BinaryWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB07 RID: 56071 RVA: 0x003A2870 File Offset: 0x003A0A70
		[CallerCount(0)]
		public unsafe virtual void LoadSummaryData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GamePersistedDataSet.NativeMethodInfoPtr_LoadSummaryData_Protected_Abstract_Virtual_New_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB08 RID: 56072 RVA: 0x003A28C0 File Offset: 0x003A0AC0
		[CallerCount(0)]
		public unsafe virtual void LoadGameData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GamePersistedDataSet.NativeMethodInfoPtr_LoadGameData_Protected_Abstract_Virtual_New_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB09 RID: 56073 RVA: 0x003A2910 File Offset: 0x003A0B10
		[CallerCount(0)]
		public unsafe virtual void WriteSummaryData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GamePersistedDataSet.NativeMethodInfoPtr_WriteSummaryData_Protected_Abstract_Virtual_New_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB0A RID: 56074 RVA: 0x003A2960 File Offset: 0x003A0B60
		[CallerCount(0)]
		public unsafe virtual void WriteGameData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GamePersistedDataSet.NativeMethodInfoPtr_WriteGameData_Protected_Abstract_Virtual_New_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB0B RID: 56075 RVA: 0x003A29B0 File Offset: 0x003A0BB0
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GamePersistedDataSet() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GamePersistedDataSet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamePersistedDataSet.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB0C RID: 56076 RVA: 0x00074D5E File Offset: 0x00072F5E
		public GamePersistedDataSet(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700456A RID: 17770
		// (get) Token: 0x0600DB0D RID: 56077 RVA: 0x003A29EC File Offset: 0x003A0BEC
		// (set) Token: 0x0600DB0E RID: 56078 RVA: 0x00074D67 File Offset: 0x00072F67
		public unsafe bool _isLoadSummary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamePersistedDataSet.NativeFieldInfoPtr__isLoadSummary);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamePersistedDataSet.NativeFieldInfoPtr__isLoadSummary)) = value;
			}
		}

		// Token: 0x04008EBC RID: 36540
		private static readonly IntPtr NativeFieldInfoPtr__isLoadSummary;

		// Token: 0x04008EBD RID: 36541
		private static readonly IntPtr NativeMethodInfoPtr_LoadSummary_Public_Virtual_Final_New_Void_Stream_0;

		// Token: 0x04008EBE RID: 36542
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Final_Void_BinaryReader_0;

		// Token: 0x04008EBF RID: 36543
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Final_Void_BinaryWriter_0;

		// Token: 0x04008EC0 RID: 36544
		private static readonly IntPtr NativeMethodInfoPtr_LoadSummaryData_Protected_Abstract_Virtual_New_Void_BinaryReader_0;

		// Token: 0x04008EC1 RID: 36545
		private static readonly IntPtr NativeMethodInfoPtr_LoadGameData_Protected_Abstract_Virtual_New_Void_BinaryReader_0;

		// Token: 0x04008EC2 RID: 36546
		private static readonly IntPtr NativeMethodInfoPtr_WriteSummaryData_Protected_Abstract_Virtual_New_Void_BinaryWriter_0;

		// Token: 0x04008EC3 RID: 36547
		private static readonly IntPtr NativeMethodInfoPtr_WriteGameData_Protected_Abstract_Virtual_New_Void_BinaryWriter_0;

		// Token: 0x04008EC4 RID: 36548
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
