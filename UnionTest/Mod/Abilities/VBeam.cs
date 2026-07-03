// Credit goes to Sendomaru for this!

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using ZeroOne.Union;
using ZeroOne.Union.Custom;
namespace Mod.Main.Abilities{
    public class VBeam : MonoBehaviour, IShowInAbilitiesMenu{
        public string DisplayTextInAbilitiesMenu(){return "V-Beam";}
        public Sprite Thumb(){return Mod.BlankIcon;}
        public LimbBehaviour LinkedLimbInAbilitiesMenu(){return limb;}
        public bool AbilitiesMenuState(){return base.enabled;}
        public bool ShowInMenu(){return true;}
        public bool HasMenu(){return false;}
        public bool ShowSwitchButton(){return true;}
        public void OpenMenu(){}
        public void Switch(){
            base.enabled = !base.enabled;
        }
        public void Switch(bool value){
            bool flag = base.enabled != value;
            if(flag){this.Switch();}
        }
        private float beamPower = 2f;
        private float chargeTime = 2f;
        private float beamDuration = 3f;
        private float beamDamage = 1500f;
        private float beamForce = 15000f;
        private float beamImpulse = 50f;
        private int explosionLevel = 0;

        private const float BEAM_WIDTH = 0.15f;
        private const float EDGE_OFFSET = 0.25f;
        private const float BEAM_EXTEND_SPEED = 1200f;

        private const float CHARGE_SHAKE_START = 0.75f;
        private const float CHARGE_SHAKE_BASE = 3f;
        private const float BEAM_SHAKE_BASE = 8f;

        private const float SPARK_INTERVAL = 0.05f;
        private float sparkTimer = 0f;

        private static readonly Color BEAM_WHITE = new Color(1f, 1f, 1f, 1f);
        private static readonly Color BEAM_GLOW = new Color(0.9f, 0.95f, 1f, 1f);

        private LimbBehaviour limb;
        private PersonBehaviour person;
        private PhysicalBehaviour phys;

        private float chargeTimer = 0f;
        private bool isCharging = false;
        private bool fullyCharged = false;
        private bool isFiring = false;

        private LightSprite chargeLight;
        private GameObject chargeGlowObj;
        private LightSprite muzzleLight;
        private GameObject muzzleLightObj;

        private LineRenderer beamLine;
        private GameObject beamRoot;

        private float currentBeamLength = 0f;
        private float actualBeamLength = 0f;

        private float headSwitchCooldown = 0f;

        void Start()
        {
            limb = GetComponent<LimbBehaviour>();
            person = GetComponentInParent<PersonBehaviour>();
            phys = GetComponent<PhysicalBehaviour>();

            /*if (phys != null)
            {
                phys.ContextMenuOptions.Buttons.Add(
                    new ContextMenuButton("setBeamPower", "Beam Power Settings",
                        "Adjust beam power level",
                        new UnityAction(() => ShowPowerDialog()))
                );
            }*/

            //this.enabled = false;
        }

        /*private void ShowPowerDialog()
        {
            DialogBoxManager.TextEntry(
                "Beam Power Settings",
                $"Enter beam level (Max 4)\nCurrent level: {beamPower}",
                new DialogButton("Apply", true, () =>
                {
                    var inputField = GameObject.FindObjectOfType<TMP_InputField>();
                    if (inputField != null && float.TryParse(inputField.text, out float value))
                    {
                        SetBeamPower(Mathf.Clamp(value, 0f, 4f));
                    }
                }),
                new DialogButton("Cancel", false, () => { })
            );
        }*/

