using UnityEngine;

namespace BrawlTwo
{
    public class Projectile : MonoBehaviour
    {
        private Vector3 direction;
        private bool fromPlayer;
        private float speed=13f;
        private float life=1.4f;
        private int damage=12;

        public static void Create(Vector3 position, Vector3 dir, bool playerOwned, float projectileSpeed=13f)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name="Energy Pellet";
            go.transform.position=position;
            go.transform.localScale=Vector3.one*0.22f;
            var renderer=go.GetComponent<Renderer>();
            renderer.material=new Material(Shader.Find("Standard"));
            renderer.material.color=playerOwned ? new Color(1f,0.78f,0.18f) : new Color(1f,0.2f,0.18f);
            var collider=go.GetComponent<SphereCollider>();
            collider.isTrigger=true;
            var body=go.AddComponent<Rigidbody>();
            body.isKinematic=true;
            body.useGravity=false;
            var projectile=go.AddComponent<Projectile>();
            projectile.direction=dir.normalized;
            projectile.fromPlayer=playerOwned;
            projectile.speed=projectileSpeed;
        }

        private void Update()
        {
            transform.position+=direction*speed*Time.deltaTime;
            life-=Time.deltaTime;
            if (life<=0 || Mathf.Abs(transform.position.x)>12 || Mathf.Abs(transform.position.z)>12) Destroy(gameObject);
        }

        private void OnTriggerEnter(Collider other)
        {
            var fighter=other.GetComponentInParent<FighterController>();
            if (fighter!=null && fighter.IsPlayer!=fromPlayer)
            {
                fighter.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
    }
}
