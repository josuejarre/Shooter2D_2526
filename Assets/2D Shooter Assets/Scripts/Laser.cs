using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField]
    private float _laserSpeed=10.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.up * _laserSpeed *Time.deltaTime);


        if(transform.position.y > 15f)
        {
            if(transform.parent != null)
            {
                //destruyo al padre
                Destroy(transform.parent.gameObject);
            }


            Destroy(this.gameObject);
        }

       // Destroy(this.gameObject, 6); ;
    }
}
