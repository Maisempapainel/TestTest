using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C04 RID: 3076
	public class ExplorerDronePointDirector : MonoBehaviour
	{
		// Token: 0x0600FB4E RID: 64334 RVA: 0x00408D00 File Offset: 0x00406F00
		// Note: this type is marked as 'beforefieldinit'.
		static ExplorerDronePointDirector()
		{
			Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "ExplorerDronePointDirector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr);
			ExplorerDronePointDirector.NativeFieldInfoPtr__gridSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "_gridSize");
			ExplorerDronePointDirector.NativeFieldInfoPtr__densityX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "_densityX");
			ExplorerDronePointDirector.NativeFieldInfoPtr__densityY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "_densityY");
			ExplorerDronePointDirector.NativeFieldInfoPtr__densityZ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "_densityZ");
			ExplorerDronePointDirector.NativeFieldInfoPtr__checkInsideOfGeometryRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "_checkInsideOfGeometryRadius");
			ExplorerDronePointDirector.NativeFieldInfoPtr_RaycastDownDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "RaycastDownDistance");
			ExplorerDronePointDirector.NativeFieldInfoPtr_NormalOffsetDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "NormalOffsetDistance");
			ExplorerDronePointDirector.NativeFieldInfoPtr_GatherPointMaskRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "GatherPointMaskRadius");
			ExplorerDronePointDirector.NativeFieldInfoPtr__scienceResourceUpOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "_scienceResourceUpOffset");
			ExplorerDronePointDirector.NativeFieldInfoPtr_PointsTooCloseDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "PointsTooCloseDistance");
			ExplorerDronePointDirector.NativeFieldInfoPtr__aboveDroneStationPointDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "_aboveDroneStationPointDistance");
			ExplorerDronePointDirector.NativeFieldInfoPtr__minimumNumberOfPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "_minimumNumberOfPoints");
			ExplorerDronePointDirector.NativeFieldInfoPtr__fallbackPointGenerationRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "_fallbackPointGenerationRadius");
			ExplorerDronePointDirector.NativeFieldInfoPtr__distToOtherStationToCheckIfPointsOverlap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "_distToOtherStationToCheckIfPointsOverlap");
			ExplorerDronePointDirector.NativeFieldInfoPtr__dronePoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "_dronePoints");
			ExplorerDronePointDirector.NativeMethodInfoPtr_get_DronePoints_Public_get_Dictionary_2_DroneStation_List_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, 100694092);
			ExplorerDronePointDirector.NativeMethodInfoPtr_GenerateAndRegisterPoints_Public_Void_DroneStation_ExplorerDrone_IExplorerDroneInterface_List_1_DiscoverableResourceData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, 100694093);
			ExplorerDronePointDirector.NativeMethodInfoPtr_RegisterPoints_Private_List_1_Vector3_DroneStation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, 100694094);
			ExplorerDronePointDirector.NativeMethodInfoPtr_DeregisterPoints_Public_Void_DroneStation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, 100694095);
			ExplorerDronePointDirector.NativeMethodInfoPtr_GetPoints_Public_List_1_Vector3_DroneStation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, 100694096);
			ExplorerDronePointDirector.NativeMethodInfoPtr_GetOtherDronePoints_Public_IEnumerable_1_Vector3_DroneStation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, 100694097);
			ExplorerDronePointDirector.NativeMethodInfoPtr_PoissonDisk_Private_List_1_Vector3_Vector3_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, 100694098);
			ExplorerDronePointDirector.NativeMethodInfoPtr_InsertPoint_Private_Void_Il2CppStructArray_1_Vector3_Vector3_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, 100694099);
			ExplorerDronePointDirector.NativeMethodInfoPtr_GenerateAround_Private_Vector3_Vector3_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, 100694100);
			ExplorerDronePointDirector.NativeMethodInfoPtr_IsValid_Private_Boolean_Il2CppStructArray_1_Vector3_Vector3_Single_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, 100694101);
			ExplorerDronePointDirector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, 100694102);
		}

		// Token: 0x1700512D RID: 20781
		// (get) Token: 0x0600FB4F RID: 64335 RVA: 0x00408F38 File Offset: 0x00407138
		public unsafe Dictionary<DroneStation, List<Vector3>> DronePoints
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 38553, RefRangeEnd = 38554, XrefRangeStart = 38553, XrefRangeEnd = 38554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.NativeMethodInfoPtr_get_DronePoints_Public_get_Dictionary_2_DroneStation_List_1_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<DroneStation, List<Vector3>>>(intPtr3) : null;
			}
		}

		// Token: 0x0600FB50 RID: 64336 RVA: 0x00408F78 File Offset: 0x00407178
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 319437, RefRangeEnd = 319438, XrefRangeStart = 319058, XrefRangeEnd = 319437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateAndRegisterPoints(DroneStation droneStation, ExplorerDrone explorerDrone, IExplorerDroneInterface explorerDroneInterface, List<DiscoverableResourceData> nearbyResources)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneStation);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(explorerDrone);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(explorerDroneInterface);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nearbyResources);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.NativeMethodInfoPtr_GenerateAndRegisterPoints_Public_Void_DroneStation_ExplorerDrone_IExplorerDroneInterface_List_1_DiscoverableResourceData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB51 RID: 64337 RVA: 0x00408FF4 File Offset: 0x004071F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319438, XrefRangeEnd = 319451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<Vector3> RegisterPoints(DroneStation droneStation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneStation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.NativeMethodInfoPtr_RegisterPoints_Private_List_1_Vector3_DroneStation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Vector3>>(intPtr3) : null;
		}

		// Token: 0x0600FB52 RID: 64338 RVA: 0x00409044 File Offset: 0x00407244
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 319455, RefRangeEnd = 319457, XrefRangeStart = 319451, XrefRangeEnd = 319455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeregisterPoints(DroneStation droneStation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneStation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.NativeMethodInfoPtr_DeregisterPoints_Public_Void_DroneStation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB53 RID: 64339 RVA: 0x00409088 File Offset: 0x00407288
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 319461, RefRangeEnd = 319462, XrefRangeStart = 319457, XrefRangeEnd = 319461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<Vector3> GetPoints(DroneStation droneStation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneStation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.NativeMethodInfoPtr_GetPoints_Public_List_1_Vector3_DroneStation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Vector3>>(intPtr3) : null;
		}

		// Token: 0x0600FB54 RID: 64340 RVA: 0x004090D8 File Offset: 0x004072D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319462, XrefRangeEnd = 319469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<Vector3> GetOtherDronePoints(DroneStation droneStation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneStation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.NativeMethodInfoPtr_GetOtherDronePoints_Public_IEnumerable_1_Vector3_DroneStation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Vector3>>(intPtr3) : null;
		}

		// Token: 0x0600FB55 RID: 64341 RVA: 0x00409128 File Offset: 0x00407328
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 319515, RefRangeEnd = 319516, XrefRangeStart = 319469, XrefRangeEnd = 319515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<Vector3> PoissonDisk(Vector3 size, float minDistance, int numberOfSamples)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref size;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minDistance;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numberOfSamples;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.NativeMethodInfoPtr_PoissonDisk_Private_List_1_Vector3_Vector3_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Vector3>>(intPtr3) : null;
		}

		// Token: 0x0600FB56 RID: 64342 RVA: 0x00409190 File Offset: 0x00407390
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 319528, RefRangeEnd = 319530, XrefRangeStart = 319516, XrefRangeEnd = 319528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InsertPoint(Il2CppStructArray<Vector3> grid, Vector3 point, float cellSize, float cellSizeX, float cellSizeZ)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(grid);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref point;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cellSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cellSizeX;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cellSizeZ;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.NativeMethodInfoPtr_InsertPoint_Private_Void_Il2CppStructArray_1_Vector3_Vector3_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB57 RID: 64343 RVA: 0x0040920C File Offset: 0x0040740C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 319538, RefRangeEnd = 319539, XrefRangeStart = 319530, XrefRangeEnd = 319538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 GenerateAround(Vector3 sourcePoint, float minDistance, float sizeX, float sizeY, float sizeZ)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref sourcePoint;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minDistance;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sizeX;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sizeY;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sizeZ;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.NativeMethodInfoPtr_GenerateAround_Private_Vector3_Vector3_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FB58 RID: 64344 RVA: 0x00409290 File Offset: 0x00407490
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 319543, RefRangeEnd = 319544, XrefRangeStart = 319539, XrefRangeEnd = 319543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValid(Il2CppStructArray<Vector3> grid, Vector3 point, float cellSize, Vector3 size, float minDistance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(grid);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref point;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cellSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.NativeMethodInfoPtr_IsValid_Private_Boolean_Il2CppStructArray_1_Vector3_Vector3_Single_Vector3_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FB59 RID: 64345 RVA: 0x00409318 File Offset: 0x00407518
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319544, XrefRangeEnd = 319552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExplorerDronePointDirector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB5A RID: 64346 RVA: 0x000871B8 File Offset: 0x000853B8
		public ExplorerDronePointDirector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700511E RID: 20766
		// (get) Token: 0x0600FB5B RID: 64347 RVA: 0x00409354 File Offset: 0x00407554
		// (set) Token: 0x0600FB5C RID: 64348 RVA: 0x000871C1 File Offset: 0x000853C1
		public unsafe float _gridSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__gridSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__gridSize)) = value;
			}
		}

		// Token: 0x1700511F RID: 20767
		// (get) Token: 0x0600FB5D RID: 64349 RVA: 0x0040937C File Offset: 0x0040757C
		// (set) Token: 0x0600FB5E RID: 64350 RVA: 0x000871DC File Offset: 0x000853DC
		public unsafe float _densityX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__densityX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__densityX)) = value;
			}
		}

		// Token: 0x17005120 RID: 20768
		// (get) Token: 0x0600FB5F RID: 64351 RVA: 0x004093A4 File Offset: 0x004075A4
		// (set) Token: 0x0600FB60 RID: 64352 RVA: 0x000871F7 File Offset: 0x000853F7
		public unsafe float _densityY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__densityY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__densityY)) = value;
			}
		}

		// Token: 0x17005121 RID: 20769
		// (get) Token: 0x0600FB61 RID: 64353 RVA: 0x004093CC File Offset: 0x004075CC
		// (set) Token: 0x0600FB62 RID: 64354 RVA: 0x00087212 File Offset: 0x00085412
		public unsafe float _densityZ
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__densityZ);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__densityZ)) = value;
			}
		}

		// Token: 0x17005122 RID: 20770
		// (get) Token: 0x0600FB63 RID: 64355 RVA: 0x004093F4 File Offset: 0x004075F4
		// (set) Token: 0x0600FB64 RID: 64356 RVA: 0x0008722D File Offset: 0x0008542D
		public unsafe float _checkInsideOfGeometryRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__checkInsideOfGeometryRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__checkInsideOfGeometryRadius)) = value;
			}
		}

		// Token: 0x17005123 RID: 20771
		// (get) Token: 0x0600FB65 RID: 64357 RVA: 0x0040941C File Offset: 0x0040761C
		// (set) Token: 0x0600FB66 RID: 64358 RVA: 0x00087248 File Offset: 0x00085448
		public unsafe float RaycastDownDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr_RaycastDownDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr_RaycastDownDistance)) = value;
			}
		}

		// Token: 0x17005124 RID: 20772
		// (get) Token: 0x0600FB67 RID: 64359 RVA: 0x00409444 File Offset: 0x00407644
		// (set) Token: 0x0600FB68 RID: 64360 RVA: 0x00087263 File Offset: 0x00085463
		public unsafe float NormalOffsetDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr_NormalOffsetDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr_NormalOffsetDistance)) = value;
			}
		}

		// Token: 0x17005125 RID: 20773
		// (get) Token: 0x0600FB69 RID: 64361 RVA: 0x0040946C File Offset: 0x0040766C
		// (set) Token: 0x0600FB6A RID: 64362 RVA: 0x0008727E File Offset: 0x0008547E
		public unsafe float GatherPointMaskRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr_GatherPointMaskRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr_GatherPointMaskRadius)) = value;
			}
		}

		// Token: 0x17005126 RID: 20774
		// (get) Token: 0x0600FB6B RID: 64363 RVA: 0x00409494 File Offset: 0x00407694
		// (set) Token: 0x0600FB6C RID: 64364 RVA: 0x00087299 File Offset: 0x00085499
		public unsafe float _scienceResourceUpOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__scienceResourceUpOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__scienceResourceUpOffset)) = value;
			}
		}

		// Token: 0x17005127 RID: 20775
		// (get) Token: 0x0600FB6D RID: 64365 RVA: 0x004094BC File Offset: 0x004076BC
		// (set) Token: 0x0600FB6E RID: 64366 RVA: 0x000872B4 File Offset: 0x000854B4
		public unsafe float PointsTooCloseDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr_PointsTooCloseDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr_PointsTooCloseDistance)) = value;
			}
		}

		// Token: 0x17005128 RID: 20776
		// (get) Token: 0x0600FB6F RID: 64367 RVA: 0x004094E4 File Offset: 0x004076E4
		// (set) Token: 0x0600FB70 RID: 64368 RVA: 0x000872CF File Offset: 0x000854CF
		public unsafe float _aboveDroneStationPointDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__aboveDroneStationPointDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__aboveDroneStationPointDistance)) = value;
			}
		}

		// Token: 0x17005129 RID: 20777
		// (get) Token: 0x0600FB71 RID: 64369 RVA: 0x0040950C File Offset: 0x0040770C
		// (set) Token: 0x0600FB72 RID: 64370 RVA: 0x000872EA File Offset: 0x000854EA
		public unsafe int _minimumNumberOfPoints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__minimumNumberOfPoints);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__minimumNumberOfPoints)) = value;
			}
		}

		// Token: 0x1700512A RID: 20778
		// (get) Token: 0x0600FB73 RID: 64371 RVA: 0x00409534 File Offset: 0x00407734
		// (set) Token: 0x0600FB74 RID: 64372 RVA: 0x00087305 File Offset: 0x00085505
		public unsafe float _fallbackPointGenerationRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__fallbackPointGenerationRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__fallbackPointGenerationRadius)) = value;
			}
		}

		// Token: 0x1700512B RID: 20779
		// (get) Token: 0x0600FB75 RID: 64373 RVA: 0x0040955C File Offset: 0x0040775C
		// (set) Token: 0x0600FB76 RID: 64374 RVA: 0x00087320 File Offset: 0x00085520
		public unsafe float _distToOtherStationToCheckIfPointsOverlap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__distToOtherStationToCheckIfPointsOverlap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__distToOtherStationToCheckIfPointsOverlap)) = value;
			}
		}

		// Token: 0x1700512C RID: 20780
		// (get) Token: 0x0600FB77 RID: 64375 RVA: 0x00409584 File Offset: 0x00407784
		// (set) Token: 0x0600FB78 RID: 64376 RVA: 0x0008733B File Offset: 0x0008553B
		public unsafe Dictionary<DroneStation, List<Vector3>> _dronePoints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__dronePoints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<DroneStation, List<Vector3>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.NativeFieldInfoPtr__dronePoints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A329 RID: 41769
		private static readonly IntPtr NativeFieldInfoPtr__gridSize;

		// Token: 0x0400A32A RID: 41770
		private static readonly IntPtr NativeFieldInfoPtr__densityX;

		// Token: 0x0400A32B RID: 41771
		private static readonly IntPtr NativeFieldInfoPtr__densityY;

		// Token: 0x0400A32C RID: 41772
		private static readonly IntPtr NativeFieldInfoPtr__densityZ;

		// Token: 0x0400A32D RID: 41773
		private static readonly IntPtr NativeFieldInfoPtr__checkInsideOfGeometryRadius;

		// Token: 0x0400A32E RID: 41774
		private static readonly IntPtr NativeFieldInfoPtr_RaycastDownDistance;

		// Token: 0x0400A32F RID: 41775
		private static readonly IntPtr NativeFieldInfoPtr_NormalOffsetDistance;

		// Token: 0x0400A330 RID: 41776
		private static readonly IntPtr NativeFieldInfoPtr_GatherPointMaskRadius;

		// Token: 0x0400A331 RID: 41777
		private static readonly IntPtr NativeFieldInfoPtr__scienceResourceUpOffset;

		// Token: 0x0400A332 RID: 41778
		private static readonly IntPtr NativeFieldInfoPtr_PointsTooCloseDistance;

		// Token: 0x0400A333 RID: 41779
		private static readonly IntPtr NativeFieldInfoPtr__aboveDroneStationPointDistance;

		// Token: 0x0400A334 RID: 41780
		private static readonly IntPtr NativeFieldInfoPtr__minimumNumberOfPoints;

		// Token: 0x0400A335 RID: 41781
		private static readonly IntPtr NativeFieldInfoPtr__fallbackPointGenerationRadius;

		// Token: 0x0400A336 RID: 41782
		private static readonly IntPtr NativeFieldInfoPtr__distToOtherStationToCheckIfPointsOverlap;

		// Token: 0x0400A337 RID: 41783
		private static readonly IntPtr NativeFieldInfoPtr__dronePoints;

		// Token: 0x0400A338 RID: 41784
		private static readonly IntPtr NativeMethodInfoPtr_get_DronePoints_Public_get_Dictionary_2_DroneStation_List_1_Vector3_0;

		// Token: 0x0400A339 RID: 41785
		private static readonly IntPtr NativeMethodInfoPtr_GenerateAndRegisterPoints_Public_Void_DroneStation_ExplorerDrone_IExplorerDroneInterface_List_1_DiscoverableResourceData_0;

		// Token: 0x0400A33A RID: 41786
		private static readonly IntPtr NativeMethodInfoPtr_RegisterPoints_Private_List_1_Vector3_DroneStation_0;

		// Token: 0x0400A33B RID: 41787
		private static readonly IntPtr NativeMethodInfoPtr_DeregisterPoints_Public_Void_DroneStation_0;

		// Token: 0x0400A33C RID: 41788
		private static readonly IntPtr NativeMethodInfoPtr_GetPoints_Public_List_1_Vector3_DroneStation_0;

		// Token: 0x0400A33D RID: 41789
		private static readonly IntPtr NativeMethodInfoPtr_GetOtherDronePoints_Public_IEnumerable_1_Vector3_DroneStation_0;

		// Token: 0x0400A33E RID: 41790
		private static readonly IntPtr NativeMethodInfoPtr_PoissonDisk_Private_List_1_Vector3_Vector3_Single_Int32_0;

		// Token: 0x0400A33F RID: 41791
		private static readonly IntPtr NativeMethodInfoPtr_InsertPoint_Private_Void_Il2CppStructArray_1_Vector3_Vector3_Single_Single_Single_0;

		// Token: 0x0400A340 RID: 41792
		private static readonly IntPtr NativeMethodInfoPtr_GenerateAround_Private_Vector3_Vector3_Single_Single_Single_Single_0;

		// Token: 0x0400A341 RID: 41793
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Private_Boolean_Il2CppStructArray_1_Vector3_Vector3_Single_Vector3_Single_0;

		// Token: 0x0400A342 RID: 41794
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200178E RID: 6030
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.ExplorerDronePointDirector+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019373 RID: 103283 RVA: 0x005E38E4 File Offset: 0x005E1AE4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ExplorerDronePointDirector.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDronePointDirector.__c>.NativeClassPtr);
				ExplorerDronePointDirector.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector.__c>.NativeClassPtr, "<>9");
				ExplorerDronePointDirector.__c.NativeFieldInfoPtr___9__17_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector.__c>.NativeClassPtr, "<>9__17_4");
				ExplorerDronePointDirector.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector.__c>.NativeClassPtr, 100694104);
				ExplorerDronePointDirector.__c.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__17_4_Internal_DroneTaskTargetType_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector.__c>.NativeClassPtr, 100694105);
			}

			// Token: 0x06019374 RID: 103284 RVA: 0x005E3960 File Offset: 0x005E1B60
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDronePointDirector.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019375 RID: 103285 RVA: 0x005E399C File Offset: 0x005E1B9C
			[CallerCount(0)]
			public unsafe DroneTaskTargetType _GenerateAndRegisterPoints_b__17_4(DroneTaskTarget x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.__c.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__17_4_Internal_DroneTaskTargetType_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019376 RID: 103286 RVA: 0x000D2DEB File Offset: 0x000D0FEB
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080FC RID: 33020
			// (get) Token: 0x06019377 RID: 103287 RVA: 0x005E39EC File Offset: 0x005E1BEC
			// (set) Token: 0x06019378 RID: 103288 RVA: 0x000D2DF4 File Offset: 0x000D0FF4
			public unsafe static ExplorerDronePointDirector.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ExplorerDronePointDirector.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDronePointDirector.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ExplorerDronePointDirector.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170080FD RID: 33021
			// (get) Token: 0x06019379 RID: 103289 RVA: 0x005E3A14 File Offset: 0x005E1C14
			// (set) Token: 0x0601937A RID: 103290 RVA: 0x000D2E06 File Offset: 0x000D1006
			public unsafe static Func<DroneTaskTarget, DroneTaskTargetType> __9__17_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ExplorerDronePointDirector.__c.NativeFieldInfoPtr___9__17_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DroneTaskTarget, DroneTaskTargetType>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ExplorerDronePointDirector.__c.NativeFieldInfoPtr___9__17_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040104A4 RID: 66724
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040104A5 RID: 66725
			private static readonly IntPtr NativeFieldInfoPtr___9__17_4;

			// Token: 0x040104A6 RID: 66726
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040104A7 RID: 66727
			private static readonly IntPtr NativeMethodInfoPtr__GenerateAndRegisterPoints_b__17_4_Internal_DroneTaskTargetType_DroneTaskTarget_0;
		}

		// Token: 0x0200178F RID: 6031
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.ExplorerDronePointDirector+<>c__DisplayClass17_0")]
		public sealed class __c__DisplayClass17_0 : Il2CppSystem.Object
		{
			// Token: 0x0601937B RID: 103291 RVA: 0x005E3A3C File Offset: 0x005E1C3C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass17_0()
			{
				Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "<>c__DisplayClass17_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_0>.NativeClassPtr);
				ExplorerDronePointDirector.__c__DisplayClass17_0.NativeFieldInfoPtr_finalPositions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_0>.NativeClassPtr, "finalPositions");
				ExplorerDronePointDirector.__c__DisplayClass17_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_0>.NativeClassPtr, 100694106);
				ExplorerDronePointDirector.__c__DisplayClass17_0.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__0_Internal_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_0>.NativeClassPtr, 100694107);
				ExplorerDronePointDirector.__c__DisplayClass17_0.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__1_Internal_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_0>.NativeClassPtr, 100694108);
				ExplorerDronePointDirector.__c__DisplayClass17_0.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__5_Internal_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_0>.NativeClassPtr, 100694109);
				ExplorerDronePointDirector.__c__DisplayClass17_0.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__6_Internal_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_0>.NativeClassPtr, 100694110);
				ExplorerDronePointDirector.__c__DisplayClass17_0.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__7_Internal_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_0>.NativeClassPtr, 100694111);
				ExplorerDronePointDirector.__c__DisplayClass17_0.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__8_Internal_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_0>.NativeClassPtr, 100694112);
			}

			// Token: 0x0601937C RID: 103292 RVA: 0x005E3B08 File Offset: 0x005E1D08
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass17_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.__c__DisplayClass17_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601937D RID: 103293 RVA: 0x005E3B44 File Offset: 0x005E1D44
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318958, XrefRangeEnd = 318961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GenerateAndRegisterPoints_b__0(Vector3 x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.__c__DisplayClass17_0.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__0_Internal_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601937E RID: 103294 RVA: 0x005E3B84 File Offset: 0x005E1D84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318961, XrefRangeEnd = 318964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GenerateAndRegisterPoints_b__1(Vector3 x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.__c__DisplayClass17_0.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__1_Internal_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601937F RID: 103295 RVA: 0x005E3BC4 File Offset: 0x005E1DC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318964, XrefRangeEnd = 318967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GenerateAndRegisterPoints_b__5(Vector3 x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.__c__DisplayClass17_0.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__5_Internal_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019380 RID: 103296 RVA: 0x005E3C04 File Offset: 0x005E1E04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318967, XrefRangeEnd = 318970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GenerateAndRegisterPoints_b__6(Vector3 x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.__c__DisplayClass17_0.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__6_Internal_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019381 RID: 103297 RVA: 0x005E3C44 File Offset: 0x005E1E44
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318970, XrefRangeEnd = 318973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GenerateAndRegisterPoints_b__7(Vector3 x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.__c__DisplayClass17_0.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__7_Internal_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019382 RID: 103298 RVA: 0x005E3C84 File Offset: 0x005E1E84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318973, XrefRangeEnd = 318976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GenerateAndRegisterPoints_b__8(Vector3 x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.__c__DisplayClass17_0.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__8_Internal_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019383 RID: 103299 RVA: 0x000D2E18 File Offset: 0x000D1018
			public __c__DisplayClass17_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080FE RID: 33022
			// (get) Token: 0x06019384 RID: 103300 RVA: 0x005E3CC4 File Offset: 0x005E1EC4
			// (set) Token: 0x06019385 RID: 103301 RVA: 0x000D2E21 File Offset: 0x000D1021
			public unsafe List<Vector3> finalPositions
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.__c__DisplayClass17_0.NativeFieldInfoPtr_finalPositions);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector3>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.__c__DisplayClass17_0.NativeFieldInfoPtr_finalPositions), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040104A8 RID: 66728
			private static readonly IntPtr NativeFieldInfoPtr_finalPositions;

			// Token: 0x040104A9 RID: 66729
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040104AA RID: 66730
			private static readonly IntPtr NativeMethodInfoPtr__GenerateAndRegisterPoints_b__0_Internal_Void_Vector3_0;

			// Token: 0x040104AB RID: 66731
			private static readonly IntPtr NativeMethodInfoPtr__GenerateAndRegisterPoints_b__1_Internal_Void_Vector3_0;

			// Token: 0x040104AC RID: 66732
			private static readonly IntPtr NativeMethodInfoPtr__GenerateAndRegisterPoints_b__5_Internal_Void_Vector3_0;

			// Token: 0x040104AD RID: 66733
			private static readonly IntPtr NativeMethodInfoPtr__GenerateAndRegisterPoints_b__6_Internal_Void_Vector3_0;

			// Token: 0x040104AE RID: 66734
			private static readonly IntPtr NativeMethodInfoPtr__GenerateAndRegisterPoints_b__7_Internal_Void_Vector3_0;

			// Token: 0x040104AF RID: 66735
			private static readonly IntPtr NativeMethodInfoPtr__GenerateAndRegisterPoints_b__8_Internal_Void_Vector3_0;
		}

		// Token: 0x02001790 RID: 6032
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.ExplorerDronePointDirector+<>c__DisplayClass17_1")]
		public sealed class __c__DisplayClass17_1 : Il2CppSystem.Object
		{
			// Token: 0x06019386 RID: 103302 RVA: 0x005E3CF4 File Offset: 0x005E1EF4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass17_1()
			{
				Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "<>c__DisplayClass17_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_1>.NativeClassPtr);
				ExplorerDronePointDirector.__c__DisplayClass17_1.NativeFieldInfoPtr_resourcesInRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_1>.NativeClassPtr, "resourcesInRange");
				ExplorerDronePointDirector.__c__DisplayClass17_1.NativeFieldInfoPtr_withinRangePositions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_1>.NativeClassPtr, "withinRangePositions");
				ExplorerDronePointDirector.__c__DisplayClass17_1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_1>.NativeClassPtr, 100694113);
				ExplorerDronePointDirector.__c__DisplayClass17_1.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__2_Internal_Void_DiscoverableResourceData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_1>.NativeClassPtr, 100694114);
				ExplorerDronePointDirector.__c__DisplayClass17_1.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__3_Internal_Boolean_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_1>.NativeClassPtr, 100694115);
			}

			// Token: 0x06019387 RID: 103303 RVA: 0x005E3D84 File Offset: 0x005E1F84
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass17_1() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDronePointDirector.__c__DisplayClass17_1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.__c__DisplayClass17_1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019388 RID: 103304 RVA: 0x005E3DC0 File Offset: 0x005E1FC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318976, XrefRangeEnd = 318980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GenerateAndRegisterPoints_b__2(DiscoverableResourceData x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.__c__DisplayClass17_1.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__2_Internal_Void_DiscoverableResourceData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019389 RID: 103305 RVA: 0x005E3E08 File Offset: 0x005E2008
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318980, XrefRangeEnd = 318983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GenerateAndRegisterPoints_b__3(Vector3 x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector.__c__DisplayClass17_1.NativeMethodInfoPtr__GenerateAndRegisterPoints_b__3_Internal_Boolean_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601938A RID: 103306 RVA: 0x000D2E40 File Offset: 0x000D1040
			public __c__DisplayClass17_1(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080FF RID: 33023
			// (get) Token: 0x0601938B RID: 103307 RVA: 0x005E3E54 File Offset: 0x005E2054
			// (set) Token: 0x0601938C RID: 103308 RVA: 0x000D2E49 File Offset: 0x000D1049
			public unsafe List<Vector3> resourcesInRange
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.__c__DisplayClass17_1.NativeFieldInfoPtr_resourcesInRange);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector3>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.__c__DisplayClass17_1.NativeFieldInfoPtr_resourcesInRange), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008100 RID: 33024
			// (get) Token: 0x0601938D RID: 103309 RVA: 0x005E3E84 File Offset: 0x005E2084
			// (set) Token: 0x0601938E RID: 103310 RVA: 0x000D2E68 File Offset: 0x000D1068
			public unsafe List<Vector3> withinRangePositions
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.__c__DisplayClass17_1.NativeFieldInfoPtr_withinRangePositions);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector3>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector.__c__DisplayClass17_1.NativeFieldInfoPtr_withinRangePositions), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040104B0 RID: 66736
			private static readonly IntPtr NativeFieldInfoPtr_resourcesInRange;

			// Token: 0x040104B1 RID: 66737
			private static readonly IntPtr NativeFieldInfoPtr_withinRangePositions;

			// Token: 0x040104B2 RID: 66738
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040104B3 RID: 66739
			private static readonly IntPtr NativeMethodInfoPtr__GenerateAndRegisterPoints_b__2_Internal_Void_DiscoverableResourceData_0;

			// Token: 0x040104B4 RID: 66740
			private static readonly IntPtr NativeMethodInfoPtr__GenerateAndRegisterPoints_b__3_Internal_Boolean_Vector3_0;
		}

		// Token: 0x02001791 RID: 6033
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.ExplorerDronePointDirector+<GetOtherDronePoints>d__21")]
		public sealed class _GetOtherDronePoints_d__21 : Il2CppSystem.Object
		{
			// Token: 0x0601938F RID: 103311 RVA: 0x005E3EB4 File Offset: 0x005E20B4
			// Note: this type is marked as 'beforefieldinit'.
			static _GetOtherDronePoints_d__21()
			{
				Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExplorerDronePointDirector>.NativeClassPtr, "<GetOtherDronePoints>d__21");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr);
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, "<>1__state");
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, "<>2__current");
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, "<>l__initialThreadId");
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, "<>4__this");
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr_droneStation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, "droneStation");
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___3__droneStation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, "<>3__droneStation");
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, "<>7__wrap1");
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, "<>7__wrap2");
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, 100694116);
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, 100694117);
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, 100694118);
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, 100694119);
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr___m__Finally2_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, 100694120);
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_Vector3__get_Current_Private_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, 100694121);
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, 100694122);
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, 100694123);
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_Vector3__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, 100694124);
				ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr, 100694125);
			}

			// Token: 0x06019390 RID: 103312 RVA: 0x005E4048 File Offset: 0x005E2248
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetOtherDronePoints_d__21(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDronePointDirector._GetOtherDronePoints_d__21>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019391 RID: 103313 RVA: 0x005E4090 File Offset: 0x005E2290
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318983, XrefRangeEnd = 318996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019392 RID: 103314 RVA: 0x005E40C4 File Offset: 0x005E22C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318996, XrefRangeEnd = 319035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019393 RID: 103315 RVA: 0x005E4100 File Offset: 0x005E2300
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319035, XrefRangeEnd = 319038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019394 RID: 103316 RVA: 0x005E4134 File Offset: 0x005E2334
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319038, XrefRangeEnd = 319041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr___m__Finally2_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17008109 RID: 33033
			// (get) Token: 0x06019395 RID: 103317 RVA: 0x005E4168 File Offset: 0x005E2368
			public unsafe Vector3 Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_Vector3__get_Current_Private_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06019396 RID: 103318 RVA: 0x005E41A4 File Offset: 0x005E23A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319041, XrefRangeEnd = 319046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700810A RID: 33034
			// (get) Token: 0x06019397 RID: 103319 RVA: 0x005E41D8 File Offset: 0x005E23D8
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319046, XrefRangeEnd = 319049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06019398 RID: 103320 RVA: 0x005E4218 File Offset: 0x005E2418
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319049, XrefRangeEnd = 319058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<Vector3> System_Collections_Generic_IEnumerable_UnityEngine_Vector3__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_Vector3__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<Vector3>>(intPtr3) : null;
			}

			// Token: 0x06019399 RID: 103321 RVA: 0x005E4258 File Offset: 0x005E2458
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x0601939A RID: 103322 RVA: 0x000D2E87 File Offset: 0x000D1087
			public _GetOtherDronePoints_d__21(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008101 RID: 33025
			// (get) Token: 0x0601939B RID: 103323 RVA: 0x005E4298 File Offset: 0x005E2498
			// (set) Token: 0x0601939C RID: 103324 RVA: 0x000D2E90 File Offset: 0x000D1090
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x17008102 RID: 33026
			// (get) Token: 0x0601939D RID: 103325 RVA: 0x005E42C0 File Offset: 0x005E24C0
			// (set) Token: 0x0601939E RID: 103326 RVA: 0x000D2EAB File Offset: 0x000D10AB
			public unsafe Vector3 __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___2__current);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___2__current)) = value;
				}
			}

			// Token: 0x17008103 RID: 33027
			// (get) Token: 0x0601939F RID: 103327 RVA: 0x005E42E8 File Offset: 0x005E24E8
			// (set) Token: 0x060193A0 RID: 103328 RVA: 0x000D2EC6 File Offset: 0x000D10C6
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x17008104 RID: 33028
			// (get) Token: 0x060193A1 RID: 103329 RVA: 0x005E4310 File Offset: 0x005E2510
			// (set) Token: 0x060193A2 RID: 103330 RVA: 0x000D2EE1 File Offset: 0x000D10E1
			public unsafe ExplorerDronePointDirector __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDronePointDirector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008105 RID: 33029
			// (get) Token: 0x060193A3 RID: 103331 RVA: 0x005E4340 File Offset: 0x005E2540
			// (set) Token: 0x060193A4 RID: 103332 RVA: 0x000D2F00 File Offset: 0x000D1100
			public unsafe DroneStation droneStation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr_droneStation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr_droneStation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008106 RID: 33030
			// (get) Token: 0x060193A5 RID: 103333 RVA: 0x005E4370 File Offset: 0x005E2570
			// (set) Token: 0x060193A6 RID: 103334 RVA: 0x000D2F1F File Offset: 0x000D111F
			public unsafe DroneStation __3__droneStation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___3__droneStation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___3__droneStation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008107 RID: 33031
			// (get) Token: 0x060193A7 RID: 103335 RVA: 0x005E43A0 File Offset: 0x005E25A0
			// (set) Token: 0x060193A8 RID: 103336 RVA: 0x000D2F3E File Offset: 0x000D113E
			public Dictionary<DroneStation, List<Vector3>>.Enumerator __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___7__wrap1);
					return new Dictionary<DroneStation, List<Vector3>>.Enumerator(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Dictionary<DroneStation, List<Vector3>>.Enumerator>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___7__wrap1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Dictionary<DroneStation, List<Vector3>>.Enumerator>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17008108 RID: 33032
			// (get) Token: 0x060193A9 RID: 103337 RVA: 0x005E43D0 File Offset: 0x005E25D0
			// (set) Token: 0x060193AA RID: 103338 RVA: 0x000D2F6C File Offset: 0x000D116C
			public List<Vector3>.Enumerator __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___7__wrap2);
					return new List<Vector3>.Enumerator(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<List<Vector3>.Enumerator>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDronePointDirector._GetOtherDronePoints_d__21.NativeFieldInfoPtr___7__wrap2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<List<Vector3>.Enumerator>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040104B5 RID: 66741
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x040104B6 RID: 66742
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x040104B7 RID: 66743
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x040104B8 RID: 66744
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x040104B9 RID: 66745
			private static readonly IntPtr NativeFieldInfoPtr_droneStation;

			// Token: 0x040104BA RID: 66746
			private static readonly IntPtr NativeFieldInfoPtr___3__droneStation;

			// Token: 0x040104BB RID: 66747
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x040104BC RID: 66748
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x040104BD RID: 66749
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040104BE RID: 66750
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040104BF RID: 66751
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040104C0 RID: 66752
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x040104C1 RID: 66753
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally2_Private_Void_0;

			// Token: 0x040104C2 RID: 66754
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_Vector3__get_Current_Private_Virtual_Final_New_get_Vector3_0;

			// Token: 0x040104C3 RID: 66755
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040104C4 RID: 66756
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040104C5 RID: 66757
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_Vector3__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Vector3_0;

			// Token: 0x040104C6 RID: 66758
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
