using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000452 RID: 1106
	public class WorldMapCameraSettings : ScriptableObject
	{
		// Token: 0x06005FF7 RID: 24567 RVA: 0x0020F284 File Offset: 0x0020D484
		// Note: this type is marked as 'beforefieldinit'.
		static WorldMapCameraSettings()
		{
			Il2CppClassPointerStore<WorldMapCameraSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "WorldMapCameraSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldMapCameraSettings>.NativeClassPtr);
			WorldMapCameraSettings.NativeFieldInfoPtr__position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldMapCameraSettings>.NativeClassPtr, "_position");
			WorldMapCameraSettings.NativeFieldInfoPtr__sliceImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldMapCameraSettings>.NativeClassPtr, "_sliceImageSize");
			WorldMapCameraSettings.NativeFieldInfoPtr__numSlices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldMapCameraSettings>.NativeClassPtr, "_numSlices");
			WorldMapCameraSettings.NativeFieldInfoPtr__worldUnitSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldMapCameraSettings>.NativeClassPtr, "_worldUnitSize");
			WorldMapCameraSettings.NativeMethodInfoPtr_get_Position_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldMapCameraSettings>.NativeClassPtr, 100675684);
			WorldMapCameraSettings.NativeMethodInfoPtr_set_Position_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldMapCameraSettings>.NativeClassPtr, 100675685);
			WorldMapCameraSettings.NativeMethodInfoPtr_get_SliceImageSize_Public_get_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldMapCameraSettings>.NativeClassPtr, 100675686);
			WorldMapCameraSettings.NativeMethodInfoPtr_set_SliceImageSize_Public_set_Void_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldMapCameraSettings>.NativeClassPtr, 100675687);
			WorldMapCameraSettings.NativeMethodInfoPtr_get_NumSlices_Public_get_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldMapCameraSettings>.NativeClassPtr, 100675688);
			WorldMapCameraSettings.NativeMethodInfoPtr_set_NumSlices_Public_set_Void_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldMapCameraSettings>.NativeClassPtr, 100675689);
			WorldMapCameraSettings.NativeMethodInfoPtr_get_WorldUnitSize_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldMapCameraSettings>.NativeClassPtr, 100675690);
			WorldMapCameraSettings.NativeMethodInfoPtr_set_WorldUnitSize_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldMapCameraSettings>.NativeClassPtr, 100675691);
			WorldMapCameraSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldMapCameraSettings>.NativeClassPtr, 100675692);
		}

		// Token: 0x17001ECF RID: 7887
		// (get) Token: 0x06005FF8 RID: 24568 RVA: 0x0020F3B8 File Offset: 0x0020D5B8
		// (set) Token: 0x06005FF9 RID: 24569 RVA: 0x0020F3F4 File Offset: 0x0020D5F4
		public unsafe Vector3 Position
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldMapCameraSettings.NativeMethodInfoPtr_get_Position_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldMapCameraSettings.NativeMethodInfoPtr_set_Position_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001ED0 RID: 7888
		// (get) Token: 0x06005FFA RID: 24570 RVA: 0x0020F434 File Offset: 0x0020D634
		// (set) Token: 0x06005FFB RID: 24571 RVA: 0x0020F470 File Offset: 0x0020D670
		public unsafe Vector2Int SliceImageSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldMapCameraSettings.NativeMethodInfoPtr_get_SliceImageSize_Public_get_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldMapCameraSettings.NativeMethodInfoPtr_set_SliceImageSize_Public_set_Void_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001ED1 RID: 7889
		// (get) Token: 0x06005FFC RID: 24572 RVA: 0x0020F4B0 File Offset: 0x0020D6B0
		// (set) Token: 0x06005FFD RID: 24573 RVA: 0x0020F4EC File Offset: 0x0020D6EC
		public unsafe Vector2Int NumSlices
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldMapCameraSettings.NativeMethodInfoPtr_get_NumSlices_Public_get_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldMapCameraSettings.NativeMethodInfoPtr_set_NumSlices_Public_set_Void_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001ED2 RID: 7890
		// (get) Token: 0x06005FFE RID: 24574 RVA: 0x0020F52C File Offset: 0x0020D72C
		// (set) Token: 0x06005FFF RID: 24575 RVA: 0x0020F568 File Offset: 0x0020D768
		public unsafe Vector2 WorldUnitSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldMapCameraSettings.NativeMethodInfoPtr_get_WorldUnitSize_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldMapCameraSettings.NativeMethodInfoPtr_set_WorldUnitSize_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006000 RID: 24576 RVA: 0x0020F5A8 File Offset: 0x0020D7A8
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldMapCameraSettings() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldMapCameraSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldMapCameraSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006001 RID: 24577 RVA: 0x00034501 File Offset: 0x00032701
		public WorldMapCameraSettings(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001ECB RID: 7883
		// (get) Token: 0x06006002 RID: 24578 RVA: 0x0020F5E4 File Offset: 0x0020D7E4
		// (set) Token: 0x06006003 RID: 24579 RVA: 0x0003450A File Offset: 0x0003270A
		public unsafe Vector3 _position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldMapCameraSettings.NativeFieldInfoPtr__position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldMapCameraSettings.NativeFieldInfoPtr__position)) = value;
			}
		}

		// Token: 0x17001ECC RID: 7884
		// (get) Token: 0x06006004 RID: 24580 RVA: 0x0020F60C File Offset: 0x0020D80C
		// (set) Token: 0x06006005 RID: 24581 RVA: 0x00034525 File Offset: 0x00032725
		public unsafe Vector2Int _sliceImageSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldMapCameraSettings.NativeFieldInfoPtr__sliceImageSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldMapCameraSettings.NativeFieldInfoPtr__sliceImageSize)) = value;
			}
		}

		// Token: 0x17001ECD RID: 7885
		// (get) Token: 0x06006006 RID: 24582 RVA: 0x0020F634 File Offset: 0x0020D834
		// (set) Token: 0x06006007 RID: 24583 RVA: 0x00034540 File Offset: 0x00032740
		public unsafe Vector2Int _numSlices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldMapCameraSettings.NativeFieldInfoPtr__numSlices);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldMapCameraSettings.NativeFieldInfoPtr__numSlices)) = value;
			}
		}

		// Token: 0x17001ECE RID: 7886
		// (get) Token: 0x06006008 RID: 24584 RVA: 0x0020F65C File Offset: 0x0020D85C
		// (set) Token: 0x06006009 RID: 24585 RVA: 0x0003455B File Offset: 0x0003275B
		public unsafe Vector2 _worldUnitSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldMapCameraSettings.NativeFieldInfoPtr__worldUnitSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldMapCameraSettings.NativeFieldInfoPtr__worldUnitSize)) = value;
			}
		}

		// Token: 0x04003EAD RID: 16045
		private static readonly IntPtr NativeFieldInfoPtr__position;

		// Token: 0x04003EAE RID: 16046
		private static readonly IntPtr NativeFieldInfoPtr__sliceImageSize;

		// Token: 0x04003EAF RID: 16047
		private static readonly IntPtr NativeFieldInfoPtr__numSlices;

		// Token: 0x04003EB0 RID: 16048
		private static readonly IntPtr NativeFieldInfoPtr__worldUnitSize;

		// Token: 0x04003EB1 RID: 16049
		private static readonly IntPtr NativeMethodInfoPtr_get_Position_Public_get_Vector3_0;

		// Token: 0x04003EB2 RID: 16050
		private static readonly IntPtr NativeMethodInfoPtr_set_Position_Public_set_Void_Vector3_0;

		// Token: 0x04003EB3 RID: 16051
		private static readonly IntPtr NativeMethodInfoPtr_get_SliceImageSize_Public_get_Vector2Int_0;

		// Token: 0x04003EB4 RID: 16052
		private static readonly IntPtr NativeMethodInfoPtr_set_SliceImageSize_Public_set_Void_Vector2Int_0;

		// Token: 0x04003EB5 RID: 16053
		private static readonly IntPtr NativeMethodInfoPtr_get_NumSlices_Public_get_Vector2Int_0;

		// Token: 0x04003EB6 RID: 16054
		private static readonly IntPtr NativeMethodInfoPtr_set_NumSlices_Public_set_Void_Vector2Int_0;

		// Token: 0x04003EB7 RID: 16055
		private static readonly IntPtr NativeMethodInfoPtr_get_WorldUnitSize_Public_get_Vector2_0;

		// Token: 0x04003EB8 RID: 16056
		private static readonly IntPtr NativeMethodInfoPtr_set_WorldUnitSize_Public_set_Void_Vector2_0;

		// Token: 0x04003EB9 RID: 16057
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
