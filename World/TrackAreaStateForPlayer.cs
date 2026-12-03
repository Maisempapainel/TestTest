using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200044C RID: 1100
	public class TrackAreaStateForPlayer : MonoBehaviour
	{
		// Token: 0x06005F70 RID: 24432 RVA: 0x0020D94C File Offset: 0x0020BB4C
		// Note: this type is marked as 'beforefieldinit'.
		static TrackAreaStateForPlayer()
		{
			Il2CppClassPointerStore<TrackAreaStateForPlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "TrackAreaStateForPlayer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrackAreaStateForPlayer>.NativeClassPtr);
			TrackAreaStateForPlayer.NativeFieldInfoPtr__area = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAreaStateForPlayer>.NativeClassPtr, "_area");
			TrackAreaStateForPlayer.NativeFieldInfoPtr__director = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAreaStateForPlayer>.NativeClassPtr, "_director");
			TrackAreaStateForPlayer.NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAreaStateForPlayer>.NativeClassPtr, 100675616);
			TrackAreaStateForPlayer.NativeMethodInfoPtr_OnTriggerExit_Public_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAreaStateForPlayer>.NativeClassPtr, 100675617);
			TrackAreaStateForPlayer.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAreaStateForPlayer>.NativeClassPtr, 100675618);
			TrackAreaStateForPlayer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAreaStateForPlayer>.NativeClassPtr, 100675619);
		}

		// Token: 0x06005F71 RID: 24433 RVA: 0x0020D9F4 File Offset: 0x0020BBF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141515, XrefRangeEnd = 141517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerEnter(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAreaStateForPlayer.NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F72 RID: 24434 RVA: 0x0020DA38 File Offset: 0x0020BC38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141517, XrefRangeEnd = 141519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerExit(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAreaStateForPlayer.NativeMethodInfoPtr_OnTriggerExit_Public_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F73 RID: 24435 RVA: 0x0020DA7C File Offset: 0x0020BC7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAreaStateForPlayer.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F74 RID: 24436 RVA: 0x0020DAB0 File Offset: 0x0020BCB0
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrackAreaStateForPlayer() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TrackAreaStateForPlayer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAreaStateForPlayer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F75 RID: 24437 RVA: 0x00033FF5 File Offset: 0x000321F5
		public TrackAreaStateForPlayer(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E9F RID: 7839
		// (get) Token: 0x06005F76 RID: 24438 RVA: 0x0020DAEC File Offset: 0x0020BCEC
		// (set) Token: 0x06005F77 RID: 24439 RVA: 0x00033FFE File Offset: 0x000321FE
		public unsafe AreaDefinition _area
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAreaStateForPlayer.NativeFieldInfoPtr__area);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AreaDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAreaStateForPlayer.NativeFieldInfoPtr__area), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EA0 RID: 7840
		// (get) Token: 0x06005F78 RID: 24440 RVA: 0x0020DB1C File Offset: 0x0020BD1C
		// (set) Token: 0x06005F79 RID: 24441 RVA: 0x0003401D File Offset: 0x0003221D
		public unsafe AreaDirector _director
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAreaStateForPlayer.NativeFieldInfoPtr__director);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AreaDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAreaStateForPlayer.NativeFieldInfoPtr__director), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003E5C RID: 15964
		private static readonly IntPtr NativeFieldInfoPtr__area;

		// Token: 0x04003E5D RID: 15965
		private static readonly IntPtr NativeFieldInfoPtr__director;

		// Token: 0x04003E5E RID: 15966
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0;

		// Token: 0x04003E5F RID: 15967
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerExit_Public_Void_Collider_0;

		// Token: 0x04003E60 RID: 15968
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x04003E61 RID: 15969
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
