using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletController : MonoBehaviour
{
    [SerializeField] private GameObject bulletDecal;
    [SerializeField] private float bulletSpeed = 20f;
    private float bulletLifeTime = 4f;

    public Vector3 target {  get; set; }
    public bool hit {  get; set; }


    private void OnEnable()
    {
        Destroy(gameObject, bulletLifeTime);
    }
    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, Time.deltaTime * bulletSpeed);
        if (!hit && Vector3.Distance(transform.position, target) < 0.01f)
        {
            Destroy(gameObject);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        ContactPoint contact = collision.GetContact(0);
        GameObject.Instantiate(bulletDecal, contact.point + contact.normal * 0.0001f, Quaternion.LookRotation(contact.normal));
        Destroy(gameObject);
    }
}
