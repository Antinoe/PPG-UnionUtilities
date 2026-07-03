using Mod.Main.Effects;
using UnityEngine;
using ZeroOne.Union.Custom;
using ZeroOne.Union.Durability;
namespace Mod.Main.Abilities{
	public class Basics : MonoBehaviour{
		public void Start(){
			LimbBehaviour limb = base.GetComponent<LimbBehaviour>();
			bool flag = limb == null || limb.Person == null;
			if(flag){UnityEngine.Object.Destroy(this);}
			else{
				PersonBehaviour person = limb.Person;
				AddBasics(person);
				UnityEngine.Object.Destroy(this);
			}
		}
		public void AddBasics(PersonBehaviour person){
			// Add limb abilities.
			int[] punchLimbs = {11,13,6,9};
			int[] crushLimbs = {11,13};
			for(int i = 0; i < person.Limbs.Length; i++){
				var l = person.Limbs[i];
				if(System.Array.IndexOf(punchLimbs, i) >= 0 && l.gameObject.GetComponent<Punch>() == null){l.gameObject.AddComponent<Punch>();}
				if(System.Array.IndexOf(crushLimbs, i) >= 0 && l.gameObject.GetComponent<Rend>() == null){l.gameObject.AddComponent<Rend>();}
				if(i == 0){
					if(l.gameObject.GetComponent<Rage>() == null) l.gameObject.AddComponent<Rage>();
					if(l.gameObject.GetComponent<Adaptation>() == null) l.gameObject.AddComponent<Adaptation>();
				}
				if(i == 1){
					if(l.gameObject.GetComponent<Flight>() == null) l.gameObject.AddComponent<Flight>();
				}
			}
		}
	}
	public class GiveHP : MonoBehaviour{
		public void Start(){
			LimbBehaviour component = base.GetComponent<LimbBehaviour>();
			bool flag = component == null || component.Person == null;
			if(flag){UnityEngine.Object.Destroy(this);}
			else{
				PersonBehaviour person = component.Person;
				GiveHealth(person, 0.1f);
				UnityEngine.Object.Destroy(this);
			}
		}
		public void GiveHealth(PersonBehaviour person, float efficiency){
			var controller = person.GetComponent<DurabilityControllerBehaviour>();
			if(controller != null){
				controller.Settings.Health.AddAdditive(() => efficiency);
			}
			else{
				foreach(var limb in person.Limbs){
					limb.InitialHealth += limb.InitialHealth * efficiency;
					limb.Health += limb.Health * efficiency;
				}
			}
		}
	}
	public class TakeHP : MonoBehaviour{
		public void Start(){
			LimbBehaviour component = base.GetComponent<LimbBehaviour>();
			bool flag = component == null || component.Person == null;
			if(flag){UnityEngine.Object.Destroy(this);}
			else{
				PersonBehaviour person = component.Person;
				TakeHealth(person, 0.1f);
				UnityEngine.Object.Destroy(this);
			}
		}
		public void TakeHealth(PersonBehaviour person, float efficiency){
			var controller = person.GetComponent<DurabilityControllerBehaviour>();
			if(controller != null){
				controller.Settings.Health.AddAdditive(() => -efficiency);
			}
			else{
				foreach(var limb in person.Limbs){
					limb.InitialHealth = Mathf.Max(50f, limb.InitialHealth * (1f - efficiency));
					limb.Health = Mathf.Max(50f, limb.Health * (1f - efficiency));
				}
			}
		}
		public bool _done;
	}
	public class HalveMass : MonoBehaviour{
		public void Start(){
			LimbBehaviour component = base.GetComponent<LimbBehaviour>();
			bool flag = component == null || component.Person == null;
			if(flag){UnityEngine.Object.Destroy(this);}
			else{
				PersonBehaviour person = component.Person;
				TakeMass(person);
				UnityEngine.Object.Destroy(this);
			}
		}
		public void TakeMass(PersonBehaviour person){
			var controller = person.GetComponent<DurabilityControllerBehaviour>();
			if(controller != null){
				controller.Settings.Mass.AddMultiplier(() => 0.5f);
			}
			else{
				foreach(var limb in person.Limbs){
					limb.BaseStrength = Mathf.Max(8f, limb.BaseStrength * 0.5f);
					limb.PhysicalBehaviour.TrueInitialMass = Mathf.Max(0.08f, limb.PhysicalBehaviour.TrueInitialMass * 0.5f);
					limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
				}
			}
		}
	}
	public class DoubleMass : MonoBehaviour{
		public void Start(){
			LimbBehaviour component = base.GetComponent<LimbBehaviour>();
			bool flag = component == null || component.Person == null;
			if(flag){UnityEngine.Object.Destroy(this);}
			else{
				PersonBehaviour person = component.Person;
				GiveMass(person);
				UnityEngine.Object.Destroy(this);
			}
		}
		public void GiveMass(PersonBehaviour person){
			var controller = person.GetComponent<DurabilityControllerBehaviour>();
			if(controller != null){
				controller.Settings.Mass.AddMultiplier(() => 2f);
			}
			else{
				foreach(var limb in person.Limbs){
					limb.BaseStrength *= 2f;
					limb.PhysicalBehaviour.TrueInitialMass *= 2f;
					limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
				}
			}
		}
		public bool _done;
	}
	public class HumanMass : MonoBehaviour{
		public void Start(){
			LimbBehaviour component = base.GetComponent<LimbBehaviour>();
			bool flag = component == null || component.Person == null;
			if(flag){UnityEngine.Object.Destroy(this);}
			else{
				PersonBehaviour person = component.Person;
				ApplyHumanMass(person);
				UnityEngine.Object.Destroy(this);
			}
		}
		public void ApplyHumanMass(PersonBehaviour person){
			var controller = person.GetComponent<DurabilityControllerBehaviour>();
			if(controller != null){
				controller.Settings.Mass.BaseValue = 1f; // Set base mass to human level.
			}
			else{
				foreach(var limb in person.Limbs){
					limb.BaseStrength = 8f;
					limb.PhysicalBehaviour.TrueInitialMass = 0.08f;
					limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
				}
			}
		}
	}
	public class FixMass : MonoBehaviour{
		public float massMultiplier = 100f; // Multiplier for mass adjustment (e.g., 2f = twice as heavy, 0.5f = half).
		public void Start(){
			LimbBehaviour component = base.GetComponent<LimbBehaviour>();
			bool flag = component == null || component.Person == null;
			if(flag){UnityEngine.Object.Destroy(this);}
			else{
				PersonBehaviour person = component.Person;
				ApplyMassFix(person);
				UnityEngine.Object.Destroy(this);
			}
		}
		public void ApplyMassFix(PersonBehaviour person){
			float humanMassPerLimb = 0.08f;
			float humanStrengthPerLimb = 8f;
			float humanScaleMagnitude = Mathf.Sqrt(3f); // ~1.732 for Vector3(1,1,1).
			float totalTargetMass = 0f;
			foreach(var limb in person.Limbs){
				float sizeFactor = limb.transform.localScale.magnitude;
				float normalizedSize = sizeFactor / humanScaleMagnitude;
				float targetMass = humanMassPerLimb * normalizedSize * massMultiplier;
				totalTargetMass += targetMass;
				limb.PhysicalBehaviour.TrueInitialMass = targetMass;
				limb.BaseStrength = humanStrengthPerLimb * normalizedSize * massMultiplier;
				limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
			}
			var controller = person.GetComponent<DurabilityControllerBehaviour>();
			if(controller != null){
				controller.Settings.Mass.BaseValue = totalTargetMass;
			}
		}
	}
	public class RandomMass : MonoBehaviour{
		public void Start(){
			LimbBehaviour component = base.GetComponent<LimbBehaviour>();
			bool flag = component == null || component.Person == null;
			if(flag){UnityEngine.Object.Destroy(this);}
			else{
				PersonBehaviour person = component.Person;
				ApplyRandomMass(person);
				UnityEngine.Object.Destroy(this);
			}
		}
		public void ApplyRandomMass(PersonBehaviour person){
			float randomNumber = UnityEngine.Random.Range(8f, 16f);
			float randomMass = randomNumber * 0.01f;
			float randomStrength = randomNumber * 1f;
			foreach(var limb in person.Limbs){
				limb.PhysicalBehaviour.TrueInitialMass = randomMass * 10f;
				limb.BaseStrength = randomStrength * 10f;
				limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
			}
			var controller = person.GetComponent<DurabilityControllerBehaviour>();
			if(controller != null){
				controller.Settings.Mass.BaseValue = UnityEngine.Random.Range(1f, 2f) * 10f;
			}
		}
	}
}