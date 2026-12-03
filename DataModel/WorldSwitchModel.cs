using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D55 RID: 3413
	public class WorldSwitchModel : Il2CppSystem.Object
	{
		// Token: 0x060119D4 RID: 72148 RVA: 0x00472688 File Offset: 0x00470888
		// Note: this type is marked as 'beforefieldinit'.
		static WorldSwitchModel()
		{
			Il2CppClassPointerStore<WorldSwitchModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "WorldSwitchModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldSwitchModel>.NativeClassPtr);
			WorldSwitchModel.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldSwitchModel>.NativeClassPtr, "state");
			WorldSwitchModel.NativeFieldInfoPtr_gameObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldSwitchModel>.NativeClassPtr, "gameObj");
			WorldSwitchModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldSwitchModel>.NativeClassPtr, 100698082);
			WorldSwitchModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldSwitchModel>.NativeClassPtr, 100698083);
			WorldSwitchModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldSwitchModel>.NativeClassPtr, 100698084);
			WorldSwitchModel.NativeMethodInfoPtr_GetGameObject_Public_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldSwitchModel>.NativeClassPtr, 100698085);
			WorldSwitchModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldSwitchModel>.NativeClassPtr, 100698086);
			WorldSwitchModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldSwitchModel>.NativeClassPtr, 100698087);
			WorldSwitchModel.NativeMethodInfoPtr_Push_Public_Void_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldSwitchModel>.NativeClassPtr, 100698088);
			WorldSwitchModel.NativeMethodInfoPtr_Pull_Public_Void_byref_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldSwitchModel>.NativeClassPtr, 100698089);
		}

		// Token: 0x060119D5 RID: 72149 RVA: 0x00472780 File Offset: 0x00470980
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldSwitchModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldSwitchModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldSwitchModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060119D6 RID: 72150 RVA: 0x004727BC File Offset: 0x004709BC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 112187, RefRangeEnd = 112198, XrefRangeStart = 112187, XrefRangeEnd = 112198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGameObject(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldSwitchModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060119D7 RID: 72151 RVA: 0x00472800 File Offset: 0x00470A00
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 144205, RefRangeEnd = 144211, XrefRangeStart = 144205, XrefRangeEnd = 144211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldSwitchModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060119D8 RID: 72152 RVA: 0x00472834 File Offset: 0x00470A34
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameObject GetGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldSwitchModel.NativeMethodInfoPtr_GetGameObject_Public_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060119D9 RID: 72153 RVA: 0x00472874 File Offset: 0x00470A74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 354485, RefRangeEnd = 354486, XrefRangeStart = 354474, XrefRangeEnd = 354485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldSwitchModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060119DA RID: 72154 RVA: 0x004728A8 File Offset: 0x00470AA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 354497, RefRangeEnd = 354498, XrefRangeStart = 354486, XrefRangeEnd = 354497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldSwitchModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060119DB RID: 72155 RVA: 0x004728DC File Offset: 0x00470ADC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 80669, RefRangeEnd = 80677, XrefRangeStart = 80669, XrefRangeEnd = 80677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(SwitchHandler.State state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldSwitchModel.NativeMethodInfoPtr_Push_Public_Void_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060119DC RID: 72156 RVA: 0x0047291C File Offset: 0x00470B1C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 339382, RefRangeEnd = 339385, XrefRangeStart = 339382, XrefRangeEnd = 339385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out SwitchHandler.State state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldSwitchModel.NativeMethodInfoPtr_Pull_Public_Void_byref_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060119DD RID: 72157 RVA: 0x00096A4D File Offset: 0x00094C4D
		public WorldSwitchModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005ACD RID: 23245
		// (get) Token: 0x060119DE RID: 72158 RVA: 0x0047295C File Offset: 0x00470B5C
		// (set) Token: 0x060119DF RID: 72159 RVA: 0x00096A56 File Offset: 0x00094C56
		public unsafe SwitchHandler.State state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldSwitchModel.NativeFieldInfoPtr_state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldSwitchModel.NativeFieldInfoPtr_state)) = value;
			}
		}

		// Token: 0x17005ACE RID: 23246
		// (get) Token: 0x060119E0 RID: 72160 RVA: 0x00472984 File Offset: 0x00470B84
		// (set) Token: 0x060119E1 RID: 72161 RVA: 0x00096A71 File Offset: 0x00094C71
		public unsafe GameObject gameObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldSwitchModel.NativeFieldInfoPtr_gameObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldSwitchModel.NativeFieldInfoPtr_gameObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B71F RID: 46879
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x0400B720 RID: 46880
		private static readonly IntPtr NativeFieldInfoPtr_gameObj;

		// Token: 0x0400B721 RID: 46881
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400B722 RID: 46882
		private static readonly IntPtr NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0;

		// Token: 0x0400B723 RID: 46883
		private static readonly IntPtr NativeMethodInfoPtr_RemoveGameObject_Public_Void_0;

		// Token: 0x0400B724 RID: 46884
		private static readonly IntPtr NativeMethodInfoPtr_GetGameObject_Public_GameObject_0;

		// Token: 0x0400B725 RID: 46885
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B726 RID: 46886
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B727 RID: 46887
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_State_0;

		// Token: 0x0400B728 RID: 46888
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_State_0;

		// Token: 0x020018C3 RID: 6339
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019DCA RID: 105930 RVA: 0x000D7FB2 File Offset: 0x000D61B2
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<WorldSwitchModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WorldSwitchModel>.NativeClassPtr, "Participant");
				WorldSwitchModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_WorldSwitchModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldSwitchModel.Participant>.NativeClassPtr, 100698090);
				WorldSwitchModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_WorldSwitchModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldSwitchModel.Participant>.NativeClassPtr, 100698091);
			}

			// Token: 0x06019DCB RID: 105931 RVA: 0x00602798 File Offset: 0x00600998
			[CallerCount(0)]
			public unsafe virtual void InitModel(WorldSwitchModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldSwitchModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_WorldSwitchModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019DCC RID: 105932 RVA: 0x006027E8 File Offset: 0x006009E8
			[CallerCount(0)]
			public unsafe virtual void SetModel(WorldSwitchModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldSwitchModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_WorldSwitchModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019DCD RID: 105933 RVA: 0x000D7FF0 File Offset: 0x000D61F0
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010AEA RID: 68330
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_WorldSwitchModel_0;

			// Token: 0x04010AEB RID: 68331
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_WorldSwitchModel_0;
		}
	}
}
