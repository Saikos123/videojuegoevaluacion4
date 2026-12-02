using UnityEngine;

public class BonificadorTiempo : MonoBehaviour
{
    public float segundosExtra = 15f;
    public float velocidadGiro = 90f;

    void Update()
    {
        // Giro visual para distinguirlo de las monedas normales
        transform.Rotate(Vector3.up * velocidadGiro * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Verifica si lo tocó la pelota (por Tag "Player" o si tiene Rigidbody)
        if (other.CompareTag("Player") || other.attachedRigidbody != null)
        {
            if (UIYTimerManager.instancia != null)
            {
                UIYTimerManager.instancia.SumarTiempo(segundosExtra);
            }
            gameObject.SetActive(false);
        }
    }
}