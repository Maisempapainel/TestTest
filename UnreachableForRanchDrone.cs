using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C43 RID: 3139
	public class UnreachableForRanchDrone : MonoBehaviour
	{
		// Token: 0x06010214 RID: 66068 RVA: 0x00420B24 File Offset: 0x0041ED24
		// Note: this type is marked as 'beforefieldinit'.
		static UnreachableForRanchDrone()
		{
			Il2CppClassPointerStore<UnreachableForRanchDrone>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "UnreachableForRanchDrone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnreachableForRanchDrone>.NativeClassPtr);
			UnreachableForRanchDrone.NativeFieldInfoPtr_MIN_DISTANCE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnreachableForRanchDrone>.NativeClassPtr, "MIN_DISTANCE");
			UnreachableForRanchDrone.NativeFieldInfoPtr_MIN_DISTANCE_SQR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnreachableForRanchDrone>.NativeClassPtr, "MIN_DISTANCE_SQR");
			UnreachableForRanchDrone.NativeFieldInfoPtr__startPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnreachableForRanchDrone>.NativeClassPtr, "_startPosition");
			UnreachableForRanchDrone.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnreachableForRanchDrone>.NativeClassPtr, 100695086);
			UnreachableForRanchDrone.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnreachableForRanchDrone>.NativeClassPtr, 100695087);
			UnreachableForRanchDrone.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnreachableForRanchDrone>.NativeClassPtr, 100695088);
			UnreachableForRanchDrone.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnreachableForRanchDrone>.NativeClassPtr, 100695089);
		}

		// Token: 0x06010215 RID: 66069 RVA: 0x00420BE0 File Offset: 0x0041EDE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325683, XrefRangeEnd = 325694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnreachableForRanchDrone.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010216 RID: 66070 RVA: 0x00420C14 File Offset: 0x0041EE14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325694, XrefRangeEnd = 325703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnreachableForRanchDrone.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010217 RID: 66071 RVA: 0x00420C48 File Offset: 0x0041EE48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325703, XrefRangeEnd = 325711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnreachableForRanchDrone.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010218 RID: 66072 RVA: 0x00420C7C File Offset: 0x0041EE7C
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnreachableForRanchDrone() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnreachableForRanchDrone>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnreachableForRanchDrone.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010219 RID: 66073 RVA: 0x0008A99B File Offset: 0x00088B9B
		public UnreachableForRanchDrone(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005378 RID: 21368
		// (get) Token: 0x0601021A RID: 66074 RVA: 0x00420CB8 File Offset: 0x0041EEB8
		// (set) Token: 0x0601021B RID: 66075 RVA: 0x0008A9A4 File Offset: 0x00088BA4
		public unsafe static float MIN_DISTANCE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(UnreachableForRanchDrone.NativeFieldInfoPtr_MIN_DISTANCE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnreachableForRanchDrone.NativeFieldInfoPtr_MIN_DISTANCE, (void*)(&value));
			}
		}

		// Token: 0x17005379 RID: 21369
		// (get) Token: 0x0601021C RID: 66076 RVA: 0x00420CD4 File Offset: 0x0041EED4
		// (set) Token: 0x0601021D RID: 66077 RVA: 0x0008A9B2 File Offset: 0x00088BB2
		public unsafe static float MIN_DISTANCE_SQR
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(UnreachableForRanchDrone.NativeFieldInfoPtr_MIN_DISTANCE_SQR, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnreachableForRanchDrone.NativeFieldInfoPtr_MIN_DISTANCE_SQR, (void*)(&value));
			}
		}

		// Token: 0x1700537A RID: 21370
		// (get) Token: 0x0601021E RID: 66078 RVA: 0x00420CF0 File Offset: 0x0041EEF0
		// (set) Token: 0x0601021F RID: 66079 RVA: 0x0008A9C0 File Offset: 0x00088BC0
		public unsafe Vector3 _startPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnreachableForRanchDrone.NativeFieldInfoPtr__startPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnreachableForRanchDrone.NativeFieldInfoPtr__startPosition)) = value;
			}
		}

		// Token: 0x0400A790 RID: 42896
		private static readonly IntPtr NativeFieldInfoPtr_MIN_DISTANCE;

		// Token: 0x0400A791 RID: 42897
		private static readonly IntPtr NativeFieldInfoPtr_MIN_DISTANCE_SQR;

		// Token: 0x0400A792 RID: 42898
		private static readonly IntPtr NativeFieldInfoPtr__startPosition;

		// Token: 0x0400A793 RID: 42899
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x0400A794 RID: 42900
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x0400A795 RID: 42901
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

		// Token: 0x0400A796 RID: 42902
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
