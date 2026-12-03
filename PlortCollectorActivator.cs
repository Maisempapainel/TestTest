using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000230 RID: 560
	public class PlortCollectorActivator : MonoBehaviour
	{
		// Token: 0x060033EB RID: 13291 RVA: 0x0017F518 File Offset: 0x0017D718
		// Note: this type is marked as 'beforefieldinit'.
		static PlortCollectorActivator()
		{
			Il2CppClassPointerStore<PlortCollectorActivator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PlortCollectorActivator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlortCollectorActivator>.NativeClassPtr);
			PlortCollectorActivator.NativeFieldInfoPtr_Collector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollectorActivator>.NativeClassPtr, "Collector");
			PlortCollectorActivator.NativeFieldInfoPtr_PressButtonCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollectorActivator>.NativeClassPtr, "PressButtonCue");
			PlortCollectorActivator.NativeFieldInfoPtr__buttonAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollectorActivator>.NativeClassPtr, "_buttonAnimator");
			PlortCollectorActivator.NativeFieldInfoPtr__buttonPressedTriggerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollectorActivator>.NativeClassPtr, "_buttonPressedTriggerId");
			PlortCollectorActivator.NativeFieldInfoPtr_TIME_BETWEEN_ACTIVATIONS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollectorActivator>.NativeClassPtr, "TIME_BETWEEN_ACTIVATIONS");
			PlortCollectorActivator.NativeFieldInfoPtr__nextAllowedActivationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollectorActivator>.NativeClassPtr, "_nextAllowedActivationTime");
			PlortCollectorActivator.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortCollectorActivator>.NativeClassPtr, 100668989);
			PlortCollectorActivator.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortCollectorActivator>.NativeClassPtr, 100668990);
			PlortCollectorActivator.NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortCollectorActivator>.NativeClassPtr, 100668991);
			PlortCollectorActivator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortCollectorActivator>.NativeClassPtr, 100668992);
		}

		// Token: 0x060033EC RID: 13292 RVA: 0x0017F610 File Offset: 0x0017D810
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 88399, XrefRangeEnd = 88409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortCollectorActivator.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033ED RID: 13293 RVA: 0x0017F644 File Offset: 0x0017D844
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 88409, XrefRangeEnd = 88423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Activate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortCollectorActivator.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x0017F678 File Offset: 0x0017D878
		[CallerCount(354)]
		[CachedScanResults(RefRangeStart = 44584, RefRangeEnd = 44938, XrefRangeStart = 44584, XrefRangeEnd = 44938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual GameObject GetCustomGuiPrefab()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortCollectorActivator.NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x0017F6B8 File Offset: 0x0017D8B8
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlortCollectorActivator() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlortCollectorActivator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortCollectorActivator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x0001DBE3 File Offset: 0x0001BDE3
		public PlortCollectorActivator(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x060033F1 RID: 13297 RVA: 0x0017F6F4 File Offset: 0x0017D8F4
		// (set) Token: 0x060033F2 RID: 13298 RVA: 0x0001DBEC File Offset: 0x0001BDEC
		public unsafe PlortCollector Collector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollectorActivator.NativeFieldInfoPtr_Collector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlortCollector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollectorActivator.NativeFieldInfoPtr_Collector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x060033F3 RID: 13299 RVA: 0x0017F724 File Offset: 0x0017D924
		// (set) Token: 0x060033F4 RID: 13300 RVA: 0x0001DC0B File Offset: 0x0001BE0B
		public unsafe SECTR_AudioCue PressButtonCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollectorActivator.NativeFieldInfoPtr_PressButtonCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollectorActivator.NativeFieldInfoPtr_PressButtonCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x060033F5 RID: 13301 RVA: 0x0017F754 File Offset: 0x0017D954
		// (set) Token: 0x060033F6 RID: 13302 RVA: 0x0001DC2A File Offset: 0x0001BE2A
		public unsafe Animator _buttonAnimator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollectorActivator.NativeFieldInfoPtr__buttonAnimator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollectorActivator.NativeFieldInfoPtr__buttonAnimator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x060033F7 RID: 13303 RVA: 0x0017F784 File Offset: 0x0017D984
		// (set) Token: 0x060033F8 RID: 13304 RVA: 0x0001DC49 File Offset: 0x0001BE49
		public unsafe int _buttonPressedTriggerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollectorActivator.NativeFieldInfoPtr__buttonPressedTriggerId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollectorActivator.NativeFieldInfoPtr__buttonPressedTriggerId)) = value;
			}
		}

		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x060033F9 RID: 13305 RVA: 0x0017F7AC File Offset: 0x0017D9AC
		// (set) Token: 0x060033FA RID: 13306 RVA: 0x0001DC64 File Offset: 0x0001BE64
		public unsafe static float TIME_BETWEEN_ACTIVATIONS
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PlortCollectorActivator.NativeFieldInfoPtr_TIME_BETWEEN_ACTIVATIONS, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlortCollectorActivator.NativeFieldInfoPtr_TIME_BETWEEN_ACTIVATIONS, (void*)(&value));
			}
		}

		// Token: 0x170010E4 RID: 4324
		// (get) Token: 0x060033FB RID: 13307 RVA: 0x0017F7C8 File Offset: 0x0017D9C8
		// (set) Token: 0x060033FC RID: 13308 RVA: 0x0001DC72 File Offset: 0x0001BE72
		public unsafe double _nextAllowedActivationTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollectorActivator.NativeFieldInfoPtr__nextAllowedActivationTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollectorActivator.NativeFieldInfoPtr__nextAllowedActivationTime)) = value;
			}
		}

		// Token: 0x04002084 RID: 8324
		private static readonly IntPtr NativeFieldInfoPtr_Collector;

		// Token: 0x04002085 RID: 8325
		private static readonly IntPtr NativeFieldInfoPtr_PressButtonCue;

		// Token: 0x04002086 RID: 8326
		private static readonly IntPtr NativeFieldInfoPtr__buttonAnimator;

		// Token: 0x04002087 RID: 8327
		private static readonly IntPtr NativeFieldInfoPtr__buttonPressedTriggerId;

		// Token: 0x04002088 RID: 8328
		private static readonly IntPtr NativeFieldInfoPtr_TIME_BETWEEN_ACTIVATIONS;

		// Token: 0x04002089 RID: 8329
		private static readonly IntPtr NativeFieldInfoPtr__nextAllowedActivationTime;

		// Token: 0x0400208A RID: 8330
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x0400208B RID: 8331
		private static readonly IntPtr NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400208C RID: 8332
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0;

		// Token: 0x0400208D RID: 8333
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
