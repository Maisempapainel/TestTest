using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.SlimeRancher.World.Teleportation;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D4A RID: 3402
	public class TeleporterModel : Object
	{
		// Token: 0x060118F5 RID: 71925 RVA: 0x0046F070 File Offset: 0x0046D270
		// Note: this type is marked as 'beforefieldinit'.
		static TeleporterModel()
		{
			Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "TeleporterModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr);
			TeleporterModel.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, "source");
			TeleporterModel.NativeFieldInfoPtr_destinations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, "destinations");
			TeleporterModel.NativeFieldInfoPtr__ForceSceneTransition_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, "<ForceSceneTransition>k__BackingField");
			TeleporterModel.NativeFieldInfoPtr__Id_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, "<Id>k__BackingField");
			TeleporterModel.NativeMethodInfoPtr_get_SourceNodeModel_Public_get_TeleporterNodeModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, 100697900);
			TeleporterModel.NativeMethodInfoPtr_get_SourceSceneGroup_Public_get_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, 100697901);
			TeleporterModel.NativeMethodInfoPtr_get_ForceSceneTransition_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, 100697902);
			TeleporterModel.NativeMethodInfoPtr_get_Id_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, 100697903);
			TeleporterModel.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, 100697904);
			TeleporterModel.NativeMethodInfoPtr_get_DestinationNodes_Public_get_List_1_TeleporterNodeModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, 100697905);
			TeleporterModel.NativeMethodInfoPtr_AddDestination_Public_Void_TeleporterNodeModel_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, 100697906);
			TeleporterModel.NativeMethodInfoPtr_RemoveDestination_Public_Void_TeleporterNodeModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, 100697907);
			TeleporterModel.NativeMethodInfoPtr_GetDestinationSceneGroup_Public_SceneGroup_TeleporterNodeModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, 100697908);
			TeleporterModel.NativeMethodInfoPtr_HasDestination_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, 100697909);
			TeleporterModel.NativeMethodInfoPtr_CreateStatic_Public_Static_TeleporterModel_TeleportSystemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, 100697910);
			TeleporterModel.NativeMethodInfoPtr_CreateGadget_Public_Static_TeleporterModel_String_GadgetDefinition_ActorId_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, 100697911);
			TeleporterModel.NativeMethodInfoPtr_UnregisterGadget_Public_Void_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, 100697912);
		}

		// Token: 0x17005A99 RID: 23193
		// (get) Token: 0x060118F6 RID: 71926 RVA: 0x0046F1F4 File Offset: 0x0046D3F4
		public unsafe TeleporterNodeModel SourceNodeModel
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 352517, RefRangeEnd = 352522, XrefRangeStart = 352517, XrefRangeEnd = 352517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.NativeMethodInfoPtr_get_SourceNodeModel_Public_get_TeleporterNodeModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TeleporterNodeModel>(intPtr3) : null;
			}
		}

		// Token: 0x17005A9A RID: 23194
		// (get) Token: 0x060118F7 RID: 71927 RVA: 0x0046F234 File Offset: 0x0046D434
		public unsafe SceneGroup SourceSceneGroup
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.NativeMethodInfoPtr_get_SourceSceneGroup_Public_get_SceneGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr3) : null;
			}
		}

		// Token: 0x17005A9B RID: 23195
		// (get) Token: 0x060118F8 RID: 71928 RVA: 0x0046F274 File Offset: 0x0046D474
		public unsafe bool ForceSceneTransition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.NativeMethodInfoPtr_get_ForceSceneTransition_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005A9C RID: 23196
		// (get) Token: 0x060118F9 RID: 71929 RVA: 0x0046F2B0 File Offset: 0x0046D4B0
		public unsafe string Id
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.NativeMethodInfoPtr_get_Id_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060118FA RID: 71930 RVA: 0x0046F2E8 File Offset: 0x0046D4E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 352531, RefRangeEnd = 352533, XrefRangeStart = 352522, XrefRangeEnd = 352531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TeleporterModel(string id, bool forceSceneTransition = false) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceSceneTransition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17005A9D RID: 23197
		// (get) Token: 0x060118FB RID: 71931 RVA: 0x0046F344 File Offset: 0x0046D544
		public unsafe List<TeleporterNodeModel> DestinationNodes
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 352558, RefRangeEnd = 352561, XrefRangeStart = 352533, XrefRangeEnd = 352558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.NativeMethodInfoPtr_get_DestinationNodes_Public_get_List_1_TeleporterNodeModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TeleporterNodeModel>>(intPtr3) : null;
			}
		}

		// Token: 0x060118FC RID: 71932 RVA: 0x0046F384 File Offset: 0x0046D584
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 352571, RefRangeEnd = 352573, XrefRangeStart = 352561, XrefRangeEnd = 352571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddDestination(TeleporterNodeModel nodeModel, SceneGroup sceneGroup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(nodeModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.NativeMethodInfoPtr_AddDestination_Public_Void_TeleporterNodeModel_SceneGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118FD RID: 71933 RVA: 0x0046F3D8 File Offset: 0x0046D5D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 352573, XrefRangeEnd = 352577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveDestination(TeleporterNodeModel nodeModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(nodeModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.NativeMethodInfoPtr_RemoveDestination_Public_Void_TeleporterNodeModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118FE RID: 71934 RVA: 0x0046F41C File Offset: 0x0046D61C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 352580, RefRangeEnd = 352583, XrefRangeStart = 352577, XrefRangeEnd = 352580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SceneGroup GetDestinationSceneGroup(TeleporterNodeModel destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.NativeMethodInfoPtr_GetDestinationSceneGroup_Public_SceneGroup_TeleporterNodeModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr3) : null;
		}

		// Token: 0x060118FF RID: 71935 RVA: 0x0046F46C File Offset: 0x0046D66C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 352586, RefRangeEnd = 352588, XrefRangeStart = 352583, XrefRangeEnd = 352586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasDestination()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.NativeMethodInfoPtr_HasDestination_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011900 RID: 71936 RVA: 0x0046F4A8 File Offset: 0x0046D6A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352631, RefRangeEnd = 352632, XrefRangeStart = 352588, XrefRangeEnd = 352631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TeleporterModel CreateStatic(TeleportSystemDefinition definition)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.NativeMethodInfoPtr_CreateStatic_Public_Static_TeleporterModel_TeleportSystemDefinition_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TeleporterModel>(intPtr3) : null;
		}

		// Token: 0x06011901 RID: 71937 RVA: 0x0046F4EC File Offset: 0x0046D6EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 352665, RefRangeEnd = 352667, XrefRangeStart = 352632, XrefRangeEnd = 352665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TeleporterModel CreateGadget(string id, GadgetDefinition gadgetDefinition, ActorId actorId, SceneGroup sceneGroup)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actorId;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.NativeMethodInfoPtr_CreateGadget_Public_Static_TeleporterModel_String_GadgetDefinition_ActorId_SceneGroup_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TeleporterModel>(intPtr3) : null;
		}

		// Token: 0x06011902 RID: 71938 RVA: 0x0046F564 File Offset: 0x0046D764
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352692, RefRangeEnd = 352693, XrefRangeStart = 352667, XrefRangeEnd = 352692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterGadget(GadgetDefinition gadgetDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.NativeMethodInfoPtr_UnregisterGadget_Public_Void_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011903 RID: 71939 RVA: 0x000963C9 File Offset: 0x000945C9
		public TeleporterModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A95 RID: 23189
		// (get) Token: 0x06011904 RID: 71940 RVA: 0x0046F5A8 File Offset: 0x0046D7A8
		// (set) Token: 0x06011905 RID: 71941 RVA: 0x000963D2 File Offset: 0x000945D2
		public unsafe TeleporterModel.TeleporterNodeInfo source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterModel.NativeFieldInfoPtr_source);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TeleporterModel.TeleporterNodeInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterModel.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A96 RID: 23190
		// (get) Token: 0x06011906 RID: 71942 RVA: 0x0046F5D8 File Offset: 0x0046D7D8
		// (set) Token: 0x06011907 RID: 71943 RVA: 0x000963F1 File Offset: 0x000945F1
		public unsafe Dictionary<string, TeleporterModel.TeleporterNodeInfo> destinations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterModel.NativeFieldInfoPtr_destinations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TeleporterModel.TeleporterNodeInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterModel.NativeFieldInfoPtr_destinations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A97 RID: 23191
		// (get) Token: 0x06011908 RID: 71944 RVA: 0x0046F608 File Offset: 0x0046D808
		// (set) Token: 0x06011909 RID: 71945 RVA: 0x00096410 File Offset: 0x00094610
		public unsafe bool _ForceSceneTransition_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterModel.NativeFieldInfoPtr__ForceSceneTransition_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterModel.NativeFieldInfoPtr__ForceSceneTransition_k__BackingField)) = value;
			}
		}

		// Token: 0x17005A98 RID: 23192
		// (get) Token: 0x0601190A RID: 71946 RVA: 0x0046F630 File Offset: 0x0046D830
		// (set) Token: 0x0601190B RID: 71947 RVA: 0x0009642B File Offset: 0x0009462B
		public unsafe string _Id_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterModel.NativeFieldInfoPtr__Id_k__BackingField);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterModel.NativeFieldInfoPtr__Id_k__BackingField), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400B688 RID: 46728
		private static readonly IntPtr NativeFieldInfoPtr_source;

		// Token: 0x0400B689 RID: 46729
		private static readonly IntPtr NativeFieldInfoPtr_destinations;

		// Token: 0x0400B68A RID: 46730
		private static readonly IntPtr NativeFieldInfoPtr__ForceSceneTransition_k__BackingField;

		// Token: 0x0400B68B RID: 46731
		private static readonly IntPtr NativeFieldInfoPtr__Id_k__BackingField;

		// Token: 0x0400B68C RID: 46732
		private static readonly IntPtr NativeMethodInfoPtr_get_SourceNodeModel_Public_get_TeleporterNodeModel_0;

		// Token: 0x0400B68D RID: 46733
		private static readonly IntPtr NativeMethodInfoPtr_get_SourceSceneGroup_Public_get_SceneGroup_0;

		// Token: 0x0400B68E RID: 46734
		private static readonly IntPtr NativeMethodInfoPtr_get_ForceSceneTransition_Public_get_Boolean_0;

		// Token: 0x0400B68F RID: 46735
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_get_String_0;

		// Token: 0x0400B690 RID: 46736
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0;

		// Token: 0x0400B691 RID: 46737
		private static readonly IntPtr NativeMethodInfoPtr_get_DestinationNodes_Public_get_List_1_TeleporterNodeModel_0;

		// Token: 0x0400B692 RID: 46738
		private static readonly IntPtr NativeMethodInfoPtr_AddDestination_Public_Void_TeleporterNodeModel_SceneGroup_0;

		// Token: 0x0400B693 RID: 46739
		private static readonly IntPtr NativeMethodInfoPtr_RemoveDestination_Public_Void_TeleporterNodeModel_0;

		// Token: 0x0400B694 RID: 46740
		private static readonly IntPtr NativeMethodInfoPtr_GetDestinationSceneGroup_Public_SceneGroup_TeleporterNodeModel_0;

		// Token: 0x0400B695 RID: 46741
		private static readonly IntPtr NativeMethodInfoPtr_HasDestination_Public_Boolean_0;

		// Token: 0x0400B696 RID: 46742
		private static readonly IntPtr NativeMethodInfoPtr_CreateStatic_Public_Static_TeleporterModel_TeleportSystemDefinition_0;

		// Token: 0x0400B697 RID: 46743
		private static readonly IntPtr NativeMethodInfoPtr_CreateGadget_Public_Static_TeleporterModel_String_GadgetDefinition_ActorId_SceneGroup_0;

		// Token: 0x0400B698 RID: 46744
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterGadget_Public_Void_GadgetDefinition_0;

		// Token: 0x020018AA RID: 6314
		public class TeleporterNodeInfo : Object
		{
			// Token: 0x06019CEF RID: 105711 RVA: 0x005FFAD4 File Offset: 0x005FDCD4
			// Note: this type is marked as 'beforefieldinit'.
			static TeleporterNodeInfo()
			{
				Il2CppClassPointerStore<TeleporterModel.TeleporterNodeInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, "TeleporterNodeInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TeleporterModel.TeleporterNodeInfo>.NativeClassPtr);
				TeleporterModel.TeleporterNodeInfo.NativeFieldInfoPtr__TeleporterNodeModel_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterModel.TeleporterNodeInfo>.NativeClassPtr, "<TeleporterNodeModel>k__BackingField");
				TeleporterModel.TeleporterNodeInfo.NativeFieldInfoPtr__SceneGroup_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterModel.TeleporterNodeInfo>.NativeClassPtr, "<SceneGroup>k__BackingField");
				TeleporterModel.TeleporterNodeInfo.NativeMethodInfoPtr_get_TeleporterNodeModel_Public_get_TeleporterNodeModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel.TeleporterNodeInfo>.NativeClassPtr, 100697913);
				TeleporterModel.TeleporterNodeInfo.NativeMethodInfoPtr_get_SceneGroup_Public_get_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel.TeleporterNodeInfo>.NativeClassPtr, 100697914);
				TeleporterModel.TeleporterNodeInfo.NativeMethodInfoPtr__ctor_Public_Void_TeleporterNodeModel_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel.TeleporterNodeInfo>.NativeClassPtr, 100697915);
			}

			// Token: 0x1700834A RID: 33610
			// (get) Token: 0x06019CF0 RID: 105712 RVA: 0x005FFB64 File Offset: 0x005FDD64
			public unsafe TeleporterNodeModel TeleporterNodeModel
			{
				[CallerCount(60)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.TeleporterNodeInfo.NativeMethodInfoPtr_get_TeleporterNodeModel_Public_get_TeleporterNodeModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<TeleporterNodeModel>(intPtr3) : null;
				}
			}

			// Token: 0x1700834B RID: 33611
			// (get) Token: 0x06019CF1 RID: 105713 RVA: 0x005FFBA4 File Offset: 0x005FDDA4
			public unsafe SceneGroup SceneGroup
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.TeleporterNodeInfo.NativeMethodInfoPtr_get_SceneGroup_Public_get_SceneGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr3) : null;
				}
			}

			// Token: 0x06019CF2 RID: 105714 RVA: 0x005FFBE4 File Offset: 0x005FDDE4
			[CallerCount(121)]
			[CachedScanResults(RefRangeStart = 83, RefRangeEnd = 204, XrefRangeStart = 83, XrefRangeEnd = 204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TeleporterNodeInfo(TeleporterNodeModel model, SceneGroup sceneGroup) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TeleporterModel.TeleporterNodeInfo>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.TeleporterNodeInfo.NativeMethodInfoPtr__ctor_Public_Void_TeleporterNodeModel_SceneGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CF3 RID: 105715 RVA: 0x000D78CA File Offset: 0x000D5ACA
			public TeleporterNodeInfo(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008348 RID: 33608
			// (get) Token: 0x06019CF4 RID: 105716 RVA: 0x005FFC44 File Offset: 0x005FDE44
			// (set) Token: 0x06019CF5 RID: 105717 RVA: 0x000D78D3 File Offset: 0x000D5AD3
			public unsafe TeleporterNodeModel _TeleporterNodeModel_k__BackingField
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterModel.TeleporterNodeInfo.NativeFieldInfoPtr__TeleporterNodeModel_k__BackingField);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TeleporterNodeModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterModel.TeleporterNodeInfo.NativeFieldInfoPtr__TeleporterNodeModel_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008349 RID: 33609
			// (get) Token: 0x06019CF6 RID: 105718 RVA: 0x005FFC74 File Offset: 0x005FDE74
			// (set) Token: 0x06019CF7 RID: 105719 RVA: 0x000D78F2 File Offset: 0x000D5AF2
			public unsafe SceneGroup _SceneGroup_k__BackingField
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterModel.TeleporterNodeInfo.NativeFieldInfoPtr__SceneGroup_k__BackingField);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterModel.TeleporterNodeInfo.NativeFieldInfoPtr__SceneGroup_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010A74 RID: 68212
			private static readonly IntPtr NativeFieldInfoPtr__TeleporterNodeModel_k__BackingField;

			// Token: 0x04010A75 RID: 68213
			private static readonly IntPtr NativeFieldInfoPtr__SceneGroup_k__BackingField;

			// Token: 0x04010A76 RID: 68214
			private static readonly IntPtr NativeMethodInfoPtr_get_TeleporterNodeModel_Public_get_TeleporterNodeModel_0;

			// Token: 0x04010A77 RID: 68215
			private static readonly IntPtr NativeMethodInfoPtr_get_SceneGroup_Public_get_SceneGroup_0;

			// Token: 0x04010A78 RID: 68216
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TeleporterNodeModel_SceneGroup_0;
		}

		// Token: 0x020018AB RID: 6315
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.TeleporterModel+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019CF8 RID: 105720 RVA: 0x005FFCA4 File Offset: 0x005FDEA4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<TeleporterModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TeleporterModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TeleporterModel.__c>.NativeClassPtr);
				TeleporterModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterModel.__c>.NativeClassPtr, "<>9");
				TeleporterModel.__c.NativeFieldInfoPtr___9__15_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterModel.__c>.NativeClassPtr, "<>9__15_0");
				TeleporterModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel.__c>.NativeClassPtr, 100697917);
				TeleporterModel.__c.NativeMethodInfoPtr__get_DestinationNodes_b__15_0_Internal_TeleporterNodeModel_TeleporterNodeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterModel.__c>.NativeClassPtr, 100697918);
			}

			// Token: 0x06019CF9 RID: 105721 RVA: 0x005FFD20 File Offset: 0x005FDF20
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TeleporterModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CFA RID: 105722 RVA: 0x005FFD5C File Offset: 0x005FDF5C
			[CallerCount(0)]
			public unsafe TeleporterNodeModel _get_DestinationNodes_b__15_0(TeleporterModel.TeleporterNodeInfo nodeInfo)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nodeInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterModel.__c.NativeMethodInfoPtr__get_DestinationNodes_b__15_0_Internal_TeleporterNodeModel_TeleporterNodeInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TeleporterNodeModel>(intPtr3) : null;
			}

			// Token: 0x06019CFB RID: 105723 RVA: 0x000D7911 File Offset: 0x000D5B11
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700834C RID: 33612
			// (get) Token: 0x06019CFC RID: 105724 RVA: 0x005FFDAC File Offset: 0x005FDFAC
			// (set) Token: 0x06019CFD RID: 105725 RVA: 0x000D791A File Offset: 0x000D5B1A
			public unsafe static TeleporterModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TeleporterModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TeleporterModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TeleporterModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700834D RID: 33613
			// (get) Token: 0x06019CFE RID: 105726 RVA: 0x005FFDD4 File Offset: 0x005FDFD4
			// (set) Token: 0x06019CFF RID: 105727 RVA: 0x000D792C File Offset: 0x000D5B2C
			public unsafe static Func<TeleporterModel.TeleporterNodeInfo, TeleporterNodeModel> __9__15_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TeleporterModel.__c.NativeFieldInfoPtr___9__15_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TeleporterModel.TeleporterNodeInfo, TeleporterNodeModel>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TeleporterModel.__c.NativeFieldInfoPtr___9__15_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010A79 RID: 68217
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010A7A RID: 68218
			private static readonly IntPtr NativeFieldInfoPtr___9__15_0;

			// Token: 0x04010A7B RID: 68219
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010A7C RID: 68220
			private static readonly IntPtr NativeMethodInfoPtr__get_DestinationNodes_b__15_0_Internal_TeleporterNodeModel_TeleporterNodeInfo_0;
		}
	}
}
