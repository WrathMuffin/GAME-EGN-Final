using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
//using static Unity.Cinemachine.IInputAxisOwner.AxisDescriptor;

public class Obstacle : MonoBehaviour
{
    protected float speed;

    private float moveDownUnit;
    private bool isMoveDown = false;

    // private Vector3 dir;

    protected virtual void Start()
    {
        speed = 1.0f;
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        transform.Translate(new Vector3(0, moveDownUnit, -speed * Time.deltaTime));
        //Destroy(gameObject, 10f);

        if (isMoveDown)
        {
            moveDownUnit = -1.0f;
        }

        else
        {
            moveDownUnit = 0.0f;
        }
    }

    protected virtual void Behaviour()
    {
        speed *= -1.0f;
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Food"))
        {
            Destroy(gameObject);
            //Behaviour();
        }

        if (other.CompareTag("Wall"))
        {
            isMoveDown = true;
            Behaviour();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Wall"))
        {
            isMoveDown = false;
        }
    }

    public virtual float GetSpawnRate()
    {
        return 1f;
    }
}