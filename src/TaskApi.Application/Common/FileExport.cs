namespace TaskApi.Application.Common;

public record FileExport(byte[] Content, string FileName, string ContentType);
