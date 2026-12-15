using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    [SerializeField] private float bulletSpeed;
    [SerializeField] private GameObject hitParticlePrefab;
    private List<I_Items> m_AllTrackingSpawns = new List<I_Items>();

    private void Start()
    {
        StartCoroutine(TimeOut());

     
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name.Contains("NPC")) //Name is temporary just in case either of you are using a tag
        {
            Destroy(collision.gameObject);

            // This finds all objects that use the scan interface.
            MonoBehaviour[] allScripts = FindObjectsByType<MonoBehaviour>();

            for (int i = 0; i < allScripts.Length; i++)
            {
                if (allScripts[i] is I_Items && allScripts[i] != this)
                    m_AllTrackingSpawns.Add(allScripts[i] as I_Items);
            }

            for (int i = 0; i < m_AllTrackingSpawns.Count; i++)
            {
                m_AllTrackingSpawns[i].CustomerExited();
            }

        }

        if (hitParticlePrefab != null || collision.gameObject.tag != "Gun" || collision.gameObject.tag != "Player")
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
