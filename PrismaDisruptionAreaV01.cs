using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AC6 RID: 2758
	public class PrismaDisruptionAreaV01 : PersistedDataSet
	{
		// Token: 0x0600E3BE RID: 58302 RVA: 0x003BC8F4 File Offset: 0x003BAAF4
		// Note: this type is marked as 'beforefieldinit'.
		static PrismaDisruptionAreaV01()
		{
			Il2CppClassPointerStore<PrismaDisruptionAreaV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PrismaDisruptionAreaV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrismaDisruptionAreaV01>.NativeClassPtr);
			PrismaDisruptionAreaV01.NativeFieldInfoPtr_AreaID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionAreaV01>.NativeClassPtr, "AreaID");
			PrismaDisruptionAreaV01.NativeFieldInfoPtr_Forecast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionAreaV01>.NativeClassPtr, "Forecast");
			PrismaDisruptionAreaV01.NativeFieldInfoPtr_LastCompletionTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionAreaV01>.NativeClassPtr, "LastCompletionTime");
			PrismaDisruptionAreaV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionAreaV01>.NativeClassPtr, 100690545);
			PrismaDisruptionAreaV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionAreaV01>.NativeClassPtr, 100690546);
			PrismaDisruptionAreaV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionAreaV01>.NativeClassPtr, 100690547);
			PrismaDisruptionAreaV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionAreaV01>.NativeClassPtr, 100690548);
			PrismaDisruptionAreaV01.NativeMethodInfoPtr_Load_Public_Static_PrismaDisruptionAreaV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionAreaV01>.NativeClassPtr, 100690549);
			PrismaDisruptionAreaV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PrismaDisruptionAreaV01_PrismaDisruptionAreaV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionAreaV01>.NativeClassPtr, 100690550);
			PrismaDisruptionAreaV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionAreaV01>.NativeClassPtr, 100690551);
		}

		// Token: 0x170048E0 RID: 18656
		// (get) Token: 0x0600E3BF RID: 58303 RVA: 0x003BC9EC File Offset: 0x003BABEC
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284453, XrefRangeEnd = 284455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaDisruptionAreaV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170048E1 RID: 18657
		// (get) Token: 0x0600E3C0 RID: 58304 RVA: 0x003BCA30 File Offset: 0x003BAC30
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaDisruptionAreaV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E3C1 RID: 58305 RVA: 0x003BCA78 File Offset: 0x003BAC78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284455, XrefRangeEnd = 284459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaDisruptionAreaV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3C2 RID: 58306 RVA: 0x003BCAC8 File Offset: 0x003BACC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284459, XrefRangeEnd = 284463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaDisruptionAreaV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3C3 RID: 58307 RVA: 0x003BCB18 File Offset: 0x003BAD18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284463, XrefRangeEnd = 284475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PrismaDisruptionAreaV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionAreaV01.NativeMethodInfoPtr_Load_Public_Static_PrismaDisruptionAreaV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PrismaDisruptionAreaV01>(intPtr3) : null;
		}

		// Token: 0x0600E3C4 RID: 58308 RVA: 0x003BCB5C File Offset: 0x003BAD5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284475, XrefRangeEnd = 284485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PrismaDisruptionAreaV01 expected, PrismaDisruptionAreaV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionAreaV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PrismaDisruptionAreaV01_PrismaDisruptionAreaV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3C5 RID: 58309 RVA: 0x003BCBA4 File Offset: 0x003BADA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 284493, RefRangeEnd = 284494, XrefRangeStart = 284485, XrefRangeEnd = 284493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PrismaDisruptionAreaV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrismaDisruptionAreaV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionAreaV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3C6 RID: 58310 RVA: 0x0007AA3C File Offset: 0x00078C3C
		public PrismaDisruptionAreaV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170048DD RID: 18653
		// (get) Token: 0x0600E3C7 RID: 58311 RVA: 0x003BCBE0 File Offset: 0x003BADE0
		// (set) Token: 0x0600E3C8 RID: 58312 RVA: 0x0007AA45 File Offset: 0x00078C45
		public unsafe int AreaID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionAreaV01.NativeFieldInfoPtr_AreaID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionAreaV01.NativeFieldInfoPtr_AreaID)) = value;
			}
		}

		// Token: 0x170048DE RID: 18654
		// (get) Token: 0x0600E3C9 RID: 58313 RVA: 0x003BCC08 File Offset: 0x003BAE08
		// (set) Token: 0x0600E3CA RID: 58314 RVA: 0x0007AA60 File Offset: 0x00078C60
		public unsafe List<PrismaDisruptionForecastEntryV01> Forecast
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionAreaV01.NativeFieldInfoPtr_Forecast);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PrismaDisruptionForecastEntryV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionAreaV01.NativeFieldInfoPtr_Forecast), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048DF RID: 18655
		// (get) Token: 0x0600E3CB RID: 58315 RVA: 0x003BCC38 File Offset: 0x003BAE38
		// (set) Token: 0x0600E3CC RID: 58316 RVA: 0x0007AA7F File Offset: 0x00078C7F
		public unsafe double LastCompletionTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionAreaV01.NativeFieldInfoPtr_LastCompletionTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionAreaV01.NativeFieldInfoPtr_LastCompletionTime)) = value;
			}
		}

		// Token: 0x040093F6 RID: 37878
		private static readonly IntPtr NativeFieldInfoPtr_AreaID;

		// Token: 0x040093F7 RID: 37879
		private static readonly IntPtr NativeFieldInfoPtr_Forecast;

		// Token: 0x040093F8 RID: 37880
		private static readonly IntPtr NativeFieldInfoPtr_LastCompletionTime;

		// Token: 0x040093F9 RID: 37881
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040093FA RID: 37882
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040093FB RID: 37883
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040093FC RID: 37884
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040093FD RID: 37885
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PrismaDisruptionAreaV01_BinaryReader_0;

		// Token: 0x040093FE RID: 37886
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PrismaDisruptionAreaV01_PrismaDisruptionAreaV01_0;

		// Token: 0x040093FF RID: 37887
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
