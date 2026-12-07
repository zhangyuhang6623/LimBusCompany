using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class DotMarker :  Marker, INotificationOptionProvider,INotification
{
    public DotKind dotKind;
    public BuffTarget buffTarget;
    public int dotLevel;
    public NotificationFlags flags { get; }
    public PropertyName id { get; }
}
