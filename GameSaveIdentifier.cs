using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher
{
	// Token: 0x0200037E RID: 894
	public sealed class GameSaveIdentifier : ValueType
	{
		// Token: 0x06004EE6 RID: 20198 RVA: 0x001DC5B8 File Offset: 0x001DA7B8
		// Note: this type is marked as 'beforefieldinit'.
		static GameSaveIdentifier()
		{
			Il2CppClassPointerStore<GameSaveIdentifier>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher", "GameSaveIdentifier");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameSaveIdentifier>.NativeClassPtr);
			GameSaveIdentifier.NativeFieldInfoPtr_GameName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSaveIdentifier>.NativeClassPtr, "GameName");
			GameSaveIdentifier.NativeFieldInfoPtr_SaveName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSaveIdentifier>.NativeClassPtr, "SaveName");
			GameSaveIdentifier.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSaveIdentifier>.NativeClassPtr, 100674164);
			GameSaveIdentifier.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSaveIdentifier>.NativeClassPtr, 100674165);
		}

		// Token: 0x06004EE7 RID: 20199 RVA: 0x001DC638 File Offset: 0x001DA838
		[CallerCount(119)]
		[CachedScanResults(RefRangeStart = 31684, RefRangeEnd = 31803, XrefRangeStart = 31684, XrefRangeEnd = 31803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameSaveIdentifier(string gameName, string saveName) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameSaveIdentifier>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(gameName);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(saveName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSaveIdentifier.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EE8 RID: 20200 RVA: 0x001DC69C File Offset: 0x001DA89C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127257, XrefRangeEnd = 127262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSaveIdentifier.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004EE9 RID: 20201 RVA: 0x0002A7B8 File Offset: 0x000289B8
		public GameSaveIdentifier(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x06004EEA RID: 20202 RVA: 0x0002A7C1 File Offset: 0x000289C1
		public GameSaveIdentifier() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameSaveIdentifier>.NativeClassPtr))
		{
		}

		// Token: 0x17001949 RID: 6473
		// (get) Token: 0x06004EEB RID: 20203 RVA: 0x001DC6D8 File Offset: 0x001DA8D8
		// (set) Token: 0x06004EEC RID: 20204 RVA: 0x0002A7D3 File Offset: 0x000289D3
		public unsafe string GameName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSaveIdentifier.NativeFieldInfoPtr_GameName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSaveIdentifier.NativeFieldInfoPtr_GameName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700194A RID: 6474
		// (get) Token: 0x06004EED RID: 20205 RVA: 0x001DC700 File Offset: 0x001DA900
		// (set) Token: 0x06004EEE RID: 20206 RVA: 0x0002A7F2 File Offset: 0x000289F2
		public unsafe string SaveName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSaveIdentifier.NativeFieldInfoPtr_SaveName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSaveIdentifier.NativeFieldInfoPtr_SaveName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400346F RID: 13423
		private static readonly IntPtr NativeFieldInfoPtr_GameName;

		// Token: 0x04003470 RID: 13424
		private static readonly IntPtr NativeFieldInfoPtr_SaveName;

		// Token: 0x04003471 RID: 13425
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x04003472 RID: 13426
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
