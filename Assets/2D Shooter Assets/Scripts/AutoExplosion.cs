using UnityEngine;

public class AutoExplosion : MonoBehaviour
{
    [SerializeField]
    private float _lifeTime = 7.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(this.gameObject, _lifeTime);
    }


}
