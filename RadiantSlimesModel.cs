using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Slime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000ACF RID: 2767
	public class RadiantSlimesModel : Object
	{
		// Token: 0x0600E42E RID: 58414 RVA: 0x003BE090 File Offset: 0x003BC290
		// Note: this type is marked as 'beforefieldinit'.
		static RadiantSlimesModel()
		{
			Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "RadiantSlimesModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr);
			RadiantSlimesModel.NativeFieldInfoPtr__participant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, "_participant");
			RadiantSlimesModel.NativeFieldInfoPtr_LastTimeRadiantCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, "LastTimeRadiantCollected");
			RadiantSlimesModel.NativeFieldInfoPtr_LastTimeLostRadiantRespawned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, "LastTimeLostRadiantRespawned");
			RadiantSlimesModel.NativeFieldInfoPtr_RadiantsCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, "RadiantsCollected");
			RadiantSlimesModel.NativeFieldInfoPtr_LostRadiantIdQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, "LostRadiantIdQueue");
			RadiantSlimesModel.NativeFieldInfoPtr_LostRadiantTimeQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, "LostRadiantTimeQueue");
			RadiantSlimesModel.NativeFieldInfoPtr_RadiantShuffleBags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, "RadiantShuffleBags");
			RadiantSlimesModel.NativeFieldInfoPtr_ApplySanctuaryUnlockedRadiantBoost = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, "ApplySanctuaryUnlockedRadiantBoost");
			RadiantSlimesModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, 100690595);
			RadiantSlimesModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, 100690596);
			RadiantSlimesModel.NativeMethodInfoPtr_NotifyParticipant_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, 100690597);
			RadiantSlimesModel.NativeMethodInfoPtr_Push_Public_Void_RadiantSlimesV03_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, 100690598);
			RadiantSlimesModel.NativeMethodInfoPtr_Pull_Public_Void_RadiantSlimesV03_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, 100690599);
			RadiantSlimesModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, 100690600);
		}

		// Token: 0x0600E42F RID: 58415 RVA: 0x003BE1D8 File Offset: 0x003BC3D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(RadiantSlimesModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E430 RID: 58416 RVA: 0x003BE21C File Offset: 0x003BC41C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 284862, RefRangeEnd = 284865, XrefRangeStart = 284859, XrefRangeEnd = 284862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E431 RID: 58417 RVA: 0x003BE250 File Offset: 0x003BC450
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 284868, RefRangeEnd = 284871, XrefRangeStart = 284865, XrefRangeEnd = 284868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipant()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.NativeMethodInfoPtr_NotifyParticipant_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E432 RID: 58418 RVA: 0x003BE284 File Offset: 0x003BC484
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 284946, RefRangeEnd = 284948, XrefRangeStart = 284871, XrefRangeEnd = 284946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(RadiantSlimesV03 persistence, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.NativeMethodInfoPtr_Push_Public_Void_RadiantSlimesV03_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E433 RID: 58419 RVA: 0x003BE2D8 File Offset: 0x003BC4D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 285026, RefRangeEnd = 285028, XrefRangeStart = 284948, XrefRangeEnd = 285026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(RadiantSlimesV03 persistence, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.NativeMethodInfoPtr_Pull_Public_Void_RadiantSlimesV03_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E434 RID: 58420 RVA: 0x003BE32C File Offset: 0x003BC52C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 285057, RefRangeEnd = 285058, XrefRangeStart = 285028, XrefRangeEnd = 285057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RadiantSlimesModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E435 RID: 58421 RVA: 0x0007AD66 File Offset: 0x00078F66
		public RadiantSlimesModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004902 RID: 18690
		// (get) Token: 0x0600E436 RID: 58422 RVA: 0x003BE368 File Offset: 0x003BC568
		// (set) Token: 0x0600E437 RID: 58423 RVA: 0x0007AD6F File Offset: 0x00078F6F
		public unsafe RadiantSlimesModel.Participant _participant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.NativeFieldInfoPtr__participant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RadiantSlimesModel.Participant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.NativeFieldInfoPtr__participant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004903 RID: 18691
		// (get) Token: 0x0600E438 RID: 58424 RVA: 0x003BE398 File Offset: 0x003BC598
		// (set) Token: 0x0600E439 RID: 58425 RVA: 0x0007AD8E File Offset: 0x00078F8E
		public unsafe double LastTimeRadiantCollected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.NativeFieldInfoPtr_LastTimeRadiantCollected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.NativeFieldInfoPtr_LastTimeRadiantCollected)) = value;
			}
		}

		// Token: 0x17004904 RID: 18692
		// (get) Token: 0x0600E43A RID: 58426 RVA: 0x003BE3C0 File Offset: 0x003BC5C0
		// (set) Token: 0x0600E43B RID: 58427 RVA: 0x0007ADA9 File Offset: 0x00078FA9
		public unsafe double LastTimeLostRadiantRespawned
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.NativeFieldInfoPtr_LastTimeLostRadiantRespawned);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.NativeFieldInfoPtr_LastTimeLostRadiantRespawned)) = value;
			}
		}

		// Token: 0x17004905 RID: 18693
		// (get) Token: 0x0600E43C RID: 58428 RVA: 0x003BE3E8 File Offset: 0x003BC5E8
		// (set) Token: 0x0600E43D RID: 58429 RVA: 0x0007ADC4 File Offset: 0x00078FC4
		public unsafe Dictionary<IdentifiableType, int> RadiantsCollected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.NativeFieldInfoPtr_RadiantsCollected);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.NativeFieldInfoPtr_RadiantsCollected), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004906 RID: 18694
		// (get) Token: 0x0600E43E RID: 58430 RVA: 0x003BE418 File Offset: 0x003BC618
		// (set) Token: 0x0600E43F RID: 58431 RVA: 0x0007ADE3 File Offset: 0x00078FE3
		public unsafe Queue<IdentifiableType> LostRadiantIdQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.NativeFieldInfoPtr_LostRadiantIdQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.NativeFieldInfoPtr_LostRadiantIdQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004907 RID: 18695
		// (get) Token: 0x0600E440 RID: 58432 RVA: 0x003BE448 File Offset: 0x003BC648
		// (set) Token: 0x0600E441 RID: 58433 RVA: 0x0007AE02 File Offset: 0x00079002
		public unsafe Queue<double> LostRadiantTimeQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.NativeFieldInfoPtr_LostRadiantTimeQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.NativeFieldInfoPtr_LostRadiantTimeQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004908 RID: 18696
		// (get) Token: 0x0600E442 RID: 58434 RVA: 0x003BE478 File Offset: 0x003BC678
		// (set) Token: 0x0600E443 RID: 58435 RVA: 0x0007AE21 File Offset: 0x00079021
		public unsafe Dictionary<IdentifiableType, RadiantShuffleBag> RadiantShuffleBags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.NativeFieldInfoPtr_RadiantShuffleBags);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, RadiantShuffleBag>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.NativeFieldInfoPtr_RadiantShuffleBags), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004909 RID: 18697
		// (get) Token: 0x0600E444 RID: 58436 RVA: 0x003BE4A8 File Offset: 0x003BC6A8
		// (set) Token: 0x0600E445 RID: 58437 RVA: 0x0007AE40 File Offset: 0x00079040
		public unsafe bool ApplySanctuaryUnlockedRadiantBoost
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.NativeFieldInfoPtr_ApplySanctuaryUnlockedRadiantBoost);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.NativeFieldInfoPtr_ApplySanctuaryUnlockedRadiantBoost)) = value;
			}
		}

		// Token: 0x0400943F RID: 37951
		private static readonly IntPtr NativeFieldInfoPtr__participant;

		// Token: 0x04009440 RID: 37952
		private static readonly IntPtr NativeFieldInfoPtr_LastTimeRadiantCollected;

		// Token: 0x04009441 RID: 37953
		private static readonly IntPtr NativeFieldInfoPtr_LastTimeLostRadiantRespawned;

		// Token: 0x04009442 RID: 37954
		private static readonly IntPtr NativeFieldInfoPtr_RadiantsCollected;

		// Token: 0x04009443 RID: 37955
		private static readonly IntPtr NativeFieldInfoPtr_LostRadiantIdQueue;

		// Token: 0x04009444 RID: 37956
		private static readonly IntPtr NativeFieldInfoPtr_LostRadiantTimeQueue;

		// Token: 0x04009445 RID: 37957
		private static readonly IntPtr NativeFieldInfoPtr_RadiantShuffleBags;

		// Token: 0x04009446 RID: 37958
		private static readonly IntPtr NativeFieldInfoPtr_ApplySanctuaryUnlockedRadiantBoost;

		// Token: 0x04009447 RID: 37959
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0;

		// Token: 0x04009448 RID: 37960
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x04009449 RID: 37961
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipant_Public_Void_0;

		// Token: 0x0400944A RID: 37962
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_RadiantSlimesV03_ILoadReferenceTranslation_0;

		// Token: 0x0400944B RID: 37963
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_RadiantSlimesV03_ISaveReferenceTranslation_0;

		// Token: 0x0400944C RID: 37964
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020016E6 RID: 5862
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x0601836B RID: 99179 RVA: 0x000CC3E1 File Offset: 0x000CA5E1
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<RadiantSlimesModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, "Participant");
				RadiantSlimesModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_RadiantSlimesModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel.Participant>.NativeClassPtr, 100690601);
				RadiantSlimesModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_RadiantSlimesModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel.Participant>.NativeClassPtr, 100690602);
			}

			// Token: 0x0601836C RID: 99180 RVA: 0x005B1520 File Offset: 0x005AF720
			[CallerCount(0)]
			public unsafe virtual void InitModel(RadiantSlimesModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantSlimesModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_RadiantSlimesModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601836D RID: 99181 RVA: 0x005B1570 File Offset: 0x005AF770
			[CallerCount(0)]
			public unsafe virtual void SetModel(RadiantSlimesModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantSlimesModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_RadiantSlimesModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601836E RID: 99182 RVA: 0x000CC41F File Offset: 0x000CA61F
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0400FA95 RID: 64149
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_RadiantSlimesModel_0;

			// Token: 0x0400FA96 RID: 64150
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_RadiantSlimesModel_0;
		}

		// Token: 0x020016E7 RID: 5863
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.RadiantSlimesModel+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601836F RID: 99183 RVA: 0x005B15C0 File Offset: 0x005AF7C0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RadiantSlimesModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadiantSlimesModel.__c>.NativeClassPtr);
				RadiantSlimesModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesModel.__c>.NativeClassPtr, "<>9");
				RadiantSlimesModel.__c.NativeFieldInfoPtr___9__12_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesModel.__c>.NativeClassPtr, "<>9__12_1");
				RadiantSlimesModel.__c.NativeFieldInfoPtr___9__12_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesModel.__c>.NativeClassPtr, "<>9__12_3");
				RadiantSlimesModel.__c.NativeFieldInfoPtr___9__13_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesModel.__c>.NativeClassPtr, "<>9__13_1");
				RadiantSlimesModel.__c.NativeFieldInfoPtr___9__13_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesModel.__c>.NativeClassPtr, "<>9__13_3");
				RadiantSlimesModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel.__c>.NativeClassPtr, 100690604);
				RadiantSlimesModel.__c.NativeMethodInfoPtr__Push_b__12_1_Internal_Int32_KeyValuePair_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel.__c>.NativeClassPtr, 100690605);
				RadiantSlimesModel.__c.NativeMethodInfoPtr__Push_b__12_3_Internal_RadiantShuffleBag_KeyValuePair_2_Int32_RadiantShuffleBagV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel.__c>.NativeClassPtr, 100690606);
				RadiantSlimesModel.__c.NativeMethodInfoPtr__Pull_b__13_1_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel.__c>.NativeClassPtr, 100690607);
				RadiantSlimesModel.__c.NativeMethodInfoPtr__Pull_b__13_3_Internal_RadiantShuffleBagV01_KeyValuePair_2_IdentifiableType_RadiantShuffleBag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel.__c>.NativeClassPtr, 100690608);
			}

			// Token: 0x06018370 RID: 99184 RVA: 0x005B16B4 File Offset: 0x005AF8B4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimesModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018371 RID: 99185 RVA: 0x005B16F0 File Offset: 0x005AF8F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284694, XrefRangeEnd = 284695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Push_b__12_1(KeyValuePair<int, int> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.__c.NativeMethodInfoPtr__Push_b__12_1_Internal_Int32_KeyValuePair_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018372 RID: 99186 RVA: 0x005B1744 File Offset: 0x005AF944
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284695, XrefRangeEnd = 284700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RadiantShuffleBag _Push_b__12_3(KeyValuePair<int, RadiantShuffleBagV01> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.__c.NativeMethodInfoPtr__Push_b__12_3_Internal_RadiantShuffleBag_KeyValuePair_2_Int32_RadiantShuffleBagV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RadiantShuffleBag>(intPtr3) : null;
			}

			// Token: 0x06018373 RID: 99187 RVA: 0x005B179C File Offset: 0x005AF99C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284700, XrefRangeEnd = 284701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Pull_b__13_1(KeyValuePair<IdentifiableType, int> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.__c.NativeMethodInfoPtr__Pull_b__13_1_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018374 RID: 99188 RVA: 0x005B17F0 File Offset: 0x005AF9F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284701, XrefRangeEnd = 284706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RadiantShuffleBagV01 _Pull_b__13_3(KeyValuePair<IdentifiableType, RadiantShuffleBag> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.__c.NativeMethodInfoPtr__Pull_b__13_3_Internal_RadiantShuffleBagV01_KeyValuePair_2_IdentifiableType_RadiantShuffleBag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RadiantShuffleBagV01>(intPtr3) : null;
			}

			// Token: 0x06018375 RID: 99189 RVA: 0x000CC428 File Offset: 0x000CA628
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C08 RID: 31752
			// (get) Token: 0x06018376 RID: 99190 RVA: 0x005B1848 File Offset: 0x005AFA48
			// (set) Token: 0x06018377 RID: 99191 RVA: 0x000CC431 File Offset: 0x000CA631
			public unsafe static RadiantSlimesModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RadiantSlimesModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C09 RID: 31753
			// (get) Token: 0x06018378 RID: 99192 RVA: 0x005B1870 File Offset: 0x005AFA70
			// (set) Token: 0x06018379 RID: 99193 RVA: 0x000CC443 File Offset: 0x000CA643
			public unsafe static Func<KeyValuePair<int, int>, int> __9__12_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesModel.__c.NativeFieldInfoPtr___9__12_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<int, int>, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesModel.__c.NativeFieldInfoPtr___9__12_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C0A RID: 31754
			// (get) Token: 0x0601837A RID: 99194 RVA: 0x005B1898 File Offset: 0x005AFA98
			// (set) Token: 0x0601837B RID: 99195 RVA: 0x000CC455 File Offset: 0x000CA655
			public unsafe static Func<KeyValuePair<int, RadiantShuffleBagV01>, RadiantShuffleBag> __9__12_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesModel.__c.NativeFieldInfoPtr___9__12_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<int, RadiantShuffleBagV01>, RadiantShuffleBag>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesModel.__c.NativeFieldInfoPtr___9__12_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C0B RID: 31755
			// (get) Token: 0x0601837C RID: 99196 RVA: 0x005B18C0 File Offset: 0x005AFAC0
			// (set) Token: 0x0601837D RID: 99197 RVA: 0x000CC467 File Offset: 0x000CA667
			public unsafe static Func<KeyValuePair<IdentifiableType, int>, int> __9__13_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesModel.__c.NativeFieldInfoPtr___9__13_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, int>, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesModel.__c.NativeFieldInfoPtr___9__13_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C0C RID: 31756
			// (get) Token: 0x0601837E RID: 99198 RVA: 0x005B18E8 File Offset: 0x005AFAE8
			// (set) Token: 0x0601837F RID: 99199 RVA: 0x000CC479 File Offset: 0x000CA679
			public unsafe static Func<KeyValuePair<IdentifiableType, RadiantShuffleBag>, RadiantShuffleBagV01> __9__13_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesModel.__c.NativeFieldInfoPtr___9__13_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, RadiantShuffleBag>, RadiantShuffleBagV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesModel.__c.NativeFieldInfoPtr___9__13_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FA97 RID: 64151
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FA98 RID: 64152
			private static readonly IntPtr NativeFieldInfoPtr___9__12_1;

			// Token: 0x0400FA99 RID: 64153
			private static readonly IntPtr NativeFieldInfoPtr___9__12_3;

			// Token: 0x0400FA9A RID: 64154
			private static readonly IntPtr NativeFieldInfoPtr___9__13_1;

			// Token: 0x0400FA9B RID: 64155
			private static readonly IntPtr NativeFieldInfoPtr___9__13_3;

			// Token: 0x0400FA9C RID: 64156
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FA9D RID: 64157
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__12_1_Internal_Int32_KeyValuePair_2_Int32_Int32_0;

			// Token: 0x0400FA9E RID: 64158
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__12_3_Internal_RadiantShuffleBag_KeyValuePair_2_Int32_RadiantShuffleBagV01_0;

			// Token: 0x0400FA9F RID: 64159
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__13_1_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0;

			// Token: 0x0400FAA0 RID: 64160
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__13_3_Internal_RadiantShuffleBagV01_KeyValuePair_2_IdentifiableType_RadiantShuffleBag_0;
		}

		// Token: 0x020016E8 RID: 5864
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.RadiantSlimesModel+<>c__DisplayClass12_0")]
		public sealed class __c__DisplayClass12_0 : Object
		{
			// Token: 0x06018380 RID: 99200 RVA: 0x005B1910 File Offset: 0x005AFB10
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass12_0()
			{
				Il2CppClassPointerStore<RadiantSlimesModel.__c__DisplayClass12_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, "<>c__DisplayClass12_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadiantSlimesModel.__c__DisplayClass12_0>.NativeClassPtr);
				RadiantSlimesModel.__c__DisplayClass12_0.NativeFieldInfoPtr_lookups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesModel.__c__DisplayClass12_0>.NativeClassPtr, "lookups");
				RadiantSlimesModel.__c__DisplayClass12_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel.__c__DisplayClass12_0>.NativeClassPtr, 100690609);
				RadiantSlimesModel.__c__DisplayClass12_0.NativeMethodInfoPtr__Push_b__0_Internal_IdentifiableType_KeyValuePair_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel.__c__DisplayClass12_0>.NativeClassPtr, 100690610);
				RadiantSlimesModel.__c__DisplayClass12_0.NativeMethodInfoPtr__Push_b__2_Internal_IdentifiableType_KeyValuePair_2_Int32_RadiantShuffleBagV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel.__c__DisplayClass12_0>.NativeClassPtr, 100690611);
			}

			// Token: 0x06018381 RID: 99201 RVA: 0x005B198C File Offset: 0x005AFB8C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass12_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimesModel.__c__DisplayClass12_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.__c__DisplayClass12_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018382 RID: 99202 RVA: 0x005B19C8 File Offset: 0x005AFBC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284706, XrefRangeEnd = 284711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IdentifiableType _Push_b__0(KeyValuePair<int, int> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.__c__DisplayClass12_0.NativeMethodInfoPtr__Push_b__0_Internal_IdentifiableType_KeyValuePair_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
			}

			// Token: 0x06018383 RID: 99203 RVA: 0x005B1A20 File Offset: 0x005AFC20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284711, XrefRangeEnd = 284716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IdentifiableType _Push_b__2(KeyValuePair<int, RadiantShuffleBagV01> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.__c__DisplayClass12_0.NativeMethodInfoPtr__Push_b__2_Internal_IdentifiableType_KeyValuePair_2_Int32_RadiantShuffleBagV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
			}

			// Token: 0x06018384 RID: 99204 RVA: 0x000CC48B File Offset: 0x000CA68B
			public __c__DisplayClass12_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C0D RID: 31757
			// (get) Token: 0x06018385 RID: 99205 RVA: 0x005B1A78 File Offset: 0x005AFC78
			// (set) Token: 0x06018386 RID: 99206 RVA: 0x000CC494 File Offset: 0x000CA694
			public unsafe ILoadReferenceTranslation lookups
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.__c__DisplayClass12_0.NativeFieldInfoPtr_lookups);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILoadReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.__c__DisplayClass12_0.NativeFieldInfoPtr_lookups), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FAA1 RID: 64161
			private static readonly IntPtr NativeFieldInfoPtr_lookups;

			// Token: 0x0400FAA2 RID: 64162
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FAA3 RID: 64163
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__0_Internal_IdentifiableType_KeyValuePair_2_Int32_Int32_0;

			// Token: 0x0400FAA4 RID: 64164
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__2_Internal_IdentifiableType_KeyValuePair_2_Int32_RadiantShuffleBagV01_0;
		}

		// Token: 0x020016E9 RID: 5865
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.RadiantSlimesModel+<>c__DisplayClass13_0")]
		public sealed class __c__DisplayClass13_0 : Object
		{
			// Token: 0x06018387 RID: 99207 RVA: 0x005B1AA8 File Offset: 0x005AFCA8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass13_0()
			{
				Il2CppClassPointerStore<RadiantSlimesModel.__c__DisplayClass13_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RadiantSlimesModel>.NativeClassPtr, "<>c__DisplayClass13_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadiantSlimesModel.__c__DisplayClass13_0>.NativeClassPtr);
				RadiantSlimesModel.__c__DisplayClass13_0.NativeFieldInfoPtr_lookups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesModel.__c__DisplayClass13_0>.NativeClassPtr, "lookups");
				RadiantSlimesModel.__c__DisplayClass13_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel.__c__DisplayClass13_0>.NativeClassPtr, 100690612);
				RadiantSlimesModel.__c__DisplayClass13_0.NativeMethodInfoPtr__Pull_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel.__c__DisplayClass13_0>.NativeClassPtr, 100690613);
				RadiantSlimesModel.__c__DisplayClass13_0.NativeMethodInfoPtr__Pull_b__2_Internal_Int32_KeyValuePair_2_IdentifiableType_RadiantShuffleBag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesModel.__c__DisplayClass13_0>.NativeClassPtr, 100690614);
			}

			// Token: 0x06018388 RID: 99208 RVA: 0x005B1B24 File Offset: 0x005AFD24
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass13_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimesModel.__c__DisplayClass13_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.__c__DisplayClass13_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018389 RID: 99209 RVA: 0x005B1B60 File Offset: 0x005AFD60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284716, XrefRangeEnd = 284721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Pull_b__0(KeyValuePair<IdentifiableType, int> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.__c__DisplayClass13_0.NativeMethodInfoPtr__Pull_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601838A RID: 99210 RVA: 0x005B1BB4 File Offset: 0x005AFDB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284721, XrefRangeEnd = 284859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Pull_b__2(KeyValuePair<IdentifiableType, RadiantShuffleBag> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesModel.__c__DisplayClass13_0.NativeMethodInfoPtr__Pull_b__2_Internal_Int32_KeyValuePair_2_IdentifiableType_RadiantShuffleBag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601838B RID: 99211 RVA: 0x000CC4B3 File Offset: 0x000CA6B3
			public __c__DisplayClass13_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C0E RID: 31758
			// (get) Token: 0x0601838C RID: 99212 RVA: 0x005B1C08 File Offset: 0x005AFE08
			// (set) Token: 0x0601838D RID: 99213 RVA: 0x000CC4BC File Offset: 0x000CA6BC
			public unsafe ISaveReferenceTranslation lookups
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.__c__DisplayClass13_0.NativeFieldInfoPtr_lookups);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISaveReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesModel.__c__DisplayClass13_0.NativeFieldInfoPtr_lookups), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FAA5 RID: 64165
			private static readonly IntPtr NativeFieldInfoPtr_lookups;

			// Token: 0x0400FAA6 RID: 64166
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FAA7 RID: 64167
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0;

			// Token: 0x0400FAA8 RID: 64168
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__2_Internal_Int32_KeyValuePair_2_IdentifiableType_RadiantShuffleBag_0;
		}
	}
}
