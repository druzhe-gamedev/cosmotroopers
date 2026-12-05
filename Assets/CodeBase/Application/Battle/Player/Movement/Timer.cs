using Cysharp.Threading.Tasks;
using UnityEngine;

namespace CodeBase.Application.Battle.Player.Movement
{
    // 1. The interface (or delegate) for communication
    public interface IAttackNotificationReceiver
    {
        void OnHitboxSpawnRequested();
        void OnComboWindowOpened();
        void OnComboWindowClosed();
    }

// 2. The ScriptableObject config
    // [CreateAssetMenu(...)]
    public class AttackConfig : ScriptableObject
    {
        public float hitboxSpawnNormalizedTime = 0.3f;
        public float comboWindowOpenNormalizedTime = 0.2f;
        public float comboWindowCloseNormalizedTime = 0.6f;
        // Note: comboWindowOpen might be BEFORE hitbox spawn, or after, depending on design.
    }

// 3. YOUR TASK: Write the HitboxSpawnerBehaviour
    public class HitboxSpawnerBehaviour : StateMachineBehaviour
    {
        // You may expose config in Inspector or get it from Animator's parameters.
        // I want to see how you handle the reference to IAttackNotificationReceiver.

        public AttackConfig AttackConfig { get; set; }
        
        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            // if(stateInfo.normalizedTime != 0)
                // handle situation
        }
        public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { /* ... */ }
        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { /* ... */ }
    }
}