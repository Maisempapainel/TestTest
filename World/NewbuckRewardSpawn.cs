using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200043F RID: 1087
	public class NewbuckRewardSpawn : ScriptableObject
	{
		// Token: 0x06005E59 RID: 24153 RVA: 0x0020A7BC File Offset: 0x002089BC
		// Note: this type is marked as 'beforefieldinit'.
		static NewbuckRewardSpawn()
		{
			Il2CppClassPointerStore<NewbuckRewardSpawn>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "NewbuckRewardSpawn");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NewbuckRewardSpawn>.NativeClassPtr);
			NewbuckRewardSpawn.NativeFieldInfoPtr__minAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NewbuckRewardSpawn>.NativeClassPtr, "_minAmount");
			NewbuckRewardSpawn.NativeFieldInfoPtr__maxAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NewbuckRewardSpawn>.NativeClassPtr, "_maxAmount");
			NewbuckRewardSpawn.NativeFieldInfoPtr__spawnFx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NewbuckRewardSpawn>.NativeClassPtr, "_spawnFx");
			NewbuckRewardSpawn.NativeMethodInfoPtr_GetAmount_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewbuckRewardSpawn>.NativeClassPtr, 100675506);
			NewbuckRewardSpawn.NativeMethodInfoPtr_SpawnRewardFrom_Public_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewbuckRewardSpawn>.NativeClassPtr, 100675507);
			NewbuckRewardSpawn.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewbuckRewardSpawn>.NativeClassPtr, 100675508);
		}

		// Token: 0x06005E5A RID: 24154 RVA: 0x0020A864 File Offset: 0x00208A64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140775, XrefRangeEnd = 140786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetAmount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewbuckRewardSpawn.NativeMethodInfoPtr_GetAmount_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005E5B RID: 24155 RVA: 0x0020A8A0 File Offset: 0x00208AA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 140821, RefRangeEnd = 140823, XrefRangeStart = 140786, XrefRangeEnd = 140821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpawnRewardFrom(Transform transform)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewbuckRewardSpawn.NativeMethodInfoPtr_SpawnRewardFrom_Public_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E5C RID: 24156 RVA: 0x0020A8E4 File Offset: 0x00208AE4
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NewbuckRewardSpawn() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NewbuckRewardSpawn>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewbuckRewardSpawn.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E5D RID: 24157 RVA: 0x00033572 File Offset: 0x00031772
		public NewbuckRewardSpawn(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E42 RID: 7746
		// (get) Token: 0x06005E5E RID: 24158 RVA: 0x0020A920 File Offset: 0x00208B20
		// (set) Token: 0x06005E5F RID: 24159 RVA: 0x0003357B File Offset: 0x0003177B
		public unsafe ScriptedInt _minAmount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewbuckRewardSpawn.NativeFieldInfoPtr__minAmount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedInt>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewbuckRewardSpawn.NativeFieldInfoPtr__minAmount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E43 RID: 7747
		// (get) Token: 0x06005E60 RID: 24160 RVA: 0x0020A950 File Offset: 0x00208B50
		// (set) Token: 0x06005E61 RID: 24161 RVA: 0x0003359A File Offset: 0x0003179A
		public unsafe ScriptedInt _maxAmount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewbuckRewardSpawn.NativeFieldInfoPtr__maxAmount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedInt>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewbuckRewardSpawn.NativeFieldInfoPtr__maxAmount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E44 RID: 7748
		// (get) Token: 0x06005E62 RID: 24162 RVA: 0x0020A980 File Offset: 0x00208B80
		// (set) Token: 0x06005E63 RID: 24163 RVA: 0x000335B9 File Offset: 0x000317B9
		public unsafe GameObject _spawnFx
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewbuckRewardSpawn.NativeFieldInfoPtr__spawnFx);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewbuckRewardSpawn.NativeFieldInfoPtr__spawnFx), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003DB8 RID: 15800
		private static readonly IntPtr NativeFieldInfoPtr__minAmount;

		// Token: 0x04003DB9 RID: 15801
		private static readonly IntPtr NativeFieldInfoPtr__maxAmount;

		// Token: 0x04003DBA RID: 15802
		private static readonly IntPtr NativeFieldInfoPtr__spawnFx;

		// Token: 0x04003DBB RID: 15803
		private static readonly IntPtr NativeMethodInfoPtr_GetAmount_Private_Int32_0;

		// Token: 0x04003DBC RID: 15804
		private static readonly IntPtr NativeMethodInfoPtr_SpawnRewardFrom_Public_Void_Transform_0;

		// Token: 0x04003DBD RID: 15805
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
