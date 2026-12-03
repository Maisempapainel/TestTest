using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher
{
	// Token: 0x0200037F RID: 895
	public class GameSettingsDirector : SRBehaviour
	{
		// Token: 0x06004EEF RID: 20207 RVA: 0x001DC728 File Offset: 0x001DA928
		// Note: this type is marked as 'beforefieldinit'.
		static GameSettingsDirector()
		{
			Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher", "GameSettingsDirector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr);
			GameSettingsDirector.NativeFieldInfoPtr_tutorialsEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, "tutorialsEnabled");
			GameSettingsDirector.NativeFieldInfoPtr_tarrEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, "tarrEnabled");
			GameSettingsDirector.NativeFieldInfoPtr_feralEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, "feralEnabled");
			GameSettingsDirector.NativeFieldInfoPtr_subtitlesEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, "subtitlesEnabled");
			GameSettingsDirector.NativeFieldInfoPtr_damageMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, "damageMultiplier");
			GameSettingsDirector.NativeFieldInfoPtr_gameIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, "gameIcon");
			GameSettingsDirector.NativeFieldInfoPtr_gameIconCollection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, "gameIconCollection");
			GameSettingsDirector.NativeFieldInfoPtr_GameSettingsUpdatedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, "GameSettingsUpdatedEvent");
			GameSettingsDirector.NativeMethodInfoPtr_add_GameSettingsUpdatedEvent_Public_add_Void_EventHandler_1_GameSettingsDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, 100674166);
			GameSettingsDirector.NativeMethodInfoPtr_remove_GameSettingsUpdatedEvent_Public_rem_Void_EventHandler_1_GameSettingsDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, 100674167);
			GameSettingsDirector.NativeMethodInfoPtr_get_TutorialsEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, 100674168);
			GameSettingsDirector.NativeMethodInfoPtr_set_TutorialsEnabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, 100674169);
			GameSettingsDirector.NativeMethodInfoPtr_get_TarrEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, 100674170);
			GameSettingsDirector.NativeMethodInfoPtr_set_TarrEnabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, 100674171);
			GameSettingsDirector.NativeMethodInfoPtr_get_FeralEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, 100674172);
			GameSettingsDirector.NativeMethodInfoPtr_set_FeralEnabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, 100674173);
			GameSettingsDirector.NativeMethodInfoPtr_get_SubtitlesEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, 100674174);
			GameSettingsDirector.NativeMethodInfoPtr_get_DamageMultiplier_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, 100674175);
			GameSettingsDirector.NativeMethodInfoPtr_get_GameIcon_Public_get_GameIconDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, 100674176);
			GameSettingsDirector.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, 100674177);
			GameSettingsDirector.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, 100674178);
			GameSettingsDirector.NativeMethodInfoPtr_OnGameSettingsUpdated_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, 100674179);
			GameSettingsDirector.NativeMethodInfoPtr_OnGameSettingsUpdated_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, 100674180);
			GameSettingsDirector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr, 100674181);
		}

		// Token: 0x06004EF0 RID: 20208 RVA: 0x001DC938 File Offset: 0x001DAB38
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 127267, RefRangeEnd = 127270, XrefRangeStart = 127262, XrefRangeEnd = 127267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_GameSettingsUpdatedEvent(EventHandler<GameSettingsDirector> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsDirector.NativeMethodInfoPtr_add_GameSettingsUpdatedEvent_Public_add_Void_EventHandler_1_GameSettingsDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EF1 RID: 20209 RVA: 0x001DC97C File Offset: 0x001DAB7C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 127275, RefRangeEnd = 127278, XrefRangeStart = 127270, XrefRangeEnd = 127275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_GameSettingsUpdatedEvent(EventHandler<GameSettingsDirector> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsDirector.NativeMethodInfoPtr_remove_GameSettingsUpdatedEvent_Public_rem_Void_EventHandler_1_GameSettingsDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001953 RID: 6483
		// (get) Token: 0x06004EF2 RID: 20210 RVA: 0x001DC9C0 File Offset: 0x001DABC0
		// (set) Token: 0x06004EF3 RID: 20211 RVA: 0x001DC9FC File Offset: 0x001DABFC
		public unsafe bool TutorialsEnabled
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127278, XrefRangeEnd = 127282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsDirector.NativeMethodInfoPtr_get_TutorialsEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127282, XrefRangeEnd = 127286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsDirector.NativeMethodInfoPtr_set_TutorialsEnabled_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001954 RID: 6484
		// (get) Token: 0x06004EF4 RID: 20212 RVA: 0x001DCA3C File Offset: 0x001DAC3C
		// (set) Token: 0x06004EF5 RID: 20213 RVA: 0x001DCA78 File Offset: 0x001DAC78
		public unsafe bool TarrEnabled
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 127290, RefRangeEnd = 127299, XrefRangeStart = 127286, XrefRangeEnd = 127290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsDirector.NativeMethodInfoPtr_get_TarrEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127299, XrefRangeEnd = 127303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsDirector.NativeMethodInfoPtr_set_TarrEnabled_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001955 RID: 6485
		// (get) Token: 0x06004EF6 RID: 20214 RVA: 0x001DCAB8 File Offset: 0x001DACB8
		// (set) Token: 0x06004EF7 RID: 20215 RVA: 0x001DCAF4 File Offset: 0x001DACF4
		public unsafe bool FeralEnabled
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 127307, RefRangeEnd = 127314, XrefRangeStart = 127303, XrefRangeEnd = 127307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsDirector.NativeMethodInfoPtr_get_FeralEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127314, XrefRangeEnd = 127318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsDirector.NativeMethodInfoPtr_set_FeralEnabled_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001956 RID: 6486
		// (get) Token: 0x06004EF8 RID: 20216 RVA: 0x001DCB34 File Offset: 0x001DAD34
		public unsafe bool SubtitlesEnabled
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127318, XrefRangeEnd = 127322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsDirector.NativeMethodInfoPtr_get_SubtitlesEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001957 RID: 6487
		// (get) Token: 0x06004EF9 RID: 20217 RVA: 0x001DCB70 File Offset: 0x001DAD70
		public unsafe float DamageMultiplier
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 127326, RefRangeEnd = 127328, XrefRangeStart = 127322, XrefRangeEnd = 127326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsDirector.NativeMethodInfoPtr_get_DamageMultiplier_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001958 RID: 6488
		// (get) Token: 0x06004EFA RID: 20218 RVA: 0x001DCBAC File Offset: 0x001DADAC
		public unsafe GameIconDefinition GameIcon
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 127348, RefRangeEnd = 127349, XrefRangeStart = 127328, XrefRangeEnd = 127348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsDirector.NativeMethodInfoPtr_get_GameIcon_Public_get_GameIconDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameIconDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x06004EFB RID: 20219 RVA: 0x001DCBEC File Offset: 0x001DADEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127349, XrefRangeEnd = 127392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsDirector.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EFC RID: 20220 RVA: 0x001DCC20 File Offset: 0x001DAE20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127392, XrefRangeEnd = 127435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsDirector.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EFD RID: 20221 RVA: 0x001DCC54 File Offset: 0x001DAE54
		[CallerCount(0)]
		public unsafe void OnGameSettingsUpdated(bool val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsDirector.NativeMethodInfoPtr_OnGameSettingsUpdated_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EFE RID: 20222 RVA: 0x001DCC94 File Offset: 0x001DAE94
		[CallerCount(0)]
		public unsafe void OnGameSettingsUpdated(float val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsDirector.NativeMethodInfoPtr_OnGameSettingsUpdated_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EFF RID: 20223 RVA: 0x001DCCD4 File Offset: 0x001DAED4
		[CallerCount(125)]
		[CachedScanResults(RefRangeStart = 40248, RefRangeEnd = 40373, XrefRangeStart = 40248, XrefRangeEnd = 40373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameSettingsDirector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameSettingsDirector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSettingsDirector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004F00 RID: 20224 RVA: 0x0002A811 File Offset: 0x00028A11
		public GameSettingsDirector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700194B RID: 6475
		// (get) Token: 0x06004F01 RID: 20225 RVA: 0x001DCD10 File Offset: 0x001DAF10
		// (set) Token: 0x06004F02 RID: 20226 RVA: 0x0002A81A File Offset: 0x00028A1A
		public unsafe ScriptedBool tutorialsEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsDirector.NativeFieldInfoPtr_tutorialsEnabled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsDirector.NativeFieldInfoPtr_tutorialsEnabled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700194C RID: 6476
		// (get) Token: 0x06004F03 RID: 20227 RVA: 0x001DCD40 File Offset: 0x001DAF40
		// (set) Token: 0x06004F04 RID: 20228 RVA: 0x0002A839 File Offset: 0x00028A39
		public unsafe ScriptedBool tarrEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsDirector.NativeFieldInfoPtr_tarrEnabled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsDirector.NativeFieldInfoPtr_tarrEnabled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700194D RID: 6477
		// (get) Token: 0x06004F05 RID: 20229 RVA: 0x001DCD70 File Offset: 0x001DAF70
		// (set) Token: 0x06004F06 RID: 20230 RVA: 0x0002A858 File Offset: 0x00028A58
		public unsafe ScriptedBool feralEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsDirector.NativeFieldInfoPtr_feralEnabled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsDirector.NativeFieldInfoPtr_feralEnabled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700194E RID: 6478
		// (get) Token: 0x06004F07 RID: 20231 RVA: 0x001DCDA0 File Offset: 0x001DAFA0
		// (set) Token: 0x06004F08 RID: 20232 RVA: 0x0002A877 File Offset: 0x00028A77
		public unsafe ScriptedBool subtitlesEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsDirector.NativeFieldInfoPtr_subtitlesEnabled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsDirector.NativeFieldInfoPtr_subtitlesEnabled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700194F RID: 6479
		// (get) Token: 0x06004F09 RID: 20233 RVA: 0x001DCDD0 File Offset: 0x001DAFD0
		// (set) Token: 0x06004F0A RID: 20234 RVA: 0x0002A896 File Offset: 0x00028A96
		public unsafe ScriptedFloat damageMultiplier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsDirector.NativeFieldInfoPtr_damageMultiplier);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsDirector.NativeFieldInfoPtr_damageMultiplier), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001950 RID: 6480
		// (get) Token: 0x06004F0B RID: 20235 RVA: 0x001DCE00 File Offset: 0x001DB000
		// (set) Token: 0x06004F0C RID: 20236 RVA: 0x0002A8B5 File Offset: 0x00028AB5
		public unsafe ScriptedFloat gameIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsDirector.NativeFieldInfoPtr_gameIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsDirector.NativeFieldInfoPtr_gameIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001951 RID: 6481
		// (get) Token: 0x06004F0D RID: 20237 RVA: 0x001DCE30 File Offset: 0x001DB030
		// (set) Token: 0x06004F0E RID: 20238 RVA: 0x0002A8D4 File Offset: 0x00028AD4
		public unsafe GameIconDefinitionCollection gameIconCollection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsDirector.NativeFieldInfoPtr_gameIconCollection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameIconDefinitionCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsDirector.NativeFieldInfoPtr_gameIconCollection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001952 RID: 6482
		// (get) Token: 0x06004F0F RID: 20239 RVA: 0x001DCE60 File Offset: 0x001DB060
		// (set) Token: 0x06004F10 RID: 20240 RVA: 0x0002A8F3 File Offset: 0x00028AF3
		public unsafe EventHandler<GameSettingsDirector> GameSettingsUpdatedEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsDirector.NativeFieldInfoPtr_GameSettingsUpdatedEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler<GameSettingsDirector>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSettingsDirector.NativeFieldInfoPtr_GameSettingsUpdatedEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003473 RID: 13427
		private static readonly IntPtr NativeFieldInfoPtr_tutorialsEnabled;

		// Token: 0x04003474 RID: 13428
		private static readonly IntPtr NativeFieldInfoPtr_tarrEnabled;

		// Token: 0x04003475 RID: 13429
		private static readonly IntPtr NativeFieldInfoPtr_feralEnabled;

		// Token: 0x04003476 RID: 13430
		private static readonly IntPtr NativeFieldInfoPtr_subtitlesEnabled;

		// Token: 0x04003477 RID: 13431
		private static readonly IntPtr NativeFieldInfoPtr_damageMultiplier;

		// Token: 0x04003478 RID: 13432
		private static readonly IntPtr NativeFieldInfoPtr_gameIcon;

		// Token: 0x04003479 RID: 13433
		private static readonly IntPtr NativeFieldInfoPtr_gameIconCollection;

		// Token: 0x0400347A RID: 13434
		private static readonly IntPtr NativeFieldInfoPtr_GameSettingsUpdatedEvent;

		// Token: 0x0400347B RID: 13435
		private static readonly IntPtr NativeMethodInfoPtr_add_GameSettingsUpdatedEvent_Public_add_Void_EventHandler_1_GameSettingsDirector_0;

		// Token: 0x0400347C RID: 13436
		private static readonly IntPtr NativeMethodInfoPtr_remove_GameSettingsUpdatedEvent_Public_rem_Void_EventHandler_1_GameSettingsDirector_0;

		// Token: 0x0400347D RID: 13437
		private static readonly IntPtr NativeMethodInfoPtr_get_TutorialsEnabled_Public_get_Boolean_0;

		// Token: 0x0400347E RID: 13438
		private static readonly IntPtr NativeMethodInfoPtr_set_TutorialsEnabled_Public_set_Void_Boolean_0;

		// Token: 0x0400347F RID: 13439
		private static readonly IntPtr NativeMethodInfoPtr_get_TarrEnabled_Public_get_Boolean_0;

		// Token: 0x04003480 RID: 13440
		private static readonly IntPtr NativeMethodInfoPtr_set_TarrEnabled_Public_set_Void_Boolean_0;

		// Token: 0x04003481 RID: 13441
		private static readonly IntPtr NativeMethodInfoPtr_get_FeralEnabled_Public_get_Boolean_0;

		// Token: 0x04003482 RID: 13442
		private static readonly IntPtr NativeMethodInfoPtr_set_FeralEnabled_Public_set_Void_Boolean_0;

		// Token: 0x04003483 RID: 13443
		private static readonly IntPtr NativeMethodInfoPtr_get_SubtitlesEnabled_Public_get_Boolean_0;

		// Token: 0x04003484 RID: 13444
		private static readonly IntPtr NativeMethodInfoPtr_get_DamageMultiplier_Public_get_Single_0;

		// Token: 0x04003485 RID: 13445
		private static readonly IntPtr NativeMethodInfoPtr_get_GameIcon_Public_get_GameIconDefinition_0;

		// Token: 0x04003486 RID: 13446
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04003487 RID: 13447
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04003488 RID: 13448
		private static readonly IntPtr NativeMethodInfoPtr_OnGameSettingsUpdated_Private_Void_Boolean_0;

		// Token: 0x04003489 RID: 13449
		private static readonly IntPtr NativeMethodInfoPtr_OnGameSettingsUpdated_Private_Void_Single_0;

		// Token: 0x0400348A RID: 13450
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
