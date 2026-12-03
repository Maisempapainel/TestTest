using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000455 RID: 1109
	public class WorldSwitchDefinitionList : ListAsset<WorldSwitchDefinition>
	{
		// Token: 0x06006035 RID: 24629 RVA: 0x0020FE54 File Offset: 0x0020E054
		// Note: this type is marked as 'beforefieldinit'.
		static WorldSwitchDefinitionList()
		{
			Il2CppClassPointerStore<WorldSwitchDefinitionList>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "WorldSwitchDefinitionList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldSwitchDefinitionList>.NativeClassPtr);
			WorldSwitchDefinitionList.NativeMethodInfoPtr_TryGetDefinition_Public_Boolean_String_byref_WorldSwitchDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldSwitchDefinitionList>.NativeClassPtr, 100675706);
			WorldSwitchDefinitionList.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldSwitchDefinitionList>.NativeClassPtr, 100675707);
		}

		// Token: 0x06006036 RID: 24630 RVA: 0x0020FEAC File Offset: 0x0020E0AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 142061, RefRangeEnd = 142063, XrefRangeStart = 142041, XrefRangeEnd = 142061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetDefinition(string id, out WorldSwitchDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WorldSwitchDefinitionList.NativeMethodInfoPtr_TryGetDefinition_Public_Boolean_String_byref_WorldSwitchDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			definition = ((intPtr4 == 0) ? null : new WorldSwitchDefinition(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06006037 RID: 24631 RVA: 0x0020FF1C File Offset: 0x0020E11C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142063, XrefRangeEnd = 142066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldSwitchDefinitionList() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldSwitchDefinitionList>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldSwitchDefinitionList.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006038 RID: 24632 RVA: 0x0003470F File Offset: 0x0003290F
		public WorldSwitchDefinitionList(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003ED4 RID: 16084
		private static readonly IntPtr NativeMethodInfoPtr_TryGetDefinition_Public_Boolean_String_byref_WorldSwitchDefinition_0;

		// Token: 0x04003ED5 RID: 16085
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200136F RID: 4975
		[ObfuscatedName("MonomiPark.SlimeRancher.World.WorldSwitchDefinitionList+<>c__DisplayClass0_0")]
		public sealed class __c__DisplayClass0_0 : Object
		{
			// Token: 0x0601659C RID: 91548 RVA: 0x00558740 File Offset: 0x00556940
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass0_0()
			{
				Il2CppClassPointerStore<WorldSwitchDefinitionList.__c__DisplayClass0_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WorldSwitchDefinitionList>.NativeClassPtr, "<>c__DisplayClass0_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldSwitchDefinitionList.__c__DisplayClass0_0>.NativeClassPtr);
				WorldSwitchDefinitionList.__c__DisplayClass0_0.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldSwitchDefinitionList.__c__DisplayClass0_0>.NativeClassPtr, "id");
				WorldSwitchDefinitionList.__c__DisplayClass0_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldSwitchDefinitionList.__c__DisplayClass0_0>.NativeClassPtr, 100675708);
				WorldSwitchDefinitionList.__c__DisplayClass0_0.NativeMethodInfoPtr__TryGetDefinition_b__0_Internal_Boolean_WorldSwitchDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldSwitchDefinitionList.__c__DisplayClass0_0>.NativeClassPtr, 100675709);
			}

			// Token: 0x0601659D RID: 91549 RVA: 0x005587A8 File Offset: 0x005569A8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass0_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldSwitchDefinitionList.__c__DisplayClass0_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldSwitchDefinitionList.__c__DisplayClass0_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601659E RID: 91550 RVA: 0x005587E4 File Offset: 0x005569E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142039, XrefRangeEnd = 142041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _TryGetDefinition_b__0(WorldSwitchDefinition def)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(def);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldSwitchDefinitionList.__c__DisplayClass0_0.NativeMethodInfoPtr__TryGetDefinition_b__0_Internal_Boolean_WorldSwitchDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601659F RID: 91551 RVA: 0x000BDF41 File Offset: 0x000BC141
			public __c__DisplayClass0_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073EF RID: 29679
			// (get) Token: 0x060165A0 RID: 91552 RVA: 0x00558834 File Offset: 0x00556A34
			// (set) Token: 0x060165A1 RID: 91553 RVA: 0x000BDF4A File Offset: 0x000BC14A
			public unsafe string id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldSwitchDefinitionList.__c__DisplayClass0_0.NativeFieldInfoPtr_id);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldSwitchDefinitionList.__c__DisplayClass0_0.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400E8A5 RID: 59557
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x0400E8A6 RID: 59558
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E8A7 RID: 59559
			private static readonly IntPtr NativeMethodInfoPtr__TryGetDefinition_b__0_Internal_Boolean_WorldSwitchDefinition_0;
		}
	}
}
