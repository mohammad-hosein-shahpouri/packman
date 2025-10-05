namespace PackManCore.Entities;
public record Artifact : BaseEntity, IEntityTypeConfiguration<Artifact>
{
    public Guid ComponentId { get; set; }

    #region Required Fields

    public string Name { get; set; } = default!;
    public EnumArchitecture Architecture { get; set; } = default!;
    public string Version { get; set; } = default!;

    #endregion Required Fields

    #region Optional Fields

    public EnumMultiArchType? MultiArch { get; set; }
    public EnumPackagePriority? Priority { get; set; }
    public bool Essential { get; set; }
    public string? Section { get; set; }
    public string? Origin { get; set; }
    public string? Maintainer { get; set; }
    public string? OriginalMaintainer { get; set; }
    public string? Bugs { get; set; }
    public long? InstalledSize { get; set; }
    public string? PreDepends { get; set; }
    public string? Depends { get; set; }
    public string? Recommends { get; set; }
    public string? Suggests { get; set; }
    public string? Filename { get; set; }
    public long? Size { get; set; }
    public string? MD5Sum { get; set; }
    public string? SHA1 { get; set; }
    public string? SHA256 { get; set; }
    public string? SHA512 { get; set; }
    public string? Homepage { get; set; }
    public string? Description { get; set; }
    public string? Task { get; set; }
    public string? DescriptionMd5 { get; set; }

    #endregion Optional Fields

    public Component Component { get; set; } = default!;

    public void Configure(EntityTypeBuilder<Artifact> builder)
    {
        builder.HasIndex(i => new { i.Name, i.Version, i.Architecture });

        builder.HasOne(o => o.Component)
            .WithMany(m => m.Artifacts)
            .HasForeignKey(fk => fk.ComponentId);
    }
}