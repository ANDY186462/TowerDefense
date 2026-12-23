/// <summary>Finds fonts and sounds.</summary>
static class Assets
{
    // The program runs from bin/, so search upwards until we find the Assets folder
    public static string Find(string name)
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            string path = Path.Combine(dir.FullName, "Assets", name);
            if (File.Exists(path)) return path;
        }
        throw new FileNotFoundException($"Could not find Assets/{name}");
    }
}