        private void SetBeamPower(float power)
        {
            beamPower = power;

            switch (Mathf.RoundToInt(power))
            {
                case 0:
                    beamDamage = 0f;
                    beamForce = 0f;
                    beamImpulse = 0f;
                    chargeTime = 0.01f;
                    beamDuration = 0.5f;
                    explosionLevel = 0;
                    break;
                case 1:
                    beamDamage = 500f;
                    beamForce = 5000f;
                    beamImpulse = 20f;
                    chargeTime = 1f;
                    beamDuration = 2f;
                    explosionLevel = 0;
                    break;
                case 2:
                    beamDamage = 1500f;
                    beamForce = 15000f;
                    beamImpulse = 50f;
                    chargeTime = 2f;
                    beamDuration = 3f;
                    explosionLevel = 0;
                    break;
                case 3:
                    beamDamage = 3000f;
                    beamForce = 30000f;
                    beamImpulse = 100f;
                    chargeTime = 5f;
                    beamDuration = 4f;
                    explosionLevel = 0;
                    break;
                case 4:
                    beamDamage = 500f;
                    beamForce = 10000f;
                    beamImpulse = 150f;
                    chargeTime = 6f;
                    beamDuration = 3f;
                    explosionLevel = 1;
                    break;
            }

            //CancelCharge();
            //ModAPI.Notify($"Beam Power: {beamPower}");
        }

        /*public override void OnCanChanged(bool value)
        {
            if (!value) CancelCharge();
        }*/

        void Update()
        {
            if (!base.enabled || isFiring) return;

			var limb = GetComponent<LimbBehaviour>();
			if(limb == null || limb.Person == null){return;}
			foreach(LimbBehaviour limbBehaviour in limb.Person.Limbs){
				if(limbBehaviour != null)
                {
                    if(limbBehaviour.gameObject.GetComponent<Rage>() != null)
                    {
                        if(limbBehaviour.gameObject.GetComponent<Rage>().enabled)
                        {
                            SetBeamPower(4f);
                        }
                    }
                }
			}
            SetBeamPower(1f);

            if (person != null && !person.IsAlive())
            {
                if (isCharging) CancelCharge();
                return;
            }

            bool limbSelected = SelectionController.Main != null &&
                SelectionController.Main.SelectedObjects.Contains(phys);
            if (!limbSelected) { if (isCharging) CancelCharge(); return; }

            if (headSwitchCooldown > 0f)
                headSwitchCooldown -= Time.deltaTime;

            if (Input.GetKeyDown(KeyCode.H) && headSwitchCooldown <= 0f)
            {
                //CycleBeamPower();
                headSwitchCooldown = 0.3f;
            }

            bool keyHeld = Input.GetKey(KeyCode.F);
            if (keyHeld && !isCharging) BeginCharge();

            if (isCharging)
            {
                if (!keyHeld)
                {
                    if (fullyCharged) StartCoroutine(FireBeam());
                    else CancelCharge();
                    return;
                }

                chargeTimer += Time.deltaTime;
                float t = Mathf.Clamp01(chargeTimer / chargeTime);
                UpdateChargeGlow(t);

                if (beamPower > 0 && t >= CHARGE_SHAKE_START)
                {
                    float st = (t - CHARGE_SHAKE_START) / (1f - CHARGE_SHAKE_START);
                    float shakeMultiplier = 1f + (beamPower * 0.5f);
                    CameraShakeBehaviour.main?.Shake(
                        Mathf.Lerp(0f, CHARGE_SHAKE_BASE * shakeMultiplier, st) * Time.deltaTime,
                        limb.transform.position);
                }

                if (!fullyCharged && chargeTimer >= chargeTime)
                {
                    fullyCharged = true;
                    if (beamPower > 0){
                        //ModAPI.Notify("Beam fully charged — release F to fire!");
                    }
                }
            }
        }

        private void CycleBeamPower()
        {
            float newPower = beamPower + 1f;
            if (newPower > 4f) newPower = 0f;
            SetBeamPower(newPower);
        }

        void BeginCharge()
        {
            if (person != null && !person.IsAlive()) return;
            isCharging = true;
            fullyCharged = false;
            chargeTimer = 0f;
            EnsureChargeGlow();
            chargeGlowObj.SetActive(true);
        }

        void EnsureChargeGlow()
        {
            if (chargeGlowObj != null) return;
            chargeGlowObj = new GameObject("BeamChargeGlow");
            chargeGlowObj.transform.SetParent(limb.transform, false);
            chargeLight = ModAPI.CreateLight(chargeGlowObj.transform, BEAM_WHITE);
            chargeLight.Brightness = 0f;
            chargeLight.Radius = 0f;
            chargeGlowObj.SetActive(false);
        }

        void UpdateChargeGlow(float t)
        {
            if (chargeLight == null) return;
            chargeLight.Brightness = Mathf.Lerp(0f, 20f, t);
            chargeLight.Radius = Mathf.Lerp(0.2f, 8f, t);
            chargeLight.Color = Color.Lerp(BEAM_WHITE, BEAM_GLOW, t);
        }

        void CancelCharge()
        {
            isCharging = false;
            fullyCharged = false;
            chargeTimer = 0f;
            StartCoroutine(FadeChargeGlow());
        }

        IEnumerator FadeChargeGlow()
        {
            if (chargeLight == null) yield break;
            float b0 = chargeLight.Brightness, r0 = chargeLight.Radius;
            for (float t = 0; t < 0.35f; t += Time.deltaTime)
            {
                if (chargeLight == null) yield break;
                float p = t / 0.35f;
                chargeLight.Brightness = Mathf.Lerp(b0, 0f, p);
                chargeLight.Radius = Mathf.Lerp(r0, 0f, p);
                yield return null;
            }
            if (chargeGlowObj != null) chargeGlowObj.SetActive(false);
        }

        IEnumerator FireBeam()
        {
            isCharging = false;
            isFiring = true;
            sparkTimer = 0f;
            if (chargeGlowObj != null) chargeGlowObj.SetActive(false);

            EnsureMuzzleLight();
            muzzleLightObj.SetActive(true);

            EnsureBeamLine();
            beamLine.enabled = true;
            currentBeamLength = 0f;
            actualBeamLength = 0f;

            float elapsed = 0f;
            bool explosionTriggered = false;
            float shakeMultiplier = 1f + (beamPower * 0.75f);
            Vector2 beamOrigin = GetBeamOrigin();
            Vector2 beamDir = GetFireDirection();

            while (elapsed < beamDuration)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / beamDuration;
                float fadeProgress = Mathf.Clamp01((progress - 0.8f) / 0.2f);
                float alpha = 1f - fadeProgress;

                currentBeamLength += BEAM_EXTEND_SPEED * Time.deltaTime;
                actualBeamLength = GetActualBeamLength(beamOrigin, beamDir);

                if (muzzleLight != null)
                {
                    muzzleLight.Brightness = Mathf.Lerp(8f, 0f, fadeProgress);
                    muzzleLight.Radius = Mathf.Lerp(4f, 0f, fadeProgress);
                }

                beamLine.startWidth = BEAM_WIDTH * (1f - fadeProgress * 0.7f);
                beamLine.endWidth = BEAM_WIDTH * 0.3f * (1f - fadeProgress * 0.7f);
                beamLine.startColor = new Color(1f, 1f, 1f, alpha);
                beamLine.endColor = new Color(1f, 1f, 1f, alpha * 0.5f);

                UpdateBeamPositions();

                if (explosionLevel == 1 && !explosionTriggered)
                {
                    explosionTriggered = CheckBeamCollision();
                    if (explosionTriggered) break;
                }

                ApplyBeamDamageAndHeat();

                if (beamPower > 0)
                {
                    CameraShakeBehaviour.main?.Shake(
                        BEAM_SHAKE_BASE * shakeMultiplier * Time.deltaTime,
                        limb.transform.position);
                }

                yield return null;
            }

            if (explosionTriggered)
            {
                TriggerBigExplosion();
            }

            SpawnEndVapor(GetBeamOrigin());

            beamLine.enabled = false;
            if (muzzleLightObj != null) muzzleLightObj.SetActive(false);

            isFiring = false;
            chargeTimer = 0f;
            fullyCharged = false;
        }

