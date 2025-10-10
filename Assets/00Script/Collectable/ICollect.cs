using UnityEngine;

public interface ICollect
{
    void Collect();
    void ClollectAnim();
    void Attractive(Transform target);
    void Despawner();
    void EventDespawner(object[] data);

}
