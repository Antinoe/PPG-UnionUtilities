using Mod.Main.Effects;
using UnityEngine;
using ZeroOne.Union.Custom;
using ZeroOne.Union.Durability;
namespace Mod.Main.Abilities{
	public class Adaptation : MonoBehaviour, IShowInAbilitiesMenu{
		public bool Status{get; private set;}
		public string DisplayTextInAbilitiesMenu(){return "Adaptation (WIP)";}
		public Sprite Thumb(){return Mod.BlankIcon;}
		public LimbBehaviour LinkedLimbInAbilitiesMenu(){return this.limb;}
		public bool AbilitiesMenuState(){return base.enabled;}
		public bool ShowInMenu(){return true;}
		public bool HasMenu(){return false;}
		public bool ShowSwitchButton(){return true;}
		public void OpenMenu(){}
		public void Switch(){base.enabled = !base.enabled;}
		public PersonBehaviour person;
		public LimbBehaviour limb;
		public float growthFactor = 0.15f;
		public float healingFactor;
		// Growth Factors below:
		/*
		- 0.25f -> +15% HP | 2,000 HP -> 2,300 HP
		- 0.15f -> +8% HP | 2,000 HP -> 2,160 HP
		*/
		public void Awake(){
			healingFactor = Mathf.Max(1f - growthFactor);
			limb = GetComponent<LimbBehaviour>();
			if(limb == null){Destroy(this); return;}
			person = limb.Person;
			foreach(var l in person.Limbs){
				if(l.GetComponent<AdaptationBehaviour>() == null){l.gameObject.AddComponent<AdaptationBehaviour>();}
			}
			base.enabled = false;
		}
	}
	public class AdaptationBehaviour : MonoBehaviour{
		public PersonBehaviour person;
		public LimbBehaviour limb;
		public SkinMaterialHandler skin; // We'll attempt to use this to detect Burn, Skin Damage and Rot.
		public float lastHealth;
		public float baseHealth;
		public bool disabled = false; // Externally used to temporarily disable Adaptation, such as when affected by Sinlak Poison.
		public Adaptation ability;
		private DurabilityControllerBehaviour _controller;
		private bool _controllerLinked = false;
		private float _healthAdditive;
		private float _consciousnessAdditive;
		private float _massAdditive;
		private float _breakingThresholdAdditive;
		private float _shotCrushAdditive;
		private float _acidRegenAdditive;
		private float _burnRegenAdditive;
		private float _skinRegenAdditive;
		private float _rottenRegenAdditive;
		private float _bleedingAdditive;
		private float _collisionAdditive;
		private float _skinAdditive;
		private float _reactionAdditive;
		// This class is *crucial* because it allows us to cache information for performance. Without it, each run would gradually build up memory usage and cause significant lag spikes.
		private void EnsureControllerCallbacks(PersonBehaviour person){
			if(_controllerLinked) return;
			_controller = person.GetComponent<DurabilityControllerBehaviour>();
			if(_controller == null) return;
			_controller.Settings.Health.AddAdditive(() => _healthAdditive);
			_controller.Settings.Consciousness.AddAdditive(() => _consciousnessAdditive);
			_controller.Settings.Mass.AddAdditive(() => _massAdditive);
			_controller.Settings.BreakingThreshold.AddAdditive(() => _breakingThresholdAdditive);
			_controller.Settings.ShotCrush.AddAdditive(() => _shotCrushAdditive);
			_controller.Settings.AcidRegen.AddAdditive(() => _acidRegenAdditive);
			_controller.Settings.BurnRegen.AddAdditive(() => _burnRegenAdditive);
			_controller.Settings.SkinRegen.AddAdditive(() => _skinRegenAdditive);
			_controller.Settings.RottenRegen.AddAdditive(() => _rottenRegenAdditive);
			_controller.Settings.Bleeding.AddAdditive(() => _bleedingAdditive);
			_controller.Settings.Collision.AddAdditive(() => _collisionAdditive);
			_controller.Settings.Skin.AddAdditive(() => _skinAdditive);
			_controller.Settings.Reaction.AddAdditive(() => _reactionAdditive);
			_controllerLinked = true;
		}
		public void Awake(){
			this.limb = base.GetComponent<LimbBehaviour>();
			if(this.limb == null){base.enabled = false; return;}
			this.person = this.limb.Person;
			this.lastHealth = this.limb.Health;
			baseHealth = limb.InitialHealth;
		}
		// Might need to move the setting of Base Health here..
		public void Start(){}
		public void LateUpdate(){
			if(person == null || limb == null){return;}
			if(ability == null){
				foreach(var l in person.Limbs){
					ability = l.GetComponent<Adaptation>();
					if(ability != null){break;}
				}
			}
			if(ability != null && ability.enabled){UpdateAdaptation(person, this.limb);}
		}
		public virtual void UpdateAdaptation(PersonBehaviour person, LimbBehaviour limb){
			float healed = limb.Health - lastHealth;
			if(healed >= 0f && limb.Health < limb.InitialHealth && person.IsAlive()){ApplyAdaptation(person, limb, healed);}
			lastHealth = limb.Health;
		}
		public bool FullBody = false; // Full-body Adaptation is currently buggy, as each AdaptationBehaviour on every LimbBehaviour runs on ALL OTHER LIMBS. This causes INSTANTANEOUS growth and healing, which can cause issues. Use with caution.
		public virtual void ApplyAdaptation(PersonBehaviour person, LimbBehaviour limb, float healed){
			var poison = limb.GetComponent<SinlakBeetlePoisonBehaviour>();
			if(poison != null || disabled){return;}
			float scaledHealing = healed * ability.healingFactor;
			float scaledGrowth  = healed * ability.growthFactor;
			float scaledGrowthUnion  = scaledGrowth * 0.001f; // Scaled growth for UnionController adjustments.
			EnsureControllerCallbacks(person);
			if(_controller != null){
				_healthAdditive += scaledGrowthUnion * 1.0f;
				_consciousnessAdditive += scaledGrowthUnion;
				_massAdditive += scaledGrowthUnion * 0.5f;
				_breakingThresholdAdditive += scaledGrowthUnion * 0.1f;
				_shotCrushAdditive += scaledGrowthUnion * 10f;
				_acidRegenAdditive += scaledGrowthUnion * 0.00001f;
				_burnRegenAdditive += scaledGrowthUnion * 0.00001f;
				_skinRegenAdditive += scaledGrowthUnion * 0.00001f;
				_rottenRegenAdditive += scaledGrowthUnion * 0.00001f;
				float scaleImprovement = -scaledGrowthUnion * 0.01f; // Approximate inverse scaling.
				_bleedingAdditive += scaleImprovement;
				_collisionAdditive += scaleImprovement;
				_skinAdditive += scaleImprovement;
				_reactionAdditive += Mathf.Max(scaleImprovement, -5f);
			}
			else{
				if(FullBody){
					foreach(var l in person.Limbs){
						l.Health += scaledHealing;
						l.InitialHealth += scaledGrowth;
					}
				}
				else{
					//limb.Health -= healed; // Remove the original healing.
					limb.Health += scaledHealing;
					limb.InitialHealth += scaledGrowth;
					//limb.transform.localScale += (new Vector3(0.0000000001f, 0.0000000001f, 0f) * Time.deltaTime); // Visual growth, WIP.
				}
			}
		}
	}
	// Before the caching:
	/*public class Adaptation : MonoBehaviour, IShowInAbilitiesMenu{
		public bool Status { get; private set; }
		public string DisplayTextInAbilitiesMenu(){return "Adaptation (WIP)";}
		public Sprite Thumb(){return Mod.BlankIcon;}
		public LimbBehaviour LinkedLimbInAbilitiesMenu(){return this.limb;}
		public bool AbilitiesMenuState(){return base.enabled;}
		public bool ShowInMenu(){return true;}
		public bool HasMenu(){return false;}
		public bool ShowSwitchButton(){return true;}
		public void OpenMenu(){}
		public void Switch(){base.enabled = !base.enabled;}
		public PersonBehaviour person;
		public LimbBehaviour limb;
		// Bob's Invincible Mod scales by multiples of 4, not 5. With that said, maybe these variables should be changed.
		public float healingFactor = 0.99f;
		public float growthFactor = 0.01f;
		public void Awake(){
			limb = GetComponent<LimbBehaviour>();
			if(limb == null){Destroy(this); return;}
			person = limb.Person;
			foreach(var l in person.Limbs){
				if(l.GetComponent<AdaptationBehaviour>() == null){l.gameObject.AddComponent<AdaptationBehaviour>();}
			}
		}
	}
	public class AdaptationBehaviour : MonoBehaviour{
		public PersonBehaviour person;
		public LimbBehaviour limb;
		public SkinMaterialHandler skin; // We'll attempt to use this to detect Burn, Skin Damage and Rot.
		public float lastHealth;
		public float baseHealth;
		public bool disabled = false; // Externally used to temporarily disable Adaptation, such as when affected by Sinlak Poison.
		public Adaptation ability;
		public void Awake(){
			this.limb = base.GetComponent<LimbBehaviour>();
			if(this.limb == null){base.enabled = false; return;}
			this.person = this.limb.Person;
			this.lastHealth = this.limb.Health;
			baseHealth = limb.InitialHealth;
			// BUG: Crashes the game..
			//foreach(LimbBehaviour limb in person.Limbs){limb.gameObject.AddComponent<AdaptiveHealing>();}
		}
		// Might need to move the setting of Base Health here..
		public void Start(){}
		public void LateUpdate(){
			if(person == null || limb == null){return;}
			if(ability == null){
				foreach(var l in person.Limbs){
					ability = l.GetComponent<Adaptation>();
					if(ability != null){break;}
				}
			}
			if(ability != null && ability.enabled){UpdateAdaptation(person, this.limb);}
		}
		public virtual void UpdateAdaptation(PersonBehaviour person, LimbBehaviour limb){
			float healed = limb.Health - lastHealth;
			if(healed >= 0f && limb.Health < limb.InitialHealth && person.IsAlive()){ApplyAdaptation(person, limb, healed);}
			lastHealth = limb.Health;
		}
		public bool FullBody = false; // Full-body Adaptation is currently buggy, as each AdaptationBehaviour on every LimbBehaviour runs on ALL OTHER LIMBS. This causes INSTANTANEOUS growth and healing, which can cause issues. Use with caution.
		public virtual void ApplyAdaptation(PersonBehaviour person, LimbBehaviour limb, float healed){
			var poison = limb.GetComponent<SinlakBeetlePoisonBehaviour>();
			if(poison != null || disabled){return;}
			float scaledHealing = healed * ability.healingFactor;
			float scaledGrowth  = healed * ability.growthFactor;
			float maxHealth = baseHealth * 2f;
			var controller = person.GetComponent<DurabilityControllerBehaviour>();
			if(controller != null){
				controller.Settings.Health.AddAdditive(() => scaledGrowth * 0.01f);
				controller.Settings.Consciousness.AddAdditive(() => scaledGrowth);
				controller.Settings.Mass.AddAdditive(() => scaledGrowth * 0.5f);
				controller.Settings.BreakingThreshold.AddAdditive(() => scaledGrowth * 0.1f);
				controller.Settings.ShotCrush.AddAdditive(() => scaledGrowth * 10f);
				controller.Settings.AcidRegen.AddAdditive(() => scaledGrowth * 0.00001f);
				controller.Settings.BurnRegen.AddAdditive(() => scaledGrowth * 0.00001f);
				controller.Settings.SkinRegen.AddAdditive(() => scaledGrowth * 0.00001f);
				controller.Settings.RottenRegen.AddAdditive(() => scaledGrowth * 0.00001f);
				// For scale-based stats, since they decrease with power, add negative to improve.
				float scaleImprovement = -scaledGrowth * 0.010416667f; // Approximate inverse scaling.
				controller.Settings.Bleeding.AddAdditive(() => scaleImprovement);
				controller.Settings.Collision.AddAdditive(() => scaleImprovement);
				controller.Settings.Skin.AddAdditive(() => scaleImprovement);
				controller.Settings.Reaction.AddAdditive(() => Mathf.Max(scaleImprovement, -5f)); // But AddAdditive might not clamp
			}
			else{
				if(FullBody){
					foreach(var l in person.Limbs){
						l.Health += scaledHealing;
						l.InitialHealth += scaledGrowth;
					}
				}
				else{
					//limb.Health -= healed; // Remove the original healing.
					limb.Health += scaledHealing;
					limb.InitialHealth += scaledGrowth;
					//limb.transform.localScale += (new Vector3(0.0000000001f, 0.0000000001f, 0f) * Time.deltaTime); // Visual growth, WIP.
				}
			}
		}
	}*/
}