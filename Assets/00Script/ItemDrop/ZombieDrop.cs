using UnityEngine;

public class ZombieDrop : Drop
{
    [SerializeField] GameObject[] DropItemPrefaps;
    [SerializeField ] int _rand;
   
    void OnEnable()
    {
        _rand = this.RandWeight();
    }
    public override void ItemDrop() 
    {
        GameObject a = ObjectPooling.Instant.GetObjects(DropItemPrefaps[0]);
        a.transform.position = this.transform.position;
        a.SetActive(true);
        if (_rand > PlayerLevel.Instance.Config.HealDropThreshold)
        {
            this.HealDrop();
        }
    }
    void HealDrop()
    {
        GameObject a = ObjectPooling.Instant.GetObjects(DropItemPrefaps[1]);
        a.transform.position = this.gameObject.transform.position;
        a.SetActive(true);
    }
    int RandWeight()
    {
        return Random.Range(0, 1000);
    }
}
