using System;

public static class LanProtocol
{
    public const int DiscoveryPort = 47777;

    public const string QueryMessage = "NGO_LOBBY_QUERY";
    public const string ResponsePrefix = "NGO_LOBBY_SERVER";

    public static string SanitizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "Server";

        return name.Replace('|', '_').Trim();
    }

    public static string BuildResponse(string name, ushort gamePort)
    {
        return $"{ResponsePrefix}|{SanitizeName(name)}|{gamePort}";
    }

    public static bool TryParseResponse(string data, out string name, out ushort port)
    {
        name = string.Empty;
        port = 0;

        if (string.IsNullOrWhiteSpace(data))
            return false;

        var parts = data.Split('|');

        if (parts.Length != 3 || parts[0] != ResponsePrefix)
            return false;

        name = parts[1];
        return ushort.TryParse(parts[2], out port);
    }
}