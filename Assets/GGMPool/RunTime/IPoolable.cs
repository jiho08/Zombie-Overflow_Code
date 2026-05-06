using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GGMPool
{
    public interface IPoolable
    {
        public PoolTypeSO PoolType { get; set; }
        public GameObject GameObject { get; }
        public void SetUpPool(Pool pool);
        public void ResetItem();
    }
}
