using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C1B RID: 3099
	public class QuantumDroneResourceFX : MonoBehaviour
	{
		// Token: 0x0600FD93 RID: 64915 RVA: 0x00410754 File Offset: 0x0040E954
		// Note: this type is marked as 'beforefieldinit'.
		static QuantumDroneResourceFX()
		{
			Il2CppClassPointerStore<QuantumDroneResourceFX>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "QuantumDroneResourceFX");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuantumDroneResourceFX>.NativeClassPtr);
			QuantumDroneResourceFX.NativeFieldInfoPtr_ResourceMeshFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceFX>.NativeClassPtr, "ResourceMeshFilter");
			QuantumDroneResourceFX.NativeFieldInfoPtr_ParentTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceFX>.NativeClassPtr, "ParentTransform");
			QuantumDroneResourceFX.NativeFieldInfoPtr_EffectLocalScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceFX>.NativeClassPtr, "EffectLocalScale");
			QuantumDroneResourceFX.NativeFieldInfoPtr_SpherePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceFX>.NativeClassPtr, "SpherePivotOffset");
			QuantumDroneResourceFX.NativeFieldInfoPtr_SphereScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceFX>.NativeClassPtr, "SphereScale");
			QuantumDroneResourceFX.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneResourceFX>.NativeClassPtr, 100694380);
		}

		// Token: 0x0600FD94 RID: 64916 RVA: 0x004107FC File Offset: 0x0040E9FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320860, XrefRangeEnd = 320865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuantumDroneResourceFX() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuantumDroneResourceFX>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneResourceFX.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD95 RID: 64917 RVA: 0x0008840D File Offset: 0x0008660D
		public QuantumDroneResourceFX(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170051F4 RID: 20980
		// (get) Token: 0x0600FD96 RID: 64918 RVA: 0x00410838 File Offset: 0x0040EA38
		// (set) Token: 0x0600FD97 RID: 64919 RVA: 0x00088416 File Offset: 0x00086616
		public unsafe MeshFilter ResourceMeshFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceFX.NativeFieldInfoPtr_ResourceMeshFilter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshFilter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceFX.NativeFieldInfoPtr_ResourceMeshFilter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051F5 RID: 20981
		// (get) Token: 0x0600FD98 RID: 64920 RVA: 0x00410868 File Offset: 0x0040EA68
		// (set) Token: 0x0600FD99 RID: 64921 RVA: 0x00088435 File Offset: 0x00086635
		public unsafe Transform ParentTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceFX.NativeFieldInfoPtr_ParentTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceFX.NativeFieldInfoPtr_ParentTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051F6 RID: 20982
		// (get) Token: 0x0600FD9A RID: 64922 RVA: 0x00410898 File Offset: 0x0040EA98
		// (set) Token: 0x0600FD9B RID: 64923 RVA: 0x00088454 File Offset: 0x00086654
		public unsafe Vector3 EffectLocalScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceFX.NativeFieldInfoPtr_EffectLocalScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceFX.NativeFieldInfoPtr_EffectLocalScale)) = value;
			}
		}

		// Token: 0x170051F7 RID: 20983
		// (get) Token: 0x0600FD9C RID: 64924 RVA: 0x004108C0 File Offset: 0x0040EAC0
		// (set) Token: 0x0600FD9D RID: 64925 RVA: 0x0008846F File Offset: 0x0008666F
		public unsafe Vector3 SpherePivotOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceFX.NativeFieldInfoPtr_SpherePivotOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceFX.NativeFieldInfoPtr_SpherePivotOffset)) = value;
			}
		}

		// Token: 0x170051F8 RID: 20984
		// (get) Token: 0x0600FD9E RID: 64926 RVA: 0x004108E8 File Offset: 0x0040EAE8
		// (set) Token: 0x0600FD9F RID: 64927 RVA: 0x0008848A File Offset: 0x0008668A
		public unsafe float SphereScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceFX.NativeFieldInfoPtr_SphereScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceFX.NativeFieldInfoPtr_SphereScale)) = value;
			}
		}

		// Token: 0x0400A4A4 RID: 42148
		private static readonly IntPtr NativeFieldInfoPtr_ResourceMeshFilter;

		// Token: 0x0400A4A5 RID: 42149
		private static readonly IntPtr NativeFieldInfoPtr_ParentTransform;

		// Token: 0x0400A4A6 RID: 42150
		private static readonly IntPtr NativeFieldInfoPtr_EffectLocalScale;

		// Token: 0x0400A4A7 RID: 42151
		private static readonly IntPtr NativeFieldInfoPtr_SpherePivotOffset;

		// Token: 0x0400A4A8 RID: 42152
		private static readonly IntPtr NativeFieldInfoPtr_SphereScale;

		// Token: 0x0400A4A9 RID: 42153
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
