namespace NetWasmDev;

internal static class ProjectLinks
{
    public const string Repository = "https://github.com/michielpost/NetWasm-dev";
    public static string Commit(string hash) => $"{Repository}/commit/{hash}";
    public const string ProjectsFile = $"{Repository}/blob/master/Projects.md";
    public const string EditProjectsFile = $"{Repository}/blob/master/Projects.md";
    public const string NetWasmWebsite = "https://www.netwasm.com";
    public const string GettingStartedTemplate = "https://github.com/matengo/NetWasm.UI/blob/main/docs/getting-started.md";
}
