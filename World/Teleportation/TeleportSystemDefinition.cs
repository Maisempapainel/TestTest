using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.World.Teleportation
{
	// Token: 0x0200045B RID: 1115
	[Serializable]
	public class TeleportSystemDefinition : Object
	{
		// Token: 0x0600608E RID: 24718 RVA: 0x00210F88 File Offset: 0x0020F188
		// Note: this type is marked as 'beforefieldinit'.
		static TeleportSystemDefinition()
		{
			Il2CppClassPointerStore<TeleportSystemDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.Teleportation", "TeleportSystemDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TeleportSystemDefinition>.NativeClassPtr);
			TeleportSystemDefinition.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportSystemDefinition>.NativeClassPtr, "Name");
			TeleportSystemDefinition.NativeFieldInfoPtr_SourceNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportSystemDefinition>.NativeClassPtr, "SourceNode");
			TeleportSystemDefinition.NativeFieldInfoPtr_DestinationNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportSystemDefinition>.NativeClassPtr, "DestinationNodes");
			TeleportSystemDefinition.NativeFieldInfoPtr_ForceSceneTransition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportSystemDefinition>.NativeClassPtr, "ForceSceneTransition");
			TeleportSystemDefinition.NativeMethodInfoPtr_GetDestinationSceneGroup_Public_SceneGroup_TeleporterNodeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportSystemDefinition>.NativeClassPtr, 100675742);
			TeleportSystemDefinition.NativeMethodInfoPtr_get_Id_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportSystemDefinition>.NativeClassPtr, 100675743);
			TeleportSystemDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportSystemDefinition>.NativeClassPtr, 100675744);
		}

		// Token: 0x0600608F RID: 24719 RVA: 0x00211044 File Offset: 0x0020F244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142231, XrefRangeEnd = 142245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SceneGroup GetDestinationSceneGroup(TeleporterNodeDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportSystemDefinition.NativeMethodInfoPtr_GetDestinationSceneGroup_Public_SceneGroup_TeleporterNodeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr3) : null;
		}

		// Token: 0x17001F0F RID: 7951
		// (get) Token: 0x06006090 RID: 24720 RVA: 0x00211094 File Offset: 0x0020F294
		public unsafe string Id
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 142250, RefRangeEnd = 142253, XrefRangeStart = 142245, XrefRangeEnd = 142250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportSystemDefinition.NativeMethodInfoPtr_get_Id_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06006091 RID: 24721 RVA: 0x002110CC File Offset: 0x0020F2CC
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TeleportSystemDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TeleportSystemDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportSystemDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006092 RID: 24722 RVA: 0x00034A0C File Offset: 0x00032C0C
		public TeleportSystemDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F0B RID: 7947
		// (get) Token: 0x06006093 RID: 24723 RVA: 0x00211108 File Offset: 0x0020F308
		// (set) Token: 0x06006094 RID: 24724 RVA: 0x00034A15 File Offset: 0x00032C15
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportSystemDefinition.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportSystemDefinition.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001F0C RID: 7948
		// (get) Token: 0x06006095 RID: 24725 RVA: 0x00211130 File Offset: 0x0020F330
		// (set) Token: 0x06006096 RID: 24726 RVA: 0x00034A34 File Offset: 0x00032C34
		public unsafe TeleporterNodeDefinition SourceNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportSystemDefinition.NativeFieldInfoPtr_SourceNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TeleporterNodeDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportSystemDefinition.NativeFieldInfoPtr_SourceNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F0D RID: 7949
		// (get) Token: 0x06006097 RID: 24727 RVA: 0x00211160 File Offset: 0x0020F360
		// (set) Token: 0x06006098 RID: 24728 RVA: 0x00034A53 File Offset: 0x00032C53
		public unsafe List<TeleportDestinationDefinition> DestinationNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportSystemDefinition.NativeFieldInfoPtr_DestinationNodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TeleportDestinationDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportSystemDefinition.NativeFieldInfoPtr_DestinationNodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F0E RID: 7950
		// (get) Token: 0x06006099 RID: 24729 RVA: 0x00211190 File Offset: 0x0020F390
		// (set) Token: 0x0600609A RID: 24730 RVA: 0x00034A72 File Offset: 0x00032C72
		public unsafe bool ForceSceneTransition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportSystemDefinition.NativeFieldInfoPtr_ForceSceneTransition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportSystemDefinition.NativeFieldInfoPtr_ForceSceneTransition)) = value;
			}
		}

		// Token: 0x04003F0B RID: 16139
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x04003F0C RID: 16140
		private static readonly IntPtr NativeFieldInfoPtr_SourceNode;

		// Token: 0x04003F0D RID: 16141
		private static readonly IntPtr NativeFieldInfoPtr_DestinationNodes;

		// Token: 0x04003F0E RID: 16142
		private static readonly IntPtr NativeFieldInfoPtr_ForceSceneTransition;

		// Token: 0x04003F0F RID: 16143
		private static readonly IntPtr NativeMethodInfoPtr_GetDestinationSceneGroup_Public_SceneGroup_TeleporterNodeDefinition_0;

		// Token: 0x04003F10 RID: 16144
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_get_String_0;

		// Token: 0x04003F11 RID: 16145
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001371 RID: 4977
		[ObfuscatedName("MonomiPark.SlimeRancher.World.Teleportation.TeleportSystemDefinition+<>c__DisplayClass4_0")]
		public sealed class __c__DisplayClass4_0 : Object
		{
			// Token: 0x060165AB RID: 91563 RVA: 0x0055899C File Offset: 0x00556B9C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass4_0()
			{
				Il2CppClassPointerStore<TeleportSystemDefinition.__c__DisplayClass4_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TeleportSystemDefinition>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TeleportSystemDefinition.__c__DisplayClass4_0>.NativeClassPtr);
				TeleportSystemDefinition.__c__DisplayClass4_0.NativeFieldInfoPtr_definition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportSystemDefinition.__c__DisplayClass4_0>.NativeClassPtr, "definition");
				TeleportSystemDefinition.__c__DisplayClass4_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportSystemDefinition.__c__DisplayClass4_0>.NativeClassPtr, 100675745);
				TeleportSystemDefinition.__c__DisplayClass4_0.NativeMethodInfoPtr__GetDestinationSceneGroup_b__0_Internal_Boolean_TeleportDestinationDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportSystemDefinition.__c__DisplayClass4_0>.NativeClassPtr, 100675746);
			}

			// Token: 0x060165AC RID: 91564 RVA: 0x00558A04 File Offset: 0x00556C04
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass4_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TeleportSystemDefinition.__c__DisplayClass4_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportSystemDefinition.__c__DisplayClass4_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060165AD RID: 91565 RVA: 0x00558A40 File Offset: 0x00556C40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142226, XrefRangeEnd = 142231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetDestinationSceneGroup_b__0(TeleportDestinationDefinition node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportSystemDefinition.__c__DisplayClass4_0.NativeMethodInfoPtr__GetDestinationSceneGroup_b__0_Internal_Boolean_TeleportDestinationDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060165AE RID: 91566 RVA: 0x000BDFCB File Offset: 0x000BC1CB
			public __c__DisplayClass4_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073F3 RID: 29683
			// (get) Token: 0x060165AF RID: 91567 RVA: 0x00558A90 File Offset: 0x00556C90
			// (set) Token: 0x060165B0 RID: 91568 RVA: 0x000BDFD4 File Offset: 0x000BC1D4
			public unsafe TeleporterNodeDefinition definition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportSystemDefinition.__c__DisplayClass4_0.NativeFieldInfoPtr_definition);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TeleporterNodeDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportSystemDefinition.__c__DisplayClass4_0.NativeFieldInfoPtr_definition), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E8AC RID: 59564
			private static readonly IntPtr NativeFieldInfoPtr_definition;

			// Token: 0x0400E8AD RID: 59565
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E8AE RID: 59566
			private static readonly IntPtr NativeMethodInfoPtr__GetDestinationSceneGroup_b__0_Internal_Boolean_TeleportDestinationDefinition_0;
		}
	}
}
