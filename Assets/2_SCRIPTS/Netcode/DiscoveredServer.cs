using System;

[Serializable]
public class DiscoveredServer
{
    public string Name;
    public string Address;
    public ushort Port;
    public DateTime LastSeenUtc;

    public string Key => $"{Name}@{Address}:{Port}";
}