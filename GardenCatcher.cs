using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x020000DD RID: 221
	public class GardenCatcher : SRBehaviour
	{
		// Token: 0x06001411 RID: 5137 RVA: 0x0011DA08 File Offset: 0x0011BC08
		// Note: this type is marked as 'beforefieldinit'.
		static GardenCatcher()
		{
			Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GardenCatcher");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr);
			GardenCatcher.NativeFieldInfoPtr_Plantable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr, "Plantable");
			GardenCatcher.NativeFieldInfoPtr_Activator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr, "Activator");
			GardenCatcher.NativeFieldInfoPtr_AcceptFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr, "AcceptFX");
			GardenCatcher.NativeFieldInfoPtr_TreeScaleUpCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr, "TreeScaleUpCue");
			GardenCatcher.NativeFieldInfoPtr_TreeScaleDownCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr, "TreeScaleDownCue");
			GardenCatcher.NativeFieldInfoPtr_FruitTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr, "FruitTypeGroup");
			GardenCatcher.NativeFieldInfoPtr__plantableDict = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr, "_plantableDict");
			GardenCatcher.NativeFieldInfoPtr__deluxeDict = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr, "_deluxeDict");
			GardenCatcher.NativeFieldInfoPtr__cropPlantedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr, "_cropPlantedEvent");
			GardenCatcher.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr, 100665558);
			GardenCatcher.NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr, 100665559);
			GardenCatcher.NativeMethodInfoPtr_Plant_Public_GameObject_IdentifiableType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr, 100665560);
			GardenCatcher.NativeMethodInfoPtr_CanAccept_Public_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr, 100665561);
			GardenCatcher.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr, 100665562);
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x0011DB50 File Offset: 0x0011BD50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 53962, XrefRangeEnd = 53968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GardenCatcher.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x0011DB84 File Offset: 0x0011BD84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 53968, XrefRangeEnd = 53998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerEnter(Collider col)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(col);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GardenCatcher.NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x0011DBC8 File Offset: 0x0011BDC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 54021, RefRangeEnd = 54023, XrefRangeStart = 53998, XrefRangeEnd = 54021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameObject Plant(IdentifiableType cropId, bool isReplacement)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(cropId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isReplacement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GardenCatcher.NativeMethodInfoPtr_Plant_Public_GameObject_IdentifiableType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x0011DC28 File Offset: 0x0011BE28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54023, XrefRangeEnd = 54030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanAccept(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GardenCatcher.NativeMethodInfoPtr_CanAccept_Public_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x0011DC78 File Offset: 0x0011BE78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54030, XrefRangeEnd = 54048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GardenCatcher() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GardenCatcher.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x0000C712 File Offset: 0x0000A912
		public GardenCatcher(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001418 RID: 5144 RVA: 0x0011DCB4 File Offset: 0x0011BEB4
		// (set) Token: 0x06001419 RID: 5145 RVA: 0x0000C71B File Offset: 0x0000A91B
		public unsafe Il2CppReferenceArray<GardenCatcher.PlantSlot> Plantable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr_Plantable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GardenCatcher.PlantSlot>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr_Plantable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x0600141A RID: 5146 RVA: 0x0011DCE4 File Offset: 0x0011BEE4
		// (set) Token: 0x0600141B RID: 5147 RVA: 0x0000C73A File Offset: 0x0000A93A
		public unsafe LandPlot Activator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr_Activator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LandPlot>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr_Activator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x0600141C RID: 5148 RVA: 0x0011DD14 File Offset: 0x0011BF14
		// (set) Token: 0x0600141D RID: 5149 RVA: 0x0000C759 File Offset: 0x0000A959
		public unsafe GameObject AcceptFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr_AcceptFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr_AcceptFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x0600141E RID: 5150 RVA: 0x0011DD44 File Offset: 0x0011BF44
		// (set) Token: 0x0600141F RID: 5151 RVA: 0x0000C778 File Offset: 0x0000A978
		public unsafe SECTR_AudioCue TreeScaleUpCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr_TreeScaleUpCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr_TreeScaleUpCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06001420 RID: 5152 RVA: 0x0011DD74 File Offset: 0x0011BF74
		// (set) Token: 0x06001421 RID: 5153 RVA: 0x0000C797 File Offset: 0x0000A997
		public unsafe SECTR_AudioCue TreeScaleDownCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr_TreeScaleDownCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr_TreeScaleDownCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001422 RID: 5154 RVA: 0x0011DDA4 File Offset: 0x0011BFA4
		// (set) Token: 0x06001423 RID: 5155 RVA: 0x0000C7B6 File Offset: 0x0000A9B6
		public unsafe IdentifiableTypeGroup FruitTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr_FruitTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr_FruitTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001424 RID: 5156 RVA: 0x0011DDD4 File Offset: 0x0011BFD4
		// (set) Token: 0x06001425 RID: 5157 RVA: 0x0000C7D5 File Offset: 0x0000A9D5
		public unsafe Dictionary<IdentifiableType, GameObject> _plantableDict
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr__plantableDict);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr__plantableDict), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06001426 RID: 5158 RVA: 0x0011DE04 File Offset: 0x0011C004
		// (set) Token: 0x06001427 RID: 5159 RVA: 0x0000C7F4 File Offset: 0x0000A9F4
		public unsafe Dictionary<IdentifiableType, GameObject> _deluxeDict
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr__deluxeDict);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr__deluxeDict), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06001428 RID: 5160 RVA: 0x0011DE34 File Offset: 0x0011C034
		// (set) Token: 0x06001429 RID: 5161 RVA: 0x0000C813 File Offset: 0x0000AA13
		public unsafe IdentifiableEventProducer _cropPlantedEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr__cropPlantedEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.NativeFieldInfoPtr__cropPlantedEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000CAC RID: 3244
		private static readonly IntPtr NativeFieldInfoPtr_Plantable;

		// Token: 0x04000CAD RID: 3245
		private static readonly IntPtr NativeFieldInfoPtr_Activator;

		// Token: 0x04000CAE RID: 3246
		private static readonly IntPtr NativeFieldInfoPtr_AcceptFX;

		// Token: 0x04000CAF RID: 3247
		private static readonly IntPtr NativeFieldInfoPtr_TreeScaleUpCue;

		// Token: 0x04000CB0 RID: 3248
		private static readonly IntPtr NativeFieldInfoPtr_TreeScaleDownCue;

		// Token: 0x04000CB1 RID: 3249
		private static readonly IntPtr NativeFieldInfoPtr_FruitTypeGroup;

		// Token: 0x04000CB2 RID: 3250
		private static readonly IntPtr NativeFieldInfoPtr__plantableDict;

		// Token: 0x04000CB3 RID: 3251
		private static readonly IntPtr NativeFieldInfoPtr__deluxeDict;

		// Token: 0x04000CB4 RID: 3252
		private static readonly IntPtr NativeFieldInfoPtr__cropPlantedEvent;

		// Token: 0x04000CB5 RID: 3253
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04000CB6 RID: 3254
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0;

		// Token: 0x04000CB7 RID: 3255
		private static readonly IntPtr NativeMethodInfoPtr_Plant_Public_GameObject_IdentifiableType_Boolean_0;

		// Token: 0x04000CB8 RID: 3256
		private static readonly IntPtr NativeMethodInfoPtr_CanAccept_Public_Boolean_IdentifiableType_0;

		// Token: 0x04000CB9 RID: 3257
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000F77 RID: 3959
		[Serializable]
		public class PlantSlot : Il2CppSystem.Object
		{
			// Token: 0x0601417B RID: 82299 RVA: 0x004E8AD8 File Offset: 0x004E6CD8
			// Note: this type is marked as 'beforefieldinit'.
			static PlantSlot()
			{
				Il2CppClassPointerStore<GardenCatcher.PlantSlot>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GardenCatcher>.NativeClassPtr, "PlantSlot");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GardenCatcher.PlantSlot>.NativeClassPtr);
				GardenCatcher.PlantSlot.NativeFieldInfoPtr_IdentType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GardenCatcher.PlantSlot>.NativeClassPtr, "IdentType");
				GardenCatcher.PlantSlot.NativeFieldInfoPtr_PlantedPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GardenCatcher.PlantSlot>.NativeClassPtr, "PlantedPrefab");
				GardenCatcher.PlantSlot.NativeFieldInfoPtr_DeluxePlantedPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GardenCatcher.PlantSlot>.NativeClassPtr, "DeluxePlantedPrefab");
				GardenCatcher.PlantSlot.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GardenCatcher.PlantSlot>.NativeClassPtr, 100665563);
			}

			// Token: 0x0601417C RID: 82300 RVA: 0x004E8B54 File Offset: 0x004E6D54
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PlantSlot() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GardenCatcher.PlantSlot>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GardenCatcher.PlantSlot.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601417D RID: 82301 RVA: 0x000ACF92 File Offset: 0x000AB192
			public PlantSlot(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170067E4 RID: 26596
			// (get) Token: 0x0601417E RID: 82302 RVA: 0x004E8B90 File Offset: 0x004E6D90
			// (set) Token: 0x0601417F RID: 82303 RVA: 0x000ACF9B File Offset: 0x000AB19B
			public unsafe IdentifiableType IdentType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.PlantSlot.NativeFieldInfoPtr_IdentType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.PlantSlot.NativeFieldInfoPtr_IdentType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170067E5 RID: 26597
			// (get) Token: 0x06014180 RID: 82304 RVA: 0x004E8BC0 File Offset: 0x004E6DC0
			// (set) Token: 0x06014181 RID: 82305 RVA: 0x000ACFBA File Offset: 0x000AB1BA
			public unsafe GameObject PlantedPrefab
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.PlantSlot.NativeFieldInfoPtr_PlantedPrefab);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.PlantSlot.NativeFieldInfoPtr_PlantedPrefab), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170067E6 RID: 26598
			// (get) Token: 0x06014182 RID: 82306 RVA: 0x004E8BF0 File Offset: 0x004E6DF0
			// (set) Token: 0x06014183 RID: 82307 RVA: 0x000ACFD9 File Offset: 0x000AB1D9
			public unsafe GameObject DeluxePlantedPrefab
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.PlantSlot.NativeFieldInfoPtr_DeluxePlantedPrefab);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GardenCatcher.PlantSlot.NativeFieldInfoPtr_DeluxePlantedPrefab), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CF7F RID: 53119
			private static readonly IntPtr NativeFieldInfoPtr_IdentType;

			// Token: 0x0400CF80 RID: 53120
			private static readonly IntPtr NativeFieldInfoPtr_PlantedPrefab;

			// Token: 0x0400CF81 RID: 53121
			private static readonly IntPtr NativeFieldInfoPtr_DeluxePlantedPrefab;

			// Token: 0x0400CF82 RID: 53122
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
