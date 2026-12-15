using UnityEngine;

public class AmmoScript : MonoBehaviour
{
    [SerializeField] private GameObject bulletObject;
    [SerializeField] private int bullets;

    public int BulletCount()
    {
        return bullets;
    }

    public void UseBullet()
    {
        if (bullets < 1) return;

        bullets--;

        if (bullets < 1) if (bulletObject.activeSelf) bulletObject.SetActive(false);
    }
}
