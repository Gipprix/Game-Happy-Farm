[System.Serializable]
public struct ResourceData
{
    public string type;
    public int amount;

    public ResourceData(ResourceType type, int amount)
    {
        this.type = type.ToString();
        this.amount = amount;
    }

    public ResourceType GetResourceType()
    {
        return (ResourceType)System.Enum.Parse(typeof(ResourceType), type);
    }
}