using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.UI;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x020000F0 RID: 240
	public class SiloStorageActivator : MonoBehaviour
	{
		// Token: 0x06001593 RID: 5523 RVA: 0x00122484 File Offset: 0x00120684
		// Note: this type is marked as 'beforefieldinit'.
		static SiloStorageActivator()
		{
			Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SiloStorageActivator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr);
			SiloStorageActivator.NativeFieldInfoPtr_SiloCatcher = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, "SiloCatcher");
			SiloStorageActivator.NativeFieldInfoPtr_SiloSlotUIs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, "SiloSlotUIs");
			SiloStorageActivator.NativeFieldInfoPtr_SiloSlotAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, "SiloSlotAnimator");
			SiloStorageActivator.NativeFieldInfoPtr_OnPressButtonCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, "OnPressButtonCue");
			SiloStorageActivator.NativeFieldInfoPtr_ActivatorIdx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, "ActivatorIdx");
			SiloStorageActivator.NativeFieldInfoPtr__buttonAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, "_buttonAnimator");
			SiloStorageActivator.NativeFieldInfoPtr__buttonAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, "_buttonAnimation");
			SiloStorageActivator.NativeFieldInfoPtr_TIME_BETWEEN_ACTIVATIONS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, "TIME_BETWEEN_ACTIVATIONS");
			SiloStorageActivator.NativeFieldInfoPtr__nextActivationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, "_nextActivationTime");
			SiloStorageActivator.NativeFieldInfoPtr__landPlotModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, "_landPlotModel");
			SiloStorageActivator.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, 100665702);
			SiloStorageActivator.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, 100665703);
			SiloStorageActivator.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, 100665704);
			SiloStorageActivator.NativeMethodInfoPtr_OnEnable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, 100665705);
			SiloStorageActivator.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, 100665706);
			SiloStorageActivator.NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, 100665707);
			SiloStorageActivator.NativeMethodInfoPtr_OnActiveSlotChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, 100665708);
			SiloStorageActivator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr, 100665709);
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x0012261C File Offset: 0x0012081C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55503, XrefRangeEnd = 55513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorageActivator.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x00122650 File Offset: 0x00120850
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(LandPlotModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorageActivator.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_LandPlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x00122694 File Offset: 0x00120894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55513, XrefRangeEnd = 55515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(LandPlotModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorageActivator.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_LandPlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x001226D8 File Offset: 0x001208D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55515, XrefRangeEnd = 55516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorageActivator.NativeMethodInfoPtr_OnEnable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x0012270C File Offset: 0x0012090C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55516, XrefRangeEnd = 55524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Activate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorageActivator.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001599 RID: 5529 RVA: 0x00122740 File Offset: 0x00120940
		[CallerCount(354)]
		[CachedScanResults(RefRangeStart = 44584, RefRangeEnd = 44938, XrefRangeStart = 44584, XrefRangeEnd = 44938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual GameObject GetCustomGuiPrefab()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorageActivator.NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x00122780 File Offset: 0x00120980
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 55532, RefRangeEnd = 55535, XrefRangeStart = 55524, XrefRangeEnd = 55532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnActiveSlotChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorageActivator.NativeMethodInfoPtr_OnActiveSlotChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x001227B4 File Offset: 0x001209B4
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SiloStorageActivator() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SiloStorageActivator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloStorageActivator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x0000D401 File Offset: 0x0000B601
		public SiloStorageActivator(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x0600159D RID: 5533 RVA: 0x001227F0 File Offset: 0x001209F0
		// (set) Token: 0x0600159E RID: 5534 RVA: 0x0000D40A File Offset: 0x0000B60A
		public unsafe SiloCatcher SiloCatcher
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr_SiloCatcher);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SiloCatcher>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr_SiloCatcher), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x0600159F RID: 5535 RVA: 0x00122820 File Offset: 0x00120A20
		// (set) Token: 0x060015A0 RID: 5536 RVA: 0x0000D429 File Offset: 0x0000B629
		public unsafe List<SiloSlotUI> SiloSlotUIs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr_SiloSlotUIs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SiloSlotUI>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr_SiloSlotUIs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x060015A1 RID: 5537 RVA: 0x00122850 File Offset: 0x00120A50
		// (set) Token: 0x060015A2 RID: 5538 RVA: 0x0000D448 File Offset: 0x0000B648
		public unsafe Animator SiloSlotAnimator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr_SiloSlotAnimator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr_SiloSlotAnimator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x060015A3 RID: 5539 RVA: 0x00122880 File Offset: 0x00120A80
		// (set) Token: 0x060015A4 RID: 5540 RVA: 0x0000D467 File Offset: 0x0000B667
		public unsafe SECTR_AudioCue OnPressButtonCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr_OnPressButtonCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr_OnPressButtonCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060015A5 RID: 5541 RVA: 0x001228B0 File Offset: 0x00120AB0
		// (set) Token: 0x060015A6 RID: 5542 RVA: 0x0000D486 File Offset: 0x0000B686
		public unsafe int ActivatorIdx
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr_ActivatorIdx);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr_ActivatorIdx)) = value;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060015A7 RID: 5543 RVA: 0x001228D8 File Offset: 0x00120AD8
		// (set) Token: 0x060015A8 RID: 5544 RVA: 0x0000D4A1 File Offset: 0x0000B6A1
		public unsafe Animator _buttonAnimator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr__buttonAnimator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr__buttonAnimator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x060015A9 RID: 5545 RVA: 0x00122908 File Offset: 0x00120B08
		// (set) Token: 0x060015AA RID: 5546 RVA: 0x0000D4C0 File Offset: 0x0000B6C0
		public unsafe int _buttonAnimation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr__buttonAnimation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr__buttonAnimation)) = value;
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060015AB RID: 5547 RVA: 0x00122930 File Offset: 0x00120B30
		// (set) Token: 0x060015AC RID: 5548 RVA: 0x0000D4DB File Offset: 0x0000B6DB
		public unsafe static float TIME_BETWEEN_ACTIVATIONS
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(SiloStorageActivator.NativeFieldInfoPtr_TIME_BETWEEN_ACTIVATIONS, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SiloStorageActivator.NativeFieldInfoPtr_TIME_BETWEEN_ACTIVATIONS, (void*)(&value));
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x060015AD RID: 5549 RVA: 0x0012294C File Offset: 0x00120B4C
		// (set) Token: 0x060015AE RID: 5550 RVA: 0x0000D4E9 File Offset: 0x0000B6E9
		public unsafe double _nextActivationTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr__nextActivationTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr__nextActivationTime)) = value;
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x060015AF RID: 5551 RVA: 0x00122974 File Offset: 0x00120B74
		// (set) Token: 0x060015B0 RID: 5552 RVA: 0x0000D504 File Offset: 0x0000B704
		public unsafe LandPlotModel _landPlotModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr__landPlotModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LandPlotModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloStorageActivator.NativeFieldInfoPtr__landPlotModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D9F RID: 3487
		private static readonly IntPtr NativeFieldInfoPtr_SiloCatcher;

		// Token: 0x04000DA0 RID: 3488
		private static readonly IntPtr NativeFieldInfoPtr_SiloSlotUIs;

		// Token: 0x04000DA1 RID: 3489
		private static readonly IntPtr NativeFieldInfoPtr_SiloSlotAnimator;

		// Token: 0x04000DA2 RID: 3490
		private static readonly IntPtr NativeFieldInfoPtr_OnPressButtonCue;

		// Token: 0x04000DA3 RID: 3491
		private static readonly IntPtr NativeFieldInfoPtr_ActivatorIdx;

		// Token: 0x04000DA4 RID: 3492
		private static readonly IntPtr NativeFieldInfoPtr__buttonAnimator;

		// Token: 0x04000DA5 RID: 3493
		private static readonly IntPtr NativeFieldInfoPtr__buttonAnimation;

		// Token: 0x04000DA6 RID: 3494
		private static readonly IntPtr NativeFieldInfoPtr_TIME_BETWEEN_ACTIVATIONS;

		// Token: 0x04000DA7 RID: 3495
		private static readonly IntPtr NativeFieldInfoPtr__nextActivationTime;

		// Token: 0x04000DA8 RID: 3496
		private static readonly IntPtr NativeFieldInfoPtr__landPlotModel;

		// Token: 0x04000DA9 RID: 3497
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04000DAA RID: 3498
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_LandPlotModel_0;

		// Token: 0x04000DAB RID: 3499
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_LandPlotModel_0;

		// Token: 0x04000DAC RID: 3500
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Void_0;

		// Token: 0x04000DAD RID: 3501
		private static readonly IntPtr NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000DAE RID: 3502
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0;

		// Token: 0x04000DAF RID: 3503
		private static readonly IntPtr NativeMethodInfoPtr_OnActiveSlotChanged_Private_Void_0;

		// Token: 0x04000DB0 RID: 3504
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
