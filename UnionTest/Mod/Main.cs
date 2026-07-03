using UnityEngine;
using ZeroOne.Union;
using ZeroOne.Union.Durability;
using ZeroOne.Union.Durability.Presets;
using ZeroOne.Union.Utilities;
using Mod.Main.Abilities;
using Mod.Main.Effects;
namespace Mod.Main{
	public static class Mod{
		public static void OnLoad(){
			Debug.Log("Union Test has loaded!");
			//Abilities.ConfigurableDurability.EnsureThumbnail();
		}
		public static void Initialize(){
			//ModSettingsManager.AddFloatSetting("mymod", "DamageMultiplier", "Punch Power", "Adjust Punch Power.", 0.01f, 0f, 0.1f, 0.005f, SettingCategory.Audio);
		}
		public static void Main(){
			Debug.Log("Union Test has loaded into a map!"); // Called when map loaded.
			//Utils.GetOrAddComponent<KeybindManager>(GameObject.Find("Managers").gameObject);
			Modification abilityPicker = new Modification();
			abilityPicker.OriginalItem = ModAPI.FindSpawnable("Brick");
			abilityPicker.NameOverride = "[Union Test] " + "Ability Picker";
			abilityPicker.DescriptionOverride = "";
			abilityPicker.CategoryOverride = ModAPI.FindCategory("Entities");
			abilityPicker.ThumbnailOverride = ModAPI.LoadSprite("Icons/Blank.png", 1f, true);
			abilityPicker.NameToOrderByOverride = "1";
			abilityPicker.AfterSpawn = delegate(GameObject Instance){
				AbilityPicker orAddComponent = Utils.GetOrAddComponent<AbilityPicker>(GameObject.Find("Managers").gameObject);
				AbilityPicker.EnsureInit();
				orAddComponent.OpenAbilitiesMenu();
				UnityEngine.Object.Destroy(Instance);
			};
			ModAPI.Register(abilityPicker);
			ModAPI.Register(new Modification{
				OriginalItem = ModAPI.FindSpawnable("Crossbow Bolt"),
				NameOverride = "[Union Test] " + ("<color=purple>Sinlak Dart</color>"),
				NameToOrderByOverride = " A1",
				DescriptionOverride = "A specially engineered weapon designed to puncture the dense tissue of Viltrumites, delivering a potent dose of Sinlak Beetle poison.",
				CategoryOverride = ModAPI.FindCategory("Entities"),
				AfterSpawn = (instance) =>{instance.AddComponent<SinlakDartBehaviour>();}
			});
			ModAPI.Register(new Modification{
				OriginalItem = ModAPI.FindSpawnable("Sticky Grenade"),
				NameOverride = "[Union Test] " + ("<color=purple>Sinlak Bomb</color>"),
				NameToOrderByOverride = " A1",
				DescriptionOverride = "A modified explosive device that releases a cloud of Sinlak Beetle poison upon detonation, affecting all within its blast radius.",
				CategoryOverride = ModAPI.FindCategory("Entities"),
				AfterSpawn = (instance) =>{instance.AddComponent<SinlakBombBehaviour>();}
			});
			ModAPI.Register(new Modification{
				OriginalItem = ModAPI.FindSpawnable("Balloon"),
				NameOverride = "[Union Test] " + ("<color=red>Depowering Orb</color>"),
				NameToOrderByOverride = " A1",
				DescriptionOverride = "A mysterious orb that, upon contact, saps the abilities and density of its target, leaving them vulnerable and weak.",
				CategoryOverride = ModAPI.FindCategory("Entities"),
				AfterSpawn = (instance) =>{instance.AddComponent<DepowerTouchBehaviour>();}
			});
			ModAPI.Register(new Modification{
				OriginalItem = ModAPI.FindSpawnable("Balloon"),
				NameOverride = "[Union Test] " + ("<color=#00FFFFFF>Powering Orb</color>"),
				NameToOrderByOverride = " A1",
				DescriptionOverride = "A mysterious orb that, upon contact, enhances the abilities of its target, leaving them capable of combat.",
				CategoryOverride = ModAPI.FindCategory("Entities"),
				AfterSpawn = (instance) =>{instance.AddComponent<PowerTouchBehaviour>();}
			});
		}
		public static void OnUnload(){
			Debug.Log("Union Test has unloaded!"); // Cleanup code here.
		}
		public static void AbilitiesInit(){
			int[] clickTarget = new int[] { -1 };
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.Durability1), clickTarget, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "50 HP"));
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.Durability5), clickTarget, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "250 HP"));
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.Durability10), clickTarget, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "500 HP"));
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.Durability20), clickTarget, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "1,000 HP"));
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.Durability40), clickTarget, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "2,000 HP"));
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.Punch), new int[]{11,13,6,9}, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "Punch"));
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.Rend), new int[]{11,13}, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "Crush"));
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.Rage), new int[]{0}, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "Rage"));
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.Flight), new int[]{1}, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "Flight"));
			//AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.Adaptation), new int[]{0,1,2,3,4,5,6,7,8,9,10,11,12,13}, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "Adaptation (WIP)"));
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.Adaptation), new int[]{0}, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "Adaptation"));
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.VBeam), new int[]{1}, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "V-Beam"));
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.Basics), new int[]{11,13}, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "Basics"));
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.GiveHP), clickTarget, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "+10% HP"));
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.TakeHP), clickTarget, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "-10% HP"));
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.Scourge), clickTarget, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "Scourge"));
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.Depower), clickTarget, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "Depower"));
			AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(Abilities.RandomMass), clickTarget, ModAPI.LoadSprite("Icons/Blank.png", 35f, false), "Random Mass"));
			//AbilityPicker.Abilities.Add(new AbilityPicker.Ability(typeof(ConfigurableDurability), clickTarget, ModAPI.LoadSprite("Icons/Common.png",35f,false), "Configurable Durability"));
		}
		public static Sprite BlankIcon = ModAPI.LoadSprite("Icons/Blank.png", 1f, true);
	}
	/*public class KeybindManager : MonoBehaviour{
		public void Update(){
			if(Input.GetKeyDown(KeyCode.Alpha0)){
				AbilityPicker orAddComponent = Utils.GetOrAddComponent<AbilityPicker>(gameObject);
				AbilityPicker.EnsureInit();
				orAddComponent.OpenAbilitiesMenu();
			}
		}
	}*/
}