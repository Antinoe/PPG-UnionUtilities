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
	public static class Durabilities{
		/*
		// ==========
		// Union
		// ==========
		public static DurabilitySettingsParams Default = new DurabilitySettingsParams
		{
			Bleed = true,
			Consciousness = 1.5f,
			Bleeding = 0.78f,
			Health = 2f,
			Skin = 1f,
			Collision = 0.78f,
			SplatBlood = 7,
			Shot = 0.9f,
			ShotCrush = 200f,
			Stab = 0.9f,
			Explosion = 0.9f,
			Mass = 2f,
			Strength = 1f,
			BreakingThreshold = 2.5f,
			Reaction = 1f,
			Damage = 0.7f
		};
		public static DurabilitySettingsParams Strongest = new DurabilitySettingsParams
		{
			Bleed = true,
			Bleeding = 0.06f,
			BreakingThreshold = 1f,
			Collision = 0.01f,
			Consciousness = 22f,
			Damage = 0.7f,
			Explosion = 0.9f,
			Health = 64f,
			IgnoreEMP = false,
			Mass = 30f,
			Shot = 0.01f,
			ShotCrush = 500f,
			Skin = 0.5f,
			SplatBlood = 200,
			Stab = 0.4f,
			Strength = 0.7f,
			Reaction = -5f,
			VitalityFragmentForce = 5f,
			ShotNotVitality = true,
			StabNotVitality = true,
			AcidRegen = 0.01f,
			BurnRegen = 0.05f,
			BloodRegen = 0.01f,
			BleedingRegen = 0.01f,
			OxygenRegen = 0.01f,
			SkinRegen = 0.01f,
			RottenRegen = 0.01f,
			PunchMult = 1f
		};
		*/
		// ==========
		// The Incredibles
		// ==========
		/*
		public static DurabilitySettingsParams Superhuman = new DurabilitySettingsParamsMaker
		{
			Health = 10f,
			Shot = 0.5f,
			Bleeding = 0.6f,
			Reaction = 1f,
			BurnRegen = 0.8f,
			BleedingRegen = 0.5f,
			Mass = 10f,
			ShotCrush = 100f,
			PunchMult = 1f,
			Stab = 0.4f,
			Damage = 0.9f,
			Explosion = 0.2f,
			BreakingThreshold = 3f,
			Collision = 0.7f
		};
		public static DurabilitySettingsParams Strong = new DurabilitySettingsParamsMaker
		{
			Health = 40f,
			Shot = 0.01f,
			Bleeding = 0.5f,
			Reaction = -2f,
			BurnRegen = 0.02f,
			BleedingRegen = 0.01f,
			Skin = 2f,
			Mass = 35f,
			Strength = 1.2f,
			ShotCrush = 500f,
			SplatBlood = 10,
			Consciousness = 6f,
			PunchMult = 3f,
			VitalityFragmentForce = 20f,
			Stab = 0.7f,
			Damage = 0.7f,
			Explosion = 0.01f,
			BreakingThreshold = 10f,
			Collision = 0.1f,
			SkinRegen = 0.3f,
			AcidRegen = 0.5f,
			Bleed = true,
			ShotNotVitality = false,
			StabNotVitality = false
		};
		*/
		public static DurabilitySettingsParams CreateDurability(float power, float massCap = 100f){
			float scale = Mathf.Max(1f / (1f + power * 0.01f), 0.6f);
			return new DurabilitySettingsParamsMaker{
				// Default:
				AcidRegen = power * 0.00001f,
				Bleeding = scale,
				BleedingRegen = 0.025f,
				BreakingThreshold = Mathf.Max(0.1f, power * 0.1f),
				BurnRegen = power * 0.00001f,
				Collision = scale,
				Consciousness = power,
				Health = power,
				Mass = Mathf.Min(power * 0.5f, massCap),
				//PunchMult = power * 0.025f,
				Reaction = Mathf.Max(scale, -5f),
				ShotCrush = power * 10.0f,
				Skin = scale,
				SkinRegen = power * 0.00001f,
				RottenRegen = power * 0.00001f,
				// The Incredibles:
				//Shot = scale,
				//Stab = scale,
				//Damage = 0.7f,
				//Explosion = scale,
				//SkinRegen = 0.001f,
				//AcidRegen = 0.001f,
				//Bleed = true,
				//ShotNotVitality = false,
				//StabNotVitality = false,
				//Consciousness = power * 0.2f,
				//VitalityFragmentForce = power,
				//SplatBlood = 7,
				//ShotCrush = power,
				//Strength = power * 0.01f,
			};
		}
		public static DurabilitySettingsParams Durability1 = new DurabilitySettingsParamsMaker{Health = 1f};
		public static DurabilitySettingsParams Durability5 = CreateDurability(5f);
		public static DurabilitySettingsParams Durability10 = CreateDurability(10f);
		public static DurabilitySettingsParams Durability20 = CreateDurability(20f);
		public static DurabilitySettingsParams Durability40 = CreateDurability(40f);
		public static DurabilitySettingsParams Durability80 = CreateDurability(80f);
	}
	public class Durability1 : MonoBehaviour{
		public void Start(){
			LimbBehaviour component = base.GetComponent<LimbBehaviour>();
			bool flag = component == null || component.Person == null;
			if(flag){UnityEngine.Object.Destroy(this);}
			else{
				PersonBehaviour person = component.Person;
				DurabilityUtility.BuffPerson(person, Durabilities.Durability1, null, false);
				UnityEngine.Object.Destroy(this);
			}
		}
	}
	public class Durability5 : MonoBehaviour{
		public void Start(){
			LimbBehaviour component = base.GetComponent<LimbBehaviour>();
			bool flag = component == null || component.Person == null;
			if(flag){UnityEngine.Object.Destroy(this);}
			else{
				PersonBehaviour person = component.Person;
				DurabilityUtility.BuffPerson(person, Durabilities.Durability5, null, false);
				UnityEngine.Object.Destroy(this);
			}
		}
	}
	public class Durability10 : MonoBehaviour{
		public void Start(){
			LimbBehaviour component = base.GetComponent<LimbBehaviour>();
			bool flag = component == null || component.Person == null;
			if(flag){UnityEngine.Object.Destroy(this);}
			else{
				PersonBehaviour person = component.Person;
				DurabilityUtility.BuffPerson(person, Durabilities.Durability10, null, false);
				UnityEngine.Object.Destroy(this);
			}
		}
	}
	public class Durability20 : MonoBehaviour{
		public void Start(){
			LimbBehaviour component = base.GetComponent<LimbBehaviour>();
			bool flag = component == null || component.Person == null;
			if(flag){UnityEngine.Object.Destroy(this);}
			else{
				PersonBehaviour person = component.Person;
				DurabilityUtility.BuffPerson(person, Durabilities.Durability20, null, false);
				UnityEngine.Object.Destroy(this);
			}
		}
	}
	public class Durability40 : MonoBehaviour{
		public void Start(){
			LimbBehaviour component = base.GetComponent<LimbBehaviour>();
			bool flag = component == null || component.Person == null;
			if(flag){UnityEngine.Object.Destroy(this);}
			else{
				PersonBehaviour person = component.Person;
				DurabilityUtility.BuffPerson(person, Durabilities.Durability40, null, false);
				UnityEngine.Object.Destroy(this);
			}
		}
	}
}