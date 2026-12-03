using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BAB RID: 2987
	public class KeyboardLayoutGroup : ScriptableObject
	{
		// Token: 0x0600F441 RID: 62529 RVA: 0x003F2DCC File Offset: 0x003F0FCC
		// Note: this type is marked as 'beforefieldinit'.
		static KeyboardLayoutGroup()
		{
			Il2CppClassPointerStore<KeyboardLayoutGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "KeyboardLayoutGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyboardLayoutGroup>.NativeClassPtr);
			KeyboardLayoutGroup.NativeFieldInfoPtr__layouts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayoutGroup>.NativeClassPtr, "_layouts");
			KeyboardLayoutGroup.NativeMethodInfoPtr_get_UniqueCharactersInKeyNames_Public_Virtual_Final_New_get_IEnumerable_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayoutGroup>.NativeClassPtr, 100693383);
			KeyboardLayoutGroup.NativeMethodInfoPtr_TryGetLayout_Public_Boolean_String_byref_KeyboardLayout_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayoutGroup>.NativeClassPtr, 100693384);
			KeyboardLayoutGroup.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayoutGroup>.NativeClassPtr, 100693385);
		}

		// Token: 0x17004EA6 RID: 20134
		// (get) Token: 0x0600F442 RID: 62530 RVA: 0x003F2E4C File Offset: 0x003F104C
		public unsafe virtual IEnumerable<char> UniqueCharactersInKeyNames
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312836, XrefRangeEnd = 312857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayoutGroup.NativeMethodInfoPtr_get_UniqueCharactersInKeyNames_Public_Virtual_Final_New_get_IEnumerable_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<char>>(intPtr3) : null;
			}
		}

		// Token: 0x0600F443 RID: 62531 RVA: 0x003F2E8C File Offset: 0x003F108C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312857, XrefRangeEnd = 312873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetLayout(string alias, out KeyboardLayout outLayout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(alias);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(KeyboardLayoutGroup.NativeMethodInfoPtr_TryGetLayout_Public_Boolean_String_byref_KeyboardLayout_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			outLayout = ((intPtr4 == 0) ? null : new KeyboardLayout(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600F444 RID: 62532 RVA: 0x003F2EFC File Offset: 0x003F10FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312873, XrefRangeEnd = 312878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyboardLayoutGroup() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyboardLayoutGroup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayoutGroup.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F445 RID: 62533 RVA: 0x000832DA File Offset: 0x000814DA
		public KeyboardLayoutGroup(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004EA5 RID: 20133
		// (get) Token: 0x0600F446 RID: 62534 RVA: 0x003F2F38 File Offset: 0x003F1138
		// (set) Token: 0x0600F447 RID: 62535 RVA: 0x000832E3 File Offset: 0x000814E3
		public unsafe Il2CppReferenceArray<KeyboardLayout> _layouts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayoutGroup.NativeFieldInfoPtr__layouts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeyboardLayout>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardLayoutGroup.NativeFieldInfoPtr__layouts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009E94 RID: 40596
		private static readonly IntPtr NativeFieldInfoPtr__layouts;

		// Token: 0x04009E95 RID: 40597
		private static readonly IntPtr NativeMethodInfoPtr_get_UniqueCharactersInKeyNames_Public_Virtual_Final_New_get_IEnumerable_1_Char_0;

		// Token: 0x04009E96 RID: 40598
		private static readonly IntPtr NativeMethodInfoPtr_TryGetLayout_Public_Boolean_String_byref_KeyboardLayout_0;

		// Token: 0x04009E97 RID: 40599
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001766 RID: 5990
		[ObfuscatedName("MonomiPark.SlimeRancher.Input.KeyboardLayoutGroup+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019236 RID: 102966 RVA: 0x005DFFAC File Offset: 0x005DE1AC
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<KeyboardLayoutGroup.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<KeyboardLayoutGroup>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyboardLayoutGroup.__c>.NativeClassPtr);
				KeyboardLayoutGroup.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayoutGroup.__c>.NativeClassPtr, "<>9");
				KeyboardLayoutGroup.__c.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardLayoutGroup.__c>.NativeClassPtr, "<>9__2_0");
				KeyboardLayoutGroup.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayoutGroup.__c>.NativeClassPtr, 100693387);
				KeyboardLayoutGroup.__c.NativeMethodInfoPtr__get_UniqueCharactersInKeyNames_b__2_0_Internal_IEnumerable_1_Char_KeyboardLayout_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardLayoutGroup.__c>.NativeClassPtr, 100693388);
			}

			// Token: 0x06019237 RID: 102967 RVA: 0x005E0028 File Offset: 0x005DE228
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyboardLayoutGroup.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayoutGroup.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019238 RID: 102968 RVA: 0x005E0064 File Offset: 0x005DE264
			[CallerCount(0)]
			public unsafe IEnumerable<char> _get_UniqueCharactersInKeyNames_b__2_0(KeyboardLayout layout)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(layout);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardLayoutGroup.__c.NativeMethodInfoPtr__get_UniqueCharactersInKeyNames_b__2_0_Internal_IEnumerable_1_Char_KeyboardLayout_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<char>>(intPtr3) : null;
			}

			// Token: 0x06019239 RID: 102969 RVA: 0x000D24E7 File Offset: 0x000D06E7
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080B3 RID: 32947
			// (get) Token: 0x0601923A RID: 102970 RVA: 0x005E00B4 File Offset: 0x005DE2B4
			// (set) Token: 0x0601923B RID: 102971 RVA: 0x000D24F0 File Offset: 0x000D06F0
			public unsafe static KeyboardLayoutGroup.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(KeyboardLayoutGroup.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyboardLayoutGroup.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(KeyboardLayoutGroup.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170080B4 RID: 32948
			// (get) Token: 0x0601923C RID: 102972 RVA: 0x005E00DC File Offset: 0x005DE2DC
			// (set) Token: 0x0601923D RID: 102973 RVA: 0x000D2502 File Offset: 0x000D0702
			public unsafe static Func<KeyboardLayout, IEnumerable<char>> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(KeyboardLayoutGroup.__c.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyboardLayout, IEnumerable<char>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(KeyboardLayoutGroup.__c.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040103E6 RID: 66534
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040103E7 RID: 66535
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x040103E8 RID: 66536
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040103E9 RID: 66537
			private static readonly IntPtr NativeMethodInfoPtr__get_UniqueCharactersInKeyNames_b__2_0_Internal_IEnumerable_1_Char_KeyboardLayout_0;
		}
	}
}
