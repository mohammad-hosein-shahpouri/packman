namespace PackMan.Domain.ViewModels.StorageClasses.CreateStorageClass;

public class CreateStorageClassRequestValidator : Validator<CreateStorageClassRequest>
{
    public CreateStorageClassRequestValidator()
    {
        RuleFor(r => r.Name)
            .NotEmpty()
            .WithMessage(m => string.Format(ErrorMessages.IS_REQUIRED, nameof(m.Name)));

        RuleFor(r => r.Kind)
            .NotEmpty()
            .WithMessage(m => string.Format(ErrorMessages.IS_REQUIRED, nameof(m.Kind)));


        RuleFor(r => r.LocalDataDirectory)
            .NotEmpty()
            .When(w => w.Kind == EnumStorageClassKind.Local)
            .WithMessage(static m => string.Format(ErrorMessages.IS_REQUIRED, nameof(m.LocalDataDirectory)))
            .MaximumLength(64)
            .WithMessage(static m => string.Format(ErrorMessages.LENGTH_SHOULD_BE_LESS_THAN, nameof(m.LocalDataDirectory), 64));


        RuleFor(r => r.S3EndpointUrl)
            .NotEmpty()
            .When(w => w.Kind == EnumStorageClassKind.S3CompatibleStorage)
            .WithMessage(m => string.Format(ErrorMessages.IS_REQUIRED, nameof(m.S3EndpointUrl)));

        RuleFor(r => r.S3BucketName)
            .NotEmpty()
            .When(w => w.Kind == EnumStorageClassKind.S3CompatibleStorage)
            .WithMessage(m => string.Format(ErrorMessages.IS_REQUIRED, nameof(m.S3BucketName)));

        RuleFor(r => r.S3AccessKey)
            .NotEmpty()
            .When(w => w.Kind == EnumStorageClassKind.S3CompatibleStorage)
            .WithMessage(m => string.Format(ErrorMessages.IS_REQUIRED, nameof(m.S3AccessKey)));

        RuleFor(r => r.S3SecretKey)
            .NotEmpty()
            .When(w => w.Kind == EnumStorageClassKind.S3CompatibleStorage)
            .WithMessage(m => string.Format(ErrorMessages.IS_REQUIRED, nameof(m.S3SecretKey)));

        RuleFor(r => r.S3Region)
            .NotEmpty()
            .When(w => w.Kind == EnumStorageClassKind.S3CompatibleStorage)
            .WithMessage(m => string.Format(ErrorMessages.IS_REQUIRED, nameof(m.S3Region)));

    }
}
