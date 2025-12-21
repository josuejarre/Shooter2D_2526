using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField]
    private GameObject _enemyPrefab;
    [SerializeField]
    private GameObject _asteroidPrefab;

    [SerializeField]
    private float _timeBetweenEnemy = 5.0f;

    [SerializeField]
    private int minEnemy = 1;
    [SerializeField]
    private int maxEnemy = 1;

    [SerializeField]
    private int minAsteroid = 1;
    [SerializeField]
    private int maxAsteroid = 1;

    //powerUps
    [SerializeField]
    private GameObject[] _powerUps;
    [SerializeField]
    private float _timeBetweenPowerUps = 5.0f;

    private GameObject asteridSpawn;

    //SINGLETON
    public static SpawnManager spawnManager { get; private set; }

    private void Awake()
    {
        if (spawnManager != null && spawnManager != this)
        {
            Destroy(this);
        }
        else
        {
            spawnManager = this;
        }
    }

    void Start()
    {


        // _powerUps[0].GetComponent<PowerUp>().PARABORRAR = "NUEVAPRUEBA";
        // Debug.Log(_powerUps[0].GetComponent<PowerUp>().PARABORRAR);


        
    }

    public void StartSpawning()
    {
        StartCoroutine(EnemySpawnRoutine());
        StartCoroutine(PowerUpSpawnRoutine());
        StartCoroutine(AsteroidSpawnRoutine());
    }

    public void StopSpawning()
    {
        StopAllCoroutines();
    }


    //ENEMIGOS

    private IEnumerator EnemySpawnRoutine()
    {

        while(!GameManager.gameManager.getGameOver())
        {
            int numEnemys = Random.Range(minEnemy, maxEnemy+1);

            Debug.Log("EN ESTA HORDA HAY " + numEnemys);
            for (int indexEnemy=0; indexEnemy < numEnemys; indexEnemy++)
            {
                float randomX = Random.Range(-7.0f, 7.0f);
                Instantiate(_enemyPrefab, new Vector3(randomX, 7.0f, 0.0f), Quaternion.identity);

            }

            
            yield return new WaitForSeconds(_timeBetweenEnemy);
        }

        
    }
    //Asteroide
    private IEnumerator AsteroidSpawnRoutine()
    {
        while (!GameManager.gameManager.getGameOver())
        {
            int numAsteroid = Random.Range(minAsteroid, maxAsteroid + 1);

            Debug.Log("EN ESTA HORDA HAY " + numAsteroid +" Asteroides");
            for (int indexAsteroid = 0; indexAsteroid < numAsteroid; indexAsteroid++)
            {
                int rdnnum = Random.Range(0, 3);
                //vamos a ver por que sitio sale y pondra el asteroide donde le interese
                //se ha dejado comentado para continuar
                Debug.Log(rdnnum);
                switch (rdnnum)
                {
                    //arriba
                    case 0:
                        Debug.Log("El meteorito baja de arriba"); 
                        float randomX = Random.Range(-7.0f, 7.0f);
                        asteridSpawn= Instantiate(_asteroidPrefab, new Vector3(randomX, 7.0f, 0.0f), Quaternion.identity);
                        asteridSpawn.GetComponent<Asteroid>().SetVectorMovement(Vector3.down);
                        break;
                    //izquierda
                    case 1:
                        Debug.Log("El meteorito sale de la derecha");
                        float randomy = Random.Range(-7.0f, 7.0f);
                        asteridSpawn = Instantiate(_asteroidPrefab, new Vector3(10, randomy, 0.0f), Quaternion.identity);
                        asteridSpawn.GetComponent<Asteroid>().SetVectorMovement(Vector3.left);
                        break;
                    //derecha
                    case 2:
                        Debug.Log("El meteorito sale de la izquierda");
                        float randomY = Random.Range(-7.0f, 7.0f);
                        asteridSpawn = Instantiate(_asteroidPrefab, new Vector3(-10, randomY, 0.0f), Quaternion.identity);
                        asteridSpawn.GetComponent<Asteroid>().SetVectorMovement(Vector3.right);
                        break;
                }
                //float randomX = Random.Range(-7.0f, 7.0f);
                //Instantiate(_asteroidPrefab, new Vector3(randomX, 7.0f, 0.0f), Quaternion.identity);

            }
            yield return new WaitForSeconds(_timeBetweenEnemy);
        }
    }




    //corrutina PowerUps
    private IEnumerator PowerUpSpawnRoutine()
    {
        while (!GameManager.gameManager.getGameOver())
        {
            float randomX = Random.Range(-7.0f, 7.0f);
            int randomPowerUp = Random.Range(0, _powerUps.Length);
            Instantiate(_powerUps[randomPowerUp], new Vector3(randomX, 7.0f, 0.0f), Quaternion.identity);
            yield return new WaitForSeconds(_timeBetweenPowerUps);
        }
    }

   



}
