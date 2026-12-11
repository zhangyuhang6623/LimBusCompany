using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class TimeLineManage : MonoBehaviour
{
    public TimelineAsset attack1;
    public TimelineAsset attack2;
    public TimelineAsset attack3;
    public PlayableDirector director;

    private void OnEnable()
    {
        director = GetComponent<PlayableDirector>();
    }
    public void TimeLineChange( TimelineAsset timelineAsset)
    {
        if (timelineAsset == null) return;
    
        if (director.state == PlayState.Playing)
            director.Stop();               // ① 先停，别在播放中直接换
    
        director.playableAsset = timelineAsset;     // ② 换资产
        // Bind(timelineAsset);                        // ③ 重新绑定（关键）
        director.time = 0;         // ④ 归零/指定起点
        director.Play();           
    }
}
