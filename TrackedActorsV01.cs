using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AEE RID: 2798
	public class TrackedActorsV01 : PersistedDataSet
	{
		// Token: 0x0600E624 RID: 58916 RVA: 0x003C5168 File Offset: 0x003C3368
		// Note: this type is marked as 'beforefieldinit'.
		static TrackedActorsV01()
		{
			Il2CppClassPointerStore<TrackedActorsV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "TrackedActorsV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrackedActorsV01>.NativeClassPtr);
			TrackedActorsV01.NativeFieldInfoPtr_TrackedActorIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackedActorsV01>.NativeClassPtr, "TrackedActorIds");
			TrackedActorsV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackedActorsV01>.NativeClassPtr, 100690957);
			TrackedActorsV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackedActorsV01>.NativeClassPtr, 100690958);
			TrackedActorsV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackedActorsV01>.NativeClassPtr, 100690959);
			TrackedActorsV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackedActorsV01>.NativeClassPtr, 100690960);
			TrackedActorsV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_TrackedActorsV01_TrackedActorsV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackedActorsV01>.NativeClassPtr, 100690961);
			TrackedActorsV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackedActorsV01>.NativeClassPtr, 100690962);
		}

		// Token: 0x170049AC RID: 18860
		// (get) Token: 0x0600E625 RID: 58917 RVA: 0x003C5224 File Offset: 0x003C3424
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288181, XrefRangeEnd = 288183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackedActorsV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170049AD RID: 18861
		// (get) Token: 0x0600E626 RID: 58918 RVA: 0x003C5268 File Offset: 0x003C3468
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackedActorsV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E627 RID: 58919 RVA: 0x003C52B0 File Offset: 0x003C34B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288183, XrefRangeEnd = 288209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackedActorsV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E628 RID: 58920 RVA: 0x003C5300 File Offset: 0x003C3500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288209, XrefRangeEnd = 288233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackedActorsV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E629 RID: 58921 RVA: 0x003C5350 File Offset: 0x003C3550
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 288244, RefRangeEnd = 288245, XrefRangeStart = 288233, XrefRangeEnd = 288244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(TrackedActorsV01 expected, TrackedActorsV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackedActorsV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_TrackedActorsV01_TrackedActorsV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E62A RID: 58922 RVA: 0x003C5398 File Offset: 0x003C3598
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 288253, RefRangeEnd = 288256, XrefRangeStart = 288245, XrefRangeEnd = 288253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrackedActorsV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TrackedActorsV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackedActorsV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E62B RID: 58923 RVA: 0x0007BB03 File Offset: 0x00079D03
		public TrackedActorsV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049AB RID: 18859
		// (get) Token: 0x0600E62C RID: 58924 RVA: 0x003C53D4 File Offset: 0x003C35D4
		// (set) Token: 0x0600E62D RID: 58925 RVA: 0x0007BB0C File Offset: 0x00079D0C
		public unsafe HashSet<long> TrackedActorIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackedActorsV01.NativeFieldInfoPtr_TrackedActorIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<long>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackedActorsV01.NativeFieldInfoPtr_TrackedActorIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400958A RID: 38282
		private static readonly IntPtr NativeFieldInfoPtr_TrackedActorIds;

		// Token: 0x0400958B RID: 38283
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400958C RID: 38284
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400958D RID: 38285
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400958E RID: 38286
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400958F RID: 38287
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_TrackedActorsV01_TrackedActorsV01_0;

		// Token: 0x04009590 RID: 38288
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020016FB RID: 5883
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.TrackedActorsV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018505 RID: 99589 RVA: 0x005B6528 File Offset: 0x005B4728
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<TrackedActorsV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TrackedActorsV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrackedActorsV01.__c>.NativeClassPtr);
				TrackedActorsV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackedActorsV01.__c>.NativeClassPtr, "<>9");
				TrackedActorsV01.__c.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackedActorsV01.__c>.NativeClassPtr, "<>9__5_0");
				TrackedActorsV01.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackedActorsV01.__c>.NativeClassPtr, "<>9__6_0");
				TrackedActorsV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackedActorsV01.__c>.NativeClassPtr, 100690964);
				TrackedActorsV01.__c.NativeMethodInfoPtr__LoadData_b__5_0_Internal_Int64_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackedActorsV01.__c>.NativeClassPtr, 100690965);
				TrackedActorsV01.__c.NativeMethodInfoPtr__WriteData_b__6_0_Internal_Double_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackedActorsV01.__c>.NativeClassPtr, 100690966);
			}

			// Token: 0x06018506 RID: 99590 RVA: 0x005B65CC File Offset: 0x005B47CC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TrackedActorsV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackedActorsV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018507 RID: 99591 RVA: 0x005B6608 File Offset: 0x005B4808
			[CallerCount(0)]
			public unsafe long _LoadData_b__5_0(double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackedActorsV01.__c.NativeMethodInfoPtr__LoadData_b__5_0_Internal_Int64_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018508 RID: 99592 RVA: 0x005B6654 File Offset: 0x005B4854
			[CallerCount(0)]
			public unsafe double _WriteData_b__6_0(long val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackedActorsV01.__c.NativeMethodInfoPtr__WriteData_b__6_0_Internal_Double_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018509 RID: 99593 RVA: 0x000CCDDA File Offset: 0x000CAFDA
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C80 RID: 31872
			// (get) Token: 0x0601850A RID: 99594 RVA: 0x005B66A0 File Offset: 0x005B48A0
			// (set) Token: 0x0601850B RID: 99595 RVA: 0x000CCDE3 File Offset: 0x000CAFE3
			public unsafe static TrackedActorsV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TrackedActorsV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TrackedActorsV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TrackedActorsV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C81 RID: 31873
			// (get) Token: 0x0601850C RID: 99596 RVA: 0x005B66C8 File Offset: 0x005B48C8
			// (set) Token: 0x0601850D RID: 99597 RVA: 0x000CCDF5 File Offset: 0x000CAFF5
			public unsafe static Func<double, long> __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TrackedActorsV01.__c.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<double, long>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TrackedActorsV01.__c.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C82 RID: 31874
			// (get) Token: 0x0601850E RID: 99598 RVA: 0x005B66F0 File Offset: 0x005B48F0
			// (set) Token: 0x0601850F RID: 99599 RVA: 0x000CCE07 File Offset: 0x000CB007
			public unsafe static Func<long, double> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TrackedActorsV01.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<long, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TrackedActorsV01.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FB8C RID: 64396
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FB8D RID: 64397
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x0400FB8E RID: 64398
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x0400FB8F RID: 64399
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FB90 RID: 64400
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__5_0_Internal_Int64_Double_0;

			// Token: 0x0400FB91 RID: 64401
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__6_0_Internal_Double_Int64_0;
		}
	}
}
