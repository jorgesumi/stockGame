using System.Text.Json;

namespace Sim;

public static class SaveGame
{
    public static void Save(GameState s, string path)
    {
        var temp = path + ".tmp";

        File.WriteAllText(temp, JsonSerializer.Serialize(s));
        File.Move(temp, path, overwrite: true);
    }

    public static GameState? Load(string path) =>
        File.Exists(path) ? JsonSerializer.Deserialize<GameState>(File.ReadAllText(path)) : null;
}
