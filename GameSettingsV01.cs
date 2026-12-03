using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A8A RID: 2698
	public class GameSettingsV01 : PersistedDataSet
	{
		// Token: 0x0600DB0F RID: 56079 RVA: 0x003A2A14 File Offset: 0x003A0C14
		// Note: this type is marked as 'beforefieldinit'.
		static GameSettingsV01()
		{
			Il2CppClassPointerStore<GameSettingsV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "GameSettingsV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameSettingsV01>.NativeClassPtr);
			GameSettingsV01.NativeFieldInfoPtr_OptionItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSettingsV01>.NativeClassPtr, "OptionItems");
			GameSettingsV01.NativeFieldInfoPtr_GameIconId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSettingsV01>.NativeClassPtr, "GameIconId");
			GameSettingsV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsV01>.NativeClassPtr, 100689666);
			GameSettingsV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsV01>.NativeClassPtr, 100689667);
			GameSettingsV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsV01>.NativeClassPtr, 100689668);
			GameSettingsV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsV01>.NativeClassPtr, 100689669);
			GameSettingsV01.NativeMethodInfoPtr_Load_Public_Static_GameSettingsV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsV01>.NativeClassPtr, 100689670);
			GameSettingsV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameSettingsV01_GameSettingsV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsV01>.NativeClassPtr, 100689671);
			GameSettingsV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsV01>.NativeClassPtr, 100689672);
		}

		// Token: 0x1700456D RID: 17773
		// (get) Token: 0x0600DB10 RID: 56080 RVA: 0x003A2AF8 File Offset: 0x003A0CF8
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263566, XrefRangeEnd = 263568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSettingsV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700456E RID: 17774
		// (get) Token: 0x0600DB11 RID: 56081 RVA: 0x003A2B3C File Offset: 0x003A0D3C
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSettingsV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DB12 RID: 56082 RVA: 0x003A2B84 File Offset: 0x003A0D84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263568, XrefRangeEnd = 263572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSettingsV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB13 RID: 56083 RVA: 0x003A2BD4 File Offset: 0x003A0DD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263572, XrefRangeEnd = 263576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSettingsV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB14 RID: 56084 RVA: 0x003A2C24 File Offset: 0x003A0E24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 263581, RefRangeEnd = 263583, XrefRangeStart = 263576, XrefRangeEnd = 263581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameSettingsV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsV01.NativeMethodInfoPtr_Load_Public_Static_GameSettingsV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameSettingsV01>(intPtr3) : null;
		}

		// Token: 0x0600DB15 RID: 56085 RVA: 0x003A2C68 File Offset: 0x003A0E68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 263591, RefRangeEnd = 263593, XrefRangeStart = 263583, XrefRangeEnd = 263591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(GameSettingsV01 expected, GameSettingsV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameSettingsV01_GameSettingsV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB16 RID: 56086 RVA: 0x003A2CB0 File Offset: 0x003A0EB0
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 263601, RefRangeEnd = 263622, XrefRangeStart = 263593, XrefRangeEnd = 263601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameSettingsV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameSettingsV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB17 RID: 56087 RVA: 0x00074D82 File Offset: 0x00072F82
		public GameSettingsV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700456B RID: 17771
		// (get) Token: 0x0600DB18 RID: 56088 RVA: 0x003A2CEC File Offset: 0x003A0EEC
		// (set) Token: 0x0600DB19 RID: 56089 RVA: 0x00074D8B File Offset: 0x00072F8B
		public unsafe List<OptionItemDataV01> OptionItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsV01.NativeFieldInfoPtr_OptionItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<OptionItemDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsV01.NativeFieldInfoPtr_OptionItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700456C RID: 17772
		// (get) Token: 0x0600DB1A RID: 56090 RVA: 0x003A2D1C File Offset: 0x003A0F1C
		// (set) Token: 0x0600DB1B RID: 56091 RVA: 0x00074DAA File Offset: 0x00072FAA
		public unsafe int GameIconId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsV01.NativeFieldInfoPtr_GameIconId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsV01.NativeFieldInfoPtr_GameIconId)) = value;
			}
		}

		// Token: 0x04008EC5 RID: 36549
		private static readonly IntPtr NativeFieldInfoPtr_OptionItems;

		// Token: 0x04008EC6 RID: 36550
		private static readonly IntPtr NativeFieldInfoPtr_GameIconId;

		// Token: 0x04008EC7 RID: 36551
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008EC8 RID: 36552
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008EC9 RID: 36553
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008ECA RID: 36554
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008ECB RID: 36555
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_GameSettingsV01_BinaryReader_0;

		// Token: 0x04008ECC RID: 36556
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameSettingsV01_GameSettingsV01_0;

		// Token: 0x04008ECD RID: 36557
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
