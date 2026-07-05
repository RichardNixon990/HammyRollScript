using UnityEngine;

public class CoinScript : MonoBehaviour
{
    [SerializeField] private int CoinValue = 1;
    [SerializeField] private float rotationSpeed = 10f;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            
            if(GameManager.Instance != null) 
            {
                GameManager.Instance.AddCoin(CoinValue);
            }

                AudioManager.instance.PlaySFX(AudioManager.instance.coinSound);
           

            Destroy(gameObject);

        }
    }
}
