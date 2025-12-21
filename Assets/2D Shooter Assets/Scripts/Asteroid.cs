using System.Collections;
using UnityEngine;
public class Asteroid : MonoBehaviour
{
    [SerializeField]
    private float _speedmin = 2.0f;
    [SerializeField]
    private float _speedmax = 2.0f;

    [SerializeField]
    private int _asteroidDamage = 1;

    [SerializeField]
    private GameObject _AsteroidExplosionPrefab;

    [SerializeField]
    private int _AsteroidPoints = 50;

    //variable para el movimiento
    private Vector3 movementVector;

    [SerializeField]
    private AudioClip _clipAsteroidExplosion;

    [SerializeField]
    private float _sizeMin = 1.0f;

    [SerializeField]
    private float _sizeMax = 1.0f;
    void Start()
    {
        float size = Random.Range(_sizeMin, _sizeMax);
        this.gameObject.transform.localScale= new Vector3(size, size, size);
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }
    private void Movement()
    {
        float _speed= Random.Range( _speedmin, _speedmax );
        transform.Translate(movementVector * _speed * Time.deltaTime);

        
        CheckBounds();
    }

    private void CheckBounds()
    {
        if (transform.position.y < -10.0f || transform.position.x < -20.0f || transform.position.x > 20.0f )
        {
            Destroy(this.gameObject);
        }
    }






    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(other.name);

        Player myPlayer = other.GetComponent<Player>();

        switch (other.tag)
        {
            case "Player":
                //Debug.Log("ES UN PLAYER");

                //HAY QUE HACERLE DAÑO AL JUGADOR

                if (myPlayer != null)
                {
                    myPlayer.DamagePlayer(_asteroidDamage);
                }
                Asteroidxplotion();

                break;
            case "Laser":
                //Debug.Log("ES UN LASER");

                //LLAMO AL GAME MANAGER PARA QUE SEA EL QUE ACTUALICE LA PUNTUACIÓN.
                GameManager.gameManager.UpdateScore(_AsteroidPoints);

                Destroy(other.gameObject);
                Asteroidxplotion();

                break;
            case "UFO":
                //Debug.Log("ES UN LASER");

                //LLAMO AL GAME MANAGER PARA QUE SEA EL QUE ACTUALICE LA PUNTUACIÓN.
                GameManager.gameManager.UpdateScore(_AsteroidPoints);
                other.gameObject.SetActive(false);
                if (myPlayer != null)
                {
                Debug.Log("ha golpeado el powerup");
                myPlayer.DisableSuperPowerUp();
                }
                Asteroidxplotion();

                break;
        }

    }


    private void Asteroidxplotion()
    {

        AudioSource.PlayClipAtPoint(_clipAsteroidExplosion, Camera.main.transform.position, 1.0f);

        Instantiate(_AsteroidExplosionPrefab, transform.position, Quaternion.identity);
        Destroy(this.gameObject);
    }

    public void SetVectorMovement(Vector3 movement)
    {
        movementVector = movement;
    }

    public Vector3 GetVectorMovement()
    {
        return movementVector;
    }

}

//hay que hacer que termine la animacion y se destruya
