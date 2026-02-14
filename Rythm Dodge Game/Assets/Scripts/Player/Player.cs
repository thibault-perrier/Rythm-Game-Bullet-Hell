using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private int MaxHearts = 3;
    private int _hearts;
    public bool IsAlive => _hearts > 0;

    void Start()
    {
        _hearts = MaxHearts;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Projectile"))
        {
            DoHit();
        }
    }

    private void DoHit()
    {
        Debug.Log("Touched");
        _hearts -= 1;

        if (_hearts == 0)
            DoDeath();
    }

    private void DoDeath()
    {
        Debug.Log("Play Death Anim");
    }
}
