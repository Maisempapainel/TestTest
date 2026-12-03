using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C0F RID: 3087
	public class CatcherOrientation : Il2CppSystem.Object
	{
		// Token: 0x0600FC12 RID: 64530 RVA: 0x0040BCC0 File Offset: 0x00409EC0
		// Note: this type is marked as 'beforefieldinit'.
		static CatcherOrientation()
		{
			Il2CppClassPointerStore<CatcherOrientation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "CatcherOrientation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CatcherOrientation>.NativeClassPtr);
			CatcherOrientation.NativeFieldInfoPtr__orientation_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CatcherOrientation>.NativeClassPtr, "<orientation>k__BackingField");
			CatcherOrientation.NativeFieldInfoPtr_BLACKLIST = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CatcherOrientation>.NativeClassPtr, "BLACKLIST");
			CatcherOrientation.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CatcherOrientation>.NativeClassPtr, "source");
			CatcherOrientation.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CatcherOrientation>.NativeClassPtr, "index");
			CatcherOrientation.NativeFieldInfoPtr_CATCHER_ORIENTATIONS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CatcherOrientation>.NativeClassPtr, "CATCHER_ORIENTATIONS");
			CatcherOrientation.NativeMethodInfoPtr_get_orientation_Public_get_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CatcherOrientation>.NativeClassPtr, 100694231);
			CatcherOrientation.NativeMethodInfoPtr_set_orientation_Private_set_Void_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CatcherOrientation>.NativeClassPtr, 100694232);
			CatcherOrientation.NativeMethodInfoPtr_IsAvailable_Public_Static_Boolean_GameObject_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CatcherOrientation>.NativeClassPtr, 100694233);
			CatcherOrientation.NativeMethodInfoPtr__ctor_Public_Void_GameObject_Int32_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CatcherOrientation>.NativeClassPtr, 100694234);
			CatcherOrientation.NativeMethodInfoPtr__ctor_Public_Void_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CatcherOrientation>.NativeClassPtr, 100694235);
			CatcherOrientation.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CatcherOrientation>.NativeClassPtr, 100694236);
		}

		// Token: 0x17005161 RID: 20833
		// (get) Token: 0x0600FC13 RID: 64531 RVA: 0x0040BDCC File Offset: 0x00409FCC
		// (set) Token: 0x0600FC14 RID: 64532 RVA: 0x0040BE0C File Offset: 0x0040A00C
		public unsafe Orientation orientation
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CatcherOrientation.NativeMethodInfoPtr_get_orientation_Public_get_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Orientation>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CatcherOrientation.NativeMethodInfoPtr_set_orientation_Private_set_Void_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600FC15 RID: 64533 RVA: 0x0040BE50 File Offset: 0x0040A050
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319810, XrefRangeEnd = 319819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsAvailable(GameObject source, int index)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CatcherOrientation.NativeMethodInfoPtr_IsAvailable_Public_Static_Boolean_GameObject_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FC16 RID: 64534 RVA: 0x0040BEA0 File Offset: 0x0040A0A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 319855, RefRangeEnd = 319856, XrefRangeStart = 319819, XrefRangeEnd = 319855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CatcherOrientation(GameObject source, int index, Orientation orientation) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CatcherOrientation>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(orientation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CatcherOrientation.NativeMethodInfoPtr__ctor_Public_Void_GameObject_Int32_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC17 RID: 64535 RVA: 0x0040BF0C File Offset: 0x0040A10C
		[CallerCount(445)]
		[CachedScanResults(RefRangeStart = 39416, RefRangeEnd = 39861, XrefRangeStart = 39416, XrefRangeEnd = 39861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CatcherOrientation(Orientation orientation) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CatcherOrientation>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(orientation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CatcherOrientation.NativeMethodInfoPtr__ctor_Public_Void_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC18 RID: 64536 RVA: 0x0040BF58 File Offset: 0x0040A158
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 319893, RefRangeEnd = 319903, XrefRangeStart = 319856, XrefRangeEnd = 319893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CatcherOrientation.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC19 RID: 64537 RVA: 0x000876BB File Offset: 0x000858BB
		public CatcherOrientation(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700515C RID: 20828
		// (get) Token: 0x0600FC1A RID: 64538 RVA: 0x0040BF8C File Offset: 0x0040A18C
		// (set) Token: 0x0600FC1B RID: 64539 RVA: 0x000876C4 File Offset: 0x000858C4
		public unsafe Orientation _orientation_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CatcherOrientation.NativeFieldInfoPtr__orientation_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Orientation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CatcherOrientation.NativeFieldInfoPtr__orientation_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700515D RID: 20829
		// (get) Token: 0x0600FC1C RID: 64540 RVA: 0x0040BFBC File Offset: 0x0040A1BC
		// (set) Token: 0x0600FC1D RID: 64541 RVA: 0x000876E3 File Offset: 0x000858E3
		public unsafe static Dictionary<GameObject, HashSet<int>> BLACKLIST
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CatcherOrientation.NativeFieldInfoPtr_BLACKLIST, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<GameObject, HashSet<int>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CatcherOrientation.NativeFieldInfoPtr_BLACKLIST, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700515E RID: 20830
		// (get) Token: 0x0600FC1E RID: 64542 RVA: 0x0040BFE4 File Offset: 0x0040A1E4
		// (set) Token: 0x0600FC1F RID: 64543 RVA: 0x000876F5 File Offset: 0x000858F5
		public unsafe GameObject source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CatcherOrientation.NativeFieldInfoPtr_source);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CatcherOrientation.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700515F RID: 20831
		// (get) Token: 0x0600FC20 RID: 64544 RVA: 0x0040C014 File Offset: 0x0040A214
		// (set) Token: 0x0600FC21 RID: 64545 RVA: 0x00087714 File Offset: 0x00085914
		public Nullable<int> index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CatcherOrientation.NativeFieldInfoPtr_index);
				return new Nullable<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CatcherOrientation.NativeFieldInfoPtr_index), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17005160 RID: 20832
		// (get) Token: 0x0600FC22 RID: 64546 RVA: 0x0040C044 File Offset: 0x0040A244
		// (set) Token: 0x0600FC23 RID: 64547 RVA: 0x00087742 File Offset: 0x00085942
		public unsafe static Il2CppReferenceArray<Orientation> CATCHER_ORIENTATIONS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CatcherOrientation.NativeFieldInfoPtr_CATCHER_ORIENTATIONS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Orientation>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CatcherOrientation.NativeFieldInfoPtr_CATCHER_ORIENTATIONS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A3AD RID: 41901
		private static readonly IntPtr NativeFieldInfoPtr__orientation_k__BackingField;

		// Token: 0x0400A3AE RID: 41902
		private static readonly IntPtr NativeFieldInfoPtr_BLACKLIST;

		// Token: 0x0400A3AF RID: 41903
		private static readonly IntPtr NativeFieldInfoPtr_source;

		// Token: 0x0400A3B0 RID: 41904
		private static readonly IntPtr NativeFieldInfoPtr_index;

		// Token: 0x0400A3B1 RID: 41905
		private static readonly IntPtr NativeFieldInfoPtr_CATCHER_ORIENTATIONS;

		// Token: 0x0400A3B2 RID: 41906
		private static readonly IntPtr NativeMethodInfoPtr_get_orientation_Public_get_Orientation_0;

		// Token: 0x0400A3B3 RID: 41907
		private static readonly IntPtr NativeMethodInfoPtr_set_orientation_Private_set_Void_Orientation_0;

		// Token: 0x0400A3B4 RID: 41908
		private static readonly IntPtr NativeMethodInfoPtr_IsAvailable_Public_Static_Boolean_GameObject_Int32_0;

		// Token: 0x0400A3B5 RID: 41909
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GameObject_Int32_Orientation_0;

		// Token: 0x0400A3B6 RID: 41910
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Orientation_0;

		// Token: 0x0400A3B7 RID: 41911
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;
	}
}
