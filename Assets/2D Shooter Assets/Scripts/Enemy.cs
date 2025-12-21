using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private float _speed = 5.0f;

    [SerializeField]
    private int _enemyDamage = 1;

    [SerializeField]
    private GameObject _enemyExplosionPrefab;

    [SerializeField]
    private int _enemyPoints = 100;



    [SerializeField]
    private AudioClip _clipEnemyExplosion;

  

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }

    private void Movement()
    {

        //movimiento hacia abajo

        transform.Translate(Vector3.down * _speed * Time.deltaTime);

        CheckBounds();
    }

  

    private void CheckBounds()
    {
        if (transform.position.y < -10.0f)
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
                

                if(myPlayer != null)
                {
                    myPlayer.DamagePlayer(_enemyDamage);
                }
                EnemyDeath();

                break;
            case "Laser":
                //Debug.Log("ES UN LASER");
                
                //LLAMO AL GAME MANAGER PARA QUE SEA EL QUE ACTUALICE LA PUNTUACIÓN.
                GameManager.gameManager.UpdateScore(_enemyPoints);
                       
                Destroy(other.gameObject);
                EnemyDeath();

                break;
            case "UFO":
                //Debug.Log("ES UN LASER");

                //LLAMO AL GAME MANAGER PARA QUE SEA EL QUE ACTUALICE LA PUNTUACIÓN.
                GameManager.gameManager.UpdateScore(_enemyPoints);
                other.gameObject.SetActive(false);
                if (myPlayer != null)
                {
                    Debug.Log("ha golpeado el powerup");
                    myPlayer.DisableSuperPowerUp();
                }
                EnemyDeath();

                break;
        }

        




    }


    private void EnemyDeath()
    {

        AudioSource.PlayClipAtPoint(_clipEnemyExplosion, Camera.main.transform.position, 1.0f);

        Instantiate(_enemyExplosionPrefab, transform.position, Quaternion.identity);
        Destroy(this.gameObject);
    }





}
