using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.World.Teleportation
{
	// Token: 0x0200045C RID: 1116
	[Serializable]
	public class TeleportDestinationDefinition : Object
	{
		// Token: 0x0600609B RID: 24731 RVA: 0x002111B8 File Offset: 0x0020F3B8
		// Note: this type is marked as 'beforefieldinit'.
		static TeleportDestinationDefinition()
		{
			Il2CppClassPointerStore<TeleportDestinationDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.Teleportation", "TeleportDestinationDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TeleportDestinationDefinition>.NativeClassPtr);
			TeleportDestinationDefinition.NativeFieldInfoPtr_DestinationNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportDestinationDefinition>.NativeClassPtr, "DestinationNode");
			TeleportDestinationDefinition.NativeFieldInfoPtr_DestinationSceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportDestinationDefinition>.NativeClassPtr, "DestinationSceneGroup");
			TeleportDestinationDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportDestinationDefinition>.NativeClassPtr, 100675747);
		}

		// Token: 0x0600609C RID: 24732 RVA: 0x00211224 File Offset: 0x0020F424
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TeleportDestinationDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TeleportDestinationDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportDestinationDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600609D RID: 24733 RVA: 0x00034A8D File Offset: 0x00032C8D
		public TeleportDestinationDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F10 RID: 7952
		// (get) Token: 0x0600609E RID: 24734 RVA: 0x00211260 File Offset: 0x0020F460
		// (set) Token: 0x0600609F RID: 24735 RVA: 0x00034A96 File Offset: 0x00032C96
		public unsafe TeleporterNodeDefinition DestinationNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportDestinationDefinition.NativeFieldInfoPtr_DestinationNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TeleporterNodeDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportDestinationDefinition.NativeFieldInfoPtr_DestinationNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F11 RID: 7953
		// (get) Token: 0x060060A0 RID: 24736 RVA: 0x00211290 File Offset: 0x0020F490
		// (set) Token: 0x060060A1 RID: 24737 RVA: 0x00034AB5 File Offset: 0x00032CB5
		public unsafe SceneGroup DestinationSceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportDestinationDefinition.NativeFieldInfoPtr_DestinationSceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportDestinationDefinition.NativeFieldInfoPtr_DestinationSceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003F12 RID: 16146
		private static readonly IntPtr NativeFieldInfoPtr_DestinationNode;

		// Token: 0x04003F13 RID: 16147
		private static readonly IntPtr NativeFieldInfoPtr_DestinationSceneGroup;

		// Token: 0x04003F14 RID: 16148
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
