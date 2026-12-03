using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BDD RID: 3037
	public class DespawnDroneController : MonoBehaviour
	{
		// Token: 0x0600F78D RID: 63373 RVA: 0x003FD240 File Offset: 0x003FB440
		// Note: this type is marked as 'beforefieldinit'.
		static DespawnDroneController()
		{
			Il2CppClassPointerStore<DespawnDroneController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DespawnDroneController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DespawnDroneController>.NativeClassPtr);
			DespawnDroneController.NativeFieldInfoPtr__time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DespawnDroneController>.NativeClassPtr, "_time");
			DespawnDroneController.NativeFieldInfoPtr__awakeTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DespawnDroneController>.NativeClassPtr, "_awakeTime");
			DespawnDroneController.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DespawnDroneController>.NativeClassPtr, 100693716);
			DespawnDroneController.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DespawnDroneController>.NativeClassPtr, 100693717);
			DespawnDroneController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DespawnDroneController>.NativeClassPtr, 100693718);
		}

		// Token: 0x0600F78E RID: 63374 RVA: 0x003FD2D4 File Offset: 0x003FB4D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315416, XrefRangeEnd = 315417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DespawnDroneController.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F78F RID: 63375 RVA: 0x003FD308 File Offset: 0x003FB508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315417, XrefRangeEnd = 315425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DespawnDroneController.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F790 RID: 63376 RVA: 0x003FD33C File Offset: 0x003FB53C
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DespawnDroneController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DespawnDroneController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DespawnDroneController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F791 RID: 63377 RVA: 0x00084F51 File Offset: 0x00083151
		public DespawnDroneController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004FC1 RID: 20417
		// (get) Token: 0x0600F792 RID: 63378 RVA: 0x003FD378 File Offset: 0x003FB578
		// (set) Token: 0x0600F793 RID: 63379 RVA: 0x00084F5A File Offset: 0x0008315A
		public unsafe float _time
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DespawnDroneController.NativeFieldInfoPtr__time);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DespawnDroneController.NativeFieldInfoPtr__time)) = value;
			}
		}

		// Token: 0x17004FC2 RID: 20418
		// (get) Token: 0x0600F794 RID: 63380 RVA: 0x003FD3A0 File Offset: 0x003FB5A0
		// (set) Token: 0x0600F795 RID: 63381 RVA: 0x00084F75 File Offset: 0x00083175
		public unsafe double _awakeTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DespawnDroneController.NativeFieldInfoPtr__awakeTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DespawnDroneController.NativeFieldInfoPtr__awakeTime)) = value;
			}
		}

		// Token: 0x0400A0A6 RID: 41126
		private static readonly IntPtr NativeFieldInfoPtr__time;

		// Token: 0x0400A0A7 RID: 41127
		private static readonly IntPtr NativeFieldInfoPtr__awakeTime;

		// Token: 0x0400A0A8 RID: 41128
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400A0A9 RID: 41129
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400A0AA RID: 41130
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
