using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000448 RID: 1096
	public class StaticColorizer : MonoBehaviour
	{
		// Token: 0x06005F08 RID: 24328 RVA: 0x0020C7C4 File Offset: 0x0020A9C4
		// Note: this type is marked as 'beforefieldinit'.
		static StaticColorizer()
		{
			Il2CppClassPointerStore<StaticColorizer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "StaticColorizer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StaticColorizer>.NativeClassPtr);
			StaticColorizer.NativeFieldInfoPtr__palette = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticColorizer>.NativeClassPtr, "_palette");
			StaticColorizer.NativeFieldInfoPtr__targetRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticColorizer>.NativeClassPtr, "_targetRenderers");
			StaticColorizer.NativeFieldInfoPtr__appliedPalette = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticColorizer>.NativeClassPtr, "_appliedPalette");
			StaticColorizer.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticColorizer>.NativeClassPtr, 100675590);
			StaticColorizer.NativeMethodInfoPtr_UpdatePalette_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticColorizer>.NativeClassPtr, 100675591);
			StaticColorizer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticColorizer>.NativeClassPtr, 100675592);
		}

		// Token: 0x06005F09 RID: 24329 RVA: 0x0020C86C File Offset: 0x0020AA6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141312, XrefRangeEnd = 141319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StaticColorizer.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F0A RID: 24330 RVA: 0x0020C8A0 File Offset: 0x0020AAA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141319, XrefRangeEnd = 141324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdatePalette()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StaticColorizer.NativeMethodInfoPtr_UpdatePalette_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F0B RID: 24331 RVA: 0x0020C8D4 File Offset: 0x0020AAD4
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StaticColorizer() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StaticColorizer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StaticColorizer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F0C RID: 24332 RVA: 0x00033BC8 File Offset: 0x00031DC8
		public StaticColorizer(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E7C RID: 7804
		// (get) Token: 0x06005F0D RID: 24333 RVA: 0x0020C910 File Offset: 0x0020AB10
		// (set) Token: 0x06005F0E RID: 24334 RVA: 0x00033BD1 File Offset: 0x00031DD1
		public unsafe ColorPalette _palette
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StaticColorizer.NativeFieldInfoPtr__palette);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ColorPalette>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StaticColorizer.NativeFieldInfoPtr__palette), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E7D RID: 7805
		// (get) Token: 0x06005F0F RID: 24335 RVA: 0x0020C940 File Offset: 0x0020AB40
		// (set) Token: 0x06005F10 RID: 24336 RVA: 0x00033BF0 File Offset: 0x00031DF0
		public unsafe Il2CppReferenceArray<Renderer> _targetRenderers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StaticColorizer.NativeFieldInfoPtr__targetRenderers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Renderer>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StaticColorizer.NativeFieldInfoPtr__targetRenderers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E7E RID: 7806
		// (get) Token: 0x06005F11 RID: 24337 RVA: 0x0020C970 File Offset: 0x0020AB70
		// (set) Token: 0x06005F12 RID: 24338 RVA: 0x00033C0F File Offset: 0x00031E0F
		public unsafe ColorPalette _appliedPalette
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StaticColorizer.NativeFieldInfoPtr__appliedPalette);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ColorPalette>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StaticColorizer.NativeFieldInfoPtr__appliedPalette), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003E1F RID: 15903
		private static readonly IntPtr NativeFieldInfoPtr__palette;

		// Token: 0x04003E20 RID: 15904
		private static readonly IntPtr NativeFieldInfoPtr__targetRenderers;

		// Token: 0x04003E21 RID: 15905
		private static readonly IntPtr NativeFieldInfoPtr__appliedPalette;

		// Token: 0x04003E22 RID: 15906
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04003E23 RID: 15907
		private static readonly IntPtr NativeMethodInfoPtr_UpdatePalette_Private_Void_0;

		// Token: 0x04003E24 RID: 15908
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
