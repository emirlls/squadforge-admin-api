using SquadForge.Localization;
using Volo.Abp.TextTemplating;
using Volo.Abp.TextTemplating.VirtualFiles;

namespace SquadForge.Emailing;

public static class SquadForgeEmailTemplates
{
    public const string Layout = "SquadForge.Email.Layout";
    public const string PasswordReset = "SquadForge.Email.PasswordReset";
    public const string EmailConfirmation = "SquadForge.Email.EmailConfirmation";
}

/// <summary>
/// Branded HTML mails. One template file per mail; the texts come from the SquadForge localization resource
/// (Email:* keys), so the mail is written in the language of the request.
/// </summary>
public class SquadForgeEmailTemplateDefinitionProvider : TemplateDefinitionProvider
{
    public override void Define(ITemplateDefinitionContext context)
    {
        context.Add(
            new TemplateDefinition(SquadForgeEmailTemplates.Layout, localizationResource: typeof(SquadForgeResource), isLayout: true)
                .WithVirtualFilePath("/Emailing/Templates/Layout.tpl", isInlineLocalized: true),
            new TemplateDefinition(SquadForgeEmailTemplates.PasswordReset, localizationResource: typeof(SquadForgeResource), layout: SquadForgeEmailTemplates.Layout)
                .WithVirtualFilePath("/Emailing/Templates/PasswordReset.tpl", isInlineLocalized: true),
            new TemplateDefinition(SquadForgeEmailTemplates.EmailConfirmation, localizationResource: typeof(SquadForgeResource), layout: SquadForgeEmailTemplates.Layout)
                .WithVirtualFilePath("/Emailing/Templates/EmailConfirmation.tpl", isInlineLocalized: true)
        );
    }
}
