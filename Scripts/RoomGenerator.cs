using UnityEngine;
using System.Collections.Generic;

public class RoomGenerator : MonoBehaviour
{
    [Header("Room Settings")]
    public int width = 16;
    public int height = 16;
    public float tileSize = 0.25f;

    [Header("Prefabs")]
    public GameObject floorPrefab;
    public GameObject topShadowPrefab;
    public GameObject vaseTopPrefab; // e.g., box (2x1 size)
    public GameObject vaseBottomPrefab; // e.g., box (2x1 size)
    public GameObject enemyPrefab;

    public GameObject wallTopPrefab;
    public GameObject wallBottomPrefab;
    public GameObject wallLeftPrefab;
    public GameObject wallRightPrefab;

    public GameObject wallCornerTLPrefab;
    public GameObject wallCornerTRPrefab;
    public GameObject wallCornerBLPrefab;
    public GameObject wallCornerBRPrefab;

    public GameObject doorPrefab;

    [Header("Spawn Settings")]
    public int obstacleCount = 5;
    public int enemyCount = 3;

    private bool[,] grid; // tracks occupied tiles

    void Start()
    {
        GenerateRoom();
    }

    public void GenerateRoom()
    {
        grid = new bool[width, height];

        // Step 1: Spawn floor
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 pos = new Vector3(x * tileSize, y * tileSize, 0);
                Instantiate(floorPrefab, pos, Quaternion.identity, transform);
            }
        }

        // Step 2: Place obstacles (2x1 size)
        for (int i = 0; i < obstacleCount; i++)
        {
            PlaceObstacle();
        }

        // Step 3: Place enemies
        for (int i = 0; i < enemyCount; i++)
        {
            PlaceEnemy();
        }

        PlaceWalls();
    }

    void PlaceWalls()
    {
        int floorWidth = width;
        int floorHeight = height;

        // Corners
        Instantiate(wallCornerBLPrefab, new Vector3((-1) * tileSize, (-1) * tileSize, 0), Quaternion.identity, transform);
        Instantiate(wallCornerBRPrefab, new Vector3(floorWidth * tileSize, (-1) * tileSize, 0), Quaternion.identity, transform);
        Instantiate(wallCornerTLPrefab, new Vector3((-1) * tileSize, (floorHeight + 2) * tileSize, 0), Quaternion.identity, transform);
        Instantiate(wallCornerTRPrefab, new Vector3(floorWidth * tileSize, (floorHeight + 2) * tileSize, 0), Quaternion.identity, transform);

        // Bottom wall
        for (int x = -0; x < floorWidth; x++)
        {
            Instantiate(wallBottomPrefab, new Vector3(x * tileSize, -1 * tileSize, 0), Quaternion.identity, transform);
        }

        // Left wall
        for (int y = 0; y < floorHeight + 2; y++)
        {
            Instantiate(wallLeftPrefab, new Vector3(-1 * tileSize, y * tileSize, 0), Quaternion.identity, transform);
        }

        // Right wall
        for (int y = 0; y < floorHeight + 2; y++)
        {
            Instantiate(wallRightPrefab, new Vector3(floorWidth * tileSize, y * tileSize, 0), Quaternion.identity, transform);
        }

        // Top wall with door in middle 2 tiles
        int doorStart = (floorWidth / 2) - 1;
        int doorEnd = doorStart + 1;
        for (int x = 0; x < floorWidth; x++)
        {
            if (x == doorStart)
            {
                Instantiate(doorPrefab, new Vector3(x * tileSize, (floorHeight + 1.1875f) * tileSize, 0), Quaternion.identity, transform);
            }
            else
            {
                if (x != doorEnd)
                {
                    // Top wall extends 3 tiles deep to give 2.5D depth
                    Instantiate(wallTopPrefab, new Vector3(x * tileSize, (floorHeight + 1) * tileSize, 0), Quaternion.identity, transform);
                }
            }

            Instantiate(topShadowPrefab, new Vector3(x * tileSize, floorHeight * tileSize, 0), Quaternion.identity, transform);
        }
    }

    void PlaceObstacle()
    {
        int tries = 20;
        while (tries-- > 0)
        {
            int x = Random.Range(0, width);
            int y = Random.Range(0, height - 1); // leave space for top tile

            // Check if two vertical tiles are free
            if (!grid[x, y] && !grid[x, y + 1])
            {
                // Bottom vase piece
                Vector3 bottomPos = new Vector3(x * tileSize, y * tileSize, 0);
                Instantiate(vaseBottomPrefab, bottomPos, Quaternion.identity, transform);

                // Top vase piece
                Vector3 topPos = new Vector3(x * tileSize, (y + 1) * tileSize, 0);
                Instantiate(vaseTopPrefab, topPos, Quaternion.identity, transform);

                // Mark both as occupied
                grid[x, y] = true;
                grid[x, y + 1] = true;
                return;
            }
        }
    }

    void PlaceEnemy()
    {
        int tries = 20;
        while (tries-- > 0)
        {
            int x = Random.Range(0, width);
            int y = Random.Range(0, height);

            if (!grid[x, y])
            {
                Vector3 pos = new Vector3(x * tileSize, y * tileSize, 0);
                Instantiate(enemyPrefab, pos, Quaternion.identity, transform);
                grid[x, y] = true;
                return;
            }
        }
    }
}