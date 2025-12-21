using UnityEngine;

public class ShootingController : MonoBehaviour
{
    public Camera mainCamera;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 30f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Vector3 direction = mainCamera.transform.forward;
        // 弾生成
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.LookRotation(direction));
        
        //弾に速度をつける
        bullet.GetComponent<Rigidbody>().linearVelocity = direction * bulletSpeed;
    }
}