using UnityEngine;
using UnityEngine.Playables;

public class HitRangAssets : PlayableAsset
{
    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        var play=ScriptPlayable<HitRangeBehaviour>.Create(graph);
        play.GetBehaviour().coliiderManager = owner.GetComponentInChildren<ColiiderManager>(true);
        return play;    
    }
}
