using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000ADB RID: 2779
	public class ResourceNodeV01 : PersistedDataSet
	{
		// Token: 0x0600E506 RID: 58630 RVA: 0x003C0F00 File Offset: 0x003BF100
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceNodeV01()
		{
			Il2CppClassPointerStore<ResourceNodeV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ResourceNodeV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNodeV01>.NativeClassPtr);
			ResourceNodeV01.NativeFieldInfoPtr_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeV01>.NativeClassPtr, "ID");
			ResourceNodeV01.NativeFieldInfoPtr_ResourceNodeState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeV01>.NativeClassPtr, "ResourceNodeState");
			ResourceNodeV01.NativeFieldInfoPtr_DespawnAtWorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeV01>.NativeClassPtr, "DespawnAtWorldTime");
			ResourceNodeV01.NativeFieldInfoPtr_ResourceNodeDefinitionId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeV01>.NativeClassPtr, "ResourceNodeDefinitionId");
			ResourceNodeV01.NativeFieldInfoPtr_ResourceNodeVariantIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeV01>.NativeClassPtr, "ResourceNodeVariantIndex");
			ResourceNodeV01.NativeFieldInfoPtr_ResourcesToSpawn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeV01>.NativeClassPtr, "ResourcesToSpawn");
			ResourceNodeV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeV01>.NativeClassPtr, 100690794);
			ResourceNodeV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeV01>.NativeClassPtr, 100690795);
			ResourceNodeV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeV01>.NativeClassPtr, 100690796);
			ResourceNodeV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeV01>.NativeClassPtr, 100690797);
			ResourceNodeV01.NativeMethodInfoPtr_Load_Public_Static_ResourceNodeV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeV01>.NativeClassPtr, 100690798);
			ResourceNodeV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeV01>.NativeClassPtr, 100690799);
		}

		// Token: 0x17004953 RID: 18771
		// (get) Token: 0x0600E507 RID: 58631 RVA: 0x003C1020 File Offset: 0x003BF220
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287010, XrefRangeEnd = 287012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceNodeV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004954 RID: 18772
		// (get) Token: 0x0600E508 RID: 58632 RVA: 0x003C1064 File Offset: 0x003BF264
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceNodeV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E509 RID: 58633 RVA: 0x003C10AC File Offset: 0x003BF2AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287012, XrefRangeEnd = 287034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceNodeV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E50A RID: 58634 RVA: 0x003C10FC File Offset: 0x003BF2FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287034, XrefRangeEnd = 287042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceNodeV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E50B RID: 58635 RVA: 0x003C114C File Offset: 0x003BF34C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 287058, RefRangeEnd = 287067, XrefRangeStart = 287042, XrefRangeEnd = 287058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ResourceNodeV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeV01.NativeMethodInfoPtr_Load_Public_Static_ResourceNodeV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceNodeV01>(intPtr3) : null;
		}

		// Token: 0x0600E50C RID: 58636 RVA: 0x003C1190 File Offset: 0x003BF390
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 287079, RefRangeEnd = 287080, XrefRangeStart = 287067, XrefRangeEnd = 287079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceNodeV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNodeV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E50D RID: 58637 RVA: 0x0007B3ED File Offset: 0x000795ED
		public ResourceNodeV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700494D RID: 18765
		// (get) Token: 0x0600E50E RID: 58638 RVA: 0x003C11CC File Offset: 0x003BF3CC
		// (set) Token: 0x0600E50F RID: 58639 RVA: 0x0007B3F6 File Offset: 0x000795F6
		public unsafe string ID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeV01.NativeFieldInfoPtr_ID);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeV01.NativeFieldInfoPtr_ID), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700494E RID: 18766
		// (get) Token: 0x0600E510 RID: 58640 RVA: 0x003C11F4 File Offset: 0x003BF3F4
		// (set) Token: 0x0600E511 RID: 58641 RVA: 0x0007B415 File Offset: 0x00079615
		public unsafe ResourceNode.NodeState ResourceNodeState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeV01.NativeFieldInfoPtr_ResourceNodeState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeV01.NativeFieldInfoPtr_ResourceNodeState)) = value;
			}
		}

		// Token: 0x1700494F RID: 18767
		// (get) Token: 0x0600E512 RID: 58642 RVA: 0x003C121C File Offset: 0x003BF41C
		// (set) Token: 0x0600E513 RID: 58643 RVA: 0x0007B430 File Offset: 0x00079630
		public unsafe double DespawnAtWorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeV01.NativeFieldInfoPtr_DespawnAtWorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeV01.NativeFieldInfoPtr_DespawnAtWorldTime)) = value;
			}
		}

		// Token: 0x17004950 RID: 18768
		// (get) Token: 0x0600E514 RID: 58644 RVA: 0x003C1244 File Offset: 0x003BF444
		// (set) Token: 0x0600E515 RID: 58645 RVA: 0x0007B44B File Offset: 0x0007964B
		public unsafe string ResourceNodeDefinitionId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeV01.NativeFieldInfoPtr_ResourceNodeDefinitionId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeV01.NativeFieldInfoPtr_ResourceNodeDefinitionId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004951 RID: 18769
		// (get) Token: 0x0600E516 RID: 58646 RVA: 0x003C126C File Offset: 0x003BF46C
		// (set) Token: 0x0600E517 RID: 58647 RVA: 0x0007B46A File Offset: 0x0007966A
		public unsafe int ResourceNodeVariantIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeV01.NativeFieldInfoPtr_ResourceNodeVariantIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeV01.NativeFieldInfoPtr_ResourceNodeVariantIndex)) = value;
			}
		}

		// Token: 0x17004952 RID: 18770
		// (get) Token: 0x0600E518 RID: 58648 RVA: 0x003C1294 File Offset: 0x003BF494
		// (set) Token: 0x0600E519 RID: 58649 RVA: 0x0007B485 File Offset: 0x00079685
		public unsafe List<int> ResourcesToSpawn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeV01.NativeFieldInfoPtr_ResourcesToSpawn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeV01.NativeFieldInfoPtr_ResourcesToSpawn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040094CA RID: 38090
		private static readonly IntPtr NativeFieldInfoPtr_ID;

		// Token: 0x040094CB RID: 38091
		private static readonly IntPtr NativeFieldInfoPtr_ResourceNodeState;

		// Token: 0x040094CC RID: 38092
		private static readonly IntPtr NativeFieldInfoPtr_DespawnAtWorldTime;

		// Token: 0x040094CD RID: 38093
		private static readonly IntPtr NativeFieldInfoPtr_ResourceNodeDefinitionId;

		// Token: 0x040094CE RID: 38094
		private static readonly IntPtr NativeFieldInfoPtr_ResourceNodeVariantIndex;

		// Token: 0x040094CF RID: 38095
		private static readonly IntPtr NativeFieldInfoPtr_ResourcesToSpawn;

		// Token: 0x040094D0 RID: 38096
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040094D1 RID: 38097
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040094D2 RID: 38098
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040094D3 RID: 38099
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040094D4 RID: 38100
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_ResourceNodeV01_BinaryReader_0;

		// Token: 0x040094D5 RID: 38101
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020016F2 RID: 5874
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.ResourceNodeV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060184B1 RID: 99505 RVA: 0x005B56A4 File Offset: 0x005B38A4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ResourceNodeV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceNodeV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNodeV01.__c>.NativeClassPtr);
				ResourceNodeV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeV01.__c>.NativeClassPtr, "<>9");
				ResourceNodeV01.__c.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeV01.__c>.NativeClassPtr, "<>9__10_0");
				ResourceNodeV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeV01.__c>.NativeClassPtr, 100690801);
				ResourceNodeV01.__c.NativeMethodInfoPtr__LoadData_b__10_0_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeV01.__c>.NativeClassPtr, 100690802);
			}

			// Token: 0x060184B2 RID: 99506 RVA: 0x005B5720 File Offset: 0x005B3920
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNodeV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060184B3 RID: 99507 RVA: 0x005B575C File Offset: 0x005B395C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__10_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeV01.__c.NativeMethodInfoPtr__LoadData_b__10_0_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060184B4 RID: 99508 RVA: 0x000CCBA3 File Offset: 0x000CADA3
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C6A RID: 31850
			// (get) Token: 0x060184B5 RID: 99509 RVA: 0x005B57AC File Offset: 0x005B39AC
			// (set) Token: 0x060184B6 RID: 99510 RVA: 0x000CCBAC File Offset: 0x000CADAC
			public unsafe static ResourceNodeV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResourceNodeV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceNodeV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResourceNodeV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C6B RID: 31851
			// (get) Token: 0x060184B7 RID: 99511 RVA: 0x005B57D4 File Offset: 0x005B39D4
			// (set) Token: 0x060184B8 RID: 99512 RVA: 0x000CCBBE File Offset: 0x000CADBE
			public unsafe static Func<BinaryReader, int> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResourceNodeV01.__c.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResourceNodeV01.__c.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FB61 RID: 64353
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FB62 RID: 64354
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x0400FB63 RID: 64355
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FB64 RID: 64356
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__10_0_Internal_Int32_BinaryReader_0;
		}
	}
}
