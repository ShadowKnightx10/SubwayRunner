using UnityEngine;

namespace SubwayRunner
{
    public class Coin : MonoBehaviour
    {
        public float rotationSpeed = 150f;
        public float bobSpeed = 4f;
        public float bobHeight = 0.15f;
        private Vector3 startPos;
        private bool collected = false;

        private void Start()
        {
            startPos = transform.position;
        }

        private void Update()
        {
            if (collected) return;

            // Rotate
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

            // Bob up and down
            float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }

        public void Collect()
        {
            if (collected) return;
            collected = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddCoin();
            }

            // Quick scale down animation before destroying
            Destroy(gameObject);
        }
    }
}
