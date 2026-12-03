using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000442 RID: 1090
	public class PuzzleSlotLockableMapData : Il2CppSystem.Object
	{
		// Token: 0x06005E94 RID: 24212 RVA: 0x0020B170 File Offset: 0x00209370
		// Note: this type is marked as 'beforefieldinit'.
		static PuzzleSlotLockableMapData()
		{
			Il2CppClassPointerStore<PuzzleSlotLockableMapData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "PuzzleSlotLockableMapData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PuzzleSlotLockableMapData>.NativeClassPtr);
			PuzzleSlotLockableMapData.NativeFieldInfoPtr_PuzzleSlots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PuzzleSlotLockableMapData>.NativeClassPtr, "PuzzleSlots");
			PuzzleSlotLockableMapData.NativeFieldInfoPtr__WorldPosition_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PuzzleSlotLockableMapData>.NativeClassPtr, "<WorldPosition>k__BackingField");
			PuzzleSlotLockableMapData.NativeFieldInfoPtr__MapMarkerIdentifier_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PuzzleSlotLockableMapData>.NativeClassPtr, "<MapMarkerIdentifier>k__BackingField");
			PuzzleSlotLockableMapData.NativeMethodInfoPtr_get_WorldPosition_Public_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleSlotLockableMapData>.NativeClassPtr, 100675523);
			PuzzleSlotLockableMapData.NativeMethodInfoPtr_set_WorldPosition_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleSlotLockableMapData>.NativeClassPtr, 100675524);
			PuzzleSlotLockableMapData.NativeMethodInfoPtr_get_MapMarkerIdentifier_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleSlotLockableMapData>.NativeClassPtr, 100675525);
			PuzzleSlotLockableMapData.NativeMethodInfoPtr_set_MapMarkerIdentifier_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleSlotLockableMapData>.NativeClassPtr, 100675526);
			PuzzleSlotLockableMapData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PuzzleSlotLockableMapData>.NativeClassPtr, 100675527);
		}

		// Token: 0x17001E5B RID: 7771
		// (get) Token: 0x06005E95 RID: 24213 RVA: 0x0020B240 File Offset: 0x00209440
		// (set) Token: 0x06005E96 RID: 24214 RVA: 0x0020B27C File Offset: 0x0020947C
		public unsafe virtual Vector3 WorldPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleSlotLockableMapData.NativeMethodInfoPtr_get_WorldPosition_Public_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleSlotLockableMapData.NativeMethodInfoPtr_set_WorldPosition_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001E5C RID: 7772
		// (get) Token: 0x06005E97 RID: 24215 RVA: 0x0020B2BC File Offset: 0x002094BC
		// (set) Token: 0x06005E98 RID: 24216 RVA: 0x0020B2F4 File Offset: 0x002094F4
		public unsafe virtual string MapMarkerIdentifier
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleSlotLockableMapData.NativeMethodInfoPtr_get_MapMarkerIdentifier_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleSlotLockableMapData.NativeMethodInfoPtr_set_MapMarkerIdentifier_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005E99 RID: 24217 RVA: 0x0020B338 File Offset: 0x00209538
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 140975, RefRangeEnd = 140976, XrefRangeStart = 140967, XrefRangeEnd = 140975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PuzzleSlotLockableMapData() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PuzzleSlotLockableMapData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PuzzleSlotLockableMapData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E9A RID: 24218 RVA: 0x00033797 File Offset: 0x00031997
		public PuzzleSlotLockableMapData(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E58 RID: 7768
		// (get) Token: 0x06005E9B RID: 24219 RVA: 0x0020B374 File Offset: 0x00209574
		// (set) Token: 0x06005E9C RID: 24220 RVA: 0x000337A0 File Offset: 0x000319A0
		public unsafe Il2CppReferenceArray<PuzzleSlotLockableMapData.PuzzleSlotData> PuzzleSlots
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleSlotLockableMapData.NativeFieldInfoPtr_PuzzleSlots);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PuzzleSlotLockableMapData.PuzzleSlotData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleSlotLockableMapData.NativeFieldInfoPtr_PuzzleSlots), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E59 RID: 7769
		// (get) Token: 0x06005E9D RID: 24221 RVA: 0x0020B3A4 File Offset: 0x002095A4
		// (set) Token: 0x06005E9E RID: 24222 RVA: 0x000337BF File Offset: 0x000319BF
		public unsafe Vector3 _WorldPosition_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleSlotLockableMapData.NativeFieldInfoPtr__WorldPosition_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleSlotLockableMapData.NativeFieldInfoPtr__WorldPosition_k__BackingField)) = value;
			}
		}

		// Token: 0x17001E5A RID: 7770
		// (get) Token: 0x06005E9F RID: 24223 RVA: 0x0020B3CC File Offset: 0x002095CC
		// (set) Token: 0x06005EA0 RID: 24224 RVA: 0x000337DA File Offset: 0x000319DA
		public unsafe string _MapMarkerIdentifier_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleSlotLockableMapData.NativeFieldInfoPtr__MapMarkerIdentifier_k__BackingField);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleSlotLockableMapData.NativeFieldInfoPtr__MapMarkerIdentifier_k__BackingField), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003DD9 RID: 15833
		private static readonly IntPtr NativeFieldInfoPtr_PuzzleSlots;

		// Token: 0x04003DDA RID: 15834
		private static readonly IntPtr NativeFieldInfoPtr__WorldPosition_k__BackingField;

		// Token: 0x04003DDB RID: 15835
		private static readonly IntPtr NativeFieldInfoPtr__MapMarkerIdentifier_k__BackingField;

		// Token: 0x04003DDC RID: 15836
		private static readonly IntPtr NativeMethodInfoPtr_get_WorldPosition_Public_Virtual_Final_New_get_Vector3_0;

		// Token: 0x04003DDD RID: 15837
		private static readonly IntPtr NativeMethodInfoPtr_set_WorldPosition_Public_set_Void_Vector3_0;

		// Token: 0x04003DDE RID: 15838
		private static readonly IntPtr NativeMethodInfoPtr_get_MapMarkerIdentifier_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04003DDF RID: 15839
		private static readonly IntPtr NativeMethodInfoPtr_set_MapMarkerIdentifier_Public_set_Void_String_0;

		// Token: 0x04003DE0 RID: 15840
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001362 RID: 4962
		public sealed class PuzzleSlotData : ValueType
		{
			// Token: 0x060164C8 RID: 91336 RVA: 0x005561F8 File Offset: 0x005543F8
			// Note: this type is marked as 'beforefieldinit'.
			static PuzzleSlotData()
			{
				Il2CppClassPointerStore<PuzzleSlotLockableMapData.PuzzleSlotData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PuzzleSlotLockableMapData>.NativeClassPtr, "PuzzleSlotData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PuzzleSlotLockableMapData.PuzzleSlotData>.NativeClassPtr);
				PuzzleSlotLockableMapData.PuzzleSlotData.NativeFieldInfoPtr_Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PuzzleSlotLockableMapData.PuzzleSlotData>.NativeClassPtr, "Id");
				PuzzleSlotLockableMapData.PuzzleSlotData.NativeFieldInfoPtr_IdentifiableTypeToCatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PuzzleSlotLockableMapData.PuzzleSlotData>.NativeClassPtr, "IdentifiableTypeToCatch");
				PuzzleSlotLockableMapData.PuzzleSlotData.NativeFieldInfoPtr_RequiredCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PuzzleSlotLockableMapData.PuzzleSlotData>.NativeClassPtr, "RequiredCount");
			}

			// Token: 0x060164C9 RID: 91337 RVA: 0x000BD7C8 File Offset: 0x000BB9C8
			public PuzzleSlotData(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060164CA RID: 91338 RVA: 0x000BD7D1 File Offset: 0x000BB9D1
			public PuzzleSlotData() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PuzzleSlotLockableMapData.PuzzleSlotData>.NativeClassPtr))
			{
			}

			// Token: 0x170073A1 RID: 29601
			// (get) Token: 0x060164CB RID: 91339 RVA: 0x00556260 File Offset: 0x00554460
			// (set) Token: 0x060164CC RID: 91340 RVA: 0x000BD7E3 File Offset: 0x000BB9E3
			public unsafe string Id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleSlotLockableMapData.PuzzleSlotData.NativeFieldInfoPtr_Id);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleSlotLockableMapData.PuzzleSlotData.NativeFieldInfoPtr_Id), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170073A2 RID: 29602
			// (get) Token: 0x060164CD RID: 91341 RVA: 0x00556288 File Offset: 0x00554488
			// (set) Token: 0x060164CE RID: 91342 RVA: 0x000BD802 File Offset: 0x000BBA02
			public unsafe IdentifiableType IdentifiableTypeToCatch
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleSlotLockableMapData.PuzzleSlotData.NativeFieldInfoPtr_IdentifiableTypeToCatch);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleSlotLockableMapData.PuzzleSlotData.NativeFieldInfoPtr_IdentifiableTypeToCatch), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073A3 RID: 29603
			// (get) Token: 0x060164CF RID: 91343 RVA: 0x005562B8 File Offset: 0x005544B8
			// (set) Token: 0x060164D0 RID: 91344 RVA: 0x000BD821 File Offset: 0x000BBA21
			public unsafe int RequiredCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleSlotLockableMapData.PuzzleSlotData.NativeFieldInfoPtr_RequiredCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PuzzleSlotLockableMapData.PuzzleSlotData.NativeFieldInfoPtr_RequiredCount)) = value;
				}
			}

			// Token: 0x0400E82D RID: 59437
			private static readonly IntPtr NativeFieldInfoPtr_Id;

			// Token: 0x0400E82E RID: 59438
			private static readonly IntPtr NativeFieldInfoPtr_IdentifiableTypeToCatch;

			// Token: 0x0400E82F RID: 59439
			private static readonly IntPtr NativeFieldInfoPtr_RequiredCount;
		}
	}
}
