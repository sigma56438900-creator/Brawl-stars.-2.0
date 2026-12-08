using UnityEngine;

namespace BrawlTwo
{
    public class FighterController : MonoBehaviour
    {
        public bool IsPlayer;
        public int Health = 100;
        public float MoveSpeed = 5.2f;
        private float fireCooldown;
        private float superCooldown;
        private bool defeated;

        private void Update()
        {
            if (defeated) return;
            fireCooldown -= Time.deltaTime;
            superCooldown -= Time.deltaTime;
            if (IsPlayer)
            {
                Vector2 input = VirtualJoystick.Value;
                if (input.sqrMagnitude < 0.01f)
                    input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
                Vector3 move = new Vector3(input.x,0,input.y);
                if (move.sqrMagnitude > 0.02f)
                {
                    transform.position += move.normalized * MoveSpeed * Time.deltaTime;
                    transform.rotation = Quaternion.LookRotation(move.normalized);
                }
                transform.position = new Vector3(Mathf.Clamp(transform.position.x,-8.7f,8.7f),0.9f,Mathf.Clamp(transform.position.z,-8.7f,8.7f));
            }
        }

        public void Fire()
        {
            if (defeated || fireCooldown > 0) return;
            fireCooldown=0.42f;
            Vector3 direction=transform.forward;
            if (direction.sqrMagnitude < 0.01f) direction=Vector3.forward;
            for (int i=-1;i<=1;i++)
            {
                Vector3 spread=Quaternion.Euler(0,i*9f,0)*direction;
                Projectile.Create(transform.position+Vector3.up*0.65f+direction*0.8f,spread,IsPlayer);
            }
        }

        public void UseSuper()
        {
            if (defeated || superCooldown > 0) return;
            superCooldown=5f;
            for (int i=0;i<8;i++)
            {
                Vector3 direction=Quaternion.Euler(0,i*45f,0)*Vector3.forward;
                Projectile.Create(transform.position+Vector3.up*0.6f,direction,IsPlayer,24f);
            }
        }

        public void TakeDamage(int amount)
        {
            if (defeated) return;
            Health=Mathf.Max(0,Health-amount);
            if (IsPlayer && GameBootstrap.Instance != null) GameBootstrap.Instance.UpdateHealth(Health);
            if (Health<=0)
            {
                defeated=true;
                if (IsPlayer) GameBootstrap.Instance.PlayerDefeated();
                else
                {
                    if (GameBootstrap.Instance != null) GameBootstrap.Instance.BotDefeated();
                    Destroy(gameObject);
                }
            }
        }
    }
}
