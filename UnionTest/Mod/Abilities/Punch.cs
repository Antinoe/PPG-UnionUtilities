using System;
using UnityEngine;
using ZeroOne.Union;
using ZeroOne.Union.Custom;
namespace Mod.Main.Abilities{
	public class Punch : MonoBehaviour, IShowInAbilitiesMenu{
		public string DisplayTextInAbilitiesMenu(){return "Punch";}
		public Sprite Thumb(){return Mod.BlankIcon;}
		public LimbBehaviour LinkedLimbInAbilitiesMenu(){return this._limb;}
		public bool AbilitiesMenuState(){return base.enabled;}
		public bool ShowInMenu(){return true;}
		public bool HasMenu(){return false;}
		public bool ShowSwitchButton(){return true;}
		public void OpenMenu(){}
		public void Switch(){
			base.enabled = !base.enabled;
			bool flag = !base.enabled;
			if(flag){this.DisableInternal();}
		}
		public void Switch(bool value){
			bool flag = base.enabled != value;
			if(flag){this.Switch();}
		}
		public void Use(){
			this.Enabled = !this.Enabled;
			bool flag = !this.Enabled;
			if(flag){this.DisableInternal();}
		}
		public void Awake(){
			this._limb = base.GetComponent<LimbBehaviour>();
			bool flag = this._limb != null;
			if(flag){this._owner = this._limb.Person;}
		}
		public void Update(){
			bool flag = !base.enabled;
			if(!flag){
				bool flag2 = this.StopOnDeath && this._owner != null && !this._owner.IsAlive();
				if(flag2){
					this.DisableInternal();
					base.enabled = false;
				}
			}
		}
		public void OnDestroy(){this.DisableInternal();}
		public void DisableInternal(){
			this.Enabled = false;
			this._nextHitTime = 0f;
		}
		public void OnCollisionEnter2D(Collision2D other){
			if(this._limb.Health <= 0 || !this._owner.IsAlive() || this._owner.Consciousness <= 0.75f){return;}
			bool flag = !base.enabled || !this.Enabled;
			if(!flag){
				bool flag2 = this.StopOnDeath && this._owner != null && !this._owner.IsAlive();
				if(flag2){
					this.DisableInternal();
					base.enabled = false;
				}
				else{
					bool flag3 = Time.time < this._nextHitTime;
					if(!flag3){
						this._nextHitTime = Time.time + 0.06f;
						float magnitude = other.relativeVelocity.magnitude;
						bool flag4 = magnitude < this.MinSpeed;
						if(!flag4){
							Vector2 point = other.GetContact(0).point;
							bool flag5 = magnitude >= 9f;
							if(flag5){
								// WIP: Health-based shake. Need to rework the formula.
								/*float health = this._limb.Health * 0.001f;
								float num = Mathf.Clamp((magnitude * this.ParticleScale) * health, 0.01f, 9999f);
								CameraShakeBehaviour.main.Shake(num,point);*/
								float num = Mathf.Clamp(magnitude * this.ParticleScale, 0.5f, 5f);
								CameraShakeBehaviour.main.Shake(num * (this._limb.Health * 0.01f),point);
								GameObject gameObject = ModAPI.CreateParticleEffect("Vapor", point);
								bool flag6 = gameObject != null;
								if(flag6){
									gameObject.transform.localScale = new Vector3(num, num, 1f);
								}
							}
							bool flag7 = other.rigidbody != null && other.rigidbody.bodyType != RigidbodyType2D.Static;
							if(flag7){
								Vector2 vector = other.rigidbody.worldCenterOfMass - (Vector2)base.transform.position;
								bool flag8 = vector.sqrMagnitude > 0.0001f;
								if(flag8){vector.Normalize();}
								float num2 = Mathf.Clamp(magnitude * this.KnockbackFactor, 0f, this.MaxImpulse);
								if(this.EnableKnockback){other.rigidbody.AddForce(vector * num2, (ForceMode2D)1);}
							}
							// WIP design based off of Bob's:
							/*
							bool flag7 = other.rigidbody != null && other.rigidbody.bodyType != RigidbodyType2D.Static;
							if(flag7)
							{
								Vector2 normal = other.GetContact(0).normal;
								if(normal.sqrMagnitude > 0.0001f){normal.Normalize();}
								float num2 = Mathf.Clamp((magnitude + this._limb.Health) * this.KnockbackFactor, 0f, this.MaxImpulse);
								if(this.EnableKnockback){other.rigidbody.AddForce(Vector2.ClampMagnitude(normal * num2 * (other.rigidbody.mass * 6f), 300f),ForceMode2D.Impulse);}
							}
							*/
							LimbBehaviour limbBehaviour;
							float num3 = (this.BasePower + magnitude + this._limb.Health) * this.DamageMultiplier;
							bool flag9 = other.gameObject.TryGetComponent<LimbBehaviour>(out limbBehaviour);
							if(flag9){
								limbBehaviour.Health -= num3;
								_limb.Health -= num3 * 0.01f;
								bool flag10 = limbBehaviour.Health <= 0f;
								if(flag10){
									bool flag11 = UnityEngine.Random.value <= this.CrushChance;
									if(flag11 && this.EnableCrushing){limbBehaviour.Crush();}
								}
							}
							DestroyableBehaviour destroyableBehaviour;
							bool flag12 = other.gameObject.TryGetComponent<DestroyableBehaviour>(out destroyableBehaviour) && magnitude >= 10f;
							if(flag12){destroyableBehaviour.Break(point);}
							/*if(flag12){
								bool shouldBreakByMass = false;
								if(destroyableBehaviour.base.rigidbody != null){
									float massMultipliedDamage = magnitude * destroyableBehaviour.base.rigidbody.mass * this.MassMultiplier;
									shouldBreakByMass = massMultipliedDamage >= this.MassThreshold;
								}
								if(magnitude >= 10f || shouldBreakByMass){
									destroyableBehaviour.Break(point);
								}
							}*/
						}
					}
				}
			}
		}
		[Header("Estado")]
		public bool Enabled = true;
		public bool StopOnDeath = false;
		[Header("Velocidade")]
		public float MinSpeed = 2f;
		[Header("Dano")]
		public float BasePower = 1f;
		public float DamageMultiplier = 0.01f;
		//public float DamageMultiplier = ModSettingsManager.GetSetting<float>("mymod", "PunchMultiplier", 0.01f);
		[Header("Física")]
		public bool EnableKnockback = true;
		public float KnockbackFactor = 0.2f;
		public float MaxImpulse = 18f;
		[Header("Efeitos")]
		public float ParticleScale = 10f;
		public bool EnableCrushing = false;
		public float CrushChance = 0.45f;
		public float _nextHitTime;
		public LimbBehaviour _limb;
		public PersonBehaviour _owner;
	}
}