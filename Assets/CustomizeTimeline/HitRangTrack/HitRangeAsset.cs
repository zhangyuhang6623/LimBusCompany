using UnityEngine;
using UnityEngine.Playables;

public class HitRangeAsset:PlayableAsset
{
    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        return Playable.Create(graph);
    }
}
