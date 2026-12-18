using UnityEngine;
using DG.Tweening;

public abstract class Food : MonoBehaviour, IBonusItems
{
    [SerializeField] protected int bonusScore;

    [SerializeField] protected float moveSpeed;
    [SerializeField] protected float spawnDuration;
    [SerializeField] protected float despawnTime;
    //[SerializeField] protected float spawnTime;

    private float timer;

    protected virtual void Start()
    {
        Debug.Log("Pew!");
    }

    protected virtual void Update()
    {
        timer += Time.deltaTime;

        if (timer >= despawnTime)
        {
            PooManager.Instance.DespawnObject(gameObject);
            timer = 0f;
        }

        transform.Translate(new Vector3(0.0f, 0.0f, moveSpeed * Time.deltaTime));
        //Destroy(gameObject, despawnTime);
    }

    protected virtual void Behavior()
    {
        Debug.Log("HEUURGHHHH");
        // do somth, idk prob a particle efect

        // doscale shrink to 0 scale in 0.25 seconds, OnComplete is to  say wats do after its done (aka whats in the curly below)
        transform.DOScale(Vector3.zero, 0.25f).SetEase(Ease.InBack).OnComplete(() =>
        {
            // reutn object pool here

            transform.Translate(new Vector3(0.0f, 0.0f,0.0f));
            GameManager.Instance.AddScore(GetBonusScore());
            PooManager.Instance.DespawnObject(gameObject);
        });
    }

    public float GetSpawnDuration()
    {
        return spawnDuration;
    }

    public int GetBonusScore()
    {
        return bonusScore;
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Animals"))
        {
            Behavior();
            //Destroy(gameObject);

        }
    }
}
