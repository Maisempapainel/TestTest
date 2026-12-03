using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x020008A4 RID: 2212
	public class DroneUIDefinitionSource : Object
	{
		// Token: 0x0600B381 RID: 45953 RVA: 0x00324034 File Offset: 0x00322234
		// Note: this type is marked as 'beforefieldinit'.
		static DroneUIDefinitionSource()
		{
			Il2CppClassPointerStore<DroneUIDefinitionSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneUIDefinitionSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneUIDefinitionSource>.NativeClassPtr);
			DroneUIDefinitionSource.NativeFieldInfoPtr__targetDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDefinitionSource>.NativeClassPtr, "_targetDefinitions");
			DroneUIDefinitionSource.NativeFieldInfoPtr__sourceDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDefinitionSource>.NativeClassPtr, "_sourceDefinitions");
			DroneUIDefinitionSource.NativeFieldInfoPtr__destinationDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDefinitionSource>.NativeClassPtr, "_destinationDefinitions");
			DroneUIDefinitionSource.NativeFieldInfoPtr__quantumCloudStorableTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDefinitionSource>.NativeClassPtr, "_quantumCloudStorableTypes");
			DroneUIDefinitionSource.NativeMethodInfoPtr__ctor_Public_Void_DroneTargetDefinitions_DroneSourceDefinitions_DroneSinkDefinitions_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDefinitionSource>.NativeClassPtr, 100685338);
			DroneUIDefinitionSource.NativeMethodInfoPtr_get_QuantumCloudStorableTypes_Public_Virtual_Final_New_get_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDefinitionSource>.NativeClassPtr, 100685339);
			DroneUIDefinitionSource.NativeMethodInfoPtr_FindTargetDefinition_Public_Virtual_Final_New_IDroneUIProgramDefinition_1_DroneTaskTargetType_DroneTaskTargetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDefinitionSource>.NativeClassPtr, 100685340);
			DroneUIDefinitionSource.NativeMethodInfoPtr_FindSourceDefinition_Public_Virtual_Final_New_IDroneUIProgramDefinition_1_DroneTaskSourceType_DroneTaskSourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDefinitionSource>.NativeClassPtr, 100685341);
			DroneUIDefinitionSource.NativeMethodInfoPtr_FindDestinationDefinition_Public_Virtual_Final_New_IDroneUIProgramDefinition_1_DroneTaskSinkType_DroneTaskSinkType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDefinitionSource>.NativeClassPtr, 100685342);
		}

		// Token: 0x0600B382 RID: 45954 RVA: 0x00324118 File Offset: 0x00322318
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 228261, RefRangeEnd = 228263, XrefRangeStart = 228256, XrefRangeEnd = 228261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneUIDefinitionSource(DroneTargetDefinitions targets, DroneSourceDefinitions sources, DroneSinkDefinitions destinations, IdentifiableTypeGroup quantumCloudStorableTypes) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneUIDefinitionSource>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(targets);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sources);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinations);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(quantumCloudStorableTypes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDefinitionSource.NativeMethodInfoPtr__ctor_Public_Void_DroneTargetDefinitions_DroneSourceDefinitions_DroneSinkDefinitions_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700385F RID: 14431
		// (get) Token: 0x0600B383 RID: 45955 RVA: 0x0032419C File Offset: 0x0032239C
		public unsafe virtual IdentifiableTypeGroup QuantumCloudStorableTypes
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDefinitionSource.NativeMethodInfoPtr_get_QuantumCloudStorableTypes_Public_Virtual_Final_New_get_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr3) : null;
			}
		}

		// Token: 0x0600B384 RID: 45956 RVA: 0x003241DC File Offset: 0x003223DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228263, XrefRangeEnd = 228270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDroneUIProgramDefinition<DroneTaskTargetType> FindTargetDefinition(DroneTaskTargetType target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref target;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDefinitionSource.NativeMethodInfoPtr_FindTargetDefinition_Public_Virtual_Final_New_IDroneUIProgramDefinition_1_DroneTaskTargetType_DroneTaskTargetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDroneUIProgramDefinition<DroneTaskTargetType>>(intPtr3) : null;
		}

		// Token: 0x0600B385 RID: 45957 RVA: 0x00324228 File Offset: 0x00322428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228270, XrefRangeEnd = 228277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDroneUIProgramDefinition<DroneTaskSourceType> FindSourceDefinition(DroneTaskSourceType source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref source;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDefinitionSource.NativeMethodInfoPtr_FindSourceDefinition_Public_Virtual_Final_New_IDroneUIProgramDefinition_1_DroneTaskSourceType_DroneTaskSourceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDroneUIProgramDefinition<DroneTaskSourceType>>(intPtr3) : null;
		}

		// Token: 0x0600B386 RID: 45958 RVA: 0x00324274 File Offset: 0x00322474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228277, XrefRangeEnd = 228284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDroneUIProgramDefinition<DroneTaskSinkType> FindDestinationDefinition(DroneTaskSinkType destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref destination;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDefinitionSource.NativeMethodInfoPtr_FindDestinationDefinition_Public_Virtual_Final_New_IDroneUIProgramDefinition_1_DroneTaskSinkType_DroneTaskSinkType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDroneUIProgramDefinition<DroneTaskSinkType>>(intPtr3) : null;
		}

		// Token: 0x0600B387 RID: 45959 RVA: 0x0005FD1C File Offset: 0x0005DF1C
		public DroneUIDefinitionSource(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700385B RID: 14427
		// (get) Token: 0x0600B388 RID: 45960 RVA: 0x003242C0 File Offset: 0x003224C0
		// (set) Token: 0x0600B389 RID: 45961 RVA: 0x0005FD25 File Offset: 0x0005DF25
		public unsafe DroneTargetDefinitions _targetDefinitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDefinitionSource.NativeFieldInfoPtr__targetDefinitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTargetDefinitions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDefinitionSource.NativeFieldInfoPtr__targetDefinitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700385C RID: 14428
		// (get) Token: 0x0600B38A RID: 45962 RVA: 0x003242F0 File Offset: 0x003224F0
		// (set) Token: 0x0600B38B RID: 45963 RVA: 0x0005FD44 File Offset: 0x0005DF44
		public unsafe DroneSourceDefinitions _sourceDefinitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDefinitionSource.NativeFieldInfoPtr__sourceDefinitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneSourceDefinitions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDefinitionSource.NativeFieldInfoPtr__sourceDefinitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700385D RID: 14429
		// (get) Token: 0x0600B38C RID: 45964 RVA: 0x00324320 File Offset: 0x00322520
		// (set) Token: 0x0600B38D RID: 45965 RVA: 0x0005FD63 File Offset: 0x0005DF63
		public unsafe DroneSinkDefinitions _destinationDefinitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDefinitionSource.NativeFieldInfoPtr__destinationDefinitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneSinkDefinitions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDefinitionSource.NativeFieldInfoPtr__destinationDefinitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700385E RID: 14430
		// (get) Token: 0x0600B38E RID: 45966 RVA: 0x00324350 File Offset: 0x00322550
		// (set) Token: 0x0600B38F RID: 45967 RVA: 0x0005FD82 File Offset: 0x0005DF82
		public unsafe IdentifiableTypeGroup _quantumCloudStorableTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDefinitionSource.NativeFieldInfoPtr__quantumCloudStorableTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDefinitionSource.NativeFieldInfoPtr__quantumCloudStorableTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04007591 RID: 30097
		private static readonly IntPtr NativeFieldInfoPtr__targetDefinitions;

		// Token: 0x04007592 RID: 30098
		private static readonly IntPtr NativeFieldInfoPtr__sourceDefinitions;

		// Token: 0x04007593 RID: 30099
		private static readonly IntPtr NativeFieldInfoPtr__destinationDefinitions;

		// Token: 0x04007594 RID: 30100
		private static readonly IntPtr NativeFieldInfoPtr__quantumCloudStorableTypes;

		// Token: 0x04007595 RID: 30101
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DroneTargetDefinitions_DroneSourceDefinitions_DroneSinkDefinitions_IdentifiableTypeGroup_0;

		// Token: 0x04007596 RID: 30102
		private static readonly IntPtr NativeMethodInfoPtr_get_QuantumCloudStorableTypes_Public_Virtual_Final_New_get_IdentifiableTypeGroup_0;

		// Token: 0x04007597 RID: 30103
		private static readonly IntPtr NativeMethodInfoPtr_FindTargetDefinition_Public_Virtual_Final_New_IDroneUIProgramDefinition_1_DroneTaskTargetType_DroneTaskTargetType_0;

		// Token: 0x04007598 RID: 30104
		private static readonly IntPtr NativeMethodInfoPtr_FindSourceDefinition_Public_Virtual_Final_New_IDroneUIProgramDefinition_1_DroneTaskSourceType_DroneTaskSourceType_0;

		// Token: 0x04007599 RID: 30105
		private static readonly IntPtr NativeMethodInfoPtr_FindDestinationDefinition_Public_Virtual_Final_New_IDroneUIProgramDefinition_1_DroneTaskSinkType_DroneTaskSinkType_0;
	}
}
