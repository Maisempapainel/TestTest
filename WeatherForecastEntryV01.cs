using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AFB RID: 2811
	public class WeatherForecastEntryV01 : PersistedDataSet
	{
		// Token: 0x0600E6CD RID: 59085 RVA: 0x003C7D40 File Offset: 0x003C5F40
		// Note: this type is marked as 'beforefieldinit'.
		static WeatherForecastEntryV01()
		{
			Il2CppClassPointerStore<WeatherForecastEntryV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "WeatherForecastEntryV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeatherForecastEntryV01>.NativeClassPtr);
			WeatherForecastEntryV01.NativeFieldInfoPtr_PatternID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherForecastEntryV01>.NativeClassPtr, "PatternID");
			WeatherForecastEntryV01.NativeFieldInfoPtr_StateID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherForecastEntryV01>.NativeClassPtr, "StateID");
			WeatherForecastEntryV01.NativeFieldInfoPtr_StartTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherForecastEntryV01>.NativeClassPtr, "StartTime");
			WeatherForecastEntryV01.NativeFieldInfoPtr_EndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherForecastEntryV01>.NativeClassPtr, "EndTime");
			WeatherForecastEntryV01.NativeFieldInfoPtr_IsEndTimeKnown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherForecastEntryV01>.NativeClassPtr, "IsEndTimeKnown");
			WeatherForecastEntryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherForecastEntryV01>.NativeClassPtr, 100691080);
			WeatherForecastEntryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherForecastEntryV01>.NativeClassPtr, 100691081);
			WeatherForecastEntryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherForecastEntryV01>.NativeClassPtr, 100691082);
			WeatherForecastEntryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherForecastEntryV01>.NativeClassPtr, 100691083);
			WeatherForecastEntryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WeatherForecastEntryV01_WeatherForecastEntryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherForecastEntryV01>.NativeClassPtr, 100691084);
			WeatherForecastEntryV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherForecastEntryV01>.NativeClassPtr, 100691085);
		}

		// Token: 0x170049DD RID: 18909
		// (get) Token: 0x0600E6CE RID: 59086 RVA: 0x003C7E4C File Offset: 0x003C604C
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289326, XrefRangeEnd = 289328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherForecastEntryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170049DE RID: 18910
		// (get) Token: 0x0600E6CF RID: 59087 RVA: 0x003C7E90 File Offset: 0x003C6090
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherForecastEntryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E6D0 RID: 59088 RVA: 0x003C7ED8 File Offset: 0x003C60D8
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherForecastEntryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6D1 RID: 59089 RVA: 0x003C7F28 File Offset: 0x003C6128
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289328, XrefRangeEnd = 289329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherForecastEntryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6D2 RID: 59090 RVA: 0x003C7F78 File Offset: 0x003C6178
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(WeatherForecastEntryV01 expected, WeatherForecastEntryV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherForecastEntryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WeatherForecastEntryV01_WeatherForecastEntryV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6D3 RID: 59091 RVA: 0x003C7FC0 File Offset: 0x003C61C0
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WeatherForecastEntryV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeatherForecastEntryV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherForecastEntryV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6D4 RID: 59092 RVA: 0x0007BEA2 File Offset: 0x0007A0A2
		public WeatherForecastEntryV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049D8 RID: 18904
		// (get) Token: 0x0600E6D5 RID: 59093 RVA: 0x003C7FFC File Offset: 0x003C61FC
		// (set) Token: 0x0600E6D6 RID: 59094 RVA: 0x0007BEAB File Offset: 0x0007A0AB
		public unsafe int PatternID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherForecastEntryV01.NativeFieldInfoPtr_PatternID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherForecastEntryV01.NativeFieldInfoPtr_PatternID)) = value;
			}
		}

		// Token: 0x170049D9 RID: 18905
		// (get) Token: 0x0600E6D7 RID: 59095 RVA: 0x003C8024 File Offset: 0x003C6224
		// (set) Token: 0x0600E6D8 RID: 59096 RVA: 0x0007BEC6 File Offset: 0x0007A0C6
		public unsafe int StateID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherForecastEntryV01.NativeFieldInfoPtr_StateID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherForecastEntryV01.NativeFieldInfoPtr_StateID)) = value;
			}
		}

		// Token: 0x170049DA RID: 18906
		// (get) Token: 0x0600E6D9 RID: 59097 RVA: 0x003C804C File Offset: 0x003C624C
		// (set) Token: 0x0600E6DA RID: 59098 RVA: 0x0007BEE1 File Offset: 0x0007A0E1
		public unsafe double StartTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherForecastEntryV01.NativeFieldInfoPtr_StartTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherForecastEntryV01.NativeFieldInfoPtr_StartTime)) = value;
			}
		}

		// Token: 0x170049DB RID: 18907
		// (get) Token: 0x0600E6DB RID: 59099 RVA: 0x003C8074 File Offset: 0x003C6274
		// (set) Token: 0x0600E6DC RID: 59100 RVA: 0x0007BEFC File Offset: 0x0007A0FC
		public unsafe double EndTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherForecastEntryV01.NativeFieldInfoPtr_EndTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherForecastEntryV01.NativeFieldInfoPtr_EndTime)) = value;
			}
		}

		// Token: 0x170049DC RID: 18908
		// (get) Token: 0x0600E6DD RID: 59101 RVA: 0x003C809C File Offset: 0x003C629C
		// (set) Token: 0x0600E6DE RID: 59102 RVA: 0x0007BF17 File Offset: 0x0007A117
		public unsafe bool IsEndTimeKnown
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherForecastEntryV01.NativeFieldInfoPtr_IsEndTimeKnown);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherForecastEntryV01.NativeFieldInfoPtr_IsEndTimeKnown)) = value;
			}
		}

		// Token: 0x040095FE RID: 38398
		private static readonly IntPtr NativeFieldInfoPtr_PatternID;

		// Token: 0x040095FF RID: 38399
		private static readonly IntPtr NativeFieldInfoPtr_StateID;

		// Token: 0x04009600 RID: 38400
		private static readonly IntPtr NativeFieldInfoPtr_StartTime;

		// Token: 0x04009601 RID: 38401
		private static readonly IntPtr NativeFieldInfoPtr_EndTime;

		// Token: 0x04009602 RID: 38402
		private static readonly IntPtr NativeFieldInfoPtr_IsEndTimeKnown;

		// Token: 0x04009603 RID: 38403
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009604 RID: 38404
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009605 RID: 38405
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009606 RID: 38406
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009607 RID: 38407
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WeatherForecastEntryV01_WeatherForecastEntryV01_0;

		// Token: 0x04009608 RID: 38408
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
