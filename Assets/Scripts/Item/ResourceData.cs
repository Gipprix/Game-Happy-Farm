[System.Serializable]
public struct ResourceData
{
    public ResourceType type;
    public int id;
    public int amount;

    public ResourceData(ResourceType type, int id , int amount)
    {
        this.type = type;
        this.amount = amount;
        this.id = id;
    }
}