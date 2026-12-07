using UnityEngine;

// Add an enum to represent an item's rarity.
public enum Rarity
{
    Common, Uncommon, Rare
}

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _explosionVfxPrefab;
    [SerializeField] private Rarity _rarity = Rarity.Common;
    // Add a member variable to represent this item's rarity.

    private bool _wasKicked;
    private GameController _gameController;

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Start ()
    {
        _gameController = UnityEngine.Object.FindAnyObjectByType<GameController>();
    }

    // ------------------------------------------------------------------------
    public void Kick(Vector3 force)
    {
        // Set the 'was kicked' flag.

        // Add the input force to the rigidbody to make the item fly.

        // Let the GameController know this object was kicked.

        if (_wasKicked)
        {
            Explode();
        }

        _wasKicked = true;
        _rigidbody.AddForce(
            new Vector2(force.x, force.y),
            ForceMode2D.Impulse
        );
        _gameController.Kicked(gameObject, _rarity);
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // If this object was kicked, explode.
    }

    // ------------------------------------------------------------------------
    private void Explode()
    {
        // Create the explosion VFX.
        if (_explosionVfxPrefab != null)
        {
            Instantiate(_explosionVfxPrefab, transform.position, Quaternion.identity);
        }
        // Destroy this item.
        Destroy(gameObject);
    }
}
