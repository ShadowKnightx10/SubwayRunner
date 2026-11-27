using System.Collections;
using UnityEngine;

namespace SubwayRunner
{
    [RequireComponent(typeof(BoxCollider))]
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Lane Settings")]
        public float laneDistance = 2.5f; // Distance between lanes
        public float laneSwitchSpeed = 16f; // Snappy lane transition
        private int currentLane = 1; // 0 = Left, 1 = Middle, 2 = Right
        private float targetX = 0f;

        [Header("Movement & Speed")]
        public float initialSpeed = 13f;
        public float maxSpeed = 30f;
        public float speedAcceleration = 0.25f; // Increases forward speed over time
        public float currentSpeed;

        [Header("Jumping & Gravity")]
        public float jumpForce = 11.5f;
        public float gravity = -32f;
        private float verticalVelocity = 0f;
        private bool isGrounded = true;
        private float groundY = 0.5f; // Normal standing Y position (cube half-height)

        [Header("Sliding / Ducking")]
        public float slideDuration = 0.65f;
        private bool isSliding = false;
        private Coroutine slideCoroutine;
        private Vector3 normalScale = new Vector3(1f, 1f, 1f);
        private Vector3 slideScale = new Vector3(1f, 0.45f, 1.4f);

        [Header("State")]
        public bool isDead = false;

        private Rigidbody rb;
        private BoxCollider col;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.isKinematic = true; // Use custom kinematic controller for arcade precision
            rb.useGravity = false;
            col = GetComponent<BoxCollider>();
            col.isTrigger = true; // Trigger collisions with obstacles & coins
            currentSpeed = initialSpeed;
        }

        private void Start()
        {
            transform.position = new Vector3(0f, groundY, 0f);
            targetX = 0f;
        }

        private void Update()
        {
            if (isDead) return;

            HandleInput();
            ApplyForwardMovement();
            ApplyLaneMovement();
            ApplyVerticalPhysics();
        }

        [Header("Touch / Mobile Controls")]
        private Vector2 touchStartPos;
        private float minSwipeDistance = 35f;
        private bool isSwiping = false;

        private void HandleInput()
        {
            // 1. Keyboard Controls (PC / Editor testing)
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            {
                MoveLaneLeft();
            }
            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                MoveLaneRight();
            }
            if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space)) && isGrounded && !isSliding)
            {
                Jump();
            }
            if ((Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) && !isSliding)
            {
                Slide();
            }

            // 2. Mobile Touch / Swipe Controls (Touch & Mouse drag)
            if (Input.GetMouseButtonDown(0))
            {
                touchStartPos = Input.mousePosition;
                isSwiping = true;
            }
            else if (Input.GetMouseButtonUp(0) && isSwiping)
            {
                isSwiping = false;
                Vector2 touchEndPos = Input.mousePosition;
                Vector2 swipeDelta = touchEndPos - touchStartPos;

                if (swipeDelta.magnitude >= minSwipeDistance)
                {
                    float absX = Mathf.Abs(swipeDelta.x);
                    float absY = Mathf.Abs(swipeDelta.y);

                    if (absX > absY)
                    {
                        // Horizontal Swipe
                        if (swipeDelta.x > 0)
                            MoveLaneRight();
                        else
                            MoveLaneLeft();
                    }
                    else
                    {
                        // Vertical Swipe
                        if (swipeDelta.y > 0 && isGrounded && !isSliding)
                            Jump();
                        else if (swipeDelta.y < 0 && !isSliding)
                            Slide();
                    }
                }
            }
        }

        private void MoveLaneLeft()
        {
            if (currentLane > 0)
            {
                currentLane--;
                targetX = (currentLane - 1) * laneDistance;
            }
        }

        private void MoveLaneRight()
        {
            if (currentLane < 2)
            {
                currentLane++;
                targetX = (currentLane - 1) * laneDistance;
            }
        }

        private void Jump()
        {
            verticalVelocity = jumpForce;
            isGrounded = false;
        }

        private void Slide()
        {
            if (!isGrounded)
            {
                verticalVelocity = -jumpForce * 1.5f;
            }
            StartSlide();
        }

        private void ApplyForwardMovement()
        {
            // Gradually accelerate
            if (currentSpeed < maxSpeed)
            {
                currentSpeed += speedAcceleration * Time.deltaTime;
            }

            // Move forward along Z
            transform.position += Vector3.forward * currentSpeed * Time.deltaTime;
        }

        private void ApplyLaneMovement()
        {
            // Smoothly move towards target X lane position
            Vector3 pos = transform.position;
            float prevX = pos.x;
            pos.x = Mathf.MoveTowards(pos.x, targetX, laneSwitchSpeed * Time.deltaTime);
            transform.position = pos;

            // Dynamic banking / tilt when switching lanes (arcade game feel)
            float xVelocity = (pos.x - prevX) / Mathf.Max(Time.deltaTime, 0.001f);
            float targetZRot = Mathf.Clamp(-xVelocity * 1.2f, -18f, 18f);
            Quaternion targetRot = Quaternion.Euler(0f, 0f, targetZRot);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 12f);
        }

        private void ApplyVerticalPhysics()
        {
            if (!isGrounded)
            {
                verticalVelocity += gravity * Time.deltaTime;
                Vector3 pos = transform.position;
                pos.y += verticalVelocity * Time.deltaTime;

                float currentGroundY = isSliding ? (slideScale.y * 0.5f) : groundY;

                if (pos.y <= currentGroundY)
                {
                    pos.y = currentGroundY;
                    verticalVelocity = 0f;
                    isGrounded = true;
                }

                transform.position = pos;
            }
        }

        private void StartSlide()
        {
            if (slideCoroutine != null) StopCoroutine(slideCoroutine);
            slideCoroutine = StartCoroutine(SlideRoutine());
        }

        private IEnumerator SlideRoutine()
        {
            isSliding = true;
            transform.localScale = slideScale;

            if (isGrounded)
            {
                Vector3 p = transform.position;
                p.y = slideScale.y * 0.5f;
                transform.position = p;
            }

            yield return new WaitForSeconds(slideDuration);

            transform.localScale = normalScale;

            if (isGrounded)
            {
                Vector3 p = transform.position;
                p.y = groundY;
                transform.position = p;
            }

            isSliding = false;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (isDead) return;

            // Check if hit obstacle
            if (other.GetComponent<Obstacle>() != null || other.GetComponentInParent<Obstacle>() != null)
            {
                Die();
            }
            // Check if collected coin
            else if (other.GetComponent<Coin>() != null)
            {
                Coin coin = other.GetComponent<Coin>();
                coin.Collect();
            }
        }

        public void Die()
        {
            if (isDead) return;
            isDead = true;
            currentSpeed = 0f;

            // Visual crash feedback: flash red and tilt
            Renderer rend = GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material.color = new Color(1f, 0.2f, 0.2f);
            }
            transform.rotation = Quaternion.Euler(20f, 0f, -25f);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnPlayerDied();
            }
        }
    }
}
