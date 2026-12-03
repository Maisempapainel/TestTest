using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.Weather;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D53 RID: 3411
	public class WeatherModel : Il2CppSystem.Object
	{
		// Token: 0x0601199A RID: 72090 RVA: 0x00471A10 File Offset: 0x0046FC10
		// Note: this type is marked as 'beforefieldinit'.
		static WeatherModel()
		{
			Il2CppClassPointerStore<WeatherModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "WeatherModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr);
			WeatherModel.NativeFieldInfoPtr__participant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, "_participant");
			WeatherModel.NativeFieldInfoPtr__zoneDatas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, "_zoneDatas");
			WeatherModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, 100698037);
			WeatherModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, 100698038);
			WeatherModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, 100698039);
			WeatherModel.NativeMethodInfoPtr_CreateZoneData_Public_ZoneData_ZoneDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, 100698040);
			WeatherModel.NativeMethodInfoPtr_Push_Public_Void_WeatherV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, 100698041);
			WeatherModel.NativeMethodInfoPtr_Pull_Public_Void_WeatherV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, 100698042);
			WeatherModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, 100698043);
		}

		// Token: 0x0601199B RID: 72091 RVA: 0x00471AF4 File Offset: 0x0046FCF4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(WeatherModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601199C RID: 72092 RVA: 0x00471B38 File Offset: 0x0046FD38
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 353823, RefRangeEnd = 353826, XrefRangeStart = 353820, XrefRangeEnd = 353823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601199D RID: 72093 RVA: 0x00471B6C File Offset: 0x0046FD6C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 353829, RefRangeEnd = 353832, XrefRangeStart = 353826, XrefRangeEnd = 353829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601199E RID: 72094 RVA: 0x00471BA0 File Offset: 0x0046FDA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 353871, RefRangeEnd = 353873, XrefRangeStart = 353832, XrefRangeEnd = 353871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WeatherModel.ZoneData CreateZoneData(ZoneDefinition def)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(def);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.NativeMethodInfoPtr_CreateZoneData_Public_ZoneData_ZoneDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WeatherModel.ZoneData>(intPtr3) : null;
		}

		// Token: 0x0601199F RID: 72095 RVA: 0x00471BF0 File Offset: 0x0046FDF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 353992, RefRangeEnd = 353994, XrefRangeStart = 353873, XrefRangeEnd = 353992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(WeatherV01 persistence, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.NativeMethodInfoPtr_Push_Public_Void_WeatherV01_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060119A0 RID: 72096 RVA: 0x00471C44 File Offset: 0x0046FE44
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 354120, RefRangeEnd = 354122, XrefRangeStart = 353994, XrefRangeEnd = 354120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(WeatherV01 persistence, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.NativeMethodInfoPtr_Pull_Public_Void_WeatherV01_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060119A1 RID: 72097 RVA: 0x00471C98 File Offset: 0x0046FE98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 354130, RefRangeEnd = 354131, XrefRangeStart = 354122, XrefRangeEnd = 354130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WeatherModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060119A2 RID: 72098 RVA: 0x000967D1 File Offset: 0x000949D1
		public WeatherModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005AB9 RID: 23225
		// (get) Token: 0x060119A3 RID: 72099 RVA: 0x00471CD4 File Offset: 0x0046FED4
		// (set) Token: 0x060119A4 RID: 72100 RVA: 0x000967DA File Offset: 0x000949DA
		public unsafe WeatherModel.Participant _participant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.NativeFieldInfoPtr__participant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherModel.Participant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.NativeFieldInfoPtr__participant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005ABA RID: 23226
		// (get) Token: 0x060119A5 RID: 72101 RVA: 0x00471D04 File Offset: 0x0046FF04
		// (set) Token: 0x060119A6 RID: 72102 RVA: 0x000967F9 File Offset: 0x000949F9
		public unsafe Dictionary<ZoneDefinition, WeatherModel.ZoneData> _zoneDatas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.NativeFieldInfoPtr__zoneDatas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ZoneDefinition, WeatherModel.ZoneData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.NativeFieldInfoPtr__zoneDatas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B6FD RID: 46845
		private static readonly IntPtr NativeFieldInfoPtr__participant;

		// Token: 0x0400B6FE RID: 46846
		private static readonly IntPtr NativeFieldInfoPtr__zoneDatas;

		// Token: 0x0400B6FF RID: 46847
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0;

		// Token: 0x0400B700 RID: 46848
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B701 RID: 46849
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B702 RID: 46850
		private static readonly IntPtr NativeMethodInfoPtr_CreateZoneData_Public_ZoneData_ZoneDefinition_0;

		// Token: 0x0400B703 RID: 46851
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_WeatherV01_ILoadReferenceTranslation_0;

		// Token: 0x0400B704 RID: 46852
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_WeatherV01_ISaveReferenceTranslation_0;

		// Token: 0x0400B705 RID: 46853
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020018B8 RID: 6328
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019D63 RID: 105827 RVA: 0x000D7C1C File Offset: 0x000D5E1C
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<WeatherModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, "Participant");
				WeatherModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_WeatherModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.Participant>.NativeClassPtr, 100698044);
				WeatherModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_WeatherModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.Participant>.NativeClassPtr, 100698045);
			}

			// Token: 0x06019D64 RID: 105828 RVA: 0x00601504 File Offset: 0x005FF704
			[CallerCount(0)]
			public unsafe virtual void InitModel(WeatherModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_WeatherModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D65 RID: 105829 RVA: 0x00601554 File Offset: 0x005FF754
			[CallerCount(0)]
			public unsafe virtual void SetModel(WeatherModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_WeatherModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D66 RID: 105830 RVA: 0x000D7C5A File Offset: 0x000D5E5A
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010AB3 RID: 68275
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_WeatherModel_0;

			// Token: 0x04010AB4 RID: 68276
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_WeatherModel_0;
		}

		// Token: 0x020018B9 RID: 6329
		public class ZoneData : Il2CppSystem.Object
		{
			// Token: 0x06019D67 RID: 105831 RVA: 0x006015A4 File Offset: 0x005FF7A4
			// Note: this type is marked as 'beforefieldinit'.
			static ZoneData()
			{
				Il2CppClassPointerStore<WeatherModel.ZoneData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, "ZoneData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeatherModel.ZoneData>.NativeClassPtr);
				WeatherModel.ZoneData.NativeFieldInfoPtr_Forecast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.ZoneData>.NativeClassPtr, "Forecast");
				WeatherModel.ZoneData.NativeFieldInfoPtr_LastCompletionTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.ZoneData>.NativeClassPtr, "LastCompletionTimes");
				WeatherModel.ZoneData.NativeFieldInfoPtr_LastPatternCompletionTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.ZoneData>.NativeClassPtr, "LastPatternCompletionTimes");
				WeatherModel.ZoneData.NativeFieldInfoPtr_Parameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.ZoneData>.NativeClassPtr, "Parameters");
				WeatherModel.ZoneData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.ZoneData>.NativeClassPtr, 100698046);
			}

			// Token: 0x06019D68 RID: 105832 RVA: 0x00601634 File Offset: 0x005FF834
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353734, XrefRangeEnd = 353763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ZoneData() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeatherModel.ZoneData>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.ZoneData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D69 RID: 105833 RVA: 0x000D7C63 File Offset: 0x000D5E63
			public ZoneData(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700835B RID: 33627
			// (get) Token: 0x06019D6A RID: 105834 RVA: 0x00601670 File Offset: 0x005FF870
			// (set) Token: 0x06019D6B RID: 105835 RVA: 0x000D7C6C File Offset: 0x000D5E6C
			public unsafe List<WeatherModel.ForecastEntry> Forecast
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ZoneData.NativeFieldInfoPtr_Forecast);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<WeatherModel.ForecastEntry>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ZoneData.NativeFieldInfoPtr_Forecast), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700835C RID: 33628
			// (get) Token: 0x06019D6C RID: 105836 RVA: 0x006016A0 File Offset: 0x005FF8A0
			// (set) Token: 0x06019D6D RID: 105837 RVA: 0x000D7C8B File Offset: 0x000D5E8B
			public unsafe Dictionary<IWeatherState, double> LastCompletionTimes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ZoneData.NativeFieldInfoPtr_LastCompletionTimes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IWeatherState, double>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ZoneData.NativeFieldInfoPtr_LastCompletionTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700835D RID: 33629
			// (get) Token: 0x06019D6E RID: 105838 RVA: 0x006016D0 File Offset: 0x005FF8D0
			// (set) Token: 0x06019D6F RID: 105839 RVA: 0x000D7CAA File Offset: 0x000D5EAA
			public unsafe Dictionary<WeatherPatternDefinition, double> LastPatternCompletionTimes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ZoneData.NativeFieldInfoPtr_LastPatternCompletionTimes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<WeatherPatternDefinition, double>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ZoneData.NativeFieldInfoPtr_LastPatternCompletionTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700835E RID: 33630
			// (get) Token: 0x06019D70 RID: 105840 RVA: 0x00601700 File Offset: 0x005FF900
			// (set) Token: 0x06019D71 RID: 105841 RVA: 0x000D7CC9 File Offset: 0x000D5EC9
			public unsafe WeatherModel.ZoneWeatherParameters Parameters
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ZoneData.NativeFieldInfoPtr_Parameters);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherModel.ZoneWeatherParameters>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ZoneData.NativeFieldInfoPtr_Parameters), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010AB5 RID: 68277
			private static readonly IntPtr NativeFieldInfoPtr_Forecast;

			// Token: 0x04010AB6 RID: 68278
			private static readonly IntPtr NativeFieldInfoPtr_LastCompletionTimes;

			// Token: 0x04010AB7 RID: 68279
			private static readonly IntPtr NativeFieldInfoPtr_LastPatternCompletionTimes;

			// Token: 0x04010AB8 RID: 68280
			private static readonly IntPtr NativeFieldInfoPtr_Parameters;

			// Token: 0x04010AB9 RID: 68281
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020018BA RID: 6330
		public class ZoneWeatherParameters : Il2CppSystem.Object
		{
			// Token: 0x06019D72 RID: 105842 RVA: 0x00601730 File Offset: 0x005FF930
			// Note: this type is marked as 'beforefieldinit'.
			static ZoneWeatherParameters()
			{
				Il2CppClassPointerStore<WeatherModel.ZoneWeatherParameters>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, "ZoneWeatherParameters");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeatherModel.ZoneWeatherParameters>.NativeClassPtr);
				WeatherModel.ZoneWeatherParameters.NativeFieldInfoPtr_WindDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.ZoneWeatherParameters>.NativeClassPtr, "WindDirection");
				WeatherModel.ZoneWeatherParameters.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.ZoneWeatherParameters>.NativeClassPtr, 100698047);
			}

			// Token: 0x06019D73 RID: 105843 RVA: 0x00601784 File Offset: 0x005FF984
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353763, XrefRangeEnd = 353770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ZoneWeatherParameters() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeatherModel.ZoneWeatherParameters>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.ZoneWeatherParameters.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D74 RID: 105844 RVA: 0x000D7CE8 File Offset: 0x000D5EE8
			public ZoneWeatherParameters(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700835F RID: 33631
			// (get) Token: 0x06019D75 RID: 105845 RVA: 0x006017C0 File Offset: 0x005FF9C0
			// (set) Token: 0x06019D76 RID: 105846 RVA: 0x000D7CF1 File Offset: 0x000D5EF1
			public unsafe Vector3 WindDirection
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ZoneWeatherParameters.NativeFieldInfoPtr_WindDirection);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ZoneWeatherParameters.NativeFieldInfoPtr_WindDirection)) = value;
				}
			}

			// Token: 0x04010ABA RID: 68282
			private static readonly IntPtr NativeFieldInfoPtr_WindDirection;

			// Token: 0x04010ABB RID: 68283
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020018BB RID: 6331
		[Serializable]
		public class ForecastEntry : Il2CppSystem.Object
		{
			// Token: 0x06019D77 RID: 105847 RVA: 0x006017E8 File Offset: 0x005FF9E8
			// Note: this type is marked as 'beforefieldinit'.
			static ForecastEntry()
			{
				Il2CppClassPointerStore<WeatherModel.ForecastEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, "ForecastEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeatherModel.ForecastEntry>.NativeClassPtr);
				WeatherModel.ForecastEntry.NativeFieldInfoPtr_Pattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.ForecastEntry>.NativeClassPtr, "Pattern");
				WeatherModel.ForecastEntry.NativeFieldInfoPtr_State = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.ForecastEntry>.NativeClassPtr, "State");
				WeatherModel.ForecastEntry.NativeFieldInfoPtr_StartTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.ForecastEntry>.NativeClassPtr, "StartTime");
				WeatherModel.ForecastEntry.NativeFieldInfoPtr_IsEndTimeKnown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.ForecastEntry>.NativeClassPtr, "IsEndTimeKnown");
				WeatherModel.ForecastEntry.NativeFieldInfoPtr_EndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.ForecastEntry>.NativeClassPtr, "EndTime");
				WeatherModel.ForecastEntry.NativeFieldInfoPtr_Started = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.ForecastEntry>.NativeClassPtr, "Started");
				WeatherModel.ForecastEntry.NativeMethodInfoPtr_IsActiveAt_Public_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.ForecastEntry>.NativeClassPtr, 100698048);
				WeatherModel.ForecastEntry.NativeMethodInfoPtr_FromPreset_Public_Static_ForecastEntry_ForecastPreset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.ForecastEntry>.NativeClassPtr, 100698049);
				WeatherModel.ForecastEntry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.ForecastEntry>.NativeClassPtr, 100698050);
			}

			// Token: 0x06019D78 RID: 105848 RVA: 0x006018C8 File Offset: 0x005FFAC8
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 353770, RefRangeEnd = 353773, XrefRangeStart = 353770, XrefRangeEnd = 353770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsActiveAt(double time)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.ForecastEntry.NativeMethodInfoPtr_IsActiveAt_Public_Boolean_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019D79 RID: 105849 RVA: 0x00601914 File Offset: 0x005FFB14
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 353779, RefRangeEnd = 353780, XrefRangeStart = 353773, XrefRangeEnd = 353779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static WeatherModel.ForecastEntry FromPreset(ZoneWeatherConfig.ForecastPreset preset)
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(preset));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.ForecastEntry.NativeMethodInfoPtr_FromPreset_Public_Static_ForecastEntry_ForecastPreset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WeatherModel.ForecastEntry>(intPtr3) : null;
			}

			// Token: 0x06019D7A RID: 105850 RVA: 0x00601960 File Offset: 0x005FFB60
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ForecastEntry() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeatherModel.ForecastEntry>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.ForecastEntry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D7B RID: 105851 RVA: 0x000D7D0C File Offset: 0x000D5F0C
			public ForecastEntry(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008360 RID: 33632
			// (get) Token: 0x06019D7C RID: 105852 RVA: 0x0060199C File Offset: 0x005FFB9C
			// (set) Token: 0x06019D7D RID: 105853 RVA: 0x000D7D15 File Offset: 0x000D5F15
			public unsafe WeatherPatternDefinition Pattern
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ForecastEntry.NativeFieldInfoPtr_Pattern);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherPatternDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ForecastEntry.NativeFieldInfoPtr_Pattern), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008361 RID: 33633
			// (get) Token: 0x06019D7E RID: 105854 RVA: 0x006019CC File Offset: 0x005FFBCC
			// (set) Token: 0x06019D7F RID: 105855 RVA: 0x000D7D34 File Offset: 0x000D5F34
			public unsafe IWeatherState State
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ForecastEntry.NativeFieldInfoPtr_State);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IWeatherState>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ForecastEntry.NativeFieldInfoPtr_State), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008362 RID: 33634
			// (get) Token: 0x06019D80 RID: 105856 RVA: 0x006019FC File Offset: 0x005FFBFC
			// (set) Token: 0x06019D81 RID: 105857 RVA: 0x000D7D53 File Offset: 0x000D5F53
			public unsafe double StartTime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ForecastEntry.NativeFieldInfoPtr_StartTime);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ForecastEntry.NativeFieldInfoPtr_StartTime)) = value;
				}
			}

			// Token: 0x17008363 RID: 33635
			// (get) Token: 0x06019D82 RID: 105858 RVA: 0x00601A24 File Offset: 0x005FFC24
			// (set) Token: 0x06019D83 RID: 105859 RVA: 0x000D7D6E File Offset: 0x000D5F6E
			public unsafe bool IsEndTimeKnown
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ForecastEntry.NativeFieldInfoPtr_IsEndTimeKnown);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ForecastEntry.NativeFieldInfoPtr_IsEndTimeKnown)) = value;
				}
			}

			// Token: 0x17008364 RID: 33636
			// (get) Token: 0x06019D84 RID: 105860 RVA: 0x00601A4C File Offset: 0x005FFC4C
			// (set) Token: 0x06019D85 RID: 105861 RVA: 0x000D7D89 File Offset: 0x000D5F89
			public unsafe double EndTime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ForecastEntry.NativeFieldInfoPtr_EndTime);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ForecastEntry.NativeFieldInfoPtr_EndTime)) = value;
				}
			}

			// Token: 0x17008365 RID: 33637
			// (get) Token: 0x06019D86 RID: 105862 RVA: 0x00601A74 File Offset: 0x005FFC74
			// (set) Token: 0x06019D87 RID: 105863 RVA: 0x000D7DA4 File Offset: 0x000D5FA4
			public unsafe bool Started
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ForecastEntry.NativeFieldInfoPtr_Started);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.ForecastEntry.NativeFieldInfoPtr_Started)) = value;
				}
			}

			// Token: 0x04010ABC RID: 68284
			private static readonly IntPtr NativeFieldInfoPtr_Pattern;

			// Token: 0x04010ABD RID: 68285
			private static readonly IntPtr NativeFieldInfoPtr_State;

			// Token: 0x04010ABE RID: 68286
			private static readonly IntPtr NativeFieldInfoPtr_StartTime;

			// Token: 0x04010ABF RID: 68287
			private static readonly IntPtr NativeFieldInfoPtr_IsEndTimeKnown;

			// Token: 0x04010AC0 RID: 68288
			private static readonly IntPtr NativeFieldInfoPtr_EndTime;

			// Token: 0x04010AC1 RID: 68289
			private static readonly IntPtr NativeFieldInfoPtr_Started;

			// Token: 0x04010AC2 RID: 68290
			private static readonly IntPtr NativeMethodInfoPtr_IsActiveAt_Public_Boolean_Double_0;

			// Token: 0x04010AC3 RID: 68291
			private static readonly IntPtr NativeMethodInfoPtr_FromPreset_Public_Static_ForecastEntry_ForecastPreset_0;

			// Token: 0x04010AC4 RID: 68292
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020018BC RID: 6332
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.WeatherModel+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019D88 RID: 105864 RVA: 0x00601A9C File Offset: 0x005FFC9C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<WeatherModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeatherModel.__c>.NativeClassPtr);
				WeatherModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.__c>.NativeClassPtr, "<>9");
				WeatherModel.__c.NativeFieldInfoPtr___9__10_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.__c>.NativeClassPtr, "<>9__10_2");
				WeatherModel.__c.NativeFieldInfoPtr___9__10_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.__c>.NativeClassPtr, "<>9__10_5");
				WeatherModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.__c>.NativeClassPtr, 100698052);
				WeatherModel.__c.NativeMethodInfoPtr__Push_b__10_2_Internal_IWeatherState_ValueTuple_2_IWeatherState_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.__c>.NativeClassPtr, 100698053);
				WeatherModel.__c.NativeMethodInfoPtr__Push_b__10_5_Internal_WeatherPatternDefinition_ValueTuple_2_WeatherPatternDefinition_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.__c>.NativeClassPtr, 100698054);
			}

			// Token: 0x06019D89 RID: 105865 RVA: 0x00601B40 File Offset: 0x005FFD40
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeatherModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D8A RID: 105866 RVA: 0x00601B7C File Offset: 0x005FFD7C
			[CallerCount(0)]
			public unsafe IWeatherState _Push_b__10_2(ValueTuple<IWeatherState, int> input)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(input));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.__c.NativeMethodInfoPtr__Push_b__10_2_Internal_IWeatherState_ValueTuple_2_IWeatherState_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeatherState>(intPtr3) : null;
			}

			// Token: 0x06019D8B RID: 105867 RVA: 0x00601BD4 File Offset: 0x005FFDD4
			[CallerCount(0)]
			public unsafe WeatherPatternDefinition _Push_b__10_5(ValueTuple<WeatherPatternDefinition, int> input)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(input));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.__c.NativeMethodInfoPtr__Push_b__10_5_Internal_WeatherPatternDefinition_ValueTuple_2_WeatherPatternDefinition_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WeatherPatternDefinition>(intPtr3) : null;
			}

			// Token: 0x06019D8C RID: 105868 RVA: 0x000D7DBF File Offset: 0x000D5FBF
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008366 RID: 33638
			// (get) Token: 0x06019D8D RID: 105869 RVA: 0x00601C2C File Offset: 0x005FFE2C
			// (set) Token: 0x06019D8E RID: 105870 RVA: 0x000D7DC8 File Offset: 0x000D5FC8
			public unsafe static WeatherModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WeatherModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WeatherModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008367 RID: 33639
			// (get) Token: 0x06019D8F RID: 105871 RVA: 0x00601C54 File Offset: 0x005FFE54
			// (set) Token: 0x06019D90 RID: 105872 RVA: 0x000D7DDA File Offset: 0x000D5FDA
			public unsafe static Func<ValueTuple<IWeatherState, int>, IWeatherState> __9__10_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WeatherModel.__c.NativeFieldInfoPtr___9__10_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ValueTuple<IWeatherState, int>, IWeatherState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WeatherModel.__c.NativeFieldInfoPtr___9__10_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008368 RID: 33640
			// (get) Token: 0x06019D91 RID: 105873 RVA: 0x00601C7C File Offset: 0x005FFE7C
			// (set) Token: 0x06019D92 RID: 105874 RVA: 0x000D7DEC File Offset: 0x000D5FEC
			public unsafe static Func<ValueTuple<WeatherPatternDefinition, int>, WeatherPatternDefinition> __9__10_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WeatherModel.__c.NativeFieldInfoPtr___9__10_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ValueTuple<WeatherPatternDefinition, int>, WeatherPatternDefinition>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WeatherModel.__c.NativeFieldInfoPtr___9__10_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010AC5 RID: 68293
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010AC6 RID: 68294
			private static readonly IntPtr NativeFieldInfoPtr___9__10_2;

			// Token: 0x04010AC7 RID: 68295
			private static readonly IntPtr NativeFieldInfoPtr___9__10_5;

			// Token: 0x04010AC8 RID: 68296
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010AC9 RID: 68297
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__10_2_Internal_IWeatherState_ValueTuple_2_IWeatherState_Int32_0;

			// Token: 0x04010ACA RID: 68298
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__10_5_Internal_WeatherPatternDefinition_ValueTuple_2_WeatherPatternDefinition_Int32_0;
		}

		// Token: 0x020018BD RID: 6333
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.WeatherModel+<>c__DisplayClass10_0")]
		public sealed class __c__DisplayClass10_0 : Il2CppSystem.Object
		{
			// Token: 0x06019D93 RID: 105875 RVA: 0x00601CA4 File Offset: 0x005FFEA4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass10_0()
			{
				Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_0>.NativeClassPtr);
				WeatherModel.__c__DisplayClass10_0.NativeFieldInfoPtr_lookups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_0>.NativeClassPtr, "lookups");
				WeatherModel.__c__DisplayClass10_0.NativeFieldInfoPtr___9__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_0>.NativeClassPtr, "<>9__0");
				WeatherModel.__c__DisplayClass10_0.NativeFieldInfoPtr___9__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_0>.NativeClassPtr, "<>9__1");
				WeatherModel.__c__DisplayClass10_0.NativeFieldInfoPtr___9__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_0>.NativeClassPtr, "<>9__4");
				WeatherModel.__c__DisplayClass10_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_0>.NativeClassPtr, 100698055);
				WeatherModel.__c__DisplayClass10_0.NativeMethodInfoPtr__Push_b__0_Internal_ForecastEntry_WeatherForecastEntryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_0>.NativeClassPtr, 100698056);
				WeatherModel.__c__DisplayClass10_0.NativeMethodInfoPtr__Push_b__1_Internal_ValueTuple_2_IWeatherState_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_0>.NativeClassPtr, 100698057);
				WeatherModel.__c__DisplayClass10_0.NativeMethodInfoPtr__Push_b__4_Internal_ValueTuple_2_WeatherPatternDefinition_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_0>.NativeClassPtr, 100698058);
			}

			// Token: 0x06019D94 RID: 105876 RVA: 0x00601D70 File Offset: 0x005FFF70
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass10_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.__c__DisplayClass10_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D95 RID: 105877 RVA: 0x00601DAC File Offset: 0x005FFFAC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353780, XrefRangeEnd = 353791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WeatherModel.ForecastEntry _Push_b__0(WeatherForecastEntryV01 persistenceForecastEntry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistenceForecastEntry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.__c__DisplayClass10_0.NativeMethodInfoPtr__Push_b__0_Internal_ForecastEntry_WeatherForecastEntryV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WeatherModel.ForecastEntry>(intPtr3) : null;
			}

			// Token: 0x06019D96 RID: 105878 RVA: 0x00601DFC File Offset: 0x005FFFFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353791, XrefRangeEnd = 353797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValueTuple<IWeatherState, int> _Push_b__1(int id, int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref id;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(WeatherModel.__c__DisplayClass10_0.NativeMethodInfoPtr__Push_b__1_Internal_ValueTuple_2_IWeatherState_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new ValueTuple<IWeatherState, int>(pointer);
			}

			// Token: 0x06019D97 RID: 105879 RVA: 0x00601E50 File Offset: 0x00600050
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353797, XrefRangeEnd = 353803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValueTuple<WeatherPatternDefinition, int> _Push_b__4(int id, int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref id;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(WeatherModel.__c__DisplayClass10_0.NativeMethodInfoPtr__Push_b__4_Internal_ValueTuple_2_WeatherPatternDefinition_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new ValueTuple<WeatherPatternDefinition, int>(pointer);
			}

			// Token: 0x06019D98 RID: 105880 RVA: 0x000D7DFE File Offset: 0x000D5FFE
			public __c__DisplayClass10_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008369 RID: 33641
			// (get) Token: 0x06019D99 RID: 105881 RVA: 0x00601EA4 File Offset: 0x006000A4
			// (set) Token: 0x06019D9A RID: 105882 RVA: 0x000D7E07 File Offset: 0x000D6007
			public unsafe ILoadReferenceTranslation lookups
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.__c__DisplayClass10_0.NativeFieldInfoPtr_lookups);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILoadReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.__c__DisplayClass10_0.NativeFieldInfoPtr_lookups), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700836A RID: 33642
			// (get) Token: 0x06019D9B RID: 105883 RVA: 0x00601ED4 File Offset: 0x006000D4
			// (set) Token: 0x06019D9C RID: 105884 RVA: 0x000D7E26 File Offset: 0x000D6026
			public unsafe Func<WeatherForecastEntryV01, WeatherModel.ForecastEntry> __9__0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.__c__DisplayClass10_0.NativeFieldInfoPtr___9__0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<WeatherForecastEntryV01, WeatherModel.ForecastEntry>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.__c__DisplayClass10_0.NativeFieldInfoPtr___9__0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700836B RID: 33643
			// (get) Token: 0x06019D9D RID: 105885 RVA: 0x00601F04 File Offset: 0x00600104
			// (set) Token: 0x06019D9E RID: 105886 RVA: 0x000D7E45 File Offset: 0x000D6045
			public unsafe Func<int, int, ValueTuple<IWeatherState, int>> __9__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.__c__DisplayClass10_0.NativeFieldInfoPtr___9__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int, ValueTuple<IWeatherState, int>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.__c__DisplayClass10_0.NativeFieldInfoPtr___9__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700836C RID: 33644
			// (get) Token: 0x06019D9F RID: 105887 RVA: 0x00601F34 File Offset: 0x00600134
			// (set) Token: 0x06019DA0 RID: 105888 RVA: 0x000D7E64 File Offset: 0x000D6064
			public unsafe Func<int, int, ValueTuple<WeatherPatternDefinition, int>> __9__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.__c__DisplayClass10_0.NativeFieldInfoPtr___9__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int, ValueTuple<WeatherPatternDefinition, int>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.__c__DisplayClass10_0.NativeFieldInfoPtr___9__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010ACB RID: 68299
			private static readonly IntPtr NativeFieldInfoPtr_lookups;

			// Token: 0x04010ACC RID: 68300
			private static readonly IntPtr NativeFieldInfoPtr___9__0;

			// Token: 0x04010ACD RID: 68301
			private static readonly IntPtr NativeFieldInfoPtr___9__1;

			// Token: 0x04010ACE RID: 68302
			private static readonly IntPtr NativeFieldInfoPtr___9__4;

			// Token: 0x04010ACF RID: 68303
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010AD0 RID: 68304
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__0_Internal_ForecastEntry_WeatherForecastEntryV01_0;

			// Token: 0x04010AD1 RID: 68305
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__1_Internal_ValueTuple_2_IWeatherState_Int32_Int32_Int32_0;

			// Token: 0x04010AD2 RID: 68306
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__4_Internal_ValueTuple_2_WeatherPatternDefinition_Int32_Int32_Int32_0;
		}

		// Token: 0x020018BE RID: 6334
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.WeatherModel+<>c__DisplayClass10_1")]
		public sealed class __c__DisplayClass10_1 : Il2CppSystem.Object
		{
			// Token: 0x06019DA1 RID: 105889 RVA: 0x00601F64 File Offset: 0x00600164
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass10_1()
			{
				Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, "<>c__DisplayClass10_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_1>.NativeClassPtr);
				WeatherModel.__c__DisplayClass10_1.NativeFieldInfoPtr_persistenceEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_1>.NativeClassPtr, "persistenceEntry");
				WeatherModel.__c__DisplayClass10_1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_1>.NativeClassPtr, 100698059);
				WeatherModel.__c__DisplayClass10_1.NativeMethodInfoPtr__Push_b__3_Internal_Double_ValueTuple_2_IWeatherState_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_1>.NativeClassPtr, 100698060);
				WeatherModel.__c__DisplayClass10_1.NativeMethodInfoPtr__Push_b__6_Internal_Double_ValueTuple_2_WeatherPatternDefinition_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_1>.NativeClassPtr, 100698061);
			}

			// Token: 0x06019DA2 RID: 105890 RVA: 0x00601FE0 File Offset: 0x006001E0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass10_1() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass10_1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.__c__DisplayClass10_1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019DA3 RID: 105891 RVA: 0x0060201C File Offset: 0x0060021C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353803, XrefRangeEnd = 353807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _Push_b__3(ValueTuple<IWeatherState, int> input)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(input));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.__c__DisplayClass10_1.NativeMethodInfoPtr__Push_b__3_Internal_Double_ValueTuple_2_IWeatherState_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019DA4 RID: 105892 RVA: 0x00602070 File Offset: 0x00600270
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353807, XrefRangeEnd = 353811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _Push_b__6(ValueTuple<WeatherPatternDefinition, int> input)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(input));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.__c__DisplayClass10_1.NativeMethodInfoPtr__Push_b__6_Internal_Double_ValueTuple_2_WeatherPatternDefinition_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019DA5 RID: 105893 RVA: 0x000D7E83 File Offset: 0x000D6083
			public __c__DisplayClass10_1(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700836D RID: 33645
			// (get) Token: 0x06019DA6 RID: 105894 RVA: 0x006020C4 File Offset: 0x006002C4
			// (set) Token: 0x06019DA7 RID: 105895 RVA: 0x000D7E8C File Offset: 0x000D608C
			public unsafe WeatherZoneEntryV01 persistenceEntry
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.__c__DisplayClass10_1.NativeFieldInfoPtr_persistenceEntry);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherZoneEntryV01>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.__c__DisplayClass10_1.NativeFieldInfoPtr_persistenceEntry), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010AD3 RID: 68307
			private static readonly IntPtr NativeFieldInfoPtr_persistenceEntry;

			// Token: 0x04010AD4 RID: 68308
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010AD5 RID: 68309
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__3_Internal_Double_ValueTuple_2_IWeatherState_Int32_0;

			// Token: 0x04010AD6 RID: 68310
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__6_Internal_Double_ValueTuple_2_WeatherPatternDefinition_Int32_0;
		}

		// Token: 0x020018BF RID: 6335
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.WeatherModel+<>c__DisplayClass11_0")]
		public sealed class __c__DisplayClass11_0 : Il2CppSystem.Object
		{
			// Token: 0x06019DA8 RID: 105896 RVA: 0x006020F4 File Offset: 0x006002F4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass11_0()
			{
				Il2CppClassPointerStore<WeatherModel.__c__DisplayClass11_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WeatherModel>.NativeClassPtr, "<>c__DisplayClass11_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass11_0>.NativeClassPtr);
				WeatherModel.__c__DisplayClass11_0.NativeFieldInfoPtr_lookups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass11_0>.NativeClassPtr, "lookups");
				WeatherModel.__c__DisplayClass11_0.NativeFieldInfoPtr___9__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass11_0>.NativeClassPtr, "<>9__0");
				WeatherModel.__c__DisplayClass11_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass11_0>.NativeClassPtr, 100698062);
				WeatherModel.__c__DisplayClass11_0.NativeMethodInfoPtr__Pull_b__0_Internal_WeatherForecastEntryV01_ForecastEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass11_0>.NativeClassPtr, 100698063);
			}

			// Token: 0x06019DA9 RID: 105897 RVA: 0x00602170 File Offset: 0x00600370
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass11_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeatherModel.__c__DisplayClass11_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.__c__DisplayClass11_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019DAA RID: 105898 RVA: 0x006021AC File Offset: 0x006003AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353811, XrefRangeEnd = 353820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WeatherForecastEntryV01 _Pull_b__0(WeatherModel.ForecastEntry forecastEntry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(forecastEntry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherModel.__c__DisplayClass11_0.NativeMethodInfoPtr__Pull_b__0_Internal_WeatherForecastEntryV01_ForecastEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WeatherForecastEntryV01>(intPtr3) : null;
			}

			// Token: 0x06019DAB RID: 105899 RVA: 0x000D7EAB File Offset: 0x000D60AB
			public __c__DisplayClass11_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700836E RID: 33646
			// (get) Token: 0x06019DAC RID: 105900 RVA: 0x006021FC File Offset: 0x006003FC
			// (set) Token: 0x06019DAD RID: 105901 RVA: 0x000D7EB4 File Offset: 0x000D60B4
			public unsafe ISaveReferenceTranslation lookups
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.__c__DisplayClass11_0.NativeFieldInfoPtr_lookups);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISaveReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.__c__DisplayClass11_0.NativeFieldInfoPtr_lookups), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700836F RID: 33647
			// (get) Token: 0x06019DAE RID: 105902 RVA: 0x0060222C File Offset: 0x0060042C
			// (set) Token: 0x06019DAF RID: 105903 RVA: 0x000D7ED3 File Offset: 0x000D60D3
			public unsafe Func<WeatherModel.ForecastEntry, WeatherForecastEntryV01> __9__0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.__c__DisplayClass11_0.NativeFieldInfoPtr___9__0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<WeatherModel.ForecastEntry, WeatherForecastEntryV01>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherModel.__c__DisplayClass11_0.NativeFieldInfoPtr___9__0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010AD7 RID: 68311
			private static readonly IntPtr NativeFieldInfoPtr_lookups;

			// Token: 0x04010AD8 RID: 68312
			private static readonly IntPtr NativeFieldInfoPtr___9__0;

			// Token: 0x04010AD9 RID: 68313
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010ADA RID: 68314
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__0_Internal_WeatherForecastEntryV01_ForecastEntry_0;
		}
	}
}
