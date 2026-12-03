using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000087 RID: 135
	public class ResourceCollectorActivator : MonoBehaviour
	{
		// Token: 0x06000BE5 RID: 3045 RVA: 0x001047C4 File Offset: 0x001029C4
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceCollectorActivator()
		{
			Il2CppClassPointerStore<ResourceCollectorActivator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ResourceCollectorActivator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceCollectorActivator>.NativeClassPtr);
			ResourceCollectorActivator.NativeFieldInfoPtr_Collector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollectorActivator>.NativeClassPtr, "Collector");
			ResourceCollectorActivator.NativeFieldInfoPtr_PressButtonCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollectorActivator>.NativeClassPtr, "PressButtonCue");
			ResourceCollectorActivator.NativeFieldInfoPtr__buttonAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollectorActivator>.NativeClassPtr, "_buttonAnimator");
			ResourceCollectorActivator.NativeFieldInfoPtr__buttonPressedTriggerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollectorActivator>.NativeClassPtr, "_buttonPressedTriggerId");
			ResourceCollectorActivator.NativeFieldInfoPtr_TIME_BETWEEN_ACTIVATIONS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollectorActivator>.NativeClassPtr, "TIME_BETWEEN_ACTIVATIONS");
			ResourceCollectorActivator.NativeFieldInfoPtr__nextAllowedActivationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollectorActivator>.NativeClassPtr, "_nextAllowedActivationTime");
			ResourceCollectorActivator.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollectorActivator>.NativeClassPtr, 100664702);
			ResourceCollectorActivator.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollectorActivator>.NativeClassPtr, 100664703);
			ResourceCollectorActivator.NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollectorActivator>.NativeClassPtr, 100664704);
			ResourceCollectorActivator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollectorActivator>.NativeClassPtr, 100664705);
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x001048BC File Offset: 0x00102ABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 44551, XrefRangeEnd = 44561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollectorActivator.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x001048F0 File Offset: 0x00102AF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 44561, XrefRangeEnd = 44584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Activate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollectorActivator.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x00104924 File Offset: 0x00102B24
		[CallerCount(354)]
		[CachedScanResults(RefRangeStart = 44584, RefRangeEnd = 44938, XrefRangeStart = 44584, XrefRangeEnd = 44584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual GameObject GetCustomGuiPrefab()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollectorActivator.NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00104964 File Offset: 0x00102B64
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceCollectorActivator() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceCollectorActivator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollectorActivator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00007E77 File Offset: 0x00006077
		public ResourceCollectorActivator(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x001049A0 File Offset: 0x00102BA0
		// (set) Token: 0x06000BEC RID: 3052 RVA: 0x00007E80 File Offset: 0x00006080
		public unsafe ResourceCollector Collector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollectorActivator.NativeFieldInfoPtr_Collector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceCollector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollectorActivator.NativeFieldInfoPtr_Collector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x001049D0 File Offset: 0x00102BD0
		// (set) Token: 0x06000BEE RID: 3054 RVA: 0x00007E9F File Offset: 0x0000609F
		public unsafe SECTR_AudioCue PressButtonCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollectorActivator.NativeFieldInfoPtr_PressButtonCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollectorActivator.NativeFieldInfoPtr_PressButtonCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000BEF RID: 3055 RVA: 0x00104A00 File Offset: 0x00102C00
		// (set) Token: 0x06000BF0 RID: 3056 RVA: 0x00007EBE File Offset: 0x000060BE
		public unsafe Animator _buttonAnimator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollectorActivator.NativeFieldInfoPtr__buttonAnimator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollectorActivator.NativeFieldInfoPtr__buttonAnimator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000BF1 RID: 3057 RVA: 0x00104A30 File Offset: 0x00102C30
		// (set) Token: 0x06000BF2 RID: 3058 RVA: 0x00007EDD File Offset: 0x000060DD
		public unsafe int _buttonPressedTriggerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollectorActivator.NativeFieldInfoPtr__buttonPressedTriggerId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollectorActivator.NativeFieldInfoPtr__buttonPressedTriggerId)) = value;
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x00104A58 File Offset: 0x00102C58
		// (set) Token: 0x06000BF4 RID: 3060 RVA: 0x00007EF8 File Offset: 0x000060F8
		public unsafe static float TIME_BETWEEN_ACTIVATIONS
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(ResourceCollectorActivator.NativeFieldInfoPtr_TIME_BETWEEN_ACTIVATIONS, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceCollectorActivator.NativeFieldInfoPtr_TIME_BETWEEN_ACTIVATIONS, (void*)(&value));
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x00104A74 File Offset: 0x00102C74
		// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x00007F06 File Offset: 0x00006106
		public unsafe double _nextAllowedActivationTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollectorActivator.NativeFieldInfoPtr__nextAllowedActivationTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollectorActivator.NativeFieldInfoPtr__nextAllowedActivationTime)) = value;
			}
		}

		// Token: 0x04000791 RID: 1937
		private static readonly IntPtr NativeFieldInfoPtr_Collector;

		// Token: 0x04000792 RID: 1938
		private static readonly IntPtr NativeFieldInfoPtr_PressButtonCue;

		// Token: 0x04000793 RID: 1939
		private static readonly IntPtr NativeFieldInfoPtr__buttonAnimator;

		// Token: 0x04000794 RID: 1940
		private static readonly IntPtr NativeFieldInfoPtr__buttonPressedTriggerId;

		// Token: 0x04000795 RID: 1941
		private static readonly IntPtr NativeFieldInfoPtr_TIME_BETWEEN_ACTIVATIONS;

		// Token: 0x04000796 RID: 1942
		private static readonly IntPtr NativeFieldInfoPtr__nextAllowedActivationTime;

		// Token: 0x04000797 RID: 1943
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04000798 RID: 1944
		private static readonly IntPtr NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000799 RID: 1945
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0;

		// Token: 0x0400079A RID: 1946
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
