using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Event;
using UnityEngine;
using UnityEngine.Events;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000453 RID: 1107
	public class WorldStateInvisibleSwitch : SRBehaviour
	{
		// Token: 0x0600600A RID: 24586 RVA: 0x0020F684 File Offset: 0x0020D884
		// Note: this type is marked as 'beforefieldinit'.
		static WorldStateInvisibleSwitch()
		{
			Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "WorldStateInvisibleSwitch");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr);
			WorldStateInvisibleSwitch.NativeFieldInfoPtr_Switchables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, "Switchables");
			WorldStateInvisibleSwitch.NativeFieldInfoPtr_SwitchDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, "SwitchDefinition");
			WorldStateInvisibleSwitch.NativeFieldInfoPtr_PressDownEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, "PressDownEvent");
			WorldStateInvisibleSwitch.NativeFieldInfoPtr_PressUpEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, "PressUpEvent");
			WorldStateInvisibleSwitch.NativeFieldInfoPtr__switchEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, "_switchEnabled");
			WorldStateInvisibleSwitch.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, "_model");
			WorldStateInvisibleSwitch.NativeFieldInfoPtr_OnUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, "OnUp");
			WorldStateInvisibleSwitch.NativeFieldInfoPtr_OnUpImmediate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, "OnUpImmediate");
			WorldStateInvisibleSwitch.NativeFieldInfoPtr_OnDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, "OnDown");
			WorldStateInvisibleSwitch.NativeFieldInfoPtr_OnDownImmediate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, "OnDownImmediate");
			WorldStateInvisibleSwitch.NativeFieldInfoPtr__started = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, "_started");
			WorldStateInvisibleSwitch.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, 100675693);
			WorldStateInvisibleSwitch.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, 100675694);
			WorldStateInvisibleSwitch.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_WorldSwitchModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, 100675695);
			WorldStateInvisibleSwitch.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_WorldSwitchModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, 100675696);
			WorldStateInvisibleSwitch.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, 100675697);
			WorldStateInvisibleSwitch.NativeMethodInfoPtr_OnEnable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, 100675698);
			WorldStateInvisibleSwitch.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, 100675699);
			WorldStateInvisibleSwitch.NativeMethodInfoPtr_SendSwitchActivatedAnalyticsEvent_Private_Void_WorldSwitchDefinition_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, 100675700);
			WorldStateInvisibleSwitch.NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, 100675701);
			WorldStateInvisibleSwitch.NativeMethodInfoPtr_SetStateForAll_Private_Void_State_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, 100675702);
			WorldStateInvisibleSwitch.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr, 100675703);
		}

		// Token: 0x0600600B RID: 24587 RVA: 0x0020F86C File Offset: 0x0020DA6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141992, XrefRangeEnd = 141998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldStateInvisibleSwitch.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600600C RID: 24588 RVA: 0x0020F8A0 File Offset: 0x0020DAA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141998, XrefRangeEnd = 142008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldStateInvisibleSwitch.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600600D RID: 24589 RVA: 0x0020F8D4 File Offset: 0x0020DAD4
		[CallerCount(0)]
		public unsafe virtual void InitModel(WorldSwitchModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldStateInvisibleSwitch.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_WorldSwitchModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600600E RID: 24590 RVA: 0x0020F918 File Offset: 0x0020DB18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(WorldSwitchModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldStateInvisibleSwitch.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_WorldSwitchModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600600F RID: 24591 RVA: 0x0020F95C File Offset: 0x0020DB5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142008, XrefRangeEnd = 142011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldStateInvisibleSwitch.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006010 RID: 24592 RVA: 0x0020F990 File Offset: 0x0020DB90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142011, XrefRangeEnd = 142012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldStateInvisibleSwitch.NativeMethodInfoPtr_OnEnable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006011 RID: 24593 RVA: 0x0020F9C4 File Offset: 0x0020DBC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 142018, RefRangeEnd = 142020, XrefRangeStart = 142012, XrefRangeEnd = 142018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Activate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldStateInvisibleSwitch.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006012 RID: 24594 RVA: 0x0020F9F8 File Offset: 0x0020DBF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142033, RefRangeEnd = 142034, XrefRangeStart = 142020, XrefRangeEnd = 142033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendSwitchActivatedAnalyticsEvent(WorldSwitchDefinition switchDefinition, SwitchHandler.State newState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(switchDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldStateInvisibleSwitch.NativeMethodInfoPtr_SendSwitchActivatedAnalyticsEvent_Private_Void_WorldSwitchDefinition_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006013 RID: 24595 RVA: 0x0020FA48 File Offset: 0x0020DC48
		[CallerCount(354)]
		[CachedScanResults(RefRangeStart = 44584, RefRangeEnd = 44938, XrefRangeStart = 44584, XrefRangeEnd = 44938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual GameObject GetCustomGuiPrefab()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldStateInvisibleSwitch.NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06006014 RID: 24596 RVA: 0x0020FA88 File Offset: 0x0020DC88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 142036, RefRangeEnd = 142038, XrefRangeStart = 142034, XrefRangeEnd = 142036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStateForAll(SwitchHandler.State state, bool immediate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref state;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref immediate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldStateInvisibleSwitch.NativeMethodInfoPtr_SetStateForAll_Private_Void_State_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006015 RID: 24597 RVA: 0x0020FAD4 File Offset: 0x0020DCD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142038, XrefRangeEnd = 142039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldStateInvisibleSwitch() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldStateInvisibleSwitch>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldStateInvisibleSwitch.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006016 RID: 24598 RVA: 0x00034576 File Offset: 0x00032776
		public WorldStateInvisibleSwitch(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001ED3 RID: 7891
		// (get) Token: 0x06006017 RID: 24599 RVA: 0x0020FB10 File Offset: 0x0020DD10
		// (set) Token: 0x06006018 RID: 24600 RVA: 0x0003457F File Offset: 0x0003277F
		public unsafe Il2CppReferenceArray<SwitchHandler.Switchable> Switchables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr_Switchables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SwitchHandler.Switchable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr_Switchables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001ED4 RID: 7892
		// (get) Token: 0x06006019 RID: 24601 RVA: 0x0020FB40 File Offset: 0x0020DD40
		// (set) Token: 0x0600601A RID: 24602 RVA: 0x0003459E File Offset: 0x0003279E
		public unsafe WorldSwitchDefinition SwitchDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr_SwitchDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldSwitchDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr_SwitchDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001ED5 RID: 7893
		// (get) Token: 0x0600601B RID: 24603 RVA: 0x0020FB70 File Offset: 0x0020DD70
		// (set) Token: 0x0600601C RID: 24604 RVA: 0x000345BD File Offset: 0x000327BD
		public unsafe WorldSwitchEventProducer PressDownEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr_PressDownEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldSwitchEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr_PressDownEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001ED6 RID: 7894
		// (get) Token: 0x0600601D RID: 24605 RVA: 0x0020FBA0 File Offset: 0x0020DDA0
		// (set) Token: 0x0600601E RID: 24606 RVA: 0x000345DC File Offset: 0x000327DC
		public unsafe WorldSwitchEventProducer PressUpEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr_PressUpEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldSwitchEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr_PressUpEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001ED7 RID: 7895
		// (get) Token: 0x0600601F RID: 24607 RVA: 0x0020FBD0 File Offset: 0x0020DDD0
		// (set) Token: 0x06006020 RID: 24608 RVA: 0x000345FB File Offset: 0x000327FB
		public unsafe bool _switchEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr__switchEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr__switchEnabled)) = value;
			}
		}

		// Token: 0x17001ED8 RID: 7896
		// (get) Token: 0x06006021 RID: 24609 RVA: 0x0020FBF8 File Offset: 0x0020DDF8
		// (set) Token: 0x06006022 RID: 24610 RVA: 0x00034616 File Offset: 0x00032816
		public unsafe WorldSwitchModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldSwitchModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001ED9 RID: 7897
		// (get) Token: 0x06006023 RID: 24611 RVA: 0x0020FC28 File Offset: 0x0020DE28
		// (set) Token: 0x06006024 RID: 24612 RVA: 0x00034635 File Offset: 0x00032835
		public unsafe UnityEvent OnUp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr_OnUp);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr_OnUp), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EDA RID: 7898
		// (get) Token: 0x06006025 RID: 24613 RVA: 0x0020FC58 File Offset: 0x0020DE58
		// (set) Token: 0x06006026 RID: 24614 RVA: 0x00034654 File Offset: 0x00032854
		public unsafe UnityEvent OnUpImmediate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr_OnUpImmediate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr_OnUpImmediate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EDB RID: 7899
		// (get) Token: 0x06006027 RID: 24615 RVA: 0x0020FC88 File Offset: 0x0020DE88
		// (set) Token: 0x06006028 RID: 24616 RVA: 0x00034673 File Offset: 0x00032873
		public unsafe UnityEvent OnDown
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr_OnDown);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr_OnDown), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EDC RID: 7900
		// (get) Token: 0x06006029 RID: 24617 RVA: 0x0020FCB8 File Offset: 0x0020DEB8
		// (set) Token: 0x0600602A RID: 24618 RVA: 0x00034692 File Offset: 0x00032892
		public unsafe UnityEvent OnDownImmediate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr_OnDownImmediate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr_OnDownImmediate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EDD RID: 7901
		// (get) Token: 0x0600602B RID: 24619 RVA: 0x0020FCE8 File Offset: 0x0020DEE8
		// (set) Token: 0x0600602C RID: 24620 RVA: 0x000346B1 File Offset: 0x000328B1
		public unsafe bool _started
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr__started);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldStateInvisibleSwitch.NativeFieldInfoPtr__started)) = value;
			}
		}

		// Token: 0x04003EBA RID: 16058
		private static readonly IntPtr NativeFieldInfoPtr_Switchables;

		// Token: 0x04003EBB RID: 16059
		private static readonly IntPtr NativeFieldInfoPtr_SwitchDefinition;

		// Token: 0x04003EBC RID: 16060
		private static readonly IntPtr NativeFieldInfoPtr_PressDownEvent;

		// Token: 0x04003EBD RID: 16061
		private static readonly IntPtr NativeFieldInfoPtr_PressUpEvent;

		// Token: 0x04003EBE RID: 16062
		private static readonly IntPtr NativeFieldInfoPtr__switchEnabled;

		// Token: 0x04003EBF RID: 16063
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x04003EC0 RID: 16064
		private static readonly IntPtr NativeFieldInfoPtr_OnUp;

		// Token: 0x04003EC1 RID: 16065
		private static readonly IntPtr NativeFieldInfoPtr_OnUpImmediate;

		// Token: 0x04003EC2 RID: 16066
		private static readonly IntPtr NativeFieldInfoPtr_OnDown;

		// Token: 0x04003EC3 RID: 16067
		private static readonly IntPtr NativeFieldInfoPtr_OnDownImmediate;

		// Token: 0x04003EC4 RID: 16068
		private static readonly IntPtr NativeFieldInfoPtr__started;

		// Token: 0x04003EC5 RID: 16069
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04003EC6 RID: 16070
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x04003EC7 RID: 16071
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_WorldSwitchModel_0;

		// Token: 0x04003EC8 RID: 16072
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_WorldSwitchModel_0;

		// Token: 0x04003EC9 RID: 16073
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x04003ECA RID: 16074
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Void_0;

		// Token: 0x04003ECB RID: 16075
		private static readonly IntPtr NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0;

		// Token: 0x04003ECC RID: 16076
		private static readonly IntPtr NativeMethodInfoPtr_SendSwitchActivatedAnalyticsEvent_Private_Void_WorldSwitchDefinition_State_0;

		// Token: 0x04003ECD RID: 16077
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0;

		// Token: 0x04003ECE RID: 16078
		private static readonly IntPtr NativeMethodInfoPtr_SetStateForAll_Private_Void_State_Boolean_0;

		// Token: 0x04003ECF RID: 16079
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
