
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Collider2D))]
public class SkillJudgment : MonoBehaviour
{
   public readonly HashSet<Collider2D> hitTarget=new ();
   public new Collider2D collider2D;
   private void OnTriggerEnter2D(Collider2D other)
   {
       if(other==collider2D)return;
       if (!hitTarget.Add(other)) return;
   }
}
