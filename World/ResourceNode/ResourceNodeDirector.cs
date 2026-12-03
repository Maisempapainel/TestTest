using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.World.ResourceNode
{
	// Token: 0x02000468 RID: 1128
	public class ResourceNodeDirector : SRBehaviour
	{
		// Token: 0x060061B7 RID: 25015 RVA: 0x002149F0 File Offset: 0x00212BF0
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceNodeDirector()
		{
			Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.ResourceNode", "ResourceNodeDirector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr);
			ResourceNodeDirector.NativeFieldInfoPtr__config = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, "_config");
			ResourceNodeDirector.NativeFieldInfoPtr__nextNodeUpdateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, "_nextNodeUpdateTime");
			ResourceNodeDirector.NativeFieldInfoPtr__nodeSpawners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, "_nodeSpawners");
			ResourceNodeDirector.NativeFieldInfoPtr__spawnersByNodeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, "_spawnersByNodeType");
			ResourceNodeDirector.NativeFieldInfoPtr__timeDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, "_timeDirector");
			ResourceNodeDirector.NativeFieldInfoPtr__AllResourceDirectors_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, "<AllResourceDirectors>k__BackingField");
			ResourceNodeDirector.NativeMethodInfoPtr_get_AllResourceDirectors_Public_Static_get_List_1_ResourceNodeDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, 100675865);
			ResourceNodeDirector.NativeMethodInfoPtr_get_NodeSpawners_Public_get_List_1_ResourceNodeSpawner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, 100675866);
			ResourceNodeDirector.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, 100675867);
			ResourceNodeDirector.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, 100675868);
			ResourceNodeDirector.NativeMethodInfoPtr_RegisterNodeSpawner_Public_Void_ResourceNodeSpawner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, 100675869);
			ResourceNodeDirector.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, 100675870);
			ResourceNodeDirector.NativeMethodInfoPtr_UnregisterNodeSpawner_Public_Void_ResourceNodeSpawner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, 100675871);
			ResourceNodeDirector.NativeMethodInfoPtr_SpawnUpToMaxNodes_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, 100675872);
			ResourceNodeDirector.NativeMethodInfoPtr_SpawnNode_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, 100675873);
			ResourceNodeDirector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, 100675874);
		}

		// Token: 0x17001F70 RID: 8048
		// (get) Token: 0x060061B8 RID: 25016 RVA: 0x00214B60 File Offset: 0x00212D60
		public unsafe static List<ResourceNodeDirector> AllResourceDirectors
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143429, XrefRangeEnd = 143433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirector.NativeMethodInfoPtr_get_AllResourceDirectors_Public_Static_get_List_1_ResourceNodeDirector_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ResourceNodeDirector>>(intPtr3) : null;
			}
		}

		// Token: 0x17001F71 RID: 8049
		// (get) Token: 0x060061B9 RID: 25017 RVA: 0x00214B94 File Offset: 0x00212D94
		public unsafe List<ResourceNodeSpawner> NodeSpawners
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirector.NativeMethodInfoPtr_get_NodeSpawners_Public_get_List_1_ResourceNodeSpawner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ResourceNodeSpawner>>(intPtr3) : null;
			}
		}

		// Token: 0x060061BA RID: 25018 RVA: 0x00214BD4 File Offset: 0x00212DD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143433, XrefRangeEnd = 143450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirector.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061BB RID: 25019 RVA: 0x00214C08 File Offset: 0x00212E08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143450, XrefRangeEnd = 143461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirector.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061BC RID: 25020 RVA: 0x00214C3C File Offset: 0x00212E3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 143481, RefRangeEnd = 143482, XrefRangeStart = 143461, XrefRangeEnd = 143481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterNodeSpawner(ResourceNodeSpawner nodeSpawner)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(nodeSpawner);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirector.NativeMethodInfoPtr_RegisterNodeSpawner_Public_Void_ResourceNodeSpawner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061BD RID: 25021 RVA: 0x00214C80 File Offset: 0x00212E80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143482, XrefRangeEnd = 143505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirector.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061BE RID: 25022 RVA: 0x00214CB4 File Offset: 0x00212EB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143505, XrefRangeEnd = 143509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterNodeSpawner(ResourceNodeSpawner nodeSpawner)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(nodeSpawner);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirector.NativeMethodInfoPtr_UnregisterNodeSpawner_Public_Void_ResourceNodeSpawner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061BF RID: 25023 RVA: 0x00214CF8 File Offset: 0x00212EF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143509, XrefRangeEnd = 143530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpawnUpToMaxNodes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirector.NativeMethodInfoPtr_SpawnUpToMaxNodes_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061C0 RID: 25024 RVA: 0x00214D2C File Offset: 0x00212F2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 143583, RefRangeEnd = 143585, XrefRangeStart = 143530, XrefRangeEnd = 143583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpawnNode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirector.NativeMethodInfoPtr_SpawnNode_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061C1 RID: 25025 RVA: 0x00214D60 File Offset: 0x00212F60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143585, XrefRangeEnd = 143600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceNodeDirector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061C2 RID: 25026 RVA: 0x000353C0 File Offset: 0x000335C0
		public ResourceNodeDirector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F6A RID: 8042
		// (get) Token: 0x060061C3 RID: 25027 RVA: 0x00214D9C File Offset: 0x00212F9C
		// (set) Token: 0x060061C4 RID: 25028 RVA: 0x000353C9 File Offset: 0x000335C9
		public unsafe ResourceNodeDirectorConfig _config
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirector.NativeFieldInfoPtr__config);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceNodeDirectorConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirector.NativeFieldInfoPtr__config), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F6B RID: 8043
		// (get) Token: 0x060061C5 RID: 25029 RVA: 0x00214DCC File Offset: 0x00212FCC
		// (set) Token: 0x060061C6 RID: 25030 RVA: 0x000353E8 File Offset: 0x000335E8
		public unsafe double _nextNodeUpdateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirector.NativeFieldInfoPtr__nextNodeUpdateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirector.NativeFieldInfoPtr__nextNodeUpdateTime)) = value;
			}
		}

		// Token: 0x17001F6C RID: 8044
		// (get) Token: 0x060061C7 RID: 25031 RVA: 0x00214DF4 File Offset: 0x00212FF4
		// (set) Token: 0x060061C8 RID: 25032 RVA: 0x00035403 File Offset: 0x00033603
		public unsafe List<ResourceNodeSpawner> _nodeSpawners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirector.NativeFieldInfoPtr__nodeSpawners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ResourceNodeSpawner>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirector.NativeFieldInfoPtr__nodeSpawners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F6D RID: 8045
		// (get) Token: 0x060061C9 RID: 25033 RVA: 0x00214E24 File Offset: 0x00213024
		// (set) Token: 0x060061CA RID: 25034 RVA: 0x00035422 File Offset: 0x00033622
		public unsafe Dictionary<ResourceNodeDefinition, List<ResourceNodeSpawner>> _spawnersByNodeType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirector.NativeFieldInfoPtr__spawnersByNodeType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ResourceNodeDefinition, List<ResourceNodeSpawner>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirector.NativeFieldInfoPtr__spawnersByNodeType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F6E RID: 8046
		// (get) Token: 0x060061CB RID: 25035 RVA: 0x00214E54 File Offset: 0x00213054
		// (set) Token: 0x060061CC RID: 25036 RVA: 0x00035441 File Offset: 0x00033641
		public unsafe TimeDirector _timeDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirector.NativeFieldInfoPtr__timeDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirector.NativeFieldInfoPtr__timeDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F6F RID: 8047
		// (get) Token: 0x060061CD RID: 25037 RVA: 0x00214E84 File Offset: 0x00213084
		// (set) Token: 0x060061CE RID: 25038 RVA: 0x00035460 File Offset: 0x00033660
		public unsafe static List<ResourceNodeDirector> _AllResourceDirectors_k__BackingField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ResourceNodeDirector.NativeFieldInfoPtr__AllResourceDirectors_k__BackingField, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ResourceNodeDirector>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceNodeDirector.NativeFieldInfoPtr__AllResourceDirectors_k__BackingField, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003FC7 RID: 16327
		private static readonly IntPtr NativeFieldInfoPtr__config;

		// Token: 0x04003FC8 RID: 16328
		private static readonly IntPtr NativeFieldInfoPtr__nextNodeUpdateTime;

		// Token: 0x04003FC9 RID: 16329
		private static readonly IntPtr NativeFieldInfoPtr__nodeSpawners;

		// Token: 0x04003FCA RID: 16330
		private static readonly IntPtr NativeFieldInfoPtr__spawnersByNodeType;

		// Token: 0x04003FCB RID: 16331
		private static readonly IntPtr NativeFieldInfoPtr__timeDirector;

		// Token: 0x04003FCC RID: 16332
		private static readonly IntPtr NativeFieldInfoPtr__AllResourceDirectors_k__BackingField;

		// Token: 0x04003FCD RID: 16333
		private static readonly IntPtr NativeMethodInfoPtr_get_AllResourceDirectors_Public_Static_get_List_1_ResourceNodeDirector_0;

		// Token: 0x04003FCE RID: 16334
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeSpawners_Public_get_List_1_ResourceNodeSpawner_0;

		// Token: 0x04003FCF RID: 16335
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04003FD0 RID: 16336
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x04003FD1 RID: 16337
		private static readonly IntPtr NativeMethodInfoPtr_RegisterNodeSpawner_Public_Void_ResourceNodeSpawner_0;

		// Token: 0x04003FD2 RID: 16338
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04003FD3 RID: 16339
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterNodeSpawner_Public_Void_ResourceNodeSpawner_0;

		// Token: 0x04003FD4 RID: 16340
		private static readonly IntPtr NativeMethodInfoPtr_SpawnUpToMaxNodes_Private_Void_0;

		// Token: 0x04003FD5 RID: 16341
		private static readonly IntPtr NativeMethodInfoPtr_SpawnNode_Private_Void_0;

		// Token: 0x04003FD6 RID: 16342
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001378 RID: 4984
		[ObfuscatedName("MonomiPark.SlimeRancher.World.ResourceNode.ResourceNodeDirector+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060165DC RID: 91612 RVA: 0x005592C4 File Offset: 0x005574C4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ResourceNodeDirector.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceNodeDirector>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNodeDirector.__c>.NativeClassPtr);
				ResourceNodeDirector.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDirector.__c>.NativeClassPtr, "<>9");
				ResourceNodeDirector.__c.NativeFieldInfoPtr___9__15_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDirector.__c>.NativeClassPtr, "<>9__15_0");
				ResourceNodeDirector.__c.NativeFieldInfoPtr___9__16_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDirector.__c>.NativeClassPtr, "<>9__16_0");
				ResourceNodeDirector.__c.NativeFieldInfoPtr___9__16_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDirector.__c>.NativeClassPtr, "<>9__16_1");
				ResourceNodeDirector.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirector.__c>.NativeClassPtr, 100675877);
				ResourceNodeDirector.__c.NativeMethodInfoPtr__SpawnUpToMaxNodes_b__15_0_Internal_Boolean_ResourceNodeSpawner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirector.__c>.NativeClassPtr, 100675878);
				ResourceNodeDirector.__c.NativeMethodInfoPtr__SpawnNode_b__16_0_Internal_Single_WeightedEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirector.__c>.NativeClassPtr, 100675879);
				ResourceNodeDirector.__c.NativeMethodInfoPtr__SpawnNode_b__16_1_Internal_Boolean_ResourceNodeSpawner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirector.__c>.NativeClassPtr, 100675880);
			}

			// Token: 0x060165DD RID: 91613 RVA: 0x00559390 File Offset: 0x00557590
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNodeDirector.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirector.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060165DE RID: 91614 RVA: 0x005593CC File Offset: 0x005575CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143426, XrefRangeEnd = 143428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _SpawnUpToMaxNodes_b__15_0(ResourceNodeSpawner spawner)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(spawner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirector.__c.NativeMethodInfoPtr__SpawnUpToMaxNodes_b__15_0_Internal_Boolean_ResourceNodeSpawner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060165DF RID: 91615 RVA: 0x0055941C File Offset: 0x0055761C
			[CallerCount(0)]
			public unsafe float _SpawnNode_b__16_0(ResourceNodeDirectorConfig.WeightedEntry weightedEntry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(weightedEntry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirector.__c.NativeMethodInfoPtr__SpawnNode_b__16_0_Internal_Single_WeightedEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060165E0 RID: 91616 RVA: 0x0055946C File Offset: 0x0055766C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143428, XrefRangeEnd = 143429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _SpawnNode_b__16_1(ResourceNodeSpawner spawner)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(spawner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirector.__c.NativeMethodInfoPtr__SpawnNode_b__16_1_Internal_Boolean_ResourceNodeSpawner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060165E1 RID: 91617 RVA: 0x000BE13D File Offset: 0x000BC33D
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007400 RID: 29696
			// (get) Token: 0x060165E2 RID: 91618 RVA: 0x005594BC File Offset: 0x005576BC
			// (set) Token: 0x060165E3 RID: 91619 RVA: 0x000BE146 File Offset: 0x000BC346
			public unsafe static ResourceNodeDirector.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResourceNodeDirector.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceNodeDirector.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResourceNodeDirector.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007401 RID: 29697
			// (get) Token: 0x060165E4 RID: 91620 RVA: 0x005594E4 File Offset: 0x005576E4
			// (set) Token: 0x060165E5 RID: 91621 RVA: 0x000BE158 File Offset: 0x000BC358
			public unsafe static Func<ResourceNodeSpawner, bool> __9__15_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResourceNodeDirector.__c.NativeFieldInfoPtr___9__15_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ResourceNodeSpawner, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResourceNodeDirector.__c.NativeFieldInfoPtr___9__15_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007402 RID: 29698
			// (get) Token: 0x060165E6 RID: 91622 RVA: 0x0055950C File Offset: 0x0055770C
			// (set) Token: 0x060165E7 RID: 91623 RVA: 0x000BE16A File Offset: 0x000BC36A
			public unsafe static Func<ResourceNodeDirectorConfig.WeightedEntry, float> __9__16_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResourceNodeDirector.__c.NativeFieldInfoPtr___9__16_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ResourceNodeDirectorConfig.WeightedEntry, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResourceNodeDirector.__c.NativeFieldInfoPtr___9__16_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007403 RID: 29699
			// (get) Token: 0x060165E8 RID: 91624 RVA: 0x00559534 File Offset: 0x00557734
			// (set) Token: 0x060165E9 RID: 91625 RVA: 0x000BE17C File Offset: 0x000BC37C
			public unsafe static Func<ResourceNodeSpawner, bool> __9__16_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResourceNodeDirector.__c.NativeFieldInfoPtr___9__16_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ResourceNodeSpawner, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResourceNodeDirector.__c.NativeFieldInfoPtr___9__16_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E8D0 RID: 59600
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400E8D1 RID: 59601
			private static readonly IntPtr NativeFieldInfoPtr___9__15_0;

			// Token: 0x0400E8D2 RID: 59602
			private static readonly IntPtr NativeFieldInfoPtr___9__16_0;

			// Token: 0x0400E8D3 RID: 59603
			private static readonly IntPtr NativeFieldInfoPtr___9__16_1;

			// Token: 0x0400E8D4 RID: 59604
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E8D5 RID: 59605
			private static readonly IntPtr NativeMethodInfoPtr__SpawnUpToMaxNodes_b__15_0_Internal_Boolean_ResourceNodeSpawner_0;

			// Token: 0x0400E8D6 RID: 59606
			private static readonly IntPtr NativeMethodInfoPtr__SpawnNode_b__16_0_Internal_Single_WeightedEntry_0;

			// Token: 0x0400E8D7 RID: 59607
			private static readonly IntPtr NativeMethodInfoPtr__SpawnNode_b__16_1_Internal_Boolean_ResourceNodeSpawner_0;
		}
	}
}
