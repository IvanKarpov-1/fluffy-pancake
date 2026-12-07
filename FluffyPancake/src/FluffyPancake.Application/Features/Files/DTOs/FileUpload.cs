namespace FluffyPancake.Application.Features.Files.DTOs;

/// <summary>
/// A file to store, independent of how it arrived. <paramref name="FileName"/>
/// come from the client and are not trusted: the stored type is detected from the file's bytes.
/// </summary>
public sealed record FileUpload(Stream FileStream, string FileName, long Size);
