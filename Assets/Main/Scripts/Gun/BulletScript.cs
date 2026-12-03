using System.Collections;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    [SerializeField] private float bulletSpeed;
    [SerializeField] private GameObject hitParticlePrefab;

    private void Start()
    {
        StartCoroutine(TimeOut());
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name.Contains("NPC")) //Name is temporary just in case either of you are using a tag
        {
            Destroy(collision.gameObject);
        }

        if (hitParticlePrefab != null)
        {
            GameObject particles = Instantiate(hitParticlePrefab);
            particles.transform.position = transform.position;
        }

        StopAllCoroutines();
        Destroy(gameObject);
    }

    private IEnumerator TimeOut()
    {
        yield return new WaitForSeconds(5);

        Destroy(gameObject);
    }
}
