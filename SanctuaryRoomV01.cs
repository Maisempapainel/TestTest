using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000ADD RID: 2781
	public class SanctuaryRoomV01 : PersistedDataSet
	{
		// Token: 0x0600E527 RID: 58663 RVA: 0x003C15EC File Offset: 0x003BF7EC
		// Note: this type is marked as 'beforefieldinit'.
		static SanctuaryRoomV01()
		{
			Il2CppClassPointerStore<SanctuaryRoomV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "SanctuaryRoomV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SanctuaryRoomV01>.NativeClassPtr);
			SanctuaryRoomV01.NativeFieldInfoPtr_ThemeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SanctuaryRoomV01>.NativeClassPtr, "ThemeId");
			SanctuaryRoomV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV01>.NativeClassPtr, 100690810);
			SanctuaryRoomV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV01>.NativeClassPtr, 100690811);
			SanctuaryRoomV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV01>.NativeClassPtr, 100690812);
			SanctuaryRoomV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV01>.NativeClassPtr, 100690813);
			SanctuaryRoomV01.NativeMethodInfoPtr_Load_Public_Static_SanctuaryRoomV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV01>.NativeClassPtr, 100690814);
			SanctuaryRoomV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SanctuaryRoomV01_SanctuaryRoomV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV01>.NativeClassPtr, 100690815);
			SanctuaryRoomV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV01>.NativeClassPtr, 100690816);
		}

		// Token: 0x1700495A RID: 18778
		// (get) Token: 0x0600E528 RID: 58664 RVA: 0x003C16BC File Offset: 0x003BF8BC
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287097, XrefRangeEnd = 287099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SanctuaryRoomV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700495B RID: 18779
		// (get) Token: 0x0600E529 RID: 58665 RVA: 0x003C1700 File Offset: 0x003BF900
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SanctuaryRoomV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E52A RID: 58666 RVA: 0x003C1748 File Offset: 0x003BF948
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SanctuaryRoomV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E52B RID: 58667 RVA: 0x003C1798 File Offset: 0x003BF998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SanctuaryRoomV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E52C RID: 58668 RVA: 0x003C17E8 File Offset: 0x003BF9E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 287104, RefRangeEnd = 287105, XrefRangeStart = 287099, XrefRangeEnd = 287104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SanctuaryRoomV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomV01.NativeMethodInfoPtr_Load_Public_Static_SanctuaryRoomV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SanctuaryRoomV01>(intPtr3) : null;
		}

		// Token: 0x0600E52D RID: 58669 RVA: 0x003C182C File Offset: 0x003BFA2C
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(SanctuaryRoomV01 expected, SanctuaryRoomV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SanctuaryRoomV01_SanctuaryRoomV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E52E RID: 58670 RVA: 0x003C1874 File Offset: 0x003BFA74
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SanctuaryRoomV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SanctuaryRoomV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E52F RID: 58671 RVA: 0x0007B4E3 File Offset: 0x000796E3
		public SanctuaryRoomV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004959 RID: 18777
		// (get) Token: 0x0600E530 RID: 58672 RVA: 0x003C18B0 File Offset: 0x003BFAB0
		// (set) Token: 0x0600E531 RID: 58673 RVA: 0x0007B4EC File Offset: 0x000796EC
		public unsafe int ThemeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomV01.NativeFieldInfoPtr_ThemeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomV01.NativeFieldInfoPtr_ThemeId)) = value;
			}
		}

		// Token: 0x040094DF RID: 38111
		private static readonly IntPtr NativeFieldInfoPtr_ThemeId;

		// Token: 0x040094E0 RID: 38112
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040094E1 RID: 38113
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040094E2 RID: 38114
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040094E3 RID: 38115
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040094E4 RID: 38116
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_SanctuaryRoomV01_BinaryReader_0;

		// Token: 0x040094E5 RID: 38117
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SanctuaryRoomV01_SanctuaryRoomV01_0;

		// Token: 0x040094E6 RID: 38118
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
