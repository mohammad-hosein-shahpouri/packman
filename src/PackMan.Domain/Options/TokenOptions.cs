namespace PackMan.Domain.Options;

public record TokenOptions
{
    public const string PATH = "Authentication:Token";

    public string CompressionAlgorithm { get; set; } = default!;
    public string SecretKey { get; set; } = default!;
    public string EncryptionKey { get; set; } = default!;
    public bool UseEncryptionKey { get; set; }
    public string Audience { get; set; } = default!;
    public string Issuer { get; set; } = default!;
}
