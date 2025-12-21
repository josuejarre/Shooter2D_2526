using System;
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    [SerializeField]
    private int _powerUpID = 0; //0 = tripleShoot, 1 =Speed Boost, 2= Shield, 3= Life

    [SerializeField]
    private float _powerUpSpeed = 3.5f;

    [SerializeField]
    private float _waitTime = 5.0f;

    [SerializeField]
    private AudioClip _audioPowerUp;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down * _powerUpSpeed * Time.deltaTime);

        CheckBounds();
    }

    private void CheckBounds()
    {
        if (transform.position.y < -5.0f)
        {


            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Colision con " + other.name);
        //si es jugador haz esto
        //TAG
        if (other.tag == "Player")
        {

            Player playerComponent;
            playerComponent = other.GetComponent<Player>();

            if (playerComponent != null)
            {
                //ACTIVAR PODER POWER UP
                switch (_powerUpID)
                {
                    case 0:
                        //triple shoot
                        playerComponent.EnableTripleShootPowerUp(_waitTime);
                        Destroy(this.gameObject);
                        break;
                    case 1:
                        //Cosas del speed boost
                        playerComponent.EnableSpeedBoostPowerUp(_waitTime);
                        Destroy(this.gameObject);
                        break;
                    case 2:
                        //Shields
                        playerComponent.EnableShieldPowerUp(_waitTime);
                        Destroy(this.gameObject);
                        break;
                    case 3:
                        if (playerComponent.GetLifes() < 3)
                        {
                            playerComponent.LifePowerUp();
                            Debug.Log("ahora tengo de vidad: " + playerComponent.GetLifes());
                            Destroy(this.gameObject);
                        }
                        break;
                    case 4:
                        Debug.Log("Aqui es el SuperPowerUp");
                        playerComponent.EnableSuperPowerUp();
                        Destroy(this.gameObject);
                        break;


                }

                AudioSource.PlayClipAtPoint(_audioPowerUp, Camera.main.transform.position, 1.0f);
                //debe de continuar el powerup si tiene mas de 3 vidas en caso contrario no

                    
            }
            else
            {
                Debug.Log("PowerUp.cs: OYE QUE TE HAS EQUIVOCAO DE OBJETO, CAMBIALO");
            }


        }

        


    }

}
