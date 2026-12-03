using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Dialogue.CommStation;
using Il2CppMonomiPark.SlimeRancher.UI.CommStation;
using UnityEngine;
using UnityEngine.UI;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A49 RID: 2633
	public class CommStation : MonoBehaviour
	{
		// Token: 0x0600D667 RID: 54887 RVA: 0x0039342C File Offset: 0x0039162C
		// Note: this type is marked as 'beforefieldinit'.
		static CommStation()
		{
			Il2CppClassPointerStore<CommStation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "CommStation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommStation>.NativeClassPtr);
			CommStation.NativeFieldInfoPtr__commStationConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommStation>.NativeClassPtr, "_commStationConfig");
			CommStation.NativeFieldInfoPtr__uiActivatorObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommStation>.NativeClassPtr, "_uiActivatorObject");
			CommStation.NativeFieldInfoPtr__screenImageObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommStation>.NativeClassPtr, "_screenImageObject");
			CommStation.NativeFieldInfoPtr__availableSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommStation>.NativeClassPtr, "_availableSprite");
			CommStation.NativeFieldInfoPtr__unavailableSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommStation>.NativeClassPtr, "_unavailableSprite");
			CommStation.NativeFieldInfoPtr__alertSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommStation>.NativeClassPtr, "_alertSprite");
			CommStation.NativeFieldInfoPtr__updateInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommStation>.NativeClassPtr, "_updateInterval");
			CommStation.NativeFieldInfoPtr__lastUpdated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommStation>.NativeClassPtr, "_lastUpdated");
			CommStation.NativeFieldInfoPtr__doUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommStation>.NativeClassPtr, "_doUpdate");
			CommStation.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommStation>.NativeClassPtr, 100689119);
			CommStation.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommStation>.NativeClassPtr, 100689120);
			CommStation.NativeMethodInfoPtr_FlagForUpdate_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommStation>.NativeClassPtr, 100689121);
			CommStation.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommStation>.NativeClassPtr, 100689122);
		}

		// Token: 0x0600D668 RID: 54888 RVA: 0x00393560 File Offset: 0x00391760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258509, XrefRangeEnd = 258514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommStation.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D669 RID: 54889 RVA: 0x00393594 File Offset: 0x00391794
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258514, XrefRangeEnd = 258522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommStation.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D66A RID: 54890 RVA: 0x003935C8 File Offset: 0x003917C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 258524, RefRangeEnd = 258525, XrefRangeStart = 258522, XrefRangeEnd = 258524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FlagForUpdate()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommStation.NativeMethodInfoPtr_FlagForUpdate_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D66B RID: 54891 RVA: 0x003935F0 File Offset: 0x003917F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258525, XrefRangeEnd = 258526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CommStation() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommStation>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommStation.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D66C RID: 54892 RVA: 0x00072834 File Offset: 0x00070A34
		public CommStation(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170043E8 RID: 17384
		// (get) Token: 0x0600D66D RID: 54893 RVA: 0x0039362C File Offset: 0x0039182C
		// (set) Token: 0x0600D66E RID: 54894 RVA: 0x0007283D File Offset: 0x00070A3D
		public unsafe CommStationConfig _commStationConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommStation.NativeFieldInfoPtr__commStationConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CommStationConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommStation.NativeFieldInfoPtr__commStationConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043E9 RID: 17385
		// (get) Token: 0x0600D66F RID: 54895 RVA: 0x0039365C File Offset: 0x0039185C
		// (set) Token: 0x0600D670 RID: 54896 RVA: 0x0007285C File Offset: 0x00070A5C
		public unsafe CommStationUIActivator _uiActivatorObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommStation.NativeFieldInfoPtr__uiActivatorObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CommStationUIActivator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommStation.NativeFieldInfoPtr__uiActivatorObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043EA RID: 17386
		// (get) Token: 0x0600D671 RID: 54897 RVA: 0x0039368C File Offset: 0x0039188C
		// (set) Token: 0x0600D672 RID: 54898 RVA: 0x0007287B File Offset: 0x00070A7B
		public unsafe Image _screenImageObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommStation.NativeFieldInfoPtr__screenImageObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommStation.NativeFieldInfoPtr__screenImageObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043EB RID: 17387
		// (get) Token: 0x0600D673 RID: 54899 RVA: 0x003936BC File Offset: 0x003918BC
		// (set) Token: 0x0600D674 RID: 54900 RVA: 0x0007289A File Offset: 0x00070A9A
		public unsafe Sprite _availableSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommStation.NativeFieldInfoPtr__availableSprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommStation.NativeFieldInfoPtr__availableSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043EC RID: 17388
		// (get) Token: 0x0600D675 RID: 54901 RVA: 0x003936EC File Offset: 0x003918EC
		// (set) Token: 0x0600D676 RID: 54902 RVA: 0x000728B9 File Offset: 0x00070AB9
		public unsafe Sprite _unavailableSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommStation.NativeFieldInfoPtr__unavailableSprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommStation.NativeFieldInfoPtr__unavailableSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043ED RID: 17389
		// (get) Token: 0x0600D677 RID: 54903 RVA: 0x0039371C File Offset: 0x0039191C
		// (set) Token: 0x0600D678 RID: 54904 RVA: 0x000728D8 File Offset: 0x00070AD8
		public unsafe Sprite _alertSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommStation.NativeFieldInfoPtr__alertSprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommStation.NativeFieldInfoPtr__alertSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043EE RID: 17390
		// (get) Token: 0x0600D679 RID: 54905 RVA: 0x0039374C File Offset: 0x0039194C
		// (set) Token: 0x0600D67A RID: 54906 RVA: 0x000728F7 File Offset: 0x00070AF7
		public unsafe float _updateInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommStation.NativeFieldInfoPtr__updateInterval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommStation.NativeFieldInfoPtr__updateInterval)) = value;
			}
		}

		// Token: 0x170043EF RID: 17391
		// (get) Token: 0x0600D67B RID: 54907 RVA: 0x00393774 File Offset: 0x00391974
		// (set) Token: 0x0600D67C RID: 54908 RVA: 0x00072912 File Offset: 0x00070B12
		public unsafe double _lastUpdated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommStation.NativeFieldInfoPtr__lastUpdated);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommStation.NativeFieldInfoPtr__lastUpdated)) = value;
			}
		}

		// Token: 0x170043F0 RID: 17392
		// (get) Token: 0x0600D67D RID: 54909 RVA: 0x0039379C File Offset: 0x0039199C
		// (set) Token: 0x0600D67E RID: 54910 RVA: 0x0007292D File Offset: 0x00070B2D
		public unsafe static bool _doUpdate
		{
			get
			{
				bool result;
				IL2CPP.il2cpp_field_static_get_value(CommStation.NativeFieldInfoPtr__doUpdate, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CommStation.NativeFieldInfoPtr__doUpdate, (void*)(&value));
			}
		}

		// Token: 0x04008BCF RID: 35791
		private static readonly IntPtr NativeFieldInfoPtr__commStationConfig;

		// Token: 0x04008BD0 RID: 35792
		private static readonly IntPtr NativeFieldInfoPtr__uiActivatorObject;

		// Token: 0x04008BD1 RID: 35793
		private static readonly IntPtr NativeFieldInfoPtr__screenImageObject;

		// Token: 0x04008BD2 RID: 35794
		private static readonly IntPtr NativeFieldInfoPtr__availableSprite;

		// Token: 0x04008BD3 RID: 35795
		private static readonly IntPtr NativeFieldInfoPtr__unavailableSprite;

		// Token: 0x04008BD4 RID: 35796
		private static readonly IntPtr NativeFieldInfoPtr__alertSprite;

		// Token: 0x04008BD5 RID: 35797
		private static readonly IntPtr NativeFieldInfoPtr__updateInterval;

		// Token: 0x04008BD6 RID: 35798
		private static readonly IntPtr NativeFieldInfoPtr__lastUpdated;

		// Token: 0x04008BD7 RID: 35799
		private static readonly IntPtr NativeFieldInfoPtr__doUpdate;

		// Token: 0x04008BD8 RID: 35800
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04008BD9 RID: 35801
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04008BDA RID: 35802
		private static readonly IntPtr NativeMethodInfoPtr_FlagForUpdate_Public_Static_Void_0;

		// Token: 0x04008BDB RID: 35803
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
