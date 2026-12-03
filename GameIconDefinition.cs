using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher
{
	// Token: 0x02000379 RID: 889
	public class GameIconDefinition : ScriptableObject
	{
		// Token: 0x06004E8E RID: 20110 RVA: 0x001DA8D4 File Offset: 0x001D8AD4
		// Note: this type is marked as 'beforefieldinit'.
		static GameIconDefinition()
		{
			Il2CppClassPointerStore<GameIconDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher", "GameIconDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameIconDefinition>.NativeClassPtr);
			GameIconDefinition.NativeFieldInfoPtr_persistenceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameIconDefinition>.NativeClassPtr, "persistenceId");
			GameIconDefinition.NativeFieldInfoPtr_gameIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameIconDefinition>.NativeClassPtr, "gameIcon");
			GameIconDefinition.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameIconDefinition>.NativeClassPtr, 100674075);
			GameIconDefinition.NativeMethodInfoPtr_get_GameIcon_Public_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameIconDefinition>.NativeClassPtr, 100674076);
			GameIconDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameIconDefinition>.NativeClassPtr, 100674077);
		}

		// Token: 0x17001943 RID: 6467
		// (get) Token: 0x06004E8F RID: 20111 RVA: 0x001DA968 File Offset: 0x001D8B68
		public unsafe virtual string ReferenceId
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameIconDefinition.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001944 RID: 6468
		// (get) Token: 0x06004E90 RID: 20112 RVA: 0x001DA9A0 File Offset: 0x001D8BA0
		public unsafe Sprite GameIcon
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameIconDefinition.NativeMethodInfoPtr_get_GameIcon_Public_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x06004E91 RID: 20113 RVA: 0x001DA9E0 File Offset: 0x001D8BE0
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameIconDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameIconDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameIconDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004E92 RID: 20114 RVA: 0x0002A68E File Offset: 0x0002888E
		public GameIconDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001941 RID: 6465
		// (get) Token: 0x06004E93 RID: 20115 RVA: 0x001DAA1C File Offset: 0x001D8C1C
		// (set) Token: 0x06004E94 RID: 20116 RVA: 0x0002A697 File Offset: 0x00028897
		public unsafe string persistenceId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameIconDefinition.NativeFieldInfoPtr_persistenceId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameIconDefinition.NativeFieldInfoPtr_persistenceId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001942 RID: 6466
		// (get) Token: 0x06004E95 RID: 20117 RVA: 0x001DAA44 File Offset: 0x001D8C44
		// (set) Token: 0x06004E96 RID: 20118 RVA: 0x0002A6B6 File Offset: 0x000288B6
		public unsafe Sprite gameIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameIconDefinition.NativeFieldInfoPtr_gameIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameIconDefinition.NativeFieldInfoPtr_gameIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003428 RID: 13352
		private static readonly IntPtr NativeFieldInfoPtr_persistenceId;

		// Token: 0x04003429 RID: 13353
		private static readonly IntPtr NativeFieldInfoPtr_gameIcon;

		// Token: 0x0400342A RID: 13354
		private static readonly IntPtr NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0;

		// Token: 0x0400342B RID: 13355
		private static readonly IntPtr NativeMethodInfoPtr_get_GameIcon_Public_get_Sprite_0;

		// Token: 0x0400342C RID: 13356
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