        float GetActualBeamLength(Vector2 origin, Vector2 dir)
        {
            int layerMask = LayerMask.GetMask("Objects", "Bounds");
            var hit = Physics2D.Raycast(origin, dir, currentBeamLength, layerMask);

            if (hit.collider != null)
            {
                var hitLimb = hit.collider.GetComponent<LimbBehaviour>();
                if (hitLimb != null && hitLimb.Person == person)
                {
                    return currentBeamLength;
                }
                return hit.distance;
            }
            return currentBeamLength;
        }

        void SpawnEndVapor(Vector2 position)
        {
            var vapor = ModAPI.CreateParticleEffect("Vapor", position);
            if (vapor != null)
            {
                vapor.transform.localScale = Vector3.one * 2f;
                var ps = vapor.GetComponent<ParticleSystem>();
                if (ps != null)
                {
                    var m = ps.main;
                    m.startColor = new Color(1f, 1f, 1f, 0.6f);
                }
            }
        }

        bool CheckBeamCollision()
        {
            if (person == null) return false;
            Vector2 origin = GetBeamOrigin();
            Vector2 dir = GetFireDirection();
            int layerMask = LayerMask.GetMask("Objects", "Bounds");

            var hits = Physics2D.RaycastAll(origin, dir, actualBeamLength, layerMask);

            foreach (var hit in hits)
            {
                if (hit.collider == null) continue;
                var hitLimb = hit.collider.GetComponent<LimbBehaviour>();

                if (hitLimb != null && hitLimb.Person == person) continue;

                if (hitLimb != null || hit.collider.GetComponent<PhysicalBehaviour>() != null)
                {
                    return true;
                }
            }
            return false;
        }

        void TriggerBigExplosion()
        {
            Vector2 origin = GetBeamOrigin();
            Vector2 dir = GetFireDirection();
            Vector2 explosionPoint = origin + dir * (actualBeamLength * 0.8f);

            var explosion = ModAPI.CreateParticleEffect("Explosion", explosionPoint);
            if (explosion != null)
            {
                explosion.transform.localScale = Vector3.one * 3f;
            }

            for (int i = 0; i < 3; i++)
            {
                Vector2 offset = UnityEngine.Random.insideUnitCircle * 2f;
                var smallExplosion = ModAPI.CreateParticleEffect("Explosion", explosionPoint + offset);
                if (smallExplosion != null)
                {
                    smallExplosion.transform.localScale = Vector3.one * 1.5f;
                }
            }

            float explosionRadius = 15f;
            float explosionDamage = 5000f;
            float explosionForce = 50000f;

            var colliders = Physics2D.OverlapCircleAll(explosionPoint, explosionRadius);
            foreach (var col in colliders)
            {
                var limb2 = col.GetComponent<LimbBehaviour>();
                if (limb2 != null && limb2.Person == person) continue;

                if (limb2 != null)
                {
                    limb2.Health -= explosionDamage;
                    if (limb2.Health <= -limb2.InitialHealth * 0.3f)
                    {
                        limb2.Crush();
                    }
                }

                var rb = col.attachedRigidbody;
                if (rb != null)
                {
                    Vector2 forceDir = (rb.worldCenterOfMass - explosionPoint).normalized;
                    float dist = Vector2.Distance(rb.worldCenterOfMass, explosionPoint);
                    float forceMult = Mathf.Clamp01(1f - dist / explosionRadius);
                    rb.AddForce(forceDir * explosionForce * forceMult, ForceMode2D.Impulse);
                }

                var dest = col.GetComponent<DestroyableBehaviour>();
                if (dest != null)
                {
                    dest.Break();
                }
            }

            CameraShakeBehaviour.main?.Shake(25f, explosionPoint);
        }

        void EnsureMuzzleLight()
        {
            if (muzzleLightObj != null) return;
            muzzleLightObj = new GameObject("MuzzleLight");
            muzzleLight = ModAPI.CreateLight(muzzleLightObj.transform, BEAM_WHITE);
            muzzleLight.Brightness = 8f;
            muzzleLight.Radius = 4f;
            muzzleLightObj.SetActive(false);
        }

