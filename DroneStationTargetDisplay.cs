using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.Drone.Data;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BF4 RID: 3060
	public class DroneStationTargetDisplay : MonoBehaviour
	{
		// Token: 0x0600F97B RID: 63867 RVA: 0x00403804 File Offset: 0x00401A04
		// Note: this type is marked as 'beforefieldinit'.
		static DroneStationTargetDisplay()
		{
			Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneStationTargetDisplay");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr);
			DroneStationTargetDisplay.NativeFieldInfoPtr__targetIconRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, "_targetIconRenderer");
			DroneStationTargetDisplay.NativeFieldInfoPtr__targetDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, "_targetDefinitions");
			DroneStationTargetDisplay.NativeFieldInfoPtr__station = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, "_station");
			DroneStationTargetDisplay.NativeFieldInfoPtr__fadeDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, "_fadeDuration");
			DroneStationTargetDisplay.NativeFieldInfoPtr__fadeOutCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, "_fadeOutCurve");
			DroneStationTargetDisplay.NativeFieldInfoPtr__fadeInCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, "_fadeInCurve");
			DroneStationTargetDisplay.NativeFieldInfoPtr__targetIconMeshFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, "_targetIconMeshFilter");
			DroneStationTargetDisplay.NativeFieldInfoPtr__fadeOutTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, "_fadeOutTimer");
			DroneStationTargetDisplay.NativeFieldInfoPtr__fadeInTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, "_fadeInTimer");
			DroneStationTargetDisplay.NativeFieldInfoPtr__fadeDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, "_fadeDirection");
			DroneStationTargetDisplay.NativeFieldInfoPtr__refreshImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, "_refreshImage");
			DroneStationTargetDisplay.NativeFieldInfoPtr__cacheSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, "_cacheSprite");
			DroneStationTargetDisplay.NativeFieldInfoPtr__iconMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, "_iconMaterial");
			DroneStationTargetDisplay.NativeFieldInfoPtr_DRONE_ITEM_TEXTURE_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, "DRONE_ITEM_TEXTURE_ID");
			DroneStationTargetDisplay.NativeFieldInfoPtr_FADE_AMOUNT_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, "FADE_AMOUNT_ID");
			DroneStationTargetDisplay.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, 100693946);
			DroneStationTargetDisplay.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, 100693947);
			DroneStationTargetDisplay.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, 100693948);
			DroneStationTargetDisplay.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, 100693949);
			DroneStationTargetDisplay.NativeMethodInfoPtr_OnTaskChanged_Private_Void_DroneTask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, 100693950);
			DroneStationTargetDisplay.NativeMethodInfoPtr_SetIcon_Private_Void_DroneTaskTargetType_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, 100693951);
			DroneStationTargetDisplay.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr, 100693952);
		}

		// Token: 0x0600F97C RID: 63868 RVA: 0x004039EC File Offset: 0x00401BEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317743, XrefRangeEnd = 317750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationTargetDisplay.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F97D RID: 63869 RVA: 0x00403A20 File Offset: 0x00401C20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317750, XrefRangeEnd = 317763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationTargetDisplay.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F97E RID: 63870 RVA: 0x00403A54 File Offset: 0x00401C54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317763, XrefRangeEnd = 317773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationTargetDisplay.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F97F RID: 63871 RVA: 0x00403A88 File Offset: 0x00401C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317773, XrefRangeEnd = 317795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationTargetDisplay.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F980 RID: 63872 RVA: 0x00403ABC File Offset: 0x00401CBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317795, XrefRangeEnd = 317797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTaskChanged(DroneTask task)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationTargetDisplay.NativeMethodInfoPtr_OnTaskChanged_Private_Void_DroneTask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F981 RID: 63873 RVA: 0x00403B00 File Offset: 0x00401D00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 317804, RefRangeEnd = 317806, XrefRangeStart = 317797, XrefRangeEnd = 317804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIcon(DroneTaskTargetType targetType, IdentifiableType targetIdentType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref targetType;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetIdentType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationTargetDisplay.NativeMethodInfoPtr_SetIcon_Private_Void_DroneTaskTargetType_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F982 RID: 63874 RVA: 0x00403B50 File Offset: 0x00401D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317806, XrefRangeEnd = 317807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneStationTargetDisplay() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneStationTargetDisplay>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationTargetDisplay.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F983 RID: 63875 RVA: 0x00085F8E File Offset: 0x0008418E
		public DroneStationTargetDisplay(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005058 RID: 20568
		// (get) Token: 0x0600F984 RID: 63876 RVA: 0x00403B8C File Offset: 0x00401D8C
		// (set) Token: 0x0600F985 RID: 63877 RVA: 0x00085F97 File Offset: 0x00084197
		public unsafe Renderer _targetIconRenderer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__targetIconRenderer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Renderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__targetIconRenderer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005059 RID: 20569
		// (get) Token: 0x0600F986 RID: 63878 RVA: 0x00403BBC File Offset: 0x00401DBC
		// (set) Token: 0x0600F987 RID: 63879 RVA: 0x00085FB6 File Offset: 0x000841B6
		public unsafe DroneTargetDefinitions _targetDefinitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__targetDefinitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTargetDefinitions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__targetDefinitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700505A RID: 20570
		// (get) Token: 0x0600F988 RID: 63880 RVA: 0x00403BEC File Offset: 0x00401DEC
		// (set) Token: 0x0600F989 RID: 63881 RVA: 0x00085FD5 File Offset: 0x000841D5
		public unsafe DroneStation _station
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__station);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__station), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700505B RID: 20571
		// (get) Token: 0x0600F98A RID: 63882 RVA: 0x00403C1C File Offset: 0x00401E1C
		// (set) Token: 0x0600F98B RID: 63883 RVA: 0x00085FF4 File Offset: 0x000841F4
		public unsafe float _fadeDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__fadeDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__fadeDuration)) = value;
			}
		}

		// Token: 0x1700505C RID: 20572
		// (get) Token: 0x0600F98C RID: 63884 RVA: 0x00403C44 File Offset: 0x00401E44
		// (set) Token: 0x0600F98D RID: 63885 RVA: 0x0008600F File Offset: 0x0008420F
		public unsafe AnimationCurve _fadeOutCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__fadeOutCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__fadeOutCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700505D RID: 20573
		// (get) Token: 0x0600F98E RID: 63886 RVA: 0x00403C74 File Offset: 0x00401E74
		// (set) Token: 0x0600F98F RID: 63887 RVA: 0x0008602E File Offset: 0x0008422E
		public unsafe AnimationCurve _fadeInCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__fadeInCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__fadeInCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700505E RID: 20574
		// (get) Token: 0x0600F990 RID: 63888 RVA: 0x00403CA4 File Offset: 0x00401EA4
		// (set) Token: 0x0600F991 RID: 63889 RVA: 0x0008604D File Offset: 0x0008424D
		public unsafe MeshFilter _targetIconMeshFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__targetIconMeshFilter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshFilter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__targetIconMeshFilter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700505F RID: 20575
		// (get) Token: 0x0600F992 RID: 63890 RVA: 0x00403CD4 File Offset: 0x00401ED4
		// (set) Token: 0x0600F993 RID: 63891 RVA: 0x0008606C File Offset: 0x0008426C
		public unsafe float _fadeOutTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__fadeOutTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__fadeOutTimer)) = value;
			}
		}

		// Token: 0x17005060 RID: 20576
		// (get) Token: 0x0600F994 RID: 63892 RVA: 0x00403CFC File Offset: 0x00401EFC
		// (set) Token: 0x0600F995 RID: 63893 RVA: 0x00086087 File Offset: 0x00084287
		public unsafe float _fadeInTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__fadeInTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__fadeInTimer)) = value;
			}
		}

		// Token: 0x17005061 RID: 20577
		// (get) Token: 0x0600F996 RID: 63894 RVA: 0x00403D24 File Offset: 0x00401F24
		// (set) Token: 0x0600F997 RID: 63895 RVA: 0x000860A2 File Offset: 0x000842A2
		public unsafe int _fadeDirection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__fadeDirection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__fadeDirection)) = value;
			}
		}

		// Token: 0x17005062 RID: 20578
		// (get) Token: 0x0600F998 RID: 63896 RVA: 0x00403D4C File Offset: 0x00401F4C
		// (set) Token: 0x0600F999 RID: 63897 RVA: 0x000860BD File Offset: 0x000842BD
		public unsafe bool _refreshImage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__refreshImage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__refreshImage)) = value;
			}
		}

		// Token: 0x17005063 RID: 20579
		// (get) Token: 0x0600F99A RID: 63898 RVA: 0x00403D74 File Offset: 0x00401F74
		// (set) Token: 0x0600F99B RID: 63899 RVA: 0x000860D8 File Offset: 0x000842D8
		public unsafe Sprite _cacheSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__cacheSprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__cacheSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005064 RID: 20580
		// (get) Token: 0x0600F99C RID: 63900 RVA: 0x00403DA4 File Offset: 0x00401FA4
		// (set) Token: 0x0600F99D RID: 63901 RVA: 0x000860F7 File Offset: 0x000842F7
		public unsafe Material _iconMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__iconMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationTargetDisplay.NativeFieldInfoPtr__iconMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005065 RID: 20581
		// (get) Token: 0x0600F99E RID: 63902 RVA: 0x00403DD4 File Offset: 0x00401FD4
		// (set) Token: 0x0600F99F RID: 63903 RVA: 0x00086116 File Offset: 0x00084316
		public unsafe static int DRONE_ITEM_TEXTURE_ID
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(DroneStationTargetDisplay.NativeFieldInfoPtr_DRONE_ITEM_TEXTURE_ID, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DroneStationTargetDisplay.NativeFieldInfoPtr_DRONE_ITEM_TEXTURE_ID, (void*)(&value));
			}
		}

		// Token: 0x17005066 RID: 20582
		// (get) Token: 0x0600F9A0 RID: 63904 RVA: 0x00403DF0 File Offset: 0x00401FF0
		// (set) Token: 0x0600F9A1 RID: 63905 RVA: 0x00086124 File Offset: 0x00084324
		public unsafe static int FADE_AMOUNT_ID
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(DroneStationTargetDisplay.NativeFieldInfoPtr_FADE_AMOUNT_ID, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DroneStationTargetDisplay.NativeFieldInfoPtr_FADE_AMOUNT_ID, (void*)(&value));
			}
		}

		// Token: 0x0400A1EC RID: 41452
		private static readonly IntPtr NativeFieldInfoPtr__targetIconRenderer;

		// Token: 0x0400A1ED RID: 41453
		private static readonly IntPtr NativeFieldInfoPtr__targetDefinitions;

		// Token: 0x0400A1EE RID: 41454
		private static readonly IntPtr NativeFieldInfoPtr__station;

		// Token: 0x0400A1EF RID: 41455
		private static readonly IntPtr NativeFieldInfoPtr__fadeDuration;

		// Token: 0x0400A1F0 RID: 41456
		private static readonly IntPtr NativeFieldInfoPtr__fadeOutCurve;

		// Token: 0x0400A1F1 RID: 41457
		private static readonly IntPtr NativeFieldInfoPtr__fadeInCurve;

		// Token: 0x0400A1F2 RID: 41458
		private static readonly IntPtr NativeFieldInfoPtr__targetIconMeshFilter;

		// Token: 0x0400A1F3 RID: 41459
		private static readonly IntPtr NativeFieldInfoPtr__fadeOutTimer;

		// Token: 0x0400A1F4 RID: 41460
		private static readonly IntPtr NativeFieldInfoPtr__fadeInTimer;

		// Token: 0x0400A1F5 RID: 41461
		private static readonly IntPtr NativeFieldInfoPtr__fadeDirection;

		// Token: 0x0400A1F6 RID: 41462
		private static readonly IntPtr NativeFieldInfoPtr__refreshImage;

		// Token: 0x0400A1F7 RID: 41463
		private static readonly IntPtr NativeFieldInfoPtr__cacheSprite;

		// Token: 0x0400A1F8 RID: 41464
		private static readonly IntPtr NativeFieldInfoPtr__iconMaterial;

		// Token: 0x0400A1F9 RID: 41465
		private static readonly IntPtr NativeFieldInfoPtr_DRONE_ITEM_TEXTURE_ID;

		// Token: 0x0400A1FA RID: 41466
		private static readonly IntPtr NativeFieldInfoPtr_FADE_AMOUNT_ID;

		// Token: 0x0400A1FB RID: 41467
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400A1FC RID: 41468
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x0400A1FD RID: 41469
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x0400A1FE RID: 41470
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400A1FF RID: 41471
		private static readonly IntPtr NativeMethodInfoPtr_OnTaskChanged_Private_Void_DroneTask_0;

		// Token: 0x0400A200 RID: 41472
		private static readonly IntPtr NativeMethodInfoPtr_SetIcon_Private_Void_DroneTaskTargetType_IdentifiableType_0;

		// Token: 0x0400A201 RID: 41473
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
