using FluentValidation;
using NzbDrone.Core.Configuration;
using NzbDrone.Core.Localization;
using NzbDrone.Core.Validation;
using Radarr.Http;

namespace Radarr.Api.V3.Config
{
    [V3ApiController("config/importlist")]

    public class ImportListConfigController : ConfigController<ImportListConfigResource>
    {
        public ImportListConfigController(IConfigService configService, ILocalizationService localizationService)
            : base(configService)
        {
            SharedValidator.RuleFor(x => x.ListSyncTag)
                .ValidId()
                .WithMessage(_ => localizationService.GetLocalizedString("ListSyncTagRequired"))
                .When(x => x.ListSyncLevel == "keepAndTag");
        }

        protected override ImportListConfigResource ToResource(IConfigService model)
        {
            return ImportListConfigResourceMapper.ToResource(model);
        }
    }
}
