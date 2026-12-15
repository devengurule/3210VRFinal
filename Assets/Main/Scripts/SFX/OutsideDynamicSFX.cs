using UnityEngine;

public class OutsideDynamicSFX : MonoBehaviour
{
    [SerializeField] private float armLength;



    private void PlayAmbientSound()
    {

    }

    private Vector3 GetRandomPoint()
    {
        float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;

        float x = armLength * Mathf.Cos(randomAngle);
        float z = armLength * Mathf.Sin(randomAngle);

        return new Vector3(x, transform.position.y, z);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(transform.position, armLength);
    }
}
