using UnityEngine;

public class AmmoScript : MonoBehaviour
{
    [SerializeField] private int bullets;

    public int BulletCount()
    {
        return bullets;
    }

    public void UseBullet()
    {
        if (bullets < 1) return;
        bullets--;
    }
}
