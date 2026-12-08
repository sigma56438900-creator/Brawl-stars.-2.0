using UnityEngine;

namespace BrawlTwo
{
    public class BotController : MonoBehaviour
    {
        public FighterController Target;
        private float attackTimer;
        private float turnOffset;

        private void Start() { turnOffset=Random.Range(-0.7f,0.7f); }

        private void Update()
        {
            if (Target==null || Target.Health<=0) return;
            Vector3 delta=Target.transform.position-transform.position;
            delta.y=0;
            float distance=delta.magnitude;
            if (distance>4.5f)
            {
                Vector3 move=delta.normalized;
                transform.position+=move*2.35f*Time.deltaTime;
                transform.rotation=Quaternion.LookRotation(move);
            }
            else
            {
                Vector3 aim=delta.normalized;
                if (aim.sqrMagnitude>0.01f) transform.rotation=Quaternion.LookRotation(aim);
                attackTimer-=Time.deltaTime;
                if (attackTimer<=0)
                {
                    attackTimer=1.35f+turnOffset;
                    var fighter=GetComponent<FighterController>();
                    if (fighter!=null) fighter.Fire();
                }
            }
        }
    }
}
