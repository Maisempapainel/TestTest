using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000244 RID: 580
	public class ResourceSpawnerDefinition : ScriptableObject
	{
		// Token: 0x06003695 RID: 13973 RVA: 0x00187798 File Offset: 0x00185998
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceSpawnerDefinition()
		{
			Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ResourceSpawnerDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr);
			ResourceSpawnerDefinition.NativeFieldInfoPtr__nameKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr, "_nameKey");
			ResourceSpawnerDefinition.NativeFieldInfoPtr__resources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr, "_resources");
			ResourceSpawnerDefinition.NativeFieldInfoPtr__minResources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr, "_minResources");
			ResourceSpawnerDefinition.NativeFieldInfoPtr__maxResources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr, "_maxResources");
			ResourceSpawnerDefinition.NativeFieldInfoPtr__persistenceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr, "_persistenceId");
			ResourceSpawnerDefinition.NativeMethodInfoPtr_get_Resources_Public_get_Il2CppReferenceArray_1_WeightedResourceEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr, 100669350);
			ResourceSpawnerDefinition.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr, 100669351);
			ResourceSpawnerDefinition.NativeMethodInfoPtr_GetResourcesToSpawn_Public_List_1_IdentifiableType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr, 100669352);
			ResourceSpawnerDefinition.NativeMethodInfoPtr_GetRandomResourceId_Private_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr, 100669353);
			ResourceSpawnerDefinition.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr, 100669354);
			ResourceSpawnerDefinition.NativeMethodInfoPtr__GetResourcesToSpawn_b__10_1_Private_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr, 100669355);
			ResourceSpawnerDefinition.NativeMethodInfoPtr__GetResourcesToSpawn_b__10_0_Private_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr, 100669356);
		}

		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x06003696 RID: 13974 RVA: 0x001878B8 File Offset: 0x00185AB8
		public unsafe Il2CppReferenceArray<ResourceSpawnerDefinition.WeightedResourceEntry> Resources
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceSpawnerDefinition.NativeMethodInfoPtr_get_Resources_Public_get_Il2CppReferenceArray_1_WeightedResourceEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ResourceSpawnerDefinition.WeightedResourceEntry>>(intPtr3) : null;
			}
		}

		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x06003697 RID: 13975 RVA: 0x001878F8 File Offset: 0x00185AF8
		public unsafe virtual string ReferenceId
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceSpawnerDefinition.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003698 RID: 13976 RVA: 0x00187930 File Offset: 0x00185B30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 91635, RefRangeEnd = 91637, XrefRangeStart = 91599, XrefRangeEnd = 91635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<IdentifiableType> GetResourcesToSpawn(bool forceMaxCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref forceMaxCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceSpawnerDefinition.NativeMethodInfoPtr_GetResourcesToSpawn_Public_List_1_IdentifiableType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr3) : null;
		}

		// Token: 0x06003699 RID: 13977 RVA: 0x0018797C File Offset: 0x00185B7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 91659, RefRangeEnd = 91661, XrefRangeStart = 91637, XrefRangeEnd = 91659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentifiableType GetRandomResourceId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceSpawnerDefinition.NativeMethodInfoPtr_GetRandomResourceId_Private_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
		}

		// Token: 0x0600369A RID: 13978 RVA: 0x001879BC File Offset: 0x00185BBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 91670, RefRangeEnd = 91672, XrefRangeStart = 91661, XrefRangeEnd = 91670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceSpawnerDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceSpawnerDefinition.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600369B RID: 13979 RVA: 0x001879F8 File Offset: 0x00185BF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91672, XrefRangeEnd = 91673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentifiableType _GetResourcesToSpawn_b__10_1(int idx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref idx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceSpawnerDefinition.NativeMethodInfoPtr__GetResourcesToSpawn_b__10_1_Private_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
		}

		// Token: 0x0600369C RID: 13980 RVA: 0x00187A44 File Offset: 0x00185C44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentifiableType _GetResourcesToSpawn_b__10_0(int idx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref idx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceSpawnerDefinition.NativeMethodInfoPtr__GetResourcesToSpawn_b__10_0_Private_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
		}

		// Token: 0x0600369D RID: 13981 RVA: 0x0001F2B2 File Offset: 0x0001D4B2
		public ResourceSpawnerDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x0600369E RID: 13982 RVA: 0x00187A90 File Offset: 0x00185C90
		// (set) Token: 0x0600369F RID: 13983 RVA: 0x0001F2BB File Offset: 0x0001D4BB
		public unsafe string _nameKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceSpawnerDefinition.NativeFieldInfoPtr__nameKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceSpawnerDefinition.NativeFieldInfoPtr__nameKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x060036A0 RID: 13984 RVA: 0x00187AB8 File Offset: 0x00185CB8
		// (set) Token: 0x060036A1 RID: 13985 RVA: 0x0001F2DA File Offset: 0x0001D4DA
		public unsafe Il2CppReferenceArray<ResourceSpawnerDefinition.WeightedResourceEntry> _resources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceSpawnerDefinition.NativeFieldInfoPtr__resources);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ResourceSpawnerDefinition.WeightedResourceEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceSpawnerDefinition.NativeFieldInfoPtr__resources), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x060036A2 RID: 13986 RVA: 0x00187AE8 File Offset: 0x00185CE8
		// (set) Token: 0x060036A3 RID: 13987 RVA: 0x0001F2F9 File Offset: 0x0001D4F9
		public unsafe int _minResources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceSpawnerDefinition.NativeFieldInfoPtr__minResources);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceSpawnerDefinition.NativeFieldInfoPtr__minResources)) = value;
			}
		}

		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x060036A4 RID: 13988 RVA: 0x00187B10 File Offset: 0x00185D10
		// (set) Token: 0x060036A5 RID: 13989 RVA: 0x0001F314 File Offset: 0x0001D514
		public unsafe int _maxResources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceSpawnerDefinition.NativeFieldInfoPtr__maxResources);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceSpawnerDefinition.NativeFieldInfoPtr__maxResources)) = value;
			}
		}

		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x060036A6 RID: 13990 RVA: 0x00187B38 File Offset: 0x00185D38
		// (set) Token: 0x060036A7 RID: 13991 RVA: 0x0001F32F File Offset: 0x0001D52F
		public unsafe string _persistenceId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceSpawnerDefinition.NativeFieldInfoPtr__persistenceId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceSpawnerDefinition.NativeFieldInfoPtr__persistenceId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04002239 RID: 8761
		private static readonly IntPtr NativeFieldInfoPtr__nameKey;

		// Token: 0x0400223A RID: 8762
		private static readonly IntPtr NativeFieldInfoPtr__resources;

		// Token: 0x0400223B RID: 8763
		private static readonly IntPtr NativeFieldInfoPtr__minResources;

		// Token: 0x0400223C RID: 8764
		private static readonly IntPtr NativeFieldInfoPtr__maxResources;

		// Token: 0x0400223D RID: 8765
		private static readonly IntPtr NativeFieldInfoPtr__persistenceId;

		// Token: 0x0400223E RID: 8766
		private static readonly IntPtr NativeMethodInfoPtr_get_Resources_Public_get_Il2CppReferenceArray_1_WeightedResourceEntry_0;

		// Token: 0x0400223F RID: 8767
		private static readonly IntPtr NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04002240 RID: 8768
		private static readonly IntPtr NativeMethodInfoPtr_GetResourcesToSpawn_Public_List_1_IdentifiableType_Boolean_0;

		// Token: 0x04002241 RID: 8769
		private static readonly IntPtr NativeMethodInfoPtr_GetRandomResourceId_Private_IdentifiableType_0;

		// Token: 0x04002242 RID: 8770
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04002243 RID: 8771
		private static readonly IntPtr NativeMethodInfoPtr__GetResourcesToSpawn_b__10_1_Private_IdentifiableType_Int32_0;

		// Token: 0x04002244 RID: 8772
		private static readonly IntPtr NativeMethodInfoPtr__GetResourcesToSpawn_b__10_0_Private_IdentifiableType_Int32_0;

		// Token: 0x020010A7 RID: 4263
		[Serializable]
		public class WeightedResourceEntry : Il2CppSystem.Object
		{
			// Token: 0x06014B56 RID: 84822 RVA: 0x005068FC File Offset: 0x00504AFC
			// Note: this type is marked as 'beforefieldinit'.
			static WeightedResourceEntry()
			{
				Il2CppClassPointerStore<ResourceSpawnerDefinition.WeightedResourceEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr, "WeightedResourceEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceSpawnerDefinition.WeightedResourceEntry>.NativeClassPtr);
				ResourceSpawnerDefinition.WeightedResourceEntry.NativeFieldInfoPtr_ResourceIdentifiableType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceSpawnerDefinition.WeightedResourceEntry>.NativeClassPtr, "ResourceIdentifiableType");
				ResourceSpawnerDefinition.WeightedResourceEntry.NativeFieldInfoPtr_Weight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceSpawnerDefinition.WeightedResourceEntry>.NativeClassPtr, "Weight");
				ResourceSpawnerDefinition.WeightedResourceEntry.NativeFieldInfoPtr_MinimumAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceSpawnerDefinition.WeightedResourceEntry>.NativeClassPtr, "MinimumAmount");
				ResourceSpawnerDefinition.WeightedResourceEntry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceSpawnerDefinition.WeightedResourceEntry>.NativeClassPtr, 100669357);
			}

			// Token: 0x06014B57 RID: 84823 RVA: 0x00506978 File Offset: 0x00504B78
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WeightedResourceEntry() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceSpawnerDefinition.WeightedResourceEntry>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceSpawnerDefinition.WeightedResourceEntry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014B58 RID: 84824 RVA: 0x000B1A0C File Offset: 0x000AFC0C
			public WeightedResourceEntry(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006A99 RID: 27289
			// (get) Token: 0x06014B59 RID: 84825 RVA: 0x005069B4 File Offset: 0x00504BB4
			// (set) Token: 0x06014B5A RID: 84826 RVA: 0x000B1A15 File Offset: 0x000AFC15
			public unsafe IdentifiableType ResourceIdentifiableType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceSpawnerDefinition.WeightedResourceEntry.NativeFieldInfoPtr_ResourceIdentifiableType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceSpawnerDefinition.WeightedResourceEntry.NativeFieldInfoPtr_ResourceIdentifiableType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006A9A RID: 27290
			// (get) Token: 0x06014B5B RID: 84827 RVA: 0x005069E4 File Offset: 0x00504BE4
			// (set) Token: 0x06014B5C RID: 84828 RVA: 0x000B1A34 File Offset: 0x000AFC34
			public unsafe float Weight
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceSpawnerDefinition.WeightedResourceEntry.NativeFieldInfoPtr_Weight);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceSpawnerDefinition.WeightedResourceEntry.NativeFieldInfoPtr_Weight)) = value;
				}
			}

			// Token: 0x17006A9B RID: 27291
			// (get) Token: 0x06014B5D RID: 84829 RVA: 0x00506A0C File Offset: 0x00504C0C
			// (set) Token: 0x06014B5E RID: 84830 RVA: 0x000B1A4F File Offset: 0x000AFC4F
			public unsafe int MinimumAmount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceSpawnerDefinition.WeightedResourceEntry.NativeFieldInfoPtr_MinimumAmount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceSpawnerDefinition.WeightedResourceEntry.NativeFieldInfoPtr_MinimumAmount)) = value;
				}
			}

			// Token: 0x0400D618 RID: 54808
			private static readonly IntPtr NativeFieldInfoPtr_ResourceIdentifiableType;

			// Token: 0x0400D619 RID: 54809
			private static readonly IntPtr NativeFieldInfoPtr_Weight;

			// Token: 0x0400D61A RID: 54810
			private static readonly IntPtr NativeFieldInfoPtr_MinimumAmount;

			// Token: 0x0400D61B RID: 54811
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020010A8 RID: 4264
		[ObfuscatedName("ResourceSpawnerDefinition+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06014B5F RID: 84831 RVA: 0x00506A34 File Offset: 0x00504C34
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ResourceSpawnerDefinition.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceSpawnerDefinition>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceSpawnerDefinition.__c>.NativeClassPtr);
				ResourceSpawnerDefinition.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceSpawnerDefinition.__c>.NativeClassPtr, "<>9");
				ResourceSpawnerDefinition.__c.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceSpawnerDefinition.__c>.NativeClassPtr, "<>9__11_0");
				ResourceSpawnerDefinition.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceSpawnerDefinition.__c>.NativeClassPtr, 100669359);
				ResourceSpawnerDefinition.__c.NativeMethodInfoPtr__GetRandomResourceId_b__11_0_Internal_Single_WeightedResourceEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceSpawnerDefinition.__c>.NativeClassPtr, 100669360);
			}

			// Token: 0x06014B60 RID: 84832 RVA: 0x00506AB0 File Offset: 0x00504CB0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceSpawnerDefinition.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceSpawnerDefinition.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014B61 RID: 84833 RVA: 0x00506AEC File Offset: 0x00504CEC
			[CallerCount(0)]
			public unsafe float _GetRandomResourceId_b__11_0(ResourceSpawnerDefinition.WeightedResourceEntry resourceEntry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(resourceEntry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceSpawnerDefinition.__c.NativeMethodInfoPtr__GetRandomResourceId_b__11_0_Internal_Single_WeightedResourceEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06014B62 RID: 84834 RVA: 0x000B1A6A File Offset: 0x000AFC6A
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006A9C RID: 27292
			// (get) Token: 0x06014B63 RID: 84835 RVA: 0x00506B3C File Offset: 0x00504D3C
			// (set) Token: 0x06014B64 RID: 84836 RVA: 0x000B1A73 File Offset: 0x000AFC73
			public unsafe static ResourceSpawnerDefinition.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResourceSpawnerDefinition.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceSpawnerDefinition.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResourceSpawnerDefinition.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006A9D RID: 27293
			// (get) Token: 0x06014B65 RID: 84837 RVA: 0x00506B64 File Offset: 0x00504D64
			// (set) Token: 0x06014B66 RID: 84838 RVA: 0x000B1A85 File Offset: 0x000AFC85
			public unsafe static Func<ResourceSpawnerDefinition.WeightedResourceEntry, float> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResourceSpawnerDefinition.__c.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ResourceSpawnerDefinition.WeightedResourceEntry, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResourceSpawnerDefinition.__c.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400D61C RID: 54812
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400D61D RID: 54813
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x0400D61E RID: 54814
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400D61F RID: 54815
			private static readonly IntPtr NativeMethodInfoPtr__GetRandomResourceId_b__11_0_Internal_Single_WeightedResourceEntry_0;
		}
	}
}
