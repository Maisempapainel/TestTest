using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000451 RID: 1105
	public class VineBulbBreakOnImpact : RegisteredActorBehaviour
	{
		// Token: 0x06005FD1 RID: 24529 RVA: 0x0020EB74 File Offset: 0x0020CD74
		// Note: this type is marked as 'beforefieldinit'.
		static VineBulbBreakOnImpact()
		{
			Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "VineBulbBreakOnImpact");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr);
			VineBulbBreakOnImpact.NativeFieldInfoPtr_COLLISION_THRESHOLD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, "COLLISION_THRESHOLD");
			VineBulbBreakOnImpact.NativeFieldInfoPtr__spawnOptionConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, "_spawnOptionConfig");
			VineBulbBreakOnImpact.NativeFieldInfoPtr__spawnRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, "_spawnRadius");
			VineBulbBreakOnImpact.NativeFieldInfoPtr_ExpireDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, "ExpireDuration");
			VineBulbBreakOnImpact.NativeFieldInfoPtr__expireVFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, "_expireVFX");
			VineBulbBreakOnImpact.NativeFieldInfoPtr__breakFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, "_breakFX");
			VineBulbBreakOnImpact.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, "_timeDir");
			VineBulbBreakOnImpact.NativeFieldInfoPtr__body = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, "_body");
			VineBulbBreakOnImpact.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, "_model");
			VineBulbBreakOnImpact.NativeFieldInfoPtr__breaking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, "_breaking");
			VineBulbBreakOnImpact.NativeFieldInfoPtr__collisionEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, "_collisionEnabled");
			VineBulbBreakOnImpact.NativeFieldInfoPtr_OnExpire = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, "OnExpire");
			VineBulbBreakOnImpact.NativeMethodInfoPtr_add_OnExpire_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, 100675669);
			VineBulbBreakOnImpact.NativeMethodInfoPtr_remove_OnExpire_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, 100675670);
			VineBulbBreakOnImpact.NativeMethodInfoPtr_get_CollisionEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, 100675671);
			VineBulbBreakOnImpact.NativeMethodInfoPtr_set_CollisionEnabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, 100675672);
			VineBulbBreakOnImpact.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, 100675673);
			VineBulbBreakOnImpact.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_ActorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, 100675674);
			VineBulbBreakOnImpact.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ActorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, 100675675);
			VineBulbBreakOnImpact.NativeMethodInfoPtr_GetExpirationProgress_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, 100675676);
			VineBulbBreakOnImpact.NativeMethodInfoPtr_RegistryUpdate_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, 100675677);
			VineBulbBreakOnImpact.NativeMethodInfoPtr_OnCollisionEnter_Public_Void_Collision_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, 100675678);
			VineBulbBreakOnImpact.NativeMethodInfoPtr_BreakOpen_Private_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, 100675679);
			VineBulbBreakOnImpact.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, 100675680);
		}

		// Token: 0x06005FD2 RID: 24530 RVA: 0x0020ED84 File Offset: 0x0020CF84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 141838, RefRangeEnd = 141839, XrefRangeStart = 141834, XrefRangeEnd = 141838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnExpire(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBulbBreakOnImpact.NativeMethodInfoPtr_add_OnExpire_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FD3 RID: 24531 RVA: 0x0020EDC8 File Offset: 0x0020CFC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141839, XrefRangeEnd = 141843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnExpire(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBulbBreakOnImpact.NativeMethodInfoPtr_remove_OnExpire_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001ECA RID: 7882
		// (get) Token: 0x06005FD4 RID: 24532 RVA: 0x0020EE0C File Offset: 0x0020D00C
		// (set) Token: 0x06005FD5 RID: 24533 RVA: 0x0020EE48 File Offset: 0x0020D048
		public unsafe bool CollisionEnabled
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBulbBreakOnImpact.NativeMethodInfoPtr_get_CollisionEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBulbBreakOnImpact.NativeMethodInfoPtr_set_CollisionEnabled_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005FD6 RID: 24534 RVA: 0x0020EE88 File Offset: 0x0020D088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141843, XrefRangeEnd = 141855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBulbBreakOnImpact.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FD7 RID: 24535 RVA: 0x0020EEBC File Offset: 0x0020D0BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141855, XrefRangeEnd = 141858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(ActorModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBulbBreakOnImpact.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_ActorModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FD8 RID: 24536 RVA: 0x0020EF00 File Offset: 0x0020D100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141858, XrefRangeEnd = 141865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(ActorModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBulbBreakOnImpact.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ActorModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FD9 RID: 24537 RVA: 0x0020EF44 File Offset: 0x0020D144
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 141865, RefRangeEnd = 141867, XrefRangeStart = 141865, XrefRangeEnd = 141865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetExpirationProgress()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBulbBreakOnImpact.NativeMethodInfoPtr_GetExpirationProgress_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005FDA RID: 24538 RVA: 0x0020EF80 File Offset: 0x0020D180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141867, XrefRangeEnd = 141886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegistryUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBulbBreakOnImpact.NativeMethodInfoPtr_RegistryUpdate_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FDB RID: 24539 RVA: 0x0020EFB4 File Offset: 0x0020D1B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141886, XrefRangeEnd = 141894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCollisionEnter(Collision col)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(col);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBulbBreakOnImpact.NativeMethodInfoPtr_OnCollisionEnter_Public_Void_Collision_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FDC RID: 24540 RVA: 0x0020EFF8 File Offset: 0x0020D1F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 141974, RefRangeEnd = 141975, XrefRangeStart = 141894, XrefRangeEnd = 141974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BreakOpen(GameObject breakVFX)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(breakVFX);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBulbBreakOnImpact.NativeMethodInfoPtr_BreakOpen_Private_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FDD RID: 24541 RVA: 0x0020F03C File Offset: 0x0020D23C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141975, XrefRangeEnd = 141992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VineBulbBreakOnImpact() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBulbBreakOnImpact.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005FDE RID: 24542 RVA: 0x000343A5 File Offset: 0x000325A5
		public VineBulbBreakOnImpact(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001EBE RID: 7870
		// (get) Token: 0x06005FDF RID: 24543 RVA: 0x0020F078 File Offset: 0x0020D278
		// (set) Token: 0x06005FE0 RID: 24544 RVA: 0x000343AE File Offset: 0x000325AE
		public unsafe static float COLLISION_THRESHOLD
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(VineBulbBreakOnImpact.NativeFieldInfoPtr_COLLISION_THRESHOLD, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VineBulbBreakOnImpact.NativeFieldInfoPtr_COLLISION_THRESHOLD, (void*)(&value));
			}
		}

		// Token: 0x17001EBF RID: 7871
		// (get) Token: 0x06005FE1 RID: 24545 RVA: 0x0020F094 File Offset: 0x0020D294
		// (set) Token: 0x06005FE2 RID: 24546 RVA: 0x000343BC File Offset: 0x000325BC
		public unsafe SpawnOptionConfig _spawnOptionConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__spawnOptionConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpawnOptionConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__spawnOptionConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EC0 RID: 7872
		// (get) Token: 0x06005FE3 RID: 24547 RVA: 0x0020F0C4 File Offset: 0x0020D2C4
		// (set) Token: 0x06005FE4 RID: 24548 RVA: 0x000343DB File Offset: 0x000325DB
		public unsafe float _spawnRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__spawnRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__spawnRadius)) = value;
			}
		}

		// Token: 0x17001EC1 RID: 7873
		// (get) Token: 0x06005FE5 RID: 24549 RVA: 0x0020F0EC File Offset: 0x0020D2EC
		// (set) Token: 0x06005FE6 RID: 24550 RVA: 0x000343F6 File Offset: 0x000325F6
		public unsafe double ExpireDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr_ExpireDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr_ExpireDuration)) = value;
			}
		}

		// Token: 0x17001EC2 RID: 7874
		// (get) Token: 0x06005FE7 RID: 24551 RVA: 0x0020F114 File Offset: 0x0020D314
		// (set) Token: 0x06005FE8 RID: 24552 RVA: 0x00034411 File Offset: 0x00032611
		public unsafe GameObject _expireVFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__expireVFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__expireVFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EC3 RID: 7875
		// (get) Token: 0x06005FE9 RID: 24553 RVA: 0x0020F144 File Offset: 0x0020D344
		// (set) Token: 0x06005FEA RID: 24554 RVA: 0x00034430 File Offset: 0x00032630
		public unsafe GameObject _breakFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__breakFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__breakFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EC4 RID: 7876
		// (get) Token: 0x06005FEB RID: 24555 RVA: 0x0020F174 File Offset: 0x0020D374
		// (set) Token: 0x06005FEC RID: 24556 RVA: 0x0003444F File Offset: 0x0003264F
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EC5 RID: 7877
		// (get) Token: 0x06005FED RID: 24557 RVA: 0x0020F1A4 File Offset: 0x0020D3A4
		// (set) Token: 0x06005FEE RID: 24558 RVA: 0x0003446E File Offset: 0x0003266E
		public unsafe Rigidbody _body
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__body);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Rigidbody>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__body), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EC6 RID: 7878
		// (get) Token: 0x06005FEF RID: 24559 RVA: 0x0020F1D4 File Offset: 0x0020D3D4
		// (set) Token: 0x06005FF0 RID: 24560 RVA: 0x0003448D File Offset: 0x0003268D
		public unsafe VineBulbModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VineBulbModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EC7 RID: 7879
		// (get) Token: 0x06005FF1 RID: 24561 RVA: 0x0020F204 File Offset: 0x0020D404
		// (set) Token: 0x06005FF2 RID: 24562 RVA: 0x000344AC File Offset: 0x000326AC
		public unsafe bool _breaking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__breaking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__breaking)) = value;
			}
		}

		// Token: 0x17001EC8 RID: 7880
		// (get) Token: 0x06005FF3 RID: 24563 RVA: 0x0020F22C File Offset: 0x0020D42C
		// (set) Token: 0x06005FF4 RID: 24564 RVA: 0x000344C7 File Offset: 0x000326C7
		public unsafe bool _collisionEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__collisionEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr__collisionEnabled)) = value;
			}
		}

		// Token: 0x17001EC9 RID: 7881
		// (get) Token: 0x06005FF5 RID: 24565 RVA: 0x0020F254 File Offset: 0x0020D454
		// (set) Token: 0x06005FF6 RID: 24566 RVA: 0x000344E2 File Offset: 0x000326E2
		public unsafe Action OnExpire
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr_OnExpire);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VineBulbBreakOnImpact.NativeFieldInfoPtr_OnExpire), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003E95 RID: 16021
		private static readonly IntPtr NativeFieldInfoPtr_COLLISION_THRESHOLD;

		// Token: 0x04003E96 RID: 16022
		private static readonly IntPtr NativeFieldInfoPtr__spawnOptionConfig;

		// Token: 0x04003E97 RID: 16023
		private static readonly IntPtr NativeFieldInfoPtr__spawnRadius;

		// Token: 0x04003E98 RID: 16024
		private static readonly IntPtr NativeFieldInfoPtr_ExpireDuration;

		// Token: 0x04003E99 RID: 16025
		private static readonly IntPtr NativeFieldInfoPtr__expireVFX;

		// Token: 0x04003E9A RID: 16026
		private static readonly IntPtr NativeFieldInfoPtr__breakFX;

		// Token: 0x04003E9B RID: 16027
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x04003E9C RID: 16028
		private static readonly IntPtr NativeFieldInfoPtr__body;

		// Token: 0x04003E9D RID: 16029
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x04003E9E RID: 16030
		private static readonly IntPtr NativeFieldInfoPtr__breaking;

		// Token: 0x04003E9F RID: 16031
		private static readonly IntPtr NativeFieldInfoPtr__collisionEnabled;

		// Token: 0x04003EA0 RID: 16032
		private static readonly IntPtr NativeFieldInfoPtr_OnExpire;

		// Token: 0x04003EA1 RID: 16033
		private static readonly IntPtr NativeMethodInfoPtr_add_OnExpire_Public_add_Void_Action_0;

		// Token: 0x04003EA2 RID: 16034
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnExpire_Public_rem_Void_Action_0;

		// Token: 0x04003EA3 RID: 16035
		private static readonly IntPtr NativeMethodInfoPtr_get_CollisionEnabled_Public_get_Boolean_0;

		// Token: 0x04003EA4 RID: 16036
		private static readonly IntPtr NativeMethodInfoPtr_set_CollisionEnabled_Public_set_Void_Boolean_0;

		// Token: 0x04003EA5 RID: 16037
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04003EA6 RID: 16038
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_ActorModel_0;

		// Token: 0x04003EA7 RID: 16039
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ActorModel_0;

		// Token: 0x04003EA8 RID: 16040
		private static readonly IntPtr NativeMethodInfoPtr_GetExpirationProgress_Public_Single_0;

		// Token: 0x04003EA9 RID: 16041
		private static readonly IntPtr NativeMethodInfoPtr_RegistryUpdate_Public_Virtual_Final_New_Void_0;

		// Token: 0x04003EAA RID: 16042
		private static readonly IntPtr NativeMethodInfoPtr_OnCollisionEnter_Public_Void_Collision_0;

		// Token: 0x04003EAB RID: 16043
		private static readonly IntPtr NativeMethodInfoPtr_BreakOpen_Private_Void_GameObject_0;

		// Token: 0x04003EAC RID: 16044
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200136E RID: 4974
		[ObfuscatedName("MonomiPark.SlimeRancher.World.VineBulbBreakOnImpact+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06016594 RID: 91540 RVA: 0x00558604 File Offset: 0x00556804
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<VineBulbBreakOnImpact.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VineBulbBreakOnImpact>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VineBulbBreakOnImpact.__c>.NativeClassPtr);
				VineBulbBreakOnImpact.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBulbBreakOnImpact.__c>.NativeClassPtr, "<>9");
				VineBulbBreakOnImpact.__c.NativeFieldInfoPtr___9__24_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VineBulbBreakOnImpact.__c>.NativeClassPtr, "<>9__24_0");
				VineBulbBreakOnImpact.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBulbBreakOnImpact.__c>.NativeClassPtr, 100675682);
				VineBulbBreakOnImpact.__c.NativeMethodInfoPtr___ctor_b__24_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VineBulbBreakOnImpact.__c>.NativeClassPtr, 100675683);
			}

			// Token: 0x06016595 RID: 91541 RVA: 0x00558680 File Offset: 0x00556880
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VineBulbBreakOnImpact.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBulbBreakOnImpact.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016596 RID: 91542 RVA: 0x005586BC File Offset: 0x005568BC
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__24_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VineBulbBreakOnImpact.__c.NativeMethodInfoPtr___ctor_b__24_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016597 RID: 91543 RVA: 0x000BDF14 File Offset: 0x000BC114
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073ED RID: 29677
			// (get) Token: 0x06016598 RID: 91544 RVA: 0x005586F0 File Offset: 0x005568F0
			// (set) Token: 0x06016599 RID: 91545 RVA: 0x000BDF1D File Offset: 0x000BC11D
			public unsafe static VineBulbBreakOnImpact.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VineBulbBreakOnImpact.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VineBulbBreakOnImpact.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VineBulbBreakOnImpact.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073EE RID: 29678
			// (get) Token: 0x0601659A RID: 91546 RVA: 0x00558718 File Offset: 0x00556918
			// (set) Token: 0x0601659B RID: 91547 RVA: 0x000BDF2F File Offset: 0x000BC12F
			public unsafe static Action __9__24_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VineBulbBreakOnImpact.__c.NativeFieldInfoPtr___9__24_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VineBulbBreakOnImpact.__c.NativeFieldInfoPtr___9__24_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E8A1 RID: 59553
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400E8A2 RID: 59554
			private static readonly IntPtr NativeFieldInfoPtr___9__24_0;

			// Token: 0x0400E8A3 RID: 59555
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E8A4 RID: 59556
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__24_0_Internal_Void_0;
		}
	}
}
