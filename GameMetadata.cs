using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher
{
	// Token: 0x0200037B RID: 891
	public sealed class GameMetadata : ValueType
	{
		// Token: 0x06004E9A RID: 20122 RVA: 0x001DAAB0 File Offset: 0x001D8CB0
		// Note: this type is marked as 'beforefieldinit'.
		static GameMetadata()
		{
			Il2CppClassPointerStore<GameMetadata>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher", "GameMetadata");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameMetadata>.NativeClassPtr);
			GameMetadata.NativeFieldInfoPtr_GameName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameMetadata>.NativeClassPtr, "GameName");
			GameMetadata.NativeFieldInfoPtr_DisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameMetadata>.NativeClassPtr, "DisplayName");
			GameMetadata.NativeFieldInfoPtr_SaveNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameMetadata>.NativeClassPtr, "SaveNumber");
			GameMetadata.NativeFieldInfoPtr_SlotIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameMetadata>.NativeClassPtr, "SlotIndex");
			GameMetadata.NativeMethodInfoPtr__ctor_Public_Void_String_String_UInt64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameMetadata>.NativeClassPtr, 100674079);
			GameMetadata.NativeMethodInfoPtr__ctor_Public_Void_GameV11_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameMetadata>.NativeClassPtr, 100674080);
			GameMetadata.NativeMethodInfoPtr_IncrementSaveNumber_Public_GameMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameMetadata>.NativeClassPtr, 100674081);
		}

		// Token: 0x06004E9B RID: 20123 RVA: 0x001DAB6C File Offset: 0x001D8D6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 125183, RefRangeEnd = 125184, XrefRangeStart = 125181, XrefRangeEnd = 125183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameMetadata(string gameName, string displayName, ulong saveNumber, int slotIndex) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameMetadata>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(gameName);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(displayName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref saveNumber;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref slotIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameMetadata.NativeMethodInfoPtr__ctor_Public_Void_String_String_UInt64_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004E9C RID: 20124 RVA: 0x001DABEC File Offset: 0x001D8DEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 125186, RefRangeEnd = 125187, XrefRangeStart = 125184, XrefRangeEnd = 125186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameMetadata(GameV11 game) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameMetadata>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(game);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameMetadata.NativeMethodInfoPtr__ctor_Public_Void_GameV11_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004E9D RID: 20125 RVA: 0x001DAC3C File Offset: 0x001D8E3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 125189, RefRangeEnd = 125190, XrefRangeStart = 125187, XrefRangeEnd = 125189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameMetadata IncrementSaveNumber()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(GameMetadata.NativeMethodInfoPtr_IncrementSaveNumber_Public_GameMetadata_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new GameMetadata(pointer);
		}

		// Token: 0x06004E9E RID: 20126 RVA: 0x0002A717 File Offset: 0x00028917
		public GameMetadata(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x06004E9F RID: 20127 RVA: 0x0002A720 File Offset: 0x00028920
		public GameMetadata() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameMetadata>.NativeClassPtr))
		{
		}

		// Token: 0x17001945 RID: 6469
		// (get) Token: 0x06004EA0 RID: 20128 RVA: 0x001DAC78 File Offset: 0x001D8E78
		// (set) Token: 0x06004EA1 RID: 20129 RVA: 0x0002A732 File Offset: 0x00028932
		public unsafe string GameName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameMetadata.NativeFieldInfoPtr_GameName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameMetadata.NativeFieldInfoPtr_GameName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001946 RID: 6470
		// (get) Token: 0x06004EA2 RID: 20130 RVA: 0x001DACA0 File Offset: 0x001D8EA0
		// (set) Token: 0x06004EA3 RID: 20131 RVA: 0x0002A751 File Offset: 0x00028951
		public unsafe string DisplayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameMetadata.NativeFieldInfoPtr_DisplayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameMetadata.NativeFieldInfoPtr_DisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001947 RID: 6471
		// (get) Token: 0x06004EA4 RID: 20132 RVA: 0x001DACC8 File Offset: 0x001D8EC8
		// (set) Token: 0x06004EA5 RID: 20133 RVA: 0x0002A770 File Offset: 0x00028970
		public unsafe ulong SaveNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameMetadata.NativeFieldInfoPtr_SaveNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameMetadata.NativeFieldInfoPtr_SaveNumber)) = value;
			}
		}

		// Token: 0x17001948 RID: 6472
		// (get) Token: 0x06004EA6 RID: 20134 RVA: 0x001DACF0 File Offset: 0x001D8EF0
		// (set) Token: 0x06004EA7 RID: 20135 RVA: 0x0002A78B File Offset: 0x0002898B
		public unsafe int SlotIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameMetadata.NativeFieldInfoPtr_SlotIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameMetadata.NativeFieldInfoPtr_SlotIndex)) = value;
			}
		}

		// Token: 0x0400342E RID: 13358
		private static readonly IntPtr NativeFieldInfoPtr_GameName;

		// Token: 0x0400342F RID: 13359
		private static readonly IntPtr NativeFieldInfoPtr_DisplayName;

		// Token: 0x04003430 RID: 13360
		private static readonly IntPtr NativeFieldInfoPtr_SaveNumber;

		// Token: 0x04003431 RID: 13361
		private static readonly IntPtr NativeFieldInfoPtr_SlotIndex;

		// Token: 0x04003432 RID: 13362
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_UInt64_Int32_0;

		// Token: 0x04003433 RID: 13363
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GameV11_0;

		// Token: 0x04003434 RID: 13364
		private static readonly IntPtr NativeMethodInfoPtr_IncrementSaveNumber_Public_GameMetadata_0;
	}
}
