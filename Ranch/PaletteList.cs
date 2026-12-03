using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A4D RID: 2637
	public class PaletteList : ListAsset<Palette>
	{
		// Token: 0x0600D6B6 RID: 54966 RVA: 0x00394624 File Offset: 0x00392824
		// Note: this type is marked as 'beforefieldinit'.
		static PaletteList()
		{
			Il2CppClassPointerStore<PaletteList>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "PaletteList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PaletteList>.NativeClassPtr);
			PaletteList.NativeMethodInfoPtr_TryGetWithKey_Public_Boolean_String_byref_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteList>.NativeClassPtr, 100689158);
			PaletteList.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteList>.NativeClassPtr, 100689159);
		}

		// Token: 0x0600D6B7 RID: 54967 RVA: 0x0039467C File Offset: 0x0039287C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 258827, RefRangeEnd = 258828, XrefRangeStart = 258805, XrefRangeEnd = 258827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetWithKey(string targetKey, out Palette target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(targetKey);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PaletteList.NativeMethodInfoPtr_TryGetWithKey_Public_Boolean_String_byref_Palette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			target = ((intPtr4 == 0) ? null : new Palette(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600D6B8 RID: 54968 RVA: 0x003946EC File Offset: 0x003928EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258828, XrefRangeEnd = 258831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PaletteList() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PaletteList>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteList.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6B9 RID: 54969 RVA: 0x00072A4E File Offset: 0x00070C4E
		public PaletteList(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04008C05 RID: 35845
		private static readonly IntPtr NativeMethodInfoPtr_TryGetWithKey_Public_Boolean_String_byref_Palette_0;

		// Token: 0x04008C06 RID: 35846
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
