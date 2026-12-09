namespace Application.Common.Settings;

public class ApplicationSettings
{
    public required ConnectionStringsSettings ConnectionStrings { get; init; }
    public required FileStorageSettings FileStorage { get; init; }
}

public class ConnectionStringsSettings
{
    public required string DefaultConnection { get; init; }
}

public class FileStorageSettings
{
    public required string RootPath { get; init; }
}