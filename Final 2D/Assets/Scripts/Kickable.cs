using UnityEngine;

// Add an enum to represent an item's rarity.
public enum itemRarity
{
    common, rare, epic
}

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _explosionVfxPrefab;
    // Add a member variable to represent this item's rarity.
    [SerializeField] private itemRarity _objectRarity;

    private bool _wasKicked;
    private GameController _gameController;
    private float inertia = 8.0f;

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Start ()
    {
        _gameController = GameObject.FindAnyObjectByType<GameController>();
    }

    // ------------------------------------------------------------------------
    public void Kick(Vector3 force)
    {
        // Add the input force to the rigidbody to make the item fly.
        // Let the GameController know this object was kicked.
        // Set the 'was kicked' flag.

        if(_wasKicked == false)
        {
            _rigidbody.AddForce(force * inertia, ForceMode2D.Impulse);
            _gameController.Kicked(gameObject, _objectRarity);
            _wasKicked = true;
        }

    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // If this object was kicked, explode.
        if(_wasKicked == true)
        {
            Explode();
        }
    }

    // ------------------------------------------------------------------------
    private void Explode()
    {
        // Create the explosion VFX.
        GameObject explosion = Instantiate(_explosionVfxPrefab);
        explosion.transform.position = transform.position;

        // Destroy this item.
        Destroy(gameObject);

    }
}