        void EnsureBeamLine()
        {
            if (beamRoot != null) return;
            string sl = GetComponent<SpriteRenderer>().sortingLayerName;
            int so = GetComponent<SpriteRenderer>().sortingOrder;
            beamRoot = new GameObject("WhiteBeam");

            var go = new GameObject("BeamLine");
            go.transform.SetParent(beamRoot.transform, false);
            beamLine = go.AddComponent<LineRenderer>();
            beamLine.positionCount = 2;
            beamLine.startWidth = BEAM_WIDTH;
            beamLine.endWidth = BEAM_WIDTH * 0.5f;
            beamLine.numCapVertices = 8;
            beamLine.numCornerVertices = 8;
            beamLine.alignment = LineAlignment.View;

            var mat = UnityEngine.Object.Instantiate(ModAPI.FindMaterial("VeryBright"));
            mat.mainTexture = ModAPI.FindMaterial("Sprites-Default").mainTexture;
            beamLine.material = mat;
            beamLine.sortingLayerName = sl;
            beamLine.sortingOrder = so + 10;
            beamLine.enabled = false;
        }

        Vector2 GetFireDirection()
        {
            float dirX = person.transform.localScale.x > 0f ? 1f : -1f;
            if (person?.Limbs != null && person.Limbs.Length > 1)
            {
                float rad = person.Limbs[1].transform.eulerAngles.z * Mathf.Deg2Rad;
                var d = new Vector2(Mathf.Cos(rad) * dirX, Mathf.Sin(rad) * dirX);
                if (d.sqrMagnitude > 0.001f) return d.normalized;
            }
            return new Vector2(dirX, 0f);
        }

        Vector2 GetBeamOrigin()
            => (Vector2)limb.transform.position + GetFireDirection() * EDGE_OFFSET;

        void UpdateBeamPositions()
        {
            if (beamLine == null || person == null) return;
            Vector2 origin = GetBeamOrigin();
            Vector2 dir = GetFireDirection();
            Vector2 endPoint = origin + dir * actualBeamLength;

            beamLine.SetPosition(0, origin);
            beamLine.SetPosition(1, endPoint);

            if (muzzleLightObj != null)
                muzzleLightObj.transform.position = new Vector3(origin.x, origin.y, 0f);
        }

