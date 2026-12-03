using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;

namespace Il2CppMonomiPark.SlimeRancher.World.Teleportation
{
	// Token: 0x02000459 RID: 1113
	public class GadgetTeleporterNode : TeleporterNode
	{
		// Token: 0x0600607D RID: 24701 RVA: 0x00210C08 File Offset: 0x0020EE08
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetTeleporterNode()
		{
			Il2CppClassPointerStore<GadgetTeleporterNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.Teleportation", "GadgetTeleporterNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetTeleporterNode>.NativeClassPtr);
			GadgetTeleporterNode.NativeFieldInfoPtr__gadgetDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetTeleporterNode>.NativeClassPtr, "_gadgetDefinition");
			GadgetTeleporterNode.NativeFieldInfoPtr__id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetTeleporterNode>.NativeClassPtr, "_id");
			GadgetTeleporterNode.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetTeleporterNode>.NativeClassPtr, "_model");
			GadgetTeleporterNode.NativeMethodInfoPtr_Awake_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetTeleporterNode>.NativeClassPtr, 100675735);
			GadgetTeleporterNode.NativeMethodInfoPtr_get_NodeId_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetTeleporterNode>.NativeClassPtr, 100675736);
			GadgetTeleporterNode.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetTeleporterNode>.NativeClassPtr, 100675737);
			GadgetTeleporterNode.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetTeleporterNode>.NativeClassPtr, 100675738);
			GadgetTeleporterNode.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetTeleporterNode>.NativeClassPtr, 100675739);
		}

		// Token: 0x0600607E RID: 24702 RVA: 0x00210CD8 File Offset: 0x0020EED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142104, XrefRangeEnd = 142129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetTeleporterNode.NativeMethodInfoPtr_Awake_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001F0A RID: 7946
		// (get) Token: 0x0600607F RID: 24703 RVA: 0x00210D14 File Offset: 0x0020EF14
		public unsafe override string NodeId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142129, XrefRangeEnd = 142135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetTeleporterNode.NativeMethodInfoPtr_get_NodeId_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06006080 RID: 24704 RVA: 0x00210D58 File Offset: 0x0020EF58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142135, XrefRangeEnd = 142148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(GadgetModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetTeleporterNode.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006081 RID: 24705 RVA: 0x00210D9C File Offset: 0x0020EF9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142148, XrefRangeEnd = 142156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(GadgetModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetTeleporterNode.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006082 RID: 24706 RVA: 0x00210DE0 File Offset: 0x0020EFE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142156, XrefRangeEnd = 142157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetTeleporterNode() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetTeleporterNode>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetTeleporterNode.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006083 RID: 24707 RVA: 0x0003499D File Offset: 0x00032B9D
		public GadgetTeleporterNode(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F07 RID: 7943
		// (get) Token: 0x06006084 RID: 24708 RVA: 0x00210E1C File Offset: 0x0020F01C
		// (set) Token: 0x06006085 RID: 24709 RVA: 0x000349A6 File Offset: 0x00032BA6
		public unsafe GadgetDefinition _gadgetDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetTeleporterNode.NativeFieldInfoPtr__gadgetDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetTeleporterNode.NativeFieldInfoPtr__gadgetDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F08 RID: 7944
		// (get) Token: 0x06006086 RID: 24710 RVA: 0x00210E4C File Offset: 0x0020F04C
		// (set) Token: 0x06006087 RID: 24711 RVA: 0x000349C5 File Offset: 0x00032BC5
		public unsafe string _id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetTeleporterNode.NativeFieldInfoPtr__id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetTeleporterNode.NativeFieldInfoPtr__id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001F09 RID: 7945
		// (get) Token: 0x06006088 RID: 24712 RVA: 0x00210E74 File Offset: 0x0020F074
		// (set) Token: 0x06006089 RID: 24713 RVA: 0x000349E4 File Offset: 0x00032BE4
		public unsafe TeleporterGadgetModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetTeleporterNode.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TeleporterGadgetModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetTeleporterNode.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003F01 RID: 16129
		private static readonly IntPtr NativeFieldInfoPtr__gadgetDefinition;

		// Token: 0x04003F02 RID: 16130
		private static readonly IntPtr NativeFieldInfoPtr__id;

		// Token: 0x04003F03 RID: 16131
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x04003F04 RID: 16132
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Protected_Virtual_Void_0;

		// Token: 0x04003F05 RID: 16133
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeId_Public_Virtual_get_String_0;

		// Token: 0x04003F06 RID: 16134
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetModel_0;

		// Token: 0x04003F07 RID: 16135
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetModel_0;

		// Token: 0x04003F08 RID: 16136
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
