using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using ZeroOne.Union.Durability;
using ZeroOne.Union.Durability.Presets;
using ZeroOne.UI.Interfaces;
using ZeroOne.Union.Utilities;
using ZeroOne.Union.Custom;
namespace Mod.Main.Effects{
	public class SinlakDartBehaviour : MonoBehaviour{
		public float uses = 1f;
		public void Lodged(Stabbing stabbing){
			var limb = stabbing.victim.GetComponent<LimbBehaviour>();
			if(stabbing.victim == null || limb == null) return;
			if(uses > 0f){
				var poison = limb.GetComponent<SinlakBeetlePoisonBehaviour>();
				if(poison != null){
					poison.ApplySinlakBeetlePoison(limb.Person, limb);
					//Destroy(poison, 0f);
				}
				else{limb.gameObject.AddComponent<SinlakBeetlePoisonBehaviour>();}
				uses -= 1f;
				//UnityEngine.Object.Destroy(this);
			}
		}
	}
	public class SinlakBombBehaviour : MonoBehaviour{
		public void OnDisable(){
			float radius = 5f;
			Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, radius);
			foreach(var hitCollider in hitColliders){
				var limb = hitCollider.GetComponent<LimbBehaviour>();
				if(limb != null){
					var poison = limb.GetComponent<SinlakBeetlePoisonBehaviour>();
					if(poison != null){
						poison.ApplySinlakBeetlePoison(limb.Person, limb);
						//Destroy(poison, 0f);
					}
					else{limb.gameObject.AddComponent<SinlakBeetlePoisonBehaviour>();}
				}
			}
		}
	}
	// Bugged, I think. Some things might need fixed..
	public class SinlakBeetlePoisonBehaviour : MonoBehaviour{
		public float healHealth = 0f;
		public float healInitialHealth = 0f;
		private float totalHealth;
		private float totalInitialHealth;
		public void Start(){
			LimbBehaviour limb = GetComponent<LimbBehaviour>();
			if(limb == null || limb.Person == null){Destroy(this); return;}
			if(!IsViltrumite(limb.Person)){Destroy(this); return;}
			ApplySinlakBeetlePoison(limb.Person, limb);
			Spread(limb.Person);
		}
		public void Update(){
			LimbBehaviour limb = base.GetComponent<LimbBehaviour>();
			HealSinlakBeetlePoison(limb.Person, limb, 300f);
		}
		private bool IsViltrumite(PersonBehaviour person){
			foreach (var limb in person.Limbs){
				var comps = limb.GetComponents<MonoBehaviour>();
				foreach (var comp in comps){
					if(comp.GetType().Name.ToLower().Contains("viltrumite")){return true;}
				}
			}
			return false;
		}
		public void Spread(PersonBehaviour person){
			if(!IsViltrumite(person)){return;}
			foreach (var limb in person.Limbs){
				if(limb.GetComponent<SinlakBeetlePoisonBehaviour>() == null){limb.gameObject.AddComponent<SinlakBeetlePoisonBehaviour>();}
			}
		}
		public void ApplySinlakBeetlePoison(PersonBehaviour person, LimbBehaviour limb){
			float removedHealth = limb.Health * 0.9f;
			float removedInitial = limb.InitialHealth * 0.9f;
			healHealth += removedHealth;
			healInitialHealth += removedInitial;
			totalHealth += removedHealth;
			totalInitialHealth += removedInitial;
			limb.Health = Mathf.Max(50f, limb.Health *= 0.1f);
			limb.InitialHealth = Mathf.Max(50f, limb.InitialHealth *= 0.1f);
		}
		public void HealSinlakBeetlePoison(PersonBehaviour person, LimbBehaviour limb, float duration){
			if(limb.Health <= 0f || !limb.Person.IsAlive()){return;}
			float rate = Time.deltaTime / duration;
			if(healHealth > 0f){
				float step = totalHealth * rate;
				step = Mathf.Min(step, healHealth);
				limb.Health += step;
				healHealth -= step;
			}
			if(healInitialHealth > 0f){
				float step = totalInitialHealth * rate;
				step = Mathf.Min(step, healInitialHealth);
				limb.InitialHealth += step;
				healInitialHealth -= step;
			}
			if(healHealth <= 0f && healInitialHealth <= 0f){Destroy(this);}
		}
		// Completely linear function. Weak characters heal faster than strong ones, which is unintentional.
		/*public void HealSinlakBeetlePoison(PersonBehaviour person, LimbBehaviour limb){
			if(limb.Health <= 0f || !limb.Person.IsAlive()){return;}
			if(healHealth > 0f){
				limb.Health += 1f * Time.deltaTime;
				healHealth -= 1f * Time.deltaTime;
			}
			if(healInitialHealth > 0f){
				limb.InitialHealth += 1f * Time.deltaTime;
				healInitialHealth -= 1f * Time.deltaTime;
			}
			if(healHealth <= 0 && healInitialHealth <= 0f){UnityEngine.Object.Destroy(this);}
		}*/
		public void OnDisable(){
			LimbBehaviour limb = base.GetComponent<LimbBehaviour>();
			limb.Health += healHealth;
			limb.InitialHealth += healInitialHealth;
			healHealth = 0f;
			healInitialHealth = 0f;
		}
	}
}