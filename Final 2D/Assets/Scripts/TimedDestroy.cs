using System.Collections.Generic;
using UnityEngine;

// Write a timer that destroys the gameobject it's attached to when time is up.
// Use this to remove your explosion VFX when they're done playing.
public class TimedDestroy : MonoBehaviour
{ 
    [SerializeField] private float _explosionTimeRemaining;
    private float _destroyTimer;

    private void OnEnable()
    {
        _destroyTimer = _explosionTimeRemaining;
    }

    private void Update()
    {
        _destroyTimer -= Time.deltaTime;
        if(_destroyTimer <= 0.0f)
        {
            Destroy(gameObject);
            Debug.Log("destroy");
        }
      
    }

}
