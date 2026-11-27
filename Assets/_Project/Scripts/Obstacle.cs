using UnityEngine;

namespace SubwayRunner
{
    public enum ObstacleType
    {
        LowHurdle,   // Can be jumped over or dodged by switching lanes
        HighBarrier, // Can be slid under or dodged by switching lanes
        TallBlock    // Must be dodged by switching lanes
    }

    public class Obstacle : MonoBehaviour
    {
        public ObstacleType obstacleType = ObstacleType.TallBlock;
    }
}
