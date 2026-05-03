using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{

    [SerializeField] private int mapWidth = 40;
    [SerializeField] private int mapHeight = 25;

    [SerializeField] private int roomCount = 5;

    [SerializeField] private int minRoomSize = 4;
    [SerializeField] private int maxRoomSize = 8;

    [SerializeField] private int maxRoomCreateCount = 10;

    private int[,] map;

    // Start is called before the first frame update
    void Start()
    {
        MapGenerate();

        PrintMapToConsole();
    }

    private void MapGenerate()
    {
        map = new int[mapWidth, mapHeight];

        for(int i = 0; i < roomCount; i++)
        {
            CreateRoom();
        }
    }

    private void CreateRoom()
    {
        for(int i = 0; i < maxRoomCreateCount; i++)
        {
            int roomWidth = Random.Range(minRoomSize, maxRoomSize + 1);
            int roomHeight = Random.Range(minRoomSize, maxRoomSize + 1);

            int roomX = Random.Range(1, mapWidth - roomWidth - 1);
            int roomY = Random.Range(1, mapHeight - roomHeight - 1);

            if (IsOverlapping(roomX, roomY, roomWidth, roomHeight)) continue;

            for(int x = roomX; x < roomX + roomWidth; x++)
            {
                for(int y = roomY; y < roomY + roomHeight; y++)
                {
                    map[x, y] = 1;
                }
            }

            return;
        }
    }

    private bool IsOverlapping(int roomX, int roomY, int roomWidth, int roomHeight)
    {
        for(int x = roomX -1; x < roomX + roomWidth + 1; x++)
        {
            for(int y = roomY - 1; y < roomY + roomHeight + 1; y++)
            {
                if(x < 0 || x >= mapWidth || y < 0 || y >= mapHeight) continue;

                if(map[x, y] == 1)
                {
                    return true;
                }
            }
        }
        return false;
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
