using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
[TrackClipType(typeof(HitRangeAsset))]
[TrackBindingType(typeof(ColiiderManager))]
[TrackColor(0,0.588f,0.533f)]
public class HitlRangeTrack : TrackAsset
{
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        return ScriptPlayable<HitRangeMixerBehaviour>.Create(graph, inputCount);
    }
}

public class HitRangeMixerBehaviour : PlayableBehaviour
{
    private ColiiderManager mTarget;
    private bool mInside;

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if (playerData is ColiiderManager cm) mTarget = cm;
        if (mTarget==null) return;

        var inside = false;
        for (int i = 0; i < playable.GetInputCount(); i++)
        {
            if (!(playable.GetInputWeight(i) > 0.0001f)) continue;//检测是否有片段开始播放
            inside = true; break;
        }

        if (inside == mInside) return;
        mInside = inside;

        if (inside) mTarget.ColliderEable();
        else        mTarget.ColliderDisable();
    }
}