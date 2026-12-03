using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D4B RID: 3403
	public class TeleporterNodeModel : Object
	{
		// Token: 0x0601190C RID: 71948 RVA: 0x0046F658 File Offset: 0x0046D858
		// Note: this type is marked as 'beforefieldinit'.
		static TeleporterNodeModel()
		{
			Il2CppClassPointerStore<TeleporterNodeModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "TeleporterNodeModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TeleporterNodeModel>.NativeClassPtr);
			TeleporterNodeModel.NativeFieldInfoPtr__NodeId_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleporterNodeModel>.NativeClassPtr, "<NodeId>k__BackingField");
			TeleporterNodeModel.NativeMethodInfoPtr_get_NodeId_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNodeModel>.NativeClassPtr, 100697919);
			TeleporterNodeModel.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNodeModel>.NativeClassPtr, 100697920);
		}

		// Token: 0x17005A9F RID: 23199
		// (get) Token: 0x0601190D RID: 71949 RVA: 0x0046F6C4 File Offset: 0x0046D8C4
		public unsafe string NodeId
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNodeModel.NativeMethodInfoPtr_get_NodeId_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0601190E RID: 71950 RVA: 0x0046F6FC File Offset: 0x0046D8FC
		[CallerCount(445)]
		[CachedScanResults(RefRangeStart = 39416, RefRangeEnd = 39861, XrefRangeStart = 39416, XrefRangeEnd = 39861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TeleporterNodeModel(string nodeId) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TeleporterNodeModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(nodeId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNodeModel.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601190F RID: 71951 RVA: 0x0009644A File Offset: 0x0009464A
		public TeleporterNodeModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A9E RID: 23198
		// (get) Token: 0x06011910 RID: 71952 RVA: 0x0046F748 File Offset: 0x0046D948
		// (set) Token: 0x06011911 RID: 71953 RVA: 0x00096453 File Offset: 0x00094653
		public unsafe string _NodeId_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNodeModel.NativeFieldInfoPtr__NodeId_k__BackingField);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleporterNodeModel.NativeFieldInfoPtr__NodeId_k__BackingField), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400B699 RID: 46745
		private static readonly IntPtr NativeFieldInfoPtr__NodeId_k__BackingField;

		// Token: 0x0400B69A RID: 46746
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeId_Public_get_String_0;

		// Token: 0x0400B69B RID: 46747
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
