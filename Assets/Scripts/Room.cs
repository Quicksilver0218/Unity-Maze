class Room
{
    public readonly int x, y, z;
    public bool forward, right, up;
    public int distance, branch;

    public Room(int x, int y, int z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }
}
