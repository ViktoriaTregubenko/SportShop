using Microsoft.AspNetCore.Razor.TagHelpers;

namespace SportShop.TagHelpers
{
    [HtmlTargetElement("breadcrumb")]
    public class BreadcrumbTagHelper : TagHelper
    {
        [HtmlAttributeName("asp-text")]
        public string Text { get; set; }
        
        [HtmlAttributeName("asp-action")]
        public string Action { get; set; } = "Index";
        
        [HtmlAttributeName("asp-controller")]
        public string Controller { get; set; } = "Home";
        
        [HtmlAttributeName("asp-active")]
        public bool IsActive { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "li";
            output.Attributes.Add("class", "breadcrumb-item" + (IsActive ? " active" : ""));

            if (!IsActive)
            {
                output.Content.SetHtmlContent(
                    $"<a href='/{Controller}/{Action}'>{Text}</a>");
            }
            else
            {
                output.Content.SetContent(Text);
                output.Attributes.Add("aria-current", "page");
            }
        }
    }
}