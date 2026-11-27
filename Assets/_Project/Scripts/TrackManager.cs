using System.Collections.Generic;
using UnityEngine;

namespace SubwayRunner
{
    public class TrackManager : MonoBehaviour
    {
        [Header("Target & Spawning")]
        public Transform player;
        public float segmentLength = 36f;
        public int initialSegments = 6;
        public float laneDistance = 2.5f;

        [Header("Materials")]
        public Material roadMaterial;
        public Material laneMarkMaterial;
        public Material curbMaterial;
        public Material obstacleMaterial;
        public Material highBarrierMaterial;
        public Material coinMaterial;

        private float spawnZ = 0f;
        private int segmentsSpawned = 0;
        private List<GameObject> activeSegments = new List<GameObject>();

        private void Start()
        {
            InitializeMaterials();

            // Spawn initial track
            for (int i = 0; i < initialSegments; i++)
            {
                // First 2 segments are safe (no obstacles)
                bool isSafe = (i < 2);
                SpawnSegment(isSafe);
            }
        }

        private void Update()
        {
            if (player == null) return;

            // When player passes the oldest segment, recycle/remove it and spawn next
            if (player.position.z - segmentLength > activeSegments[0].transform.position.z)
            {
                Destroy(activeSegments[0]);
                activeSegments.RemoveAt(0);
                SpawnSegment(false);
            }
        }

        private void InitializeMaterials()
        {
            Shader standardShader = Shader.Find("Standard");

            if (roadMaterial == null)
            {
                roadMaterial = new Material(standardShader) { name = "RoadMat", color = new Color(0.12f, 0.13f, 0.16f) };
            }
            if (laneMarkMaterial == null)
            {
                laneMarkMaterial = new Material(standardShader) { name = "LaneMarkMat", color = new Color(0.9f, 0.9f, 0.95f) };
            }
            if (curbMaterial == null)
            {
                curbMaterial = new Material(standardShader) { name = "CurbMat", color = new Color(0.25f, 0.28f, 0.35f) };
            }
            if (obstacleMaterial == null)
            {
                obstacleMaterial = new Material(standardShader) { name = "ObstacleMat", color = new Color(0.95f, 0.22f, 0.22f) }; // Red
            }
            if (highBarrierMaterial == null)
            {
                highBarrierMaterial = new Material(standardShader) { name = "HighBarrierMat", color = new Color(1f, 0.55f, 0.1f) }; // Orange/Yellow stripe
            }
            if (coinMaterial == null)
            {
                coinMaterial = new Material(standardShader) { name = "CoinMat", color = new Color(1f, 0.85f, 0.15f) }; // Gold
            }
        }

        private void SpawnSegment(bool isSafe)
        {
            GameObject segment = new GameObject($"Segment_{segmentsSpawned}");
            segment.transform.position = new Vector3(0f, 0f, spawnZ);
            segment.transform.parent = transform;

            // 1. Road base
            GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "Road";
            road.transform.parent = segment.transform;
            road.transform.localPosition = new Vector3(0f, -0.2f, segmentLength * 0.5f);
            road.transform.localScale = new Vector3(8.5f, 0.4f, segmentLength);
            road.GetComponent<Renderer>().sharedMaterial = roadMaterial;
            // Disable collider on road mesh since player uses custom kinematic controller
            Destroy(road.GetComponent<Collider>());

            // 2. Side Curbs
            CreateCurb(segment.transform, -4.3f);
            CreateCurb(segment.transform, 4.3f);

            // 3. Lane dashed strips
            CreateLaneStrip(segment.transform, -1.25f);
            CreateLaneStrip(segment.transform, 1.25f);

            // 4. Obstacles & Coins
            if (!isSafe)
            {
                SpawnObstaclePattern(segment.transform, 12f);
                SpawnObstaclePattern(segment.transform, 24f);
            }

            activeSegments.Add(segment);
            spawnZ += segmentLength;
            segmentsSpawned++;
        }

        private void CreateCurb(Transform parent, float xPos)
        {
            GameObject curb = GameObject.CreatePrimitive(PrimitiveType.Cube);
            curb.name = "Curb";
            curb.transform.parent = parent;
            curb.transform.localPosition = new Vector3(xPos, 0.25f, segmentLength * 0.5f);
            curb.transform.localScale = new Vector3(0.4f, 0.6f, segmentLength);
            curb.GetComponent<Renderer>().sharedMaterial = curbMaterial;
            Destroy(curb.GetComponent<Collider>());
        }

        private void CreateLaneStrip(Transform parent, float xPos)
        {
            // Dashed strips
            int dashes = 6;
            float step = segmentLength / dashes;
            for (int i = 0; i < dashes; i++)
            {
                GameObject strip = GameObject.CreatePrimitive(PrimitiveType.Cube);
                strip.name = "Strip";
                strip.transform.parent = parent;
                strip.transform.localPosition = new Vector3(xPos, 0.01f, i * step + step * 0.5f);
                strip.transform.localScale = new Vector3(0.12f, 0.02f, step * 0.5f);
                strip.GetComponent<Renderer>().sharedMaterial = laneMarkMaterial;
                Destroy(strip.GetComponent<Collider>());
            }
        }

        private void SpawnObstaclePattern(Transform parent, float localZ)
        {
            // Pattern choice:
            // 0: One tall block (1 lane blocked, 2 free)
            // 1: Two tall blocks (2 lanes blocked, 1 free - classic lane weave!)
            // 2: One low hurdle (jumpable or dodgeable) + coins over it
            // 3: One high barrier (slideable or dodgeable)
            // 4: Clean coin lane
            int pattern = Random.Range(0, 5);

            int freeLane = Random.Range(0, 3); // 0=Left, 1=Middle, 2=Right

            switch (pattern)
            {
                case 0:
                    // 1 Tall block in a random blocked lane
                    int blockLane = (freeLane + 1) % 3;
                    CreateTallBlock(parent, GetLaneX(blockLane), localZ);
                    SpawnCoinRow(parent, GetLaneX(freeLane), localZ - 4f, 4);
                    break;

                case 1:
                    // 2 Tall blocks, leaving 1 lane open
                    for (int l = 0; l < 3; l++)
                    {
                        if (l != freeLane)
                        {
                            CreateTallBlock(parent, GetLaneX(l), localZ);
                        }
                    }
                    SpawnCoinRow(parent, GetLaneX(freeLane), localZ - 4f, 4);
                    break;

                case 2:
                    // Low hurdle on 1 or 2 lanes, with coins arcing over
                    int hurdleLane = Random.Range(0, 3);
                    CreateLowHurdle(parent, GetLaneX(hurdleLane), localZ);
                    SpawnCoinArc(parent, GetLaneX(hurdleLane), localZ);
                    break;

                case 3:
                    // High barrier (requires slide or lane switch)
                    int barrierLane = Random.Range(0, 3);
                    CreateHighBarrier(parent, GetLaneX(barrierLane), localZ);
                    break;

                case 4:
                    // Generous coin trail
                    SpawnCoinRow(parent, GetLaneX(freeLane), localZ - 6f, 5);
                    break;
            }
        }

        private float GetLaneX(int laneIndex)
        {
            return (laneIndex - 1) * laneDistance;
        }

        private void CreateTallBlock(Transform parent, float xPos, float zPos)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = "Obstacle_TallBlock";
            block.transform.parent = parent;
            block.transform.localPosition = new Vector3(xPos, 1.25f, zPos);
            block.transform.localScale = new Vector3(1.8f, 2.5f, 1.5f);
            block.GetComponent<Renderer>().sharedMaterial = obstacleMaterial;

            BoxCollider col = block.GetComponent<BoxCollider>();
            col.isTrigger = true;

            Obstacle obs = block.AddComponent<Obstacle>();
            obs.obstacleType = ObstacleType.TallBlock;
        }

        private void CreateLowHurdle(Transform parent, float xPos, float zPos)
        {
            GameObject hurdle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hurdle.name = "Obstacle_LowHurdle";
            hurdle.transform.parent = parent;
            hurdle.transform.localPosition = new Vector3(xPos, 0.35f, zPos);
            hurdle.transform.localScale = new Vector3(2.0f, 0.7f, 0.6f);
            hurdle.GetComponent<Renderer>().sharedMaterial = obstacleMaterial;

            BoxCollider col = hurdle.GetComponent<BoxCollider>();
            col.isTrigger = true;

            Obstacle obs = hurdle.AddComponent<Obstacle>();
            obs.obstacleType = ObstacleType.LowHurdle;
        }

        private void CreateHighBarrier(Transform parent, float xPos, float zPos)
        {
            GameObject barrier = new GameObject("Obstacle_HighBarrier");
            barrier.transform.parent = parent;
            barrier.transform.localPosition = new Vector3(xPos, 0f, zPos);

            // Left post
            GameObject postL = GameObject.CreatePrimitive(PrimitiveType.Cube);
            postL.transform.parent = barrier.transform;
            postL.transform.localPosition = new Vector3(-1.0f, 0.75f, 0f);
            postL.transform.localScale = new Vector3(0.2f, 1.5f, 0.2f);
            postL.GetComponent<Renderer>().sharedMaterial = curbMaterial;
            Destroy(postL.GetComponent<Collider>());

            // Right post
            GameObject postR = GameObject.CreatePrimitive(PrimitiveType.Cube);
            postR.transform.parent = barrier.transform;
            postR.transform.localPosition = new Vector3(1.0f, 0.75f, 0f);
            postR.transform.localScale = new Vector3(0.2f, 1.5f, 0.2f);
            postR.GetComponent<Renderer>().sharedMaterial = curbMaterial;
            Destroy(postR.GetComponent<Collider>());

            // Overhead Crossbar (bottom at 0.65m, player standing top is 1.0m, sliding top is 0.45m)
            GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bar.name = "Crossbar";
            bar.transform.parent = barrier.transform;
            bar.transform.localPosition = new Vector3(0f, 1.0f, 0f);
            bar.transform.localScale = new Vector3(2.2f, 0.7f, 0.4f);
            bar.GetComponent<Renderer>().sharedMaterial = highBarrierMaterial;

            BoxCollider col = bar.GetComponent<BoxCollider>();
            col.isTrigger = true;

            Obstacle obs = bar.AddComponent<Obstacle>();
            obs.obstacleType = ObstacleType.HighBarrier;
        }

        private void SpawnCoinRow(Transform parent, float xPos, float startZ, int count)
        {
            float spacing = 2.0f;
            for (int i = 0; i < count; i++)
            {
                CreateCoin(parent, new Vector3(xPos, 0.6f, startZ + i * spacing));
            }
        }

        private void SpawnCoinArc(Transform parent, float xPos, float hurdleZ)
        {
            // Arc over hurdle: 3 coins
            CreateCoin(parent, new Vector3(xPos, 0.7f, hurdleZ - 2.0f));
            CreateCoin(parent, new Vector3(xPos, 1.6f, hurdleZ));
            CreateCoin(parent, new Vector3(xPos, 0.7f, hurdleZ + 2.0f));
        }

        private void CreateCoin(Transform parent, Vector3 localPos)
        {
            GameObject coinObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            coinObj.name = "Coin";
            coinObj.transform.parent = parent;
            coinObj.transform.localPosition = localPos;
            coinObj.transform.localScale = new Vector3(0.45f, 0.45f, 0.15f);
            coinObj.GetComponent<Renderer>().sharedMaterial = coinMaterial;

            BoxCollider col = coinObj.GetComponent<BoxCollider>();
            col.isTrigger = true;

            coinObj.AddComponent<Coin>();
        }
    }
}
