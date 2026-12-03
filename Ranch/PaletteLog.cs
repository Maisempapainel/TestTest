using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A4E RID: 2638
	public static class PaletteLog : Il2CppSystem.Object
	{
		// Token: 0x0600D6BA RID: 54970 RVA: 0x00394728 File Offset: 0x00392928
		// Note: this type is marked as 'beforefieldinit'.
		static PaletteLog()
		{
			Il2CppClassPointerStore<PaletteLog>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "PaletteLog");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PaletteLog>.NativeClassPtr);
			PaletteLog.NativeFieldInfoPtr_SYSTEM_NAME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaletteLog>.NativeClassPtr, "SYSTEM_NAME");
			PaletteLog.NativeMethodInfoPtr_DebugLog_Public_Static_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteLog>.NativeClassPtr, 100689160);
			PaletteLog.NativeMethodInfoPtr_DebugLogWarning_Public_Static_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteLog>.NativeClassPtr, 100689161);
			PaletteLog.NativeMethodInfoPtr_Log_Public_Static_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteLog>.NativeClassPtr, 100689162);
		}

		// Token: 0x0600D6BB RID: 54971 RVA: 0x003947A8 File Offset: 0x003929A8
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DebugLog(string msg, UnityEngine.Object target = null)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(msg);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteLog.NativeMethodInfoPtr_DebugLog_Public_Static_Void_String_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6BC RID: 54972 RVA: 0x003947F0 File Offset: 0x003929F0
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DebugLogWarning(string msg, UnityEngine.Object target = null)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(msg);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteLog.NativeMethodInfoPtr_DebugLogWarning_Public_Static_Void_String_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6BD RID: 54973 RVA: 0x00394838 File Offset: 0x00392A38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258831, XrefRangeEnd = 258838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Log(string msg, UnityEngine.Object target = null)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(msg);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteLog.NativeMethodInfoPtr_Log_Public_Static_Void_String_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6BE RID: 54974 RVA: 0x00072A57 File Offset: 0x00070C57
		public PaletteLog(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004400 RID: 17408
		// (get) Token: 0x0600D6BF RID: 54975 RVA: 0x00394880 File Offset: 0x00392A80
		// (set) Token: 0x0600D6C0 RID: 54976 RVA: 0x00072A60 File Offset: 0x00070C60
		public unsafe static string SYSTEM_NAME
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PaletteLog.NativeFieldInfoPtr_SYSTEM_NAME, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PaletteLog.NativeFieldInfoPtr_SYSTEM_NAME, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04008C07 RID: 35847
		private static readonly IntPtr NativeFieldInfoPtr_SYSTEM_NAME;

		// Token: 0x04008C08 RID: 35848
		private static readonly IntPtr NativeMethodInfoPtr_DebugLog_Public_Static_Void_String_Object_0;

		// Token: 0x04008C09 RID: 35849
		private static readonly IntPtr NativeMethodInfoPtr_DebugLogWarning_Public_Static_Void_String_Object_0;

		// Token: 0x04008C0A RID: 35850
		private static readonly IntPtr NativeMethodInfoPtr_Log_Public_Static_Void_String_Object_0;
	}
}
