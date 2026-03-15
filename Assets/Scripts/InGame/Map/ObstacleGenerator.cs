using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleGenerator : MonoBehaviour
{
    [SerializeField] private int generateNum;
    [SerializeField] private List<Transform> generatePoints;
    [SerializeField] private List<Obstacle> obstacleList = new();
    
    private void Awake()
    {
        bool[] pointList = new bool[generatePoints.Count];

        for (int i = 0; i < generateNum; i++)
        {
            Obstacle obstaclePref = obstacleList[UnityEngine.Random.Range(0, obstacleList.Count)];
            int randomPointIndex = UnityEngine.Random.Range(0, generatePoints.Count);
            if (pointList[randomPointIndex]) continue;

            Obstacle obstacleOb = Instantiate(obstaclePref, transform);
            obstacleOb.transform.position = new Vector3(
                generatePoints[randomPointIndex].position.x,
                obstaclePref.GenerateY,
                generatePoints[randomPointIndex].position.z 
                );
            pointList[randomPointIndex] = true;
        }
    }
}
