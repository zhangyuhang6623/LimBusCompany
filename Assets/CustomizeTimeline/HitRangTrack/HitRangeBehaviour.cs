using UnityEngine;
using UnityEngine.Playables;

public class HitRangeBehaviour : PlayableBehaviour
{
    public ColiiderManager coliiderManager;
    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if (coliiderManager == null)
        {
            coliiderManager = (ColiiderManager)playerData;
        }
    }
    
    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if (coliiderManager == null) return;
        coliiderManager.ColliderEable();
    }
    
    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if(coliiderManager == null)return;
        coliiderManager.ColliderDisable();
    }
}

