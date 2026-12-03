using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World.Teleportation
{
	// Token: 0x02000460 RID: 1120
	public class TeleporterNodeDefinition : ScriptableObject
	{
		// Token: 0x06006113 RID: 24851 RVA: 0x00212DC4 File Offset: 0x00210FC4
		// Note: this type is marked as 'beforefieldinit'.
		static TeleporterNodeDefinition()
		{
			Il2CppClassPointerStore<TeleporterNodeDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.Teleportation", "TeleporterNodeDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TeleporterNodeDefinition>.NativeClassPtr);
			TeleporterNodeDefinition.NativeMethodInfoPtr_get_NodeId_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNodeDefinition>.NativeClassPtr, 100675818);
			TeleporterNodeDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleporterNodeDefinition>.NativeClassPtr, 100675819);
		}

		// Token: 0x17001F31 RID: 7985
		// (get) Token: 0x06006114 RID: 24852 RVA: 0x00212E1C File Offset: 0x0021101C
		public unsafe string NodeId
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 121451, RefRangeEnd = 121461, XrefRangeStart = 121451, XrefRangeEnd = 121461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNodeDefinition.NativeMethodInfoPtr_get_NodeId_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06006115 RID: 24853 RVA: 0x00212E54 File Offset: 0x00211054
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TeleporterNodeDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TeleporterNodeDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleporterNodeDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006116 RID: 24854 RVA: 0x00034DF5 File Offset: 0x00032FF5
		public TeleporterNodeDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003F66 RID: 16230
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeId_Public_get_String_0;

		// Token: 0x04003F67 RID: 16231
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
