using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World.Teleportation
{
	// Token: 0x0200045D RID: 1117
	public class StaticTeleporterNode : TeleporterNode
	{
		// Token: 0x060060A2 RID: 24738 RVA: 0x002112C0 File Offset: 0x0020F4C0
		// Note: this type is marked as 'beforefieldinit'.
		static StaticTeleporterNode()
		{
			Il2CppClassPointerStore<StaticTeleporterNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.Teleportation", "StaticTeleporterNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StaticTeleporterNode>.NativeClassPtr);
			StaticTeleporterNode.NativeFieldInfoPtr__nodeDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StaticTeleporterNode>.NativeClassPtr, "_nodeDefinition");
			StaticTeleporterNode.NativeMethodInfoPtr_get_NodeId_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticTeleporterNode>.NativeClassPtr, 100675748);
			StaticTeleporterNode.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticTeleporterNode>.NativeClassPtr, 100675749);
			StaticTeleporterNode.NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticTeleporterNode>.NativeClassPtr, 100675750);
			StaticTeleporterNode.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StaticTeleporterNode>.NativeClassPtr, 100675751);
		}

		// Token: 0x17001F13 RID: 7955
		// (get) Token: 0x060060A3 RID: 24739 RVA: 0x00211354 File Offset: 0x0020F554
		public unsafe override string NodeId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142253, XrefRangeEnd = 142259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StaticTeleporterNode.NativeMethodInfoPtr_get_NodeId_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060060A4 RID: 24740 RVA: 0x00211398 File Offset: 0x0020F598
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142259, XrefRangeEnd = 142277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Activate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StaticTeleporterNode.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060A5 RID: 24741 RVA: 0x002113CC File Offset: 0x0020F5CC
		[CallerCount(354)]
		[CachedScanResults(RefRangeStart = 44584, RefRangeEnd = 44938, XrefRangeStart = 44584, XrefRangeEnd = 44938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual GameObject GetCustomGuiPrefab()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StaticTeleporterNode.NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060060A6 RID: 24742 RVA: 0x0021140C File Offset: 0x0020F60C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StaticTeleporterNode() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StaticTeleporterNode>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StaticTeleporterNode.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060A7 RID: 24743 RVA: 0x00034AD4 File Offset: 0x00032CD4
		public StaticTeleporterNode(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F12 RID: 7954
		// (get) Token: 0x060060A8 RID: 24744 RVA: 0x00211448 File Offset: 0x0020F648
		// (set) Token: 0x060060A9 RID: 24745 RVA: 0x00034ADD File Offset: 0x00032CDD
		public unsafe TeleporterNodeDefinition _nodeDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StaticTeleporterNode.NativeFieldInfoPtr__nodeDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TeleporterNodeDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StaticTeleporterNode.NativeFieldInfoPtr__nodeDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003F15 RID: 16149
		private static readonly IntPtr NativeFieldInfoPtr__nodeDefinition;

		// Token: 0x04003F16 RID: 16150
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeId_Public_Virtual_get_String_0;

		// Token: 0x04003F17 RID: 16151
		private static readonly IntPtr NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0;

		// Token: 0x04003F18 RID: 16152
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0;

		// Token: 0x04003F19 RID: 16153
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
