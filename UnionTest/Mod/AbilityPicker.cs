using System;
using System.Collections.Generic;
using UnityEngine;
using ZeroOne.UI.Interfaces;
namespace Mod.Main
{
	// Token: 0x02000007 RID: 7
	public class AbilityPicker : MonoBehaviour
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002EC1 File Offset: 0x000010C1
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002EC8 File Offset: 0x000010C8
		public static bool Initialized { get; private set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002ED0 File Offset: 0x000010D0
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002ED8 File Offset: 0x000010D8
		public int SelectedIndex { get; private set; } = -1;

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002EE1 File Offset: 0x000010E1
		public bool IsPicking
		{
			get
			{
				return this.SelectedIndex >= 0;
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002EF0 File Offset: 0x000010F0
		public static void EnsureInit()
		{
			bool initialized = AbilityPicker.Initialized;
			if (!initialized)
			{
				AbilityPicker.Initialized = true;
				AbilityPicker.Abilities.Clear();
				Mod.AbilitiesInit();
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002F24 File Offset: 0x00001124
		public void Start()
		{
			this._cam = Global.main.camera;
			LightSprite lightSprite = ModAPI.CreateLight(null, new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue), 2f, 8f);
			this.abilityLight = ((lightSprite != null) ? lightSprite.gameObject : null);
			bool flag = this.abilityLight;
			if (flag)
			{
				this.abilityLight.SetActive(false);
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002FA8 File Offset: 0x000011A8
		public void OpenAbilitiesMenu()
		{
			ButtonListUI.CreateUI("");
			for (int i = 0; i < AbilityPicker.Abilities.Count; i++)
			{
				int idx = i;
				AbilityPicker.Ability ability = AbilityPicker.Abilities[idx];
				ButtonListUI.CreateButton(ability.Name, ability.Icon, delegate()
				{
					this.SelectedIndex = idx;
					ButtonListUI.CloseUI();
				});
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003020 File Offset: 0x00001220
		public void Update()
		{
			bool flag = this.abilityLight;
			if (flag)
			{
				this.abilityLight.SetActive(this.IsPicking);
			}
			bool flag2 = !this.IsPicking;
			if (!flag2)
			{
				this.UpdateLightPosition();
				bool flag3 = Input.GetMouseButtonDown(1) || Input.GetKeyDown((KeyCode)27);
				if (flag3)
				{
					this.ResetSelection();
				}
				else
				{
					bool flag4 = !Input.GetMouseButtonDown(0);
					if (!flag4)
					{
						LimbBehaviour victim;
						bool flag5 = this.TryGetLimbUnderMouse(out victim);
						if (flag5)
						{
							this.AddAbilityToVictim(victim);
						}
						else
						{
							this.NotifyAndReset("<color=red>Error");
						}
					}
				}
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000030C0 File Offset: 0x000012C0
		public void UpdateLightPosition()
		{
			bool flag = !this.abilityLight || this._cam == null;
			if (!flag)
			{
				Vector3 position = this._cam.ScreenToWorldPoint(Input.mousePosition);
				position.z = 5f;
				this.abilityLight.transform.position = position;
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003120 File Offset: 0x00001320
		public bool TryGetLimbUnderMouse(out LimbBehaviour limb)
		{
			limb = null;
			PhysicalBehaviour currentlyUnderMouse = SelectionController.Main.CurrentlyUnderMouse;
			return currentlyUnderMouse != null && currentlyUnderMouse.gameObject.TryGetComponent<LimbBehaviour>(out limb) && limb.Person != null;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003168 File Offset: 0x00001368
		public void AddAbilityToVictim(LimbBehaviour victim)
		{
			bool flag = this.SelectedIndex < 0 || this.SelectedIndex >= AbilityPicker.Abilities.Count;
			if (flag)
			{
				this.ResetSelection();
			return;
		}

		AbilityPicker.Ability ability = AbilityPicker.Abilities[this.SelectedIndex];
		PersonBehaviour person = victim.Person;
		bool flag2 = person == null || person.Limbs == null;
		if (flag2)
		{
			this.NotifyAndReset("<color=red>Error");
			return;
		}

		int[] targets = ability.Limbs;
		if (targets == null || targets.Length == 0 || (targets.Length == 1 && targets[0] < 0))
		{
			int victimIndex = Array.IndexOf(person.Limbs, victim);
			if (victimIndex < 0)
			{
				this.NotifyAndReset("<color=red>Error</color> Invalid limb");
				return;
			}
			targets = new int[] { victimIndex };
		}

		foreach (int num in targets)
		{
			bool flag3 = this.IsInvalidLimb(person, num);
			if (!flag3)
			{
				bool flag4 = person.Limbs[num].GetComponent(ability.MainType) != null;
				if (flag4)
				{
					this.NotifyAndReset(string.Format("<color=red>Error</color> Limb {0} already has this ability", num));
					return;
				}
			}
		}

		foreach (int num2 in targets)
		{
			bool flag5 = this.IsInvalidLimb(person, num2);
			if (!flag5)
			{
				person.Limbs[num2].gameObject.AddComponent(ability.MainType);
			}
		}

		this.NotifyAndReset("<color=green>Success");
		}

		public bool IsInvalidLimb(PersonBehaviour p, int index)
		{
			return p == null || p.Limbs == null || index < 0 || index >= p.Limbs.Length || p.Limbs[index] == null;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000032EA File Offset: 0x000014EA
		public void NotifyAndReset(string message)
		{
			//DialogBoxManager.Notification(message);
			ModAPI.Notify(message);
			this.ResetSelection();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000032FB File Offset: 0x000014FB
		public void ResetSelection()
		{
			this.SelectedIndex = -1;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003308 File Offset: 0x00001508
		public void OnDestroy()
		{
			bool flag = this.abilityLight;
			if (flag)
			{
				UnityEngine.Object.Destroy(this.abilityLight);
			}
		}

		// Token: 0x0400002A RID: 42
		public static readonly List<AbilityPicker.Ability> Abilities = new List<AbilityPicker.Ability>(64);

		// Token: 0x0400002C RID: 44
		[SerializeField]
		public GameObject abilityLight;

		// Token: 0x0400002D RID: 45
		public Camera _cam;

		// Token: 0x0400002E RID: 46
		public const float LightZ = 5f;

		// Token: 0x02000044 RID: 68
		public struct Ability
		{
			// Token: 0x060003AB RID: 939 RVA: 0x0001A7EA File Offset: 0x000189EA
			public Ability(Type mainType, int[] limbs, Sprite icon, string name)
			{
				this.MainType = mainType;
				this.Limbs = limbs;
				this.Name = name;
				this.Icon = icon;
			}

			// Token: 0x0400030C RID: 780
			public readonly Type MainType;

			// Token: 0x0400030D RID: 781
			public readonly int[] Limbs;

			// Token: 0x0400030E RID: 782
			public readonly string Name;

			// Token: 0x0400030F RID: 783
			public readonly Sprite Icon;
		}
	}
}

// ====
// Old:
// ====
/*
using System;
using System.Collections.Generic;
using UnityEngine;
using ZeroOne.UI.Interfaces;

namespace Mod.Main
{
	// Token: 0x02000007 RID: 7
	public class AbilityPicker : MonoBehaviour
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002EC1 File Offset: 0x000010C1
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002EC8 File Offset: 0x000010C8
		public static bool Initialized { get; public set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002ED0 File Offset: 0x000010D0
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002ED8 File Offset: 0x000010D8
		public int SelectedIndex { get; public set; } = -1;

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002EE1 File Offset: 0x000010E1
		public bool IsPicking
		{
			get
			{
				return this.SelectedIndex >= 0;
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002EF0 File Offset: 0x000010F0
		public static void EnsureInit()
		{
			bool initialized = AbilityPicker.Initialized;
			if (!initialized)
			{
				AbilityPicker.Initialized = true;
				AbilityPicker.Abilities.Clear();
				Mod.AbilitiesInit();
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002F24 File Offset: 0x00001124
		public void Start()
		{
			this._cam = Global.main.camera;
			LightSprite lightSprite = ModAPI.CreateLight(null, new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue), 2f, 8f);
			this.abilityLight = ((lightSprite != null) ? lightSprite.gameObject : null);
			bool flag = this.abilityLight;
			if (flag)
			{
				this.abilityLight.SetActive(false);
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002FA8 File Offset: 0x000011A8
		public void OpenAbilitiesMenu()
		{
			ButtonListUI.CreateUI("");
			for (int i = 0; i < AbilityPicker.Abilities.Count; i++)
			{
				int idx = i;
				AbilityPicker.Ability ability = AbilityPicker.Abilities[idx];
				ButtonListUI.CreateButton(ability.Name, ability.Icon, delegate()
				{
					this.SelectedIndex = idx;
					ButtonListUI.CloseUI();
				});
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003020 File Offset: 0x00001220
		public void Update()
		{
			bool flag = this.abilityLight;
			if (flag)
			{
				this.abilityLight.SetActive(this.IsPicking);
			}
			bool flag2 = !this.IsPicking;
			if (!flag2)
			{
				this.UpdateLightPosition();
				bool flag3 = Input.GetMouseButtonDown(1) || Input.GetKeyDown((KeyCode)27);
				if (flag3)
				{
					this.ResetSelection();
				}
				else
				{
					bool flag4 = !Input.GetMouseButtonDown(0);
					if (!flag4)
					{
						LimbBehaviour victim;
						bool flag5 = this.TryGetLimbUnderMouse(out victim);
						if (flag5)
						{
							this.AddAbilityToVictim(victim);
						}
						else
						{
							this.NotifyAndReset("<color=red>Error");
						}
					}
				}
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000030C0 File Offset: 0x000012C0
		public void UpdateLightPosition()
		{
			bool flag = !this.abilityLight || this._cam == null;
			if (!flag)
			{
				Vector3 position = this._cam.ScreenToWorldPoint(Input.mousePosition);
				position.z = 5f;
				this.abilityLight.transform.position = position;
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003120 File Offset: 0x00001320
		public bool TryGetLimbUnderMouse(out LimbBehaviour limb)
		{
			limb = null;
			PhysicalBehaviour currentlyUnderMouse = SelectionController.Main.CurrentlyUnderMouse;
			return currentlyUnderMouse != null && currentlyUnderMouse.gameObject.TryGetComponent<LimbBehaviour>(out limb) && limb.Person != null;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003168 File Offset: 0x00001368
		public void AddAbilityToVictim(LimbBehaviour victim)
		{
			bool flag = this.SelectedIndex < 0 || this.SelectedIndex >= AbilityPicker.Abilities.Count;
			if (flag)
			{
				this.ResetSelection();
			}
			else
			{
				AbilityPicker.Ability ability = AbilityPicker.Abilities[this.SelectedIndex];
				PersonBehaviour person = victim.Person;
				bool flag2 = person == null || person.Limbs == null;
				if (flag2)
				{
					this.NotifyAndReset("<color=red>Error");
				}
				else
				{
					foreach (int num in ability.Limbs)
					{
						bool flag3 = this.IsInvalidLimb(person, num);
						if (!flag3)
						{
							bool flag4 = person.Limbs[num].GetComponent(ability.MainType) != null;
							if (flag4)
							{
								this.NotifyAndReset(string.Format("<color=red>Error</color> Limb {0} already has this ability", num));
								return;
							}
						}
					}
					foreach (int num2 in ability.Limbs)
					{
						bool flag5 = this.IsInvalidLimb(person, num2);
						if (!flag5)
						{
							person.Limbs[num2].gameObject.AddComponent(ability.MainType);
						}
					}
					this.NotifyAndReset("<color=green>Success");
				}
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000032B8 File Offset: 0x000014B8
		public bool IsInvalidLimb(PersonBehaviour p, int index)
		{
			return index < 0 || index >= p.Limbs.Length || p.Limbs[index] == null;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000032EA File Offset: 0x000014EA
		public void NotifyAndReset(string message)
		{
			DialogBoxManager.Notification(message);
			this.ResetSelection();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000032FB File Offset: 0x000014FB
		public void ResetSelection()
		{
			this.SelectedIndex = -1;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003308 File Offset: 0x00001508
		public void OnDestroy()
		{
			bool flag = this.abilityLight;
			if (flag)
			{
				UnityEngine.Object.Destroy(this.abilityLight);
			}
		}

		// Token: 0x0400002A RID: 42
		public static readonly List<AbilityPicker.Ability> Abilities = new List<AbilityPicker.Ability>(64);

		// Token: 0x0400002C RID: 44
		[SerializeField]
		public GameObject abilityLight;

		// Token: 0x0400002D RID: 45
		public Camera _cam;

		// Token: 0x0400002E RID: 46
		public const float LightZ = 5f;

		// Token: 0x02000044 RID: 68
		public struct Ability
		{
			// Token: 0x060003AB RID: 939 RVA: 0x0001A7EA File Offset: 0x000189EA
			public Ability(Type mainType, int[] limbs, Sprite icon, string name)
			{
				this.MainType = mainType;
				this.Limbs = limbs;
				this.Name = name;
				this.Icon = icon;
			}

			// Token: 0x0400030C RID: 780
			public readonly Type MainType;

			// Token: 0x0400030D RID: 781
			public readonly int[] Limbs;

			// Token: 0x0400030E RID: 782
			public readonly string Name;

			// Token: 0x0400030F RID: 783
			public readonly Sprite Icon;
		}
	}
}
*/