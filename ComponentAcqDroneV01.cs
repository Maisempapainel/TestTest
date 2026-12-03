using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A77 RID: 2679
	public class ComponentAcqDroneV01 : PersistedDataSet
	{
		// Token: 0x0600D9FE RID: 55806 RVA: 0x0039ECAC File Offset: 0x0039CEAC
		// Note: this type is marked as 'beforefieldinit'.
		static ComponentAcqDroneV01()
		{
			Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ComponentAcqDroneV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr);
			ComponentAcqDroneV01.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, "TypeId");
			ComponentAcqDroneV01.NativeFieldInfoPtr_ActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, "ActorId");
			ComponentAcqDroneV01.NativeFieldInfoPtr_Pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, "Pos");
			ComponentAcqDroneV01.NativeFieldInfoPtr_Rot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, "Rot");
			ComponentAcqDroneV01.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, "SceneGroup");
			ComponentAcqDroneV01.NativeFieldInfoPtr_IsInReverse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, "IsInReverse");
			ComponentAcqDroneV01.NativeFieldInfoPtr_CurrentSplineIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, "CurrentSplineIndex");
			ComponentAcqDroneV01.NativeFieldInfoPtr_CurrentWaitTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, "CurrentWaitTime");
			ComponentAcqDroneV01.NativeFieldInfoPtr_Awarded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, "Awarded");
			ComponentAcqDroneV01.NativeFieldInfoPtr_SpawnerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, "SpawnerId");
			ComponentAcqDroneV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, 100689512);
			ComponentAcqDroneV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, 100689513);
			ComponentAcqDroneV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, 100689514);
			ComponentAcqDroneV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, 100689515);
			ComponentAcqDroneV01.NativeMethodInfoPtr_Load_Public_Static_ComponentAcqDroneV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, 100689516);
			ComponentAcqDroneV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ComponentAcqDroneV01_ComponentAcqDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, 100689517);
			ComponentAcqDroneV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr, 100689518);
		}

		// Token: 0x1700451D RID: 17693
		// (get) Token: 0x0600D9FF RID: 55807 RVA: 0x0039EE30 File Offset: 0x0039D030
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262445, XrefRangeEnd = 262447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ComponentAcqDroneV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700451E RID: 17694
		// (get) Token: 0x0600DA00 RID: 55808 RVA: 0x0039EE74 File Offset: 0x0039D074
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ComponentAcqDroneV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DA01 RID: 55809 RVA: 0x0039EEBC File Offset: 0x0039D0BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262447, XrefRangeEnd = 262460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ComponentAcqDroneV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA02 RID: 55810 RVA: 0x0039EF0C File Offset: 0x0039D10C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262460, XrefRangeEnd = 262463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ComponentAcqDroneV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA03 RID: 55811 RVA: 0x0039EF5C File Offset: 0x0039D15C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262463, XrefRangeEnd = 262477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ComponentAcqDroneV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneV01.NativeMethodInfoPtr_Load_Public_Static_ComponentAcqDroneV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComponentAcqDroneV01>(intPtr3) : null;
		}

		// Token: 0x0600DA04 RID: 55812 RVA: 0x0039EFA0 File Offset: 0x0039D1A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 262493, RefRangeEnd = 262495, XrefRangeStart = 262477, XrefRangeEnd = 262493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(ComponentAcqDroneV01 expected, ComponentAcqDroneV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ComponentAcqDroneV01_ComponentAcqDroneV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA05 RID: 55813 RVA: 0x0039EFE8 File Offset: 0x0039D1E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 262505, RefRangeEnd = 262506, XrefRangeStart = 262495, XrefRangeEnd = 262505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComponentAcqDroneV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComponentAcqDroneV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA06 RID: 55814 RVA: 0x00074670 File Offset: 0x00072870
		public ComponentAcqDroneV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004513 RID: 17683
		// (get) Token: 0x0600DA07 RID: 55815 RVA: 0x0039F024 File Offset: 0x0039D224
		// (set) Token: 0x0600DA08 RID: 55816 RVA: 0x00074679 File Offset: 0x00072879
		public unsafe int TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x17004514 RID: 17684
		// (get) Token: 0x0600DA09 RID: 55817 RVA: 0x0039F04C File Offset: 0x0039D24C
		// (set) Token: 0x0600DA0A RID: 55818 RVA: 0x00074694 File Offset: 0x00072894
		public unsafe long ActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_ActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_ActorId)) = value;
			}
		}

		// Token: 0x17004515 RID: 17685
		// (get) Token: 0x0600DA0B RID: 55819 RVA: 0x0039F074 File Offset: 0x0039D274
		// (set) Token: 0x0600DA0C RID: 55820 RVA: 0x000746AF File Offset: 0x000728AF
		public unsafe Vector3V01 Pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_Pos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_Pos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004516 RID: 17686
		// (get) Token: 0x0600DA0D RID: 55821 RVA: 0x0039F0A4 File Offset: 0x0039D2A4
		// (set) Token: 0x0600DA0E RID: 55822 RVA: 0x000746CE File Offset: 0x000728CE
		public unsafe Vector3V01 Rot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_Rot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_Rot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004517 RID: 17687
		// (get) Token: 0x0600DA0F RID: 55823 RVA: 0x0039F0D4 File Offset: 0x0039D2D4
		// (set) Token: 0x0600DA10 RID: 55824 RVA: 0x000746ED File Offset: 0x000728ED
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x17004518 RID: 17688
		// (get) Token: 0x0600DA11 RID: 55825 RVA: 0x0039F0FC File Offset: 0x0039D2FC
		// (set) Token: 0x0600DA12 RID: 55826 RVA: 0x00074708 File Offset: 0x00072908
		public unsafe bool IsInReverse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_IsInReverse);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_IsInReverse)) = value;
			}
		}

		// Token: 0x17004519 RID: 17689
		// (get) Token: 0x0600DA13 RID: 55827 RVA: 0x0039F124 File Offset: 0x0039D324
		// (set) Token: 0x0600DA14 RID: 55828 RVA: 0x00074723 File Offset: 0x00072923
		public unsafe int CurrentSplineIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_CurrentSplineIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_CurrentSplineIndex)) = value;
			}
		}

		// Token: 0x1700451A RID: 17690
		// (get) Token: 0x0600DA15 RID: 55829 RVA: 0x0039F14C File Offset: 0x0039D34C
		// (set) Token: 0x0600DA16 RID: 55830 RVA: 0x0007473E File Offset: 0x0007293E
		public unsafe double CurrentWaitTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_CurrentWaitTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_CurrentWaitTime)) = value;
			}
		}

		// Token: 0x1700451B RID: 17691
		// (get) Token: 0x0600DA17 RID: 55831 RVA: 0x0039F174 File Offset: 0x0039D374
		// (set) Token: 0x0600DA18 RID: 55832 RVA: 0x00074759 File Offset: 0x00072959
		public unsafe bool Awarded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_Awarded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_Awarded)) = value;
			}
		}

		// Token: 0x1700451C RID: 17692
		// (get) Token: 0x0600DA19 RID: 55833 RVA: 0x0039F19C File Offset: 0x0039D39C
		// (set) Token: 0x0600DA1A RID: 55834 RVA: 0x00074774 File Offset: 0x00072974
		public unsafe string SpawnerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_SpawnerId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneV01.NativeFieldInfoPtr_SpawnerId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04008E13 RID: 36371
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x04008E14 RID: 36372
		private static readonly IntPtr NativeFieldInfoPtr_ActorId;

		// Token: 0x04008E15 RID: 36373
		private static readonly IntPtr NativeFieldInfoPtr_Pos;

		// Token: 0x04008E16 RID: 36374
		private static readonly IntPtr NativeFieldInfoPtr_Rot;

		// Token: 0x04008E17 RID: 36375
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x04008E18 RID: 36376
		private static readonly IntPtr NativeFieldInfoPtr_IsInReverse;

		// Token: 0x04008E19 RID: 36377
		private static readonly IntPtr NativeFieldInfoPtr_CurrentSplineIndex;

		// Token: 0x04008E1A RID: 36378
		private static readonly IntPtr NativeFieldInfoPtr_CurrentWaitTime;

		// Token: 0x04008E1B RID: 36379
		private static readonly IntPtr NativeFieldInfoPtr_Awarded;

		// Token: 0x04008E1C RID: 36380
		private static readonly IntPtr NativeFieldInfoPtr_SpawnerId;

		// Token: 0x04008E1D RID: 36381
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008E1E RID: 36382
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008E1F RID: 36383
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008E20 RID: 36384
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008E21 RID: 36385
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_ComponentAcqDroneV01_BinaryReader_0;

		// Token: 0x04008E22 RID: 36386
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ComponentAcqDroneV01_ComponentAcqDroneV01_0;

		// Token: 0x04008E23 RID: 36387
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
