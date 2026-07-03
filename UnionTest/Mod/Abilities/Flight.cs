using UnityEngine;
using ZeroOne.Union.Custom;
namespace Mod.Main.Abilities{
	public class Flight : MonoBehaviour, IShowInAbilitiesMenu{
		public bool Status { get; private set; }
		public string DisplayTextInAbilitiesMenu(){return "Flight";}
		public Sprite Thumb(){return Mod.BlankIcon;}
		public LimbBehaviour LinkedLimbInAbilitiesMenu(){return this.limb;}
		public bool AbilitiesMenuState(){return base.enabled;}
		public bool ShowInMenu(){return true;}
		public bool HasMenu(){return false;}
		public bool ShowSwitchButton(){return true;}
		public void OpenMenu(){}
		public void Awake(){
			this.limb = base.GetComponent<LimbBehaviour>();
			bool flag = !this.limb;
			if(flag){base.enabled = false;}
			else{
				this.person = this.limb.Person;
				Transform transform = this.person.transform.Find("Body/MiddleBody");
				bool flag2 = transform != null;
				if(flag2){this.middleBodyRb = transform.GetComponent<Rigidbody2D>();}
			}
		}
		public void Switch(){
			base.enabled = !base.enabled;
			bool flag = !base.enabled && this.isFlying;
			if(flag){this.TurnOff();}
		}
		public void Switch(bool value){
			bool flag = (value && !base.enabled) || (!value && base.enabled);
			if(flag){this.Switch();}
		}
		public void Use(){
			bool flag = !base.enabled;
			if(!flag){
				bool flag2 = this.isFlying;
				if(flag2){this.TurnOff();}
				else{this.TurnOn();}
			}
		}
		public void TurnOn(){
			bool flag = !this.person.IsAlive();
			if(!flag){
				this.isFlying = true;
				foreach(LimbBehaviour limbBehaviour in this.person.Limbs){
					if(this.CanFlyLimb(limbBehaviour)){
						this.LimbFlyOn(limbBehaviour, limbBehaviour.PhysicalBehaviour.rigidbody);
					}
					else if(limbBehaviour != null){
						this.LimbFlyOff(limbBehaviour, limbBehaviour.PhysicalBehaviour.rigidbody);
					}
				}
			}
		}
		public void TurnOff(){
			this.isFlying = false;
			foreach(LimbBehaviour limbBehaviour in this.person.Limbs){
				bool flag = limbBehaviour == null;
				if(!flag){
					this.LimbFlyOff(limbBehaviour, limbBehaviour.PhysicalBehaviour.rigidbody);
				}
			}
		}
		public void DisableFlight(){
			foreach(LimbBehaviour limbBehaviour in this.person.Limbs){
				bool flag = limbBehaviour == null;
				if(!flag){
					this.LimbFlyOff(limbBehaviour, limbBehaviour.PhysicalBehaviour.rigidbody);
				}
			}
		}
		public void FixedUpdate(){
			bool flag = !base.enabled || !this.isFlying || !this.person.IsAlive();
			if(!flag){
				this.StabilizeLimbs();
				//this.StabilizeRotation();
			}
			if(this.person.PainLevel >= 0.3f || this.person.ShockLevel >= 0.3f || this.person.Consciousness <= 0.75f || !this.person.IsAlive()){this.DisableFlight();}
		}
		public void LimbFlyOn(LimbBehaviour limb, Rigidbody2D rigidbody){
			//rigidbody.velocity *= 0.95f;
			//rigidbody.angularVelocity *= 0.95f;
			rigidbody.angularDrag = 5f;
			rigidbody.drag = 5f;
			rigidbody.gravityScale = 0f;
		}
		public void LimbFlyOff(LimbBehaviour limb, Rigidbody2D rigidbody){
			//rigidbody.velocity = Vector2.zero;
			//rigidbody.angularVelocity = 0f;
			rigidbody.angularDrag = 0f;
			rigidbody.drag = 0f;
			rigidbody.gravityScale = 1f;
		}
		public void StabilizeLimbs(){
			foreach(LimbBehaviour limbBehaviour in this.person.Limbs){
				if(this.CanFlyLimb(limbBehaviour)){
					this.LimbFlyOn(limbBehaviour, limbBehaviour.PhysicalBehaviour.rigidbody);
				}
				else if(limbBehaviour != null){
					this.LimbFlyOff(limbBehaviour, limbBehaviour.PhysicalBehaviour.rigidbody);
				}
			}
		}
		public void StabilizeRotation(){
			bool flag = this.middleBodyRb == null;
			if(!flag){
				float num = Mathf.DeltaAngle(this.middleBodyRb.rotation, 0f);
				float num2 = num * this.middleBodyRb.mass * 0.3f;
				this.middleBodyRb.AddTorque(num2);
			}
		}
		private bool CanFlyLimb(LimbBehaviour limb){return limb != null && !limb.IsDismembered && !limb.Broken && limb.Health > 0f;}
		/*public void Update(){
			bool flag = this.isFlying && !this.person.IsAlive();
			if(flag){this.TurnOff();}
		}*/
		public void OnDestroy(){
			if(this.isFlying){this.TurnOff();}
		}
		public void OnDisable(){
			if(this.isFlying){this.TurnOff();}
		}
		public PersonBehaviour person;
		public LimbBehaviour limb;
		public Rigidbody2D middleBodyRb;
		public bool isFlying;
	}
}