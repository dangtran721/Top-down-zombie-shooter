using UnityEngine;

public class A : MonoBehaviour
{
    Rigidbody2D _rigi;
    [SerializeField] GameObject B,Prefaps,SpawnPos;
    GameObject a;
    Vector2 dir;
    [SerializeField] Vector2 Force;
    void Start()
    {
        dir = (B.transform.position - this.transform.position).normalized;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            // _rigi.gravityScale = 0;
            a = Instantiate(Prefaps,
            SpawnPos.transform.position, SpawnPos.transform.rotation);
            a.SetActive(true);

            _rigi = a.GetComponent<Rigidbody2D>();
            _rigi.gravityScale = 0;
            a.GetComponent<Rigidbody2D>().AddForce(Force);
            _rigi.gravityScale = 1;
            // _rigi.linearVelocity = 10f * SpawnPos.transform.up;
            //  Debug.Log(SpawnPos.transform.up);

       
        }

    }
}
