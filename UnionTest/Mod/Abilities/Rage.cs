using System;
using UnityEngine;
using ZeroOne.Union;
using ZeroOne.Union.Custom;
namespace Mod.Main.Abilities{
	public class Rage : MonoBehaviour, IShowInAbilitiesMenu{
		public bool Status { get; private set; }
		public string DisplayTextInAbilitiesMenu(){return "Rage";}
		public Sprite Thumb(){return Mod.BlankIcon;}
		public LimbBehaviour LinkedLimbInAbilitiesMenu(){return this.GetComponent<LimbBehaviour>();}
		public bool AbilitiesMenuState(){return base.enabled;}
		public bool ShowInMenu(){return true;}
		public bool HasMenu(){return false;}
		public bool ShowSwitchButton(){return true;}
		public void OpenMenu(){}
		public void Awake(){
			if(GetComponent<LimbBehaviour>() == null){Destroy(this); return;}
			//TurnOff();
			base.enabled = false;
		}
		public void Switch(){
			base.enabled = !base.enabled;
			if(base.enabled){TurnOn();}
			else{TurnOff();}
		}
		public void Switch(bool value){
			bool flag = (value && !base.enabled) || (!value && base.enabled);
			if(flag){this.Switch();}
		}
		public void TurnOn(){
			var limb = GetComponent<LimbBehaviour>();
			if(limb == null || limb.Person == null){return;}
			foreach(LimbBehaviour limbBehaviour in limb.Person.Limbs){
				bool flag = limbBehaviour != null && limbBehaviour.gameObject.GetComponent<Punch>() != null;
				if(flag){
					limbBehaviour.gameObject.GetComponent<Punch>().DamageMultiplier = 0.1f;
				}
			}
			//base.enabled = true;
		}
		public void TurnOff(){
			var limb = GetComponent<LimbBehaviour>();
			if(limb == null || limb.Person == null){return;}
			foreach(LimbBehaviour limbBehaviour in limb.Person.Limbs){
				bool flag = limbBehaviour != null && limbBehaviour.gameObject.GetComponent<Punch>() != null;
				if(flag){
					limbBehaviour.gameObject.GetComponent<Punch>().DamageMultiplier = 0.01f;
				}
			}
			//base.enabled = false;
		}
		public void Update(){
			var limb = GetComponent<LimbBehaviour>();
			var person = limb.Person;
			if(base.enabled){
				person.AdrenalineLevel = 1f;
				//if(!person.IsAlive() || person.Consciousness <= 0.75f){this.TurnOff();}
			}
			// This is for testing. Remove later.
			/*if(Input.GetKeyDown(KeyCode.R)){
				this.Switch();
			}*/
		}
	}
}