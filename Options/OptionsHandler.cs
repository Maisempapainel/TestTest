using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B37 RID: 2871
	public class OptionsHandler : MonoBehaviour
	{
		// Token: 0x0600EBB3 RID: 60339 RVA: 0x003D7088 File Offset: 0x003D5288
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsHandler()
		{
			Il2CppClassPointerStore<OptionsHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "OptionsHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsHandler>.NativeClassPtr);
			OptionsHandler.NativeFieldInfoPtr__optionsDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsHandler>.NativeClassPtr, "_optionsDirector");
			OptionsHandler.NativeFieldInfoPtr__settingEntities = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsHandler>.NativeClassPtr, "_settingEntities");
			OptionsHandler.NativeFieldInfoPtr_LOGWarnings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsHandler>.NativeClassPtr, "LOGWarnings");
			OptionsHandler.NativeMethodInfoPtr_get_SettingEntities_Public_get_List_1_SettingEntity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsHandler>.NativeClassPtr, 100692338);
			OptionsHandler.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsHandler>.NativeClassPtr, 100692339);
			OptionsHandler.NativeMethodInfoPtr_Setup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsHandler>.NativeClassPtr, 100692340);
			OptionsHandler.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsHandler>.NativeClassPtr, 100692341);
		}

		// Token: 0x17004BD9 RID: 19417
		// (get) Token: 0x0600EBB4 RID: 60340 RVA: 0x003D7144 File Offset: 0x003D5344
		public unsafe List<SettingEntity> SettingEntities
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsHandler.NativeMethodInfoPtr_get_SettingEntities_Public_get_List_1_SettingEntity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<SettingEntity>>(intPtr3) : null;
			}
		}

		// Token: 0x0600EBB5 RID: 60341 RVA: 0x003D7184 File Offset: 0x003D5384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304939, XrefRangeEnd = 304945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsHandler.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EBB6 RID: 60342 RVA: 0x003D71B8 File Offset: 0x003D53B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 304992, RefRangeEnd = 304993, XrefRangeStart = 304945, XrefRangeEnd = 304992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsHandler.NativeMethodInfoPtr_Setup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EBB7 RID: 60343 RVA: 0x003D71EC File Offset: 0x003D53EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304993, XrefRangeEnd = 305001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsHandler() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsHandler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsHandler.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EBB8 RID: 60344 RVA: 0x0007ECF5 File Offset: 0x0007CEF5
		public OptionsHandler(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004BD6 RID: 19414
		// (get) Token: 0x0600EBB9 RID: 60345 RVA: 0x003D7228 File Offset: 0x003D5428
		// (set) Token: 0x0600EBBA RID: 60346 RVA: 0x0007ECFE File Offset: 0x0007CEFE
		public unsafe OptionsDirector _optionsDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsHandler.NativeFieldInfoPtr__optionsDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsHandler.NativeFieldInfoPtr__optionsDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BD7 RID: 19415
		// (get) Token: 0x0600EBBB RID: 60347 RVA: 0x003D7258 File Offset: 0x003D5458
		// (set) Token: 0x0600EBBC RID: 60348 RVA: 0x0007ED1D File Offset: 0x0007CF1D
		public unsafe List<SettingEntity> _settingEntities
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsHandler.NativeFieldInfoPtr__settingEntities);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SettingEntity>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsHandler.NativeFieldInfoPtr__settingEntities), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BD8 RID: 19416
		// (get) Token: 0x0600EBBD RID: 60349 RVA: 0x003D7288 File Offset: 0x003D5488
		// (set) Token: 0x0600EBBE RID: 60350 RVA: 0x0007ED3C File Offset: 0x0007CF3C
		public unsafe bool LOGWarnings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsHandler.NativeFieldInfoPtr_LOGWarnings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsHandler.NativeFieldInfoPtr_LOGWarnings)) = value;
			}
		}

		// Token: 0x04009902 RID: 39170
		private static readonly IntPtr NativeFieldInfoPtr__optionsDirector;

		// Token: 0x04009903 RID: 39171
		private static readonly IntPtr NativeFieldInfoPtr__settingEntities;

		// Token: 0x04009904 RID: 39172
		private static readonly IntPtr NativeFieldInfoPtr_LOGWarnings;

		// Token: 0x04009905 RID: 39173
		private static readonly IntPtr NativeMethodInfoPtr_get_SettingEntities_Public_get_List_1_SettingEntity_0;

		// Token: 0x04009906 RID: 39174
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04009907 RID: 39175
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Private_Void_0;

		// Token: 0x04009908 RID: 39176
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200171E RID: 5918
		[ObfuscatedName("MonomiPark.SlimeRancher.Options.OptionsHandler+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06018F89 RID: 102281 RVA: 0x005D8950 File Offset: 0x005D6B50
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<OptionsHandler.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionsHandler>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsHandler.__c>.NativeClassPtr);
				OptionsHandler.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsHandler.__c>.NativeClassPtr, "<>9");
				OptionsHandler.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsHandler.__c>.NativeClassPtr, "<>9__6_0");
				OptionsHandler.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsHandler.__c>.NativeClassPtr, 100692343);
				OptionsHandler.__c.NativeMethodInfoPtr__Setup_b__6_0_Internal_Boolean_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsHandler.__c>.NativeClassPtr, 100692344);
			}

			// Token: 0x06018F8A RID: 102282 RVA: 0x005D89CC File Offset: 0x005D6BCC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsHandler.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsHandler.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F8B RID: 102283 RVA: 0x005D8A08 File Offset: 0x005D6C08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304938, XrefRangeEnd = 304939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _Setup_b__6_0(OptionsItemModel o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsHandler.__c.NativeMethodInfoPtr__Setup_b__6_0_Internal_Boolean_OptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018F8C RID: 102284 RVA: 0x000D0E37 File Offset: 0x000CF037
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007FF2 RID: 32754
			// (get) Token: 0x06018F8D RID: 102285 RVA: 0x005D8A58 File Offset: 0x005D6C58
			// (set) Token: 0x06018F8E RID: 102286 RVA: 0x000D0E40 File Offset: 0x000CF040
			public unsafe static OptionsHandler.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsHandler.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsHandler.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsHandler.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FF3 RID: 32755
			// (get) Token: 0x06018F8F RID: 102287 RVA: 0x005D8A80 File Offset: 0x005D6C80
			// (set) Token: 0x06018F90 RID: 102288 RVA: 0x000D0E52 File Offset: 0x000CF052
			public unsafe static Func<OptionsItemModel, bool> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsHandler.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionsItemModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsHandler.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010262 RID: 66146
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010263 RID: 66147
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04010264 RID: 66148
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010265 RID: 66149
			private static readonly IntPtr NativeMethodInfoPtr__Setup_b__6_0_Internal_Boolean_OptionsItemModel_0;
		}
	}
}
