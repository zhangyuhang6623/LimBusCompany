using System.Collections.Generic;
using UnityEngine;
namespace CollisionDetection
{
    public  class StruckDetection<T> where T : Component
    {
        private  List<Collider2D> collider = new();
        private  HashSet<T> colliderSet = new();
        private  ContactFilter2D filter;
        private T isNotMy;
        public StruckDetection(T t)
        {
            isNotMy = t;
            filter = new ContactFilter2D
            {
                useTriggers = true,
                useLayerMask = true,
                layerMask = LayerMask.GetMask("Struck", "Default"), // [FIX] 临时包含 Default 层（敌人当前在 Default）
                useDepth = false,
                useNormalAngle = false
            };
        }

        public int StruckerList(List<T> compants,PolygonCollider2D poly)
        {
            collider.Clear();
            compants.Clear();
            colliderSet.Clear();
            if(poly==null)return 0;
            // [FIX] 判定框由 Timeline 控制启用；这里不再临时启用
            if (!poly.enabled) { Debug.LogWarning("[Struck] 判定框未启用，检查 Timeline 是否在窗口内触发"); return 0; }
            int count=poly.OverlapCollider(filter,collider);
            for (int i = 0; i < count; i++)
            {
                Collider2D col = collider[i];
                if (col == null) continue;
                T comp = GetOwner(col);
                if (comp != isNotMy&&comp!=null)
                {
                    if (colliderSet.Add(comp))
                    {
                        compants.Add(comp);
                    }
                }
            }
            return compants.Count;
        }
       private T GetOwner(Collider2D col)
        {
            Rigidbody2D rb = col.attachedRigidbody;
            if (rb != null && rb.TryGetComponent(out T fromBody))
                return fromBody;

            return col.GetComponentInParent<T>();
        }
    }
}
