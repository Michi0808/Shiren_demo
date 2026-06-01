using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DungeonGenerator : MonoBehaviour
{

    // wall and floor sprites
    [SerializeField] private TileBase wallTile;
    [SerializeField] private TileBase floorTile;

    // Set the map size
    [SerializeField] private int mapWidth = 40;
    [SerializeField] private int mapHeight = 25;

    // Set the number of rooms
    [SerializeField] private int roomCount = 5;

    // Set the room size range
    [SerializeField] private int minRoomSize = 4;
    [SerializeField] private int maxRoomSize = 8;

    // Set the maximum number of attempts to create a room
    [SerializeField] private int maxRoomCreateCount = 10;

    // Store the map data as a 2D array
    private int[,] map;

    // Store the center points of the rooms
    private readonly List<Vector2Int> roomCenters = new List<Vector2Int>();

    // wall and floor Tilemap
    [SerializeField] private Tilemap wallTilemap;
    [SerializeField] private Tilemap floorTilemap;

    // Start is called before the first frame update
    void Start()
    {
        MapGenerate();

        PrintMapToConsole();
    }

    private void MapGenerate()
    {
        // Initialize the map
        map = new int[mapWidth, mapHeight];

        // Clear the room center list
        roomCenters.Clear();

        for(int i = 0; i < roomCount; i++)
        {
            CreateRoom();
        }

        // Create corridors
        ConnectRoomsInOrder();

        // Display Tiles
        InstantiateTile();
    }

    private void CreateRoom()
    {
        for(int i = 0; i < maxRoomCreateCount; i++)
        {
            // Decide the room size
            int roomWidth = Random.Range(minRoomSize, maxRoomSize + 1);
            int roomHeight = Random.Range(minRoomSize, maxRoomSize + 1);

            // Decide the room position
            int roomX = Random.Range(1, mapWidth - roomWidth - 1);
            int roomY = Random.Range(1, mapHeight - roomHeight - 1);

            // Check if the room overlaps another room
            if (IsOverlapping(roomX, roomY, roomWidth, roomHeight)) continue;

            for(int x = roomX; x < roomX + roomWidth; x++)
            {
                for(int y = roomY; y < roomY + roomHeight; y++)
                {
                    // Use 1 to represent a floor tile
                    map[x, y] = 1;
                }
            }

            // Save the center point
            int currentX = roomX + roomWidth / 2;
            int currentY = roomY + roomHeight / 2;
            roomCenters.Add(new Vector2Int(currentX, currentY));

            return;
        }
    }

    private bool IsOverlapping(int roomX, int roomY, int roomWidth, int roomHeight)
    {
        for(int x = roomX -1; x < roomX + roomWidth + 1; x++)
        {
            for(int y = roomY - 1; y < roomY + roomHeight + 1; y++)
            {
                // Check if the position is outside the map
                if(x < 0 || x >= mapWidth || y < 0 || y >= mapHeight) continue;

                // Check if there is already a floor tile in the room area
                if(map[x, y] == 1)
                {
                    // overlapping
                    return true;
                }
            }
        }
        // not overlapping
        return false;
    }

    // Connect rooms in the order they were created
    private void ConnectRoomsInOrder()
    {
        // Do nothing if there is only one room
        if(roomCenters.Count < 2) return;

        for(int i = 0; i < roomCenters.Count - 1; i++)
        {
            Vector2Int fromRoom = roomCenters[i];
            Vector2Int toRoom = roomCenters[i + 1];
            CarveCorridorL(fromRoom, toRoom);
        }
    }

    private void CarveCorridorL(Vector2Int from, Vector2Int to)
    {
        // Create a corridor along the x-axis
        // Check whether the target is to the left or right of the start point, then place floor tiles
        int xStep = from.x <= to.x ? 1 : -1;
        for (int x = from.x; x != to.x; x += xStep)
        {
            map[x, from.y] = 1;
        }

        // Place a floor tile at the L-shaped corner
        map[to.x, from.y] = 1;

        // Create a corridor along the y-axis
        int yStep = from.y <= to.y ? 1 : -1;
        for (int y = from.y; y != to.y; y += yStep)
        {
            map[to.x, y] = 1;
        }

        // Place a floor tile at the destination
        map[to.x, to.y] = 1;
    }

    // Places tiles based on the contents of the map
    private void InstantiateTile()
    {
        // Clear the tilemaps because the map will be regenerated
        wallTilemap.ClearAllTiles();
        floorTilemap.ClearAllTiles();

        for (int x = 0; x < mapWidth; x++)
        {
            for(int y = 0; y < mapHeight; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);

                if (map[x, y] == 1)
                {
                    // Place a floor tile
                    floorTilemap.SetTile(pos, floorTile);
                }
                else
                {
                    // Place a wall tile
                    wallTilemap.SetTile(pos, wallTile);
                }
            }
        }
    }
    public void PrintMapToConsole()
    {
        for(int y = mapHeight - 1; y >= 0; y--)
        {
            string line = "";
            for (int x = 0; x < mapWidth; x++)
            {
                line += map[x, y] == 1 ? "■" : "□";
            }
            Debug.Log(line);
        }
    }
}
