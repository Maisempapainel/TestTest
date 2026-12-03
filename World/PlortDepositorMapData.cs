using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Map;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000441 RID: 1089
	public class PlortDepositorMapData : MapMarkerDataBase
	{
		// Token: 0x06005E8B RID: 24203 RVA: 0x0020AF8C File Offset: 0x0020918C
		// Note: this type is marked as 'beforefieldinit'.
		static PlortDepositorMapData()
		{
			Il2CppClassPointerStore<PlortDepositorMapData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "PlortDepositorMapData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlortDepositorMapData>.NativeClassPtr);
			PlortDepositorMapData.NativeFieldInfoPtr__identifiableType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositorMapData>.NativeClassPtr, "_identifiableType");
			PlortDepositorMapData.NativeFieldInfoPtr__amount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositorMapData>.NativeClassPtr, "_amount");
			PlortDepositorMapData.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositorMapData>.NativeClassPtr, 100675520);
			PlortDepositorMapData.NativeMethodInfoPtr_get_IdentifiableType_Public_get_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositorMapData>.NativeClassPtr, 100675521);
			PlortDepositorMapData.NativeMethodInfoPtr_get_AmountToCatch_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositorMapData>.NativeClassPtr, 100675522);
		}

		// Token: 0x06005E8C RID: 24204 RVA: 0x0020B020 File Offset: 0x00209220
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 140966, RefRangeEnd = 140967, XrefRangeStart = 140964, XrefRangeEnd = 140966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlortDepositorMapData(string identifier, Vector3 worldPosition, IdentifiableType identifiableType, int amount) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlortDepositorMapData>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(identifier);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identifiableType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref amount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositorMapData.NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001E56 RID: 7766
		// (get) Token: 0x06005E8D RID: 24205 RVA: 0x0020B09C File Offset: 0x0020929C
		public unsafe IdentifiableType IdentifiableType
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositorMapData.NativeMethodInfoPtr_get_IdentifiableType_Public_get_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
			}
		}

		// Token: 0x17001E57 RID: 7767
		// (get) Token: 0x06005E8E RID: 24206 RVA: 0x0020B0DC File Offset: 0x002092DC
		public unsafe int AmountToCatch
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 88436, RefRangeEnd = 88437, XrefRangeStart = 88436, XrefRangeEnd = 88437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositorMapData.NativeMethodInfoPtr_get_AmountToCatch_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005E8F RID: 24207 RVA: 0x00033754 File Offset: 0x00031954
		public PlortDepositorMapData(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E54 RID: 7764
		// (get) Token: 0x06005E90 RID: 24208 RVA: 0x0020B118 File Offset: 0x00209318
		// (set) Token: 0x06005E91 RID: 24209 RVA: 0x0003375D File Offset: 0x0003195D
		public unsafe IdentifiableType _identifiableType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositorMapData.NativeFieldInfoPtr__identifiableType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositorMapData.NativeFieldInfoPtr__identifiableType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E55 RID: 7765
		// (get) Token: 0x06005E92 RID: 24210 RVA: 0x0020B148 File Offset: 0x00209348
		// (set) Token: 0x06005E93 RID: 24211 RVA: 0x0003377C File Offset: 0x0003197C
		public unsafe int _amount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositorMapData.NativeFieldInfoPtr__amount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositorMapData.NativeFieldInfoPtr__amount)) = value;
			}
		}

		// Token: 0x04003DD4 RID: 15828
		private static readonly IntPtr NativeFieldInfoPtr__identifiableType;

		// Token: 0x04003DD5 RID: 15829
		private static readonly IntPtr NativeFieldInfoPtr__amount;

		// Token: 0x04003DD6 RID: 15830
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Vector3_IdentifiableType_Int32_0;

		// Token: 0x04003DD7 RID: 15831
		private static readonly IntPtr NativeMethodInfoPtr_get_IdentifiableType_Public_get_IdentifiableType_0;

		// Token: 0x04003DD8 RID: 15832
		private static readonly IntPtr NativeMethodInfoPtr_get_AmountToCatch_Public_get_Int32_0;
	}
}
