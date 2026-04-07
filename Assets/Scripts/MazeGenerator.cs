using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [SerializeField]
    private GameObject roomPrefab, roomRPrefab, roomUPrefab, roomFPrefab, roomRUPrefab, roomUFPrefab, roomRFPrefab, roomRUFPrefab;
    [SerializeField]
    private GameObject stairsPrefab;
    [SerializeField]
    private GameObject wallLPrefab, wallBPrefab;
    [SerializeField]
    private GameObject ground, target;
    [SerializeField]
    private float roomSize, roomHeight, roomSpaceSize;
    [SerializeField]
    private int branchLimit = 2;
    
    void Start()
    {
        int width = StartSceneManager.Width, height = StartSceneManager.Height, length = StartSceneManager.Length;
        Room[] rooms = GenerateMaze(width, height, length);
        Room maxDistanceRoom = rooms[0];
        foreach (Room room in rooms)
        {
            if (room.up)
            {
                if (room.right)
                    if (room.forward)
                        Instantiate(roomRUFPrefab, new Vector3(room.x * roomSize, room.y * roomHeight, room.z * roomSize), Quaternion.identity);
                    else
                        Instantiate(roomRUPrefab, new Vector3(room.x * roomSize, room.y * roomHeight, room.z * roomSize), Quaternion.identity);
                else if (room.forward)
                    Instantiate(roomUFPrefab, new Vector3(room.x * roomSize, room.y * roomHeight, room.z * roomSize), Quaternion.identity);
                else
                    Instantiate(roomUPrefab, new Vector3(room.x * roomSize, room.y * roomHeight, room.z * roomSize), Quaternion.identity);
                Instantiate(stairsPrefab, new Vector3(room.x * roomSize + roomSpaceSize / 2, room.y * roomHeight, room.z * roomSize + roomSpaceSize / 2), Quaternion.Euler(0, Random.Range(0, 4) * 90, 0));
            }
            else if (room.right)
                if (room.forward)
                    Instantiate(roomRFPrefab, new Vector3(room.x * roomSize, room.y * roomHeight, room.z * roomSize), Quaternion.identity);
                else
                    Instantiate(roomRPrefab, new Vector3(room.x * roomSize, room.y * roomHeight, room.z * roomSize), Quaternion.identity);
            else if (room.forward)
                Instantiate(roomFPrefab, new Vector3(room.x * roomSize, room.y * roomHeight, room.z * roomSize), Quaternion.identity);
            else
                Instantiate(roomPrefab, new Vector3(room.x * roomSize, room.y * roomHeight, room.z * roomSize), Quaternion.identity);
            if (room.distance > maxDistanceRoom.distance)
                maxDistanceRoom = room;
        }
        target.transform.position = new Vector3(maxDistanceRoom.x * roomSize + roomSpaceSize / 2, maxDistanceRoom.y * roomHeight, maxDistanceRoom.z * roomSize + roomSpaceSize / 2);
        target.SetActive(true);
        for (int y = 0; y < height; y++)
        {
            for (int z = 0; z < length; z++)
                if (y != 0 || z != 0)
                    Instantiate(wallLPrefab, new Vector3(0, roomHeight * y, roomSize * z), Quaternion.identity);
            for (int x = 0; x < width; x++)
                if (y != 0 || x != 0)
                    Instantiate(wallBPrefab, new Vector3(roomSize * x, roomHeight * y, 0), Quaternion.identity);
        }
        ground.transform.localScale = roomSize / 10 * new Vector3(width, 1, length);
        ground.transform.position = new Vector3(width * roomSize / 2, 0, length * roomSize / 2);
    }

    Room[] GenerateMaze(int width, int height, int length)
    {
        Room[] rooms = new Room[width * height * length];
        for (int i = 0; i < width; i++)
            for (int j = 0; j < height; j++)
                for (int k = 0; k < length; k++)
                    rooms[i * height * length + j * length + k] = new(i, j, k);
        HashSet<Room> remainingRooms = new(rooms.Skip(1).Take(rooms.Length - 1));
        List<(Room, Room)> availableCorridors = new();
        if (width > 1)
            availableCorridors.Add((rooms[0], rooms[height * length]));
        if (height > 1)
            availableCorridors.Add((rooms[0], rooms[length]));
        if (length > 1)
            availableCorridors.Add((rooms[0], rooms[1]));
        while (availableCorridors.Count > 0)
        {
            (Room from, Room to) = availableCorridors[Random.Range(0, availableCorridors.Count)];
            if (from.x != to.x)
            {
                if (from.x < to.x)
                    from.right = true;
                else
                    to.right = true;
            }
            else if (from.y != to.y)
            {
                if (from.y < to.y)
                    from.up = true;
                else
                    to.up = true;
            }
            else
            {
                if (from.z < to.z)
                    from.forward = true;
                else
                    to.forward = true;
            }
            to.distance = from.distance + 1;
            remainingRooms.Remove(to);
            for (int i = availableCorridors.Count - 1; i >= 0; i--)
                if (availableCorridors[i].Item2 == to)
                    availableCorridors.RemoveAt(i);
            from.branch++;
            if (from.branch >= branchLimit)
                for (int i = availableCorridors.Count - 1; i >= 0; i--)
                    if (availableCorridors[i].Item1 == from)
                        availableCorridors.RemoveAt(i);
            if (to.x - 1 >= 0)
            {
                Room room = rooms[(to.x - 1) * height * length + to.y * length + to.z];
                if (remainingRooms.Contains(room))
                    availableCorridors.Add((to, room));
            }
            if (to.x + 1 < width)
            {
                Room room = rooms[(to.x + 1) * height * length + to.y * length + to.z];
                if (remainingRooms.Contains(room))
                    availableCorridors.Add((to, room));
            }
            if (to.y - 1 >= 0)
            {
                Room room = rooms[to.x * height * length + (to.y - 1) * length + to.z];
                if (remainingRooms.Contains(room))
                    availableCorridors.Add((to, room));
            }
            if (to.y + 1 < height)
            {
                Room room = rooms[to.x * height * length + (to.y + 1) * length + to.z];
                if (remainingRooms.Contains(room))
                    availableCorridors.Add((to, room));
            }
            if (to.z - 1 >= 0)
            {
                Room room = rooms[to.x * height * length + to.y * length + to.z - 1];
                if (remainingRooms.Contains(room))
                    availableCorridors.Add((to, room));
            }
            if (to.z + 1 < length)
            {
                Room room = rooms[to.x * height * length + to.y * length + to.z + 1];
                if (remainingRooms.Contains(room))
                    availableCorridors.Add((to, room));
            }
        }
        return rooms;
    }
}
