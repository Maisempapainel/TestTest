using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Player.PlayerItems;
using Il2CppMonomiPark.SlimeRancher.World;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace Il2Cpp
{
	// Token: 0x02000255 RID: 597
	public class SyncedGadgetRange : MonoBehaviour
	{
		// Token: 0x0600374C RID: 14156 RVA: 0x001896C8 File Offset: 0x001878C8
		// Note: this type is marked as 'beforefieldinit'.
		static SyncedGadgetRange()
		{
			Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SyncedGadgetRange");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr);
			SyncedGadgetRange.NativeFieldInfoPtr_GadgetDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, "GadgetDefinition");
			SyncedGadgetRange.NativeFieldInfoPtr_RangeObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, "RangeObject");
			SyncedGadgetRange.NativeFieldInfoPtr_RangeMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, "RangeMesh");
			SyncedGadgetRange.NativeFieldInfoPtr_RangeDecal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, "RangeDecal");
			SyncedGadgetRange.NativeFieldInfoPtr_Size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, "Size");
			SyncedGadgetRange.NativeFieldInfoPtr_HideRangeObjectAfterPlacement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, "HideRangeObjectAfterPlacement");
			SyncedGadgetRange.NativeFieldInfoPtr_HideRangeObjectInRanch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, "HideRangeObjectInRanch");
			SyncedGadgetRange.NativeFieldInfoPtr_TurnOffShadowCasting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, "TurnOffShadowCasting");
			SyncedGadgetRange.NativeFieldInfoPtr__playerState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, "_playerState");
			SyncedGadgetRange.NativeFieldInfoPtr__gadgetDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, "_gadgetDirector");
			SyncedGadgetRange.NativeFieldInfoPtr__gadgetItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, "_gadgetItem");
			SyncedGadgetRange.NativeFieldInfoPtr__gadget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, "_gadget");
			SyncedGadgetRange.NativeFieldInfoPtr_IS_VALID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, "IS_VALID");
			SyncedGadgetRange.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, 100669414);
			SyncedGadgetRange.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, 100669415);
			SyncedGadgetRange.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, 100669416);
			SyncedGadgetRange.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr, 100669417);
		}

		// Token: 0x0600374D RID: 14157 RVA: 0x0018984C File Offset: 0x00187A4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 92059, XrefRangeEnd = 92067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SyncedGadgetRange.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600374E RID: 14158 RVA: 0x00189880 File Offset: 0x00187A80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 92067, XrefRangeEnd = 92095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SyncedGadgetRange.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600374F RID: 14159 RVA: 0x001898B4 File Offset: 0x00187AB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 92095, XrefRangeEnd = 92127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SyncedGadgetRange.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003750 RID: 14160 RVA: 0x001898E8 File Offset: 0x00187AE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 92127, XrefRangeEnd = 92128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SyncedGadgetRange() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SyncedGadgetRange>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SyncedGadgetRange.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003751 RID: 14161 RVA: 0x0001F8D7 File Offset: 0x0001DAD7
		public SyncedGadgetRange(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170011FF RID: 4607
		// (get) Token: 0x06003752 RID: 14162 RVA: 0x00189924 File Offset: 0x00187B24
		// (set) Token: 0x06003753 RID: 14163 RVA: 0x0001F8E0 File Offset: 0x0001DAE0
		public unsafe GadgetDefinition GadgetDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr_GadgetDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr_GadgetDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001200 RID: 4608
		// (get) Token: 0x06003754 RID: 14164 RVA: 0x00189954 File Offset: 0x00187B54
		// (set) Token: 0x06003755 RID: 14165 RVA: 0x0001F8FF File Offset: 0x0001DAFF
		public unsafe GameObject RangeObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr_RangeObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr_RangeObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001201 RID: 4609
		// (get) Token: 0x06003756 RID: 14166 RVA: 0x00189984 File Offset: 0x00187B84
		// (set) Token: 0x06003757 RID: 14167 RVA: 0x0001F91E File Offset: 0x0001DB1E
		public unsafe MeshRenderer RangeMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr_RangeMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr_RangeMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001202 RID: 4610
		// (get) Token: 0x06003758 RID: 14168 RVA: 0x001899B4 File Offset: 0x00187BB4
		// (set) Token: 0x06003759 RID: 14169 RVA: 0x0001F93D File Offset: 0x0001DB3D
		public unsafe DecalProjector RangeDecal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr_RangeDecal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalProjector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr_RangeDecal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x0600375A RID: 14170 RVA: 0x001899E4 File Offset: 0x00187BE4
		// (set) Token: 0x0600375B RID: 14171 RVA: 0x0001F95C File Offset: 0x0001DB5C
		public unsafe float Size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr_Size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr_Size)) = value;
			}
		}

		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x0600375C RID: 14172 RVA: 0x00189A0C File Offset: 0x00187C0C
		// (set) Token: 0x0600375D RID: 14173 RVA: 0x0001F977 File Offset: 0x0001DB77
		public unsafe bool HideRangeObjectAfterPlacement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr_HideRangeObjectAfterPlacement);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr_HideRangeObjectAfterPlacement)) = value;
			}
		}

		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x0600375E RID: 14174 RVA: 0x00189A34 File Offset: 0x00187C34
		// (set) Token: 0x0600375F RID: 14175 RVA: 0x0001F992 File Offset: 0x0001DB92
		public unsafe bool HideRangeObjectInRanch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr_HideRangeObjectInRanch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr_HideRangeObjectInRanch)) = value;
			}
		}

		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x06003760 RID: 14176 RVA: 0x00189A5C File Offset: 0x00187C5C
		// (set) Token: 0x06003761 RID: 14177 RVA: 0x0001F9AD File Offset: 0x0001DBAD
		public unsafe bool TurnOffShadowCasting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr_TurnOffShadowCasting);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr_TurnOffShadowCasting)) = value;
			}
		}

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x06003762 RID: 14178 RVA: 0x00189A84 File Offset: 0x00187C84
		// (set) Token: 0x06003763 RID: 14179 RVA: 0x0001F9C8 File Offset: 0x0001DBC8
		public unsafe PlayerState _playerState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr__playerState);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr__playerState), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x06003764 RID: 14180 RVA: 0x00189AB4 File Offset: 0x00187CB4
		// (set) Token: 0x06003765 RID: 14181 RVA: 0x0001F9E7 File Offset: 0x0001DBE7
		public unsafe GadgetDirector _gadgetDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr__gadgetDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr__gadgetDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x06003766 RID: 14182 RVA: 0x00189AE4 File Offset: 0x00187CE4
		// (set) Token: 0x06003767 RID: 14183 RVA: 0x0001FA06 File Offset: 0x0001DC06
		public unsafe GadgetItem _gadgetItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr__gadgetItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetItem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr__gadgetItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x06003768 RID: 14184 RVA: 0x00189B14 File Offset: 0x00187D14
		// (set) Token: 0x06003769 RID: 14185 RVA: 0x0001FA25 File Offset: 0x0001DC25
		public unsafe Gadget _gadget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr__gadget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gadget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SyncedGadgetRange.NativeFieldInfoPtr__gadget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x0600376A RID: 14186 RVA: 0x00189B44 File Offset: 0x00187D44
		// (set) Token: 0x0600376B RID: 14187 RVA: 0x0001FA44 File Offset: 0x0001DC44
		public unsafe static int IS_VALID
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(SyncedGadgetRange.NativeFieldInfoPtr_IS_VALID, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SyncedGadgetRange.NativeFieldInfoPtr_IS_VALID, (void*)(&value));
			}
		}

		// Token: 0x0400229F RID: 8863
		private static readonly IntPtr NativeFieldInfoPtr_GadgetDefinition;

		// Token: 0x040022A0 RID: 8864
		private static readonly IntPtr NativeFieldInfoPtr_RangeObject;

		// Token: 0x040022A1 RID: 8865
		private static readonly IntPtr NativeFieldInfoPtr_RangeMesh;

		// Token: 0x040022A2 RID: 8866
		private static readonly IntPtr NativeFieldInfoPtr_RangeDecal;

		// Token: 0x040022A3 RID: 8867
		private static readonly IntPtr NativeFieldInfoPtr_Size;

		// Token: 0x040022A4 RID: 8868
		private static readonly IntPtr NativeFieldInfoPtr_HideRangeObjectAfterPlacement;

		// Token: 0x040022A5 RID: 8869
		private static readonly IntPtr NativeFieldInfoPtr_HideRangeObjectInRanch;

		// Token: 0x040022A6 RID: 8870
		private static readonly IntPtr NativeFieldInfoPtr_TurnOffShadowCasting;

		// Token: 0x040022A7 RID: 8871
		private static readonly IntPtr NativeFieldInfoPtr__playerState;

		// Token: 0x040022A8 RID: 8872
		private static readonly IntPtr NativeFieldInfoPtr__gadgetDirector;

		// Token: 0x040022A9 RID: 8873
		private static readonly IntPtr NativeFieldInfoPtr__gadgetItem;

		// Token: 0x040022AA RID: 8874
		private static readonly IntPtr NativeFieldInfoPtr__gadget;

		// Token: 0x040022AB RID: 8875
		private static readonly IntPtr NativeFieldInfoPtr_IS_VALID;

		// Token: 0x040022AC RID: 8876
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x040022AD RID: 8877
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x040022AE RID: 8878
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

		// Token: 0x040022AF RID: 8879
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
