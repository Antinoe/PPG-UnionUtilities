using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using ZeroOne.Union.Durability;
using ZeroOne.Union.Durability.Presets;
using ZeroOne.UI.Interfaces;
using ZeroOne.Union.Utilities;
using ZeroOne.Union.Custom;
namespace Mod.Main.Abilities{
	public class Scourge : MonoBehaviour{
		public void Start(){
			LimbBehaviour limb = base.GetComponent<LimbBehaviour>();
			bool flag = limb == null || limb.Person == null;
			if(flag){UnityEngine.Object.Destroy(this);}
			else{
				PersonBehaviour person = limb.Person;
				RemoveViltrumiteGenes(person);
				UnityEngine.Object.Destroy(this);
			}
		}
		public void RemoveViltrumiteGenes(PersonBehaviour person){
			foreach(var limb in person.Limbs){
				var comps = limb.GetComponents<MonoBehaviour>();
				foreach(var c in comps){
					var name = c.GetType().Name.ToLower();
					// Bob.
					if(name.Contains("viltrumite")){UnityEngine.Object.Destroy(c);}
					//if(name.Contains("vregeneration")){UnityEngine.Object.Destroy(c);}
				}
			}
		}
	}
	public class Depower : MonoBehaviour{
		public void Start(){
			LimbBehaviour limb = base.GetComponent<LimbBehaviour>();
			var controller = limb.Person.GetComponent<DurabilityControllerBehaviour>();
			bool flag = limb == null || limb.Person == null;
			if(flag){UnityEngine.Object.Destroy(this);}
			else{
				PersonBehaviour person = limb.Person;
				RemoveAbilities(person); // Remove abilities first to prevent issues with dependencies.
				DurabilityUtility.UnbuffPerson(person);
				RemoveComponents(person);
				ResetStats(person);
				if(controller){UnityEngine.Object.Destroy(controller);}
				UnityEngine.Object.Destroy(this);
			}
		}
		public virtual void RemoveAbilities(PersonBehaviour person){
			foreach(var limb in person.Limbs){
				var abilities = limb.GetComponents<IShowInAbilitiesMenu>();
				foreach(var ability in abilities){UnityEngine.Object.Destroy((UnityEngine.Object)ability);}
			}
		}
		public virtual void RemoveViltrumiteGenes(PersonBehaviour person){
			foreach(var limb in person.Limbs){
				var comps = limb.GetComponents<MonoBehaviour>();
				foreach(var c in comps){
					var name = c.GetType().Name.ToLower();
					// Bob.
					if(name.Contains("viltrumite")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("vregeneration")){UnityEngine.Object.Destroy(c);}
				}
			}
		}
		public virtual void RemoveComponents(PersonBehaviour person){
			var root = person.transform.root;
			foreach(var comp in root.GetComponents<MonoBehaviour>()){
				var name = comp.GetType().Name.ToLower();
				// Bob:
				if(name.Contains("reallydurablenew")){Destroy(comp);}
				// Sendomaru:
				if(name.Contains("durabilitysystem")){UnityEngine.Object.Destroy(comp);}
				if(name.Contains("increasestatonstart")){UnityEngine.Object.Destroy(comp);}
				if(name.Contains("regeneration")){UnityEngine.Object.Destroy(comp);}
				if(name.Contains("nofear")){UnityEngine.Object.Destroy(comp);}
			}
			foreach(var limb in person.Limbs){
				var comps = limb.GetComponents<MonoBehaviour>();
				foreach(var c in comps){
					var name = c.GetType().Name.ToLower();
					// Bob:
					if(name.Contains("absorb")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("atomeve")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("aura")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("barragepower")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("camo")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("crushhead")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("elect")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("flight")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("ifgonedeletethis")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("intangibility")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("kinetic")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("kryptonian")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("laservision")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("multiply")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("personcontroller")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("physicalstrengththing")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("punch")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("powerplex")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("rage")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("reallydurablenew")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("rexplode")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("semiburnproof")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("shrink")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("superscream")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("techgun")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("teleport")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("useeventtrigger")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("unbreakable")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("viltrumite")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("vregeneration")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("wakeup")){UnityEngine.Object.Destroy(c);}
					// Sendomaru:
					if(name.Contains("abilitymenu")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("dashteleport")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("multipliersandstuffs")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("powerbeam")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("punchpower")){UnityEngine.Object.Destroy(c);}
					if(name.Contains("superspeed")){UnityEngine.Object.Destroy(c);}
				}
			}
		}
		public virtual void ResetStats(PersonBehaviour person){
			//return;
			foreach(LimbBehaviour limb in person.Limbs){
				limb.BaseStrength = 10f; // Remember: If Mass and Strength don't match up, you get a wobbly character!
				limb.BreakingThreshold = 5f;
				limb.CirculationBehaviour.ImmuneToDamage = false;
				if(!limb.name.ToLower().Contains("upperbody")){
					limb.CirculationBehaviour.IsPump = false;
				}
				else{limb.CirculationBehaviour.IsPump = true;}
				limb.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");
				limb.InitialHealth = 50f;
				limb.Health = 50f;
				limb.IsLethalToBreak = true;
				limb.ImmuneToDamage = false;
				limb.ImpactDamageMultiplier = 1f;
				//limb.Joint.breakForce = 100f;
				//limb.Joint.breakTorque = 100f;
				limb.PhysicalBehaviour.BulletPenetration = true;
				limb.PhysicalBehaviour.ChargeBurns = true;
				limb.PhysicalBehaviour.ConductOverride = true;
				limb.PhysicalBehaviour.ForceNoChargeParticles = false;
				limb.PhysicalBehaviour.TrueInitialMass = 0.1f;
				limb.PhysicalBehaviour.ReflectsLasers = false;
				limb.PhysicalBehaviour.rigidbody.mass = 0.1f;
				limb.PhysicalBehaviour.Properties.Conducting = true;
				limb.PhysicalBehaviour.Properties.Flammability = 0.815f;
				limb.PhysicalBehaviour.RecalculateMassBasedOnSize();
			}
			/*foreach(PhysicalBehaviour pb in person.PhysicalObjects){
				pb.BulletPenetration = true;
				pb.ChargeBurns = true;
				pb.ConductOverride = true;
				pb.ForceNoChargeParticles = false;
				pb.TrueInitialMass = 0.1f;
				pb.ReflectsLasers = false;
				pb.rigidbody.mass = 0.1f;
				pb.Properties.Conducting = true;
				pb.Properties.Flammability = 0.815f;
				pb.RecalculateMassBasedOnSize();
			}*/
		}
	}
	public class DepowerTouchBehaviour : MonoBehaviour{
		public void Start(){
			gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 0f;
		}
		public void OnCollisionEnter2D(Collision2D collision){
			if(collision.gameObject.layer == 9 && collision.gameObject.GetComponent<LimbBehaviour>() != null){
				collision.gameObject.AddComponent<Depower>();
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}
	public class PowerTouchBehaviour : MonoBehaviour{
		public void Start(){
			gameObject.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 0f;
		}
		public void OnCollisionEnter2D(Collision2D collision){
			if(collision.gameObject.layer == 9 && collision.gameObject.GetComponent<LimbBehaviour>() != null){
				collision.gameObject.AddComponent<Basics>();
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}
}