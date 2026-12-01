using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using UnityEngine;
namespace ObjectPool
{
    public class Pool<TItem> where TItem : Component,IPoolable
    {
        private TItem prefab;
        private Transform parent;
        private int maxPool;
        private readonly Queue<TItem> pool = new();
        /// <summary>
        /// 构造指定对象的对象池
        /// </summary>
        /// <param name="item"></param>
        /// <param name="transform"></param>
        /// <param name="maxPool"></param>
        public Pool(TItem item,Transform transform,int maxPool)
        {
            prefab = item;
            parent = transform;
            this.maxPool = maxPool;
            CreatePool();
        }
        public void CreatePool()
        {
            if (pool.Count <= 0)
            {
                for(int i = 0;i<maxPool; i++)
                {
                    TItem item = CreateTItem();
                    pool.Enqueue(item);
                }
            }
        }
        /// <summary>
        /// 获取池中的元素
        /// </summary>
        /// <returns></returns>
        public TItem GetItem()
        {
            if (pool.Count > 0)
            {
                TItem a = pool.Dequeue();
                a.gameObject.SetActive(true);
                a.OnSpawn();
                return a;
            }
            TItem b = CreateTItem();
            b.gameObject.SetActive(true);
            b.OnSpawn();
            return b;
        }
        /// <summary>
        /// 归还获取的对象
        /// </summary>
        /// <param name="go"></param>
        public void ReturnItem(TItem go)
        {
            if (!go.gameObject.activeSelf) return;
            go.OnDespawn();
            if (pool.Count >= maxPool)
            {
                UnityEngine.Object.Destroy(go);
                return;
            }
            go.gameObject.SetActive(false);
            pool.Enqueue(go);
        }
        private TItem CreateTItem()
        {
            TItem b = UnityEngine.Object.Instantiate<TItem>(prefab, parent);
            b.SetReturnAction(() => ReturnItem(b));
            b.gameObject .SetActive(false);
            return b;
        }
    }
}
