
using UnityEngine;
using UnityEngine.Playables;

public class DotApplyReceiver: MonoBehaviour,INotificationReceiver
{
    [SerializeField]public Attack attack;
    public void OnNotify(Playable origin, INotification notification, object context)
    {
        if (notification is not DotMarker m ) return;//A is not B C:A是否是B，然后令A为C 
        if(attack==null) return;
        attack.DotApply(m.buffTarget,m.dotKind,m.dotLevel);
        Debug.Log("yes");
    }
}