        void ApplyBeamDamageAndHeat()
        {
            if (person == null) return;
            Vector2 origin = GetBeamOrigin();
            Vector2 dir = GetFireDirection();
            int layerMask = LayerMask.GetMask("Objects", "Bounds");
            int boundsLayer = LayerMask.NameToLayer("Bounds");

            var hits = Physics2D.RaycastAll(origin, dir, actualBeamLength, layerMask);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            sparkTimer += Time.deltaTime;

            foreach (var hit in hits)
            {
                if (hit.collider == null) continue;
                var hitLimb = hit.collider.GetComponent<LimbBehaviour>();
                if (hitLimb != null && hitLimb.Person == person) continue;

                if (sparkTimer >= SPARK_INTERVAL)
                {
                    Vector2 hitPoint = hit.point;

                    var spark = ModAPI.CreateParticleEffect("Spark", hitPoint);
                    if (spark != null)
                    {
                        spark.transform.localScale = Vector3.one * 0.8f;
                        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                        spark.transform.rotation = Quaternion.Euler(0, 0, angle + 90f);
                    }

                    for (int i = 0; i < 2; i++)
                    {
                        Vector2 sparkOffset = UnityEngine.Random.insideUnitCircle * 0.3f;
                        var smallSpark = ModAPI.CreateParticleEffect("Spark", hitPoint + sparkOffset);
                        if (smallSpark != null)
                        {
                            smallSpark.transform.localScale = Vector3.one * 0.5f;
                        }
                    }

                    sparkTimer = 0f;
                }

                if (hitLimb != null)
                {
                    hitLimb.PhysicalBehaviour.Temperature += 500f * Time.deltaTime;
                }
                else
                {
                    var phys2 = hit.collider.GetComponent<PhysicalBehaviour>();
                    if (phys2 != null)
                    {
                        phys2.Temperature += 500f * Time.deltaTime;
                    }
                }

                if (beamDamage > 0)
                {
                    if (hitLimb != null)
                    {
                        hitLimb.Health -= beamDamage * Time.deltaTime;
                        hitLimb.CirculationBehaviour.BleedingRate += 2f * Time.deltaTime;

                        if (beamPower >= 2f && hitLimb.Person != null && hitLimb.Person != person)
                        {
                            if (hitLimb.Health <= hitLimb.InitialHealth * 0.25f)
                            {
                                //StripAbilities(hitLimb.Person);
                                hitLimb.gameObject.AddComponent<Depower>();
                            }
                        }

                        if (hitLimb.Health <= -hitLimb.InitialHealth * 0.5f &&
                            UnityEngine.Random.value < 0.02f)
                        {
                            hitLimb.Crush();
                            var rb = hitLimb.GetComponent<Rigidbody2D>();
                            if (rb != null)
                            {
                                rb.AddForce(dir * beamImpulse, ForceMode2D.Impulse);
                            }
                        }
                    }

                    var rb2 = hit.collider.attachedRigidbody;
                    if (rb2 != null)
                    {
                        float distRatio = hit.distance / Mathf.Max(1f, actualBeamLength);
                        float fm = Mathf.Lerp(3.5f, 1.0f, distRatio);
                        rb2.AddForce(dir * beamForce * fm * Time.deltaTime, ForceMode2D.Force);
                    }

                    if (hitLimb == null)
                    {
                        var dest = hit.collider.GetComponent<DestroyableBehaviour>();
                        if (dest != null && hit.collider.gameObject.layer != boundsLayer &&
                            UnityEngine.Random.value < 0.01f)
                            dest.Break();
                    }
                }

                if (hitLimb == null)
                {
                    break;
                }
            }
        }
        /*void StripAbilities(PersonBehaviour targetPerson)
        {
            if (targetPerson == null) return;

            foreach (var limb in targetPerson.Limbs)
            {
                if (limb == null) continue;

                var components = limb.gameObject.GetComponentsInChildren<Component>(true);
                foreach (var comp in components)
                {
                    if (comp == null) continue;
                    foreach (var iface in comp.GetType().GetInterfaces())
                    {
                        if (iface.Name == "ICompoundVAbility")
                        {
                            Destroy(comp);
                            break;
                        }
                    }
                }

                limb.BreakingThreshold = 100f;
                limb.ImmuneToDamage = false;
                limb.ShotDamageMultiplier = 1f;
                limb.ImpactDamageMultiplier = 1f;
                limb.ImpactPainMultiplier = 1f;

                var rb = limb.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.mass = 1f;
                    limb.PhysicalBehaviour.TrueInitialMass = 1f;
                }

                limb.InitialHealth = 100f;
                limb.Health = Mathf.Min(limb.Health, 100f);

                if (limb.CirculationBehaviour != null)
                    limb.CirculationBehaviour.ImmuneToDamage = false;

                if (limb.PhysicalBehaviour != null)
                {
                    limb.PhysicalBehaviour.BulletPenetration = true;
                    limb.PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Human");
                }
            }

            var personComponents = targetPerson.GetComponentsInChildren<Component>(true);
            foreach (var comp in personComponents)
            {
                if (comp == null) continue;
                foreach (var iface in comp.GetType().GetInterfaces())
                {
                    if (iface.Name == "ICompoundVAbility")
                    {
                        Destroy(comp);
                        break;
                    }
                }
            }
        }*/
        void OnDisable()
        {
            if (isCharging) CancelCharge();
        }
        void OnDestroy()
        {
            if (chargeGlowObj != null) Destroy(chargeGlowObj);
            if (muzzleLightObj != null) Destroy(muzzleLightObj);
            if (beamRoot != null) Destroy(beamRoot);
        }
    }
}