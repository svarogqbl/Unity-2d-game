using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmyMove : MonoBehaviour
{
    private int _units;

    public int units { set { _units = value;} get {return _units;}}
    public int status;

    Vector3 moveVector;
    float moveSpeed = 9f;

    void Update()
    {
        transform.position += moveVector * moveSpeed * Time.deltaTime;
    }

    public void CalculateMove(Transform target)
    {
        moveVector = (target.position - transform.position).normalized;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        CastleController e = other.collider.GetComponent<CastleController>();
        if (e != null)
        {
            e.ArmyArrival(this);
        }
        Destroy(gameObject);
    }
}
