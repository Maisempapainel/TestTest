using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200043E RID: 1086
	public class LiquidSourceSurface : SRBehaviour
	{
		// Token: 0x06005E43 RID: 24131 RVA: 0x0020A410 File Offset: 0x00208610
		// Note: this type is marked as 'beforefieldinit'.
		static LiquidSourceSurface()
		{
			Il2CppClassPointerStore<LiquidSourceSurface>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "LiquidSourceSurface");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LiquidSourceSurface>.NativeClassPtr);
			LiquidSourceSurface.NativeFieldInfoPtr_LiquidIdentifiableType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiquidSourceSurface>.NativeClassPtr, "LiquidIdentifiableType");
			LiquidSourceSurface.NativeFieldInfoPtr_DestroyOnVac = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiquidSourceSurface>.NativeClassPtr, "DestroyOnVac");
			LiquidSourceSurface.NativeFieldInfoPtr_FillVac = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiquidSourceSurface>.NativeClassPtr, "FillVac");
			LiquidSourceSurface.NativeFieldInfoPtr_DamageTarr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiquidSourceSurface>.NativeClassPtr, "DamageTarr");
			LiquidSourceSurface.NativeFieldInfoPtr_AmbientAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiquidSourceSurface>.NativeClassPtr, "AmbientAudioCue");
			LiquidSourceSurface.NativeFieldInfoPtr__ambientAudioCueInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiquidSourceSurface>.NativeClassPtr, "_ambientAudioCueInstance");
			LiquidSourceSurface.NativeFieldInfoPtr__despawnEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiquidSourceSurface>.NativeClassPtr, "_despawnEffect");
			LiquidSourceSurface.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiquidSourceSurface>.NativeClassPtr, 100675500);
			LiquidSourceSurface.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiquidSourceSurface>.NativeClassPtr, 100675501);
			LiquidSourceSurface.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiquidSourceSurface>.NativeClassPtr, 100675502);
			LiquidSourceSurface.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiquidSourceSurface>.NativeClassPtr, 100675503);
			LiquidSourceSurface.NativeMethodInfoPtr_OnVacuumConsumed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiquidSourceSurface>.NativeClassPtr, 100675504);
			LiquidSourceSurface.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiquidSourceSurface>.NativeClassPtr, 100675505);
		}

		// Token: 0x06005E44 RID: 24132 RVA: 0x0020A544 File Offset: 0x00208744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140727, XrefRangeEnd = 140737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiquidSourceSurface.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E45 RID: 24133 RVA: 0x0020A578 File Offset: 0x00208778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140737, XrefRangeEnd = 140747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiquidSourceSurface.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E46 RID: 24134 RVA: 0x0020A5AC File Offset: 0x002087AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140747, XrefRangeEnd = 140758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiquidSourceSurface.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E47 RID: 24135 RVA: 0x0020A5E0 File Offset: 0x002087E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140758, XrefRangeEnd = 140763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiquidSourceSurface.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E48 RID: 24136 RVA: 0x0020A614 File Offset: 0x00208814
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 140773, RefRangeEnd = 140774, XrefRangeStart = 140763, XrefRangeEnd = 140773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnVacuumConsumed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiquidSourceSurface.NativeMethodInfoPtr_OnVacuumConsumed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E49 RID: 24137 RVA: 0x0020A648 File Offset: 0x00208848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140774, XrefRangeEnd = 140775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LiquidSourceSurface() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LiquidSourceSurface>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiquidSourceSurface.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E4A RID: 24138 RVA: 0x0003348D File Offset: 0x0003168D
		public LiquidSourceSurface(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E3B RID: 7739
		// (get) Token: 0x06005E4B RID: 24139 RVA: 0x0020A684 File Offset: 0x00208884
		// (set) Token: 0x06005E4C RID: 24140 RVA: 0x00033496 File Offset: 0x00031696
		public unsafe LiquidDefinition LiquidIdentifiableType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiquidSourceSurface.NativeFieldInfoPtr_LiquidIdentifiableType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LiquidDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiquidSourceSurface.NativeFieldInfoPtr_LiquidIdentifiableType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E3C RID: 7740
		// (get) Token: 0x06005E4D RID: 24141 RVA: 0x0020A6B4 File Offset: 0x002088B4
		// (set) Token: 0x06005E4E RID: 24142 RVA: 0x000334B5 File Offset: 0x000316B5
		public unsafe bool DestroyOnVac
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiquidSourceSurface.NativeFieldInfoPtr_DestroyOnVac);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiquidSourceSurface.NativeFieldInfoPtr_DestroyOnVac)) = value;
			}
		}

		// Token: 0x17001E3D RID: 7741
		// (get) Token: 0x06005E4F RID: 24143 RVA: 0x0020A6DC File Offset: 0x002088DC
		// (set) Token: 0x06005E50 RID: 24144 RVA: 0x000334D0 File Offset: 0x000316D0
		public unsafe bool FillVac
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiquidSourceSurface.NativeFieldInfoPtr_FillVac);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiquidSourceSurface.NativeFieldInfoPtr_FillVac)) = value;
			}
		}

		// Token: 0x17001E3E RID: 7742
		// (get) Token: 0x06005E51 RID: 24145 RVA: 0x0020A704 File Offset: 0x00208904
		// (set) Token: 0x06005E52 RID: 24146 RVA: 0x000334EB File Offset: 0x000316EB
		public unsafe bool DamageTarr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiquidSourceSurface.NativeFieldInfoPtr_DamageTarr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiquidSourceSurface.NativeFieldInfoPtr_DamageTarr)) = value;
			}
		}

		// Token: 0x17001E3F RID: 7743
		// (get) Token: 0x06005E53 RID: 24147 RVA: 0x0020A72C File Offset: 0x0020892C
		// (set) Token: 0x06005E54 RID: 24148 RVA: 0x00033506 File Offset: 0x00031706
		public unsafe SECTR_AudioCue AmbientAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiquidSourceSurface.NativeFieldInfoPtr_AmbientAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiquidSourceSurface.NativeFieldInfoPtr_AmbientAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E40 RID: 7744
		// (get) Token: 0x06005E55 RID: 24149 RVA: 0x0020A75C File Offset: 0x0020895C
		// (set) Token: 0x06005E56 RID: 24150 RVA: 0x00033525 File Offset: 0x00031725
		public Nullable<SECTR_AudioCueInstance> _ambientAudioCueInstance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiquidSourceSurface.NativeFieldInfoPtr__ambientAudioCueInstance);
				return new Nullable<SECTR_AudioCueInstance>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<SECTR_AudioCueInstance>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiquidSourceSurface.NativeFieldInfoPtr__ambientAudioCueInstance), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<SECTR_AudioCueInstance>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17001E41 RID: 7745
		// (get) Token: 0x06005E57 RID: 24151 RVA: 0x0020A78C File Offset: 0x0020898C
		// (set) Token: 0x06005E58 RID: 24152 RVA: 0x00033553 File Offset: 0x00031753
		public unsafe GameObject _despawnEffect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiquidSourceSurface.NativeFieldInfoPtr__despawnEffect);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiquidSourceSurface.NativeFieldInfoPtr__despawnEffect), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003DAB RID: 15787
		private static readonly IntPtr NativeFieldInfoPtr_LiquidIdentifiableType;

		// Token: 0x04003DAC RID: 15788
		private static readonly IntPtr NativeFieldInfoPtr_DestroyOnVac;

		// Token: 0x04003DAD RID: 15789
		private static readonly IntPtr NativeFieldInfoPtr_FillVac;

		// Token: 0x04003DAE RID: 15790
		private static readonly IntPtr NativeFieldInfoPtr_DamageTarr;

		// Token: 0x04003DAF RID: 15791
		private static readonly IntPtr NativeFieldInfoPtr_AmbientAudioCue;

		// Token: 0x04003DB0 RID: 15792
		private static readonly IntPtr NativeFieldInfoPtr__ambientAudioCueInstance;

		// Token: 0x04003DB1 RID: 15793
		private static readonly IntPtr NativeFieldInfoPtr__despawnEffect;

		// Token: 0x04003DB2 RID: 15794
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04003DB3 RID: 15795
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04003DB4 RID: 15796
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04003DB5 RID: 15797
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04003DB6 RID: 15798
		private static readonly IntPtr NativeMethodInfoPtr_OnVacuumConsumed_Public_Void_0;

		// Token: 0x04003DB7 RID: 15799
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
