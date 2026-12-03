using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C0E RID: 3086
	public class Orientation : Il2CppSystem.Object
	{
		// Token: 0x0600FC0A RID: 64522 RVA: 0x0040BB5C File Offset: 0x00409D5C
		// Note: this type is marked as 'beforefieldinit'.
		static Orientation()
		{
			Il2CppClassPointerStore<Orientation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "Orientation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Orientation>.NativeClassPtr);
			Orientation.NativeFieldInfoPtr_pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Orientation>.NativeClassPtr, "pos");
			Orientation.NativeFieldInfoPtr_rot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Orientation>.NativeClassPtr, "rot");
			Orientation.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Orientation>.NativeClassPtr, 100694229);
			Orientation.NativeMethodInfoPtr__ctor_Public_Void_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Orientation>.NativeClassPtr, 100694230);
		}

		// Token: 0x0600FC0B RID: 64523 RVA: 0x0040BBDC File Offset: 0x00409DDC
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Orientation() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Orientation>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Orientation.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC0C RID: 64524 RVA: 0x0040BC18 File Offset: 0x00409E18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 319809, RefRangeEnd = 319810, XrefRangeStart = 319808, XrefRangeEnd = 319809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Orientation(Vector3 pos, Quaternion rot) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Orientation>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref pos;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Orientation.NativeMethodInfoPtr__ctor_Public_Void_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC0D RID: 64525 RVA: 0x0008767C File Offset: 0x0008587C
		public Orientation(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700515A RID: 20826
		// (get) Token: 0x0600FC0E RID: 64526 RVA: 0x0040BC70 File Offset: 0x00409E70
		// (set) Token: 0x0600FC0F RID: 64527 RVA: 0x00087685 File Offset: 0x00085885
		public unsafe Vector3 pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Orientation.NativeFieldInfoPtr_pos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Orientation.NativeFieldInfoPtr_pos)) = value;
			}
		}

		// Token: 0x1700515B RID: 20827
		// (get) Token: 0x0600FC10 RID: 64528 RVA: 0x0040BC98 File Offset: 0x00409E98
		// (set) Token: 0x0600FC11 RID: 64529 RVA: 0x000876A0 File Offset: 0x000858A0
		public unsafe Quaternion rot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Orientation.NativeFieldInfoPtr_rot);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Orientation.NativeFieldInfoPtr_rot)) = value;
			}
		}

		// Token: 0x0400A3A9 RID: 41897
		private static readonly IntPtr NativeFieldInfoPtr_pos;

		// Token: 0x0400A3AA RID: 41898
		private static readonly IntPtr NativeFieldInfoPtr_rot;

		// Token: 0x0400A3AB RID: 41899
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400A3AC RID: 41900
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector3_Quaternion_0;
	}
}
