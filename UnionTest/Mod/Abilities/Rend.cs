using System;
using UnityEngine;
using ZeroOne.Union;
using ZeroOne.Union.Custom;
namespace Mod.Main.Abilities{
	public static class CrushUtility{
		/// <summary>Returns any limb currently held by this hand.</summary>
		public static GameObject GetHeldLimb(this GameObject hand){
			HingeJoint2D[] joints = hand.GetComponents<HingeJoint2D>();
			if(joints == null || joints.Length == 0) return null;
			foreach(HingeJoint2D joint in joints){
				if(joint == null || joint.connectedBody == null) continue;
				GameObject connectedObject = joint.connectedBody.gameObject;
				if(connectedObject.transform.root.gameObject == hand.transform.root.gameObject) continue; // Same character.
				if(!connectedObject.GetComponent<LimbBehaviour>()) continue; // Not a limb.
				//if(connectedObject.name.ToLower().Contains("head")) return connectedObject;
				return connectedObject;
			}
			return null;
		}
		/// <summary>Crushes or slices a limb, bypassing immunity if needed.</summary>
		public static void CrushOrSlice(this GameObject targetObject, LimbBehaviour targetLimb, float crushChance){
			bool wasImmune = targetLimb.ImmuneToDamage;
			if(wasImmune) targetLimb.ImmuneToDamage = false;
			if(UnityEngine.Random.Range(0f, 100f) < crushChance){targetLimb.Crush();}
			else{targetLimb.Slice();}
			if(wasImmune) targetLimb.ImmuneToDamage = true;
			// Kill entire body if a torso segment is crushed.
			/*
			bool isTorso = targetObject.transform.root.Find("Body").Find("UpperBody").gameObject == targetObject || targetObject.transform.root.Find("Body").Find("MiddleBody").gameObject == targetObject || targetObject.transform.root.Find("Body").Find("LowerBody").gameObject == targetObject;
			if(isTorso){
				PersonBehaviour person = targetObject.transform.root.GetComponent<PersonBehaviour>();
				foreach(LimbBehaviour limb in person.Limbs){limb.Health = 0f;}
			}
			*/
		}
	}
	public class Rend : MonoBehaviour, IShowInAbilitiesMenu{
		public bool Status { get; private set; }
		public string DisplayTextInAbilitiesMenu(){return "Rend";}
		public Sprite Thumb(){return Mod.BlankIcon;}
		public LimbBehaviour LinkedLimbInAbilitiesMenu(){
			LimbBehaviour limb = base.GetComponent<LimbBehaviour>();
			if(limb != null){return limb;}
			else{return null;}
		}
		public bool AbilitiesMenuState(){return base.enabled;}
		public bool ShowInMenu(){return true;}
		public bool HasMenu(){return false;}
		public bool ShowSwitchButton(){return true;}
		public void OpenMenu(){}
		public void Switch(){base.enabled = !base.enabled;}
		private float cooldown = 0f;
		public void Update(){
			if(!base.enabled){return;}
			cooldown = Mathf.Max(0f, cooldown - Time.deltaTime);
			LimbBehaviour thisLimb = GetComponent<LimbBehaviour>();
			Punch punch = thisLimb.GetComponent<Punch>();
			GameObject heldLimb = gameObject.GetHeldLimb();
			if(heldLimb == null || punch == null) return;
			LimbBehaviour heldLimbBehaviour = heldLimb.GetComponent<LimbBehaviour>();
			if(heldLimbBehaviour == null) return;
			HandleActions(thisLimb, punch, heldLimb, heldLimbBehaviour);
		}
		public void HandleActions(LimbBehaviour thisLimb, Punch punch, GameObject heldLimb, LimbBehaviour heldLimbBehaviour){
			if(heldLimb == null || heldLimbBehaviour == null || punch == null){return;}
			//ModAPI.Notify("Attempting to crush a limb...");
			float thisHealthThreshold = 15f;
			float healthMultiplier = heldLimbBehaviour.IsConsideredAlive ? 10000f : 20000f;
			bool canCrush = thisLimb.Health > 0 && thisLimb.Health >= thisHealthThreshold && thisLimb.Health * healthMultiplier > heldLimbBehaviour.InitialHealth;
			if(!canCrush){return;}
			//bool targetIsWeaker = heldLimbBehaviour.Health <= thisLimb.Health * 1f; if(!targetIsWeaker){return;}
			if((Input.GetKey(KeyCode.H) || Input.GetKey(KeyCode.J) || Input.GetKey(KeyCode.K)) && punch != null){
				MakeVulnerable(heldLimb, heldLimbBehaviour, thisLimb, punch.DamageMultiplier);
				DrainHealth(heldLimb, heldLimbBehaviour, thisLimb, punch.DamageMultiplier);
			}
			if(Input.GetKey(KeyCode.H) && heldLimbBehaviour.Health <= 0){heldLimbBehaviour.BreakBone();}
			if(Input.GetKey(KeyCode.J) && heldLimbBehaviour.Health <= 0){heldLimbBehaviour.Slice();}
			if(Input.GetKey(KeyCode.K) && heldLimbBehaviour.Health <= 0 && cooldown <= 0f){
				ApplyCrushScale(heldLimb, heldLimbBehaviour, thisLimb, punch.DamageMultiplier);
				//heldLimb.GetComponent<Rigidbody2D>().velocity = transform.up * -20f;
				//Vector2 crushVelocity = UnityEngine.Random.insideUnitCircle.normalized * 20f;
				//heldLimb.GetComponent<Rigidbody2D>().velocity = crushVelocity;
				//if(UnityEngine.Random.Range(0f, 100f) < 1f){heldLimbBehaviour.Crush();}
			}
		}
		private void MakeVulnerable(GameObject heldLimb, LimbBehaviour heldLimbBehaviour, LimbBehaviour thisLimb, float damageMultiplier){
			bool wasImmune = heldLimbBehaviour.ImmuneToDamage;
			if(wasImmune){heldLimbBehaviour.ImmuneToDamage = false;}
		}
		private void DrainHealth(GameObject heldLimb, LimbBehaviour heldLimbBehaviour, LimbBehaviour thisLimb, float damageMultiplier){
			if(heldLimb == null || heldLimbBehaviour == null || thisLimb == null){return;}
			if(thisLimb.Health <= thisLimb.InitialHealth * 0.25f){thisLimb.BreakBone();}
			float crushDamage = (thisLimb.Health * damageMultiplier) * 0.025f;
			float selfDamage = Mathf.Max(1f, heldLimbBehaviour.Health) * 0.001f;
			heldLimbBehaviour.Health -= crushDamage;
			thisLimb.Health -= selfDamage;
		}
		// BUG: Successfully crushing a limb permanently disables Punching.. I've no idea why yet.
		private void ApplyCrushScale(GameObject heldLimb, LimbBehaviour heldLimbBehaviour, LimbBehaviour thisLimb, float damageMultiplier){
			if(heldLimb == null || heldLimbBehaviour == null || thisLimb == null){return;}
			//heldLimb.GetOrAddComponent<SquishResetBehaviour>();
			Vector3 currentScale = heldLimb.transform.localScale;
			float strengthFactor = Mathf.Clamp01(heldLimbBehaviour.InitialHealth / 150f);
			float minScaleX = Mathf.Lerp(0.05f, 0.4f, strengthFactor);
			float healthDrain = (thisLimb.Health * damageMultiplier) * 0.025f;
			float squeezeAmount = Mathf.Clamp(healthDrain / Mathf.Max(heldLimbBehaviour.InitialHealth, 1f), 0.001f, 0.06f);
			float nextScaleX = Mathf.Max(minScaleX, currentScale.x - squeezeAmount);
			//float appliedSquish = currentScale.x - nextScaleX;
			heldLimb.transform.localScale = new Vector3(nextScaleX, currentScale.y, currentScale.z);
			// Screenshake.
			/*CameraShakeBehaviour.main.Shake(squeezeAmount, heldLimb.transform.position);
			float crushProgress = 1f - (nextScaleX / minScaleX);
			float shakeStrength = Mathf.Pow(crushProgress, 2f) * 2f;
			CameraShakeBehaviour.main.Shake(shakeStrength, heldLimb.transform.position);*/
			// Final crush.
			if(nextScaleX <= minScaleX){
				//heldLimb.transform.localScale = new Vector3(nextScaleX + appliedSquish, currentScale.y, currentScale.z);
				heldLimb.transform.localScale = new Vector3(1f, currentScale.y, currentScale.z);
				heldLimbBehaviour.Crush();
				cooldown = 0.5f;
				return;
			}
		}
	}
	public class SquishResetBehaviour : MonoBehaviour{
		public void OnDisable(){
			LimbBehaviour limb = base.GetComponent<LimbBehaviour>();
			if(limb == null){return;}
			limb.transform.localScale = Vector3.one;
			//ModAPI.Notify("Resetting scale of " + limb.name);
		}
	}
}