using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.AspNetCore.Routing;
using System.Text.Encodings.Web;

namespace TABIBK.TagHelpers;

/// <summary>
/// زرار حذف جاهز بنافذة تأكيد. بدل ما تكرر الفورم وكل خصائص data-confirm في كل مكان:
///
///   <delete-form action="DeleteClinic" controller="Doctor"
///                route-id="@c.Id" name="@c.Name" entity="العيادة" />
///
/// بيطلع فورم POST فيه anti-forgery token وزرار "حذف"، وعليه خصائص نافذة التأكيد.
/// </summary>
[HtmlTargetElement("delete-form")]
public class DeleteFormTagHelper : TagHelper
{
    private readonly IUrlHelperFactory _urlHelperFactory;
    private readonly IHtmlGenerator _htmlGenerator;

    public DeleteFormTagHelper(IUrlHelperFactory urlHelperFactory, IHtmlGenerator htmlGenerator)
    {
        _urlHelperFactory = urlHelperFactory;
        _htmlGenerator = htmlGenerator;
    }

    [ViewContext]
    [HtmlAttributeNotBound]
    public ViewContext ViewContext { get; set; } = default!;

    // ===== الوجهة =====
    public string Action { get; set; } = string.Empty;
    public string? Controller { get; set; }

    /// <summary>أي route-xxx="..." بيتحول لـ route value (مثلاً route-id="5" route-page="2")</summary>
    [HtmlAttributeName("route-all", DictionaryAttributePrefix = "route-")]
    public IDictionary<string, string> RouteValues { get; set; } = new Dictionary<string, string>();

    // ===== نص النافذة (كله اختياري) =====
    /// <summary>اسم العنصر المحذوف (بيظهر بخط عريض في النافذة)</summary>
    public string? Name { get; set; }

    /// <summary>نوع العنصر: بيتركب منه العنوان "حذف {Entity}"</summary>
    public string Entity { get; set; } = "العنصر";

    public string? Title { get; set; }
    public string Message { get; set; } = "هل أنت متأكد من الحذف؟ لا يمكن التراجع عن هذا الإجراء.";
    public string OkText { get; set; } = "نعم، احذف";

    // ===== شكل الزرار (اختياري) =====
    public string Text { get; set; } = "حذف";
    public string Icon { get; set; } = "bi bi-trash";
    public string ButtonClass { get; set; } = "btn-action btn-action--delete";

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        var routeValues = new RouteValueDictionary();
        foreach (var kv in RouteValues)
            routeValues[kv.Key] = kv.Value;

        var url = _urlHelperFactory.GetUrlHelper(ViewContext).Action(Action, Controller, routeValues);

        output.TagName = "form";
        output.TagMode = TagMode.StartTagAndEndTag;
        output.Attributes.SetAttribute("method", "post");
        output.Attributes.SetAttribute("action", url);

        // خصائص نافذة التأكيد (confirm.js)
        output.Attributes.SetAttribute("data-confirm", Message);
        output.Attributes.SetAttribute("data-confirm-title", Title ?? $"حذف {Entity}");
        output.Attributes.SetAttribute("data-confirm-ok", OkText);
        if (!string.IsNullOrWhiteSpace(Name))
            output.Attributes.SetAttribute("data-confirm-name", Name);

        // الزرار
        var encoder = HtmlEncoder.Default;
        output.Content.SetHtmlContent(
            $"<button type=\"submit\" class=\"{encoder.Encode(ButtonClass)}\">" +
            $"<i class=\"{encoder.Encode(Icon)}\"></i> {encoder.Encode(Text)}</button>");

        // anti-forgery token (علشان [ValidateAntiForgeryToken] في الـ action يشتغل)
        var antiforgery = _htmlGenerator.GenerateAntiforgery(ViewContext);

        if (antiforgery is not null)
            output.Content.AppendHtml(antiforgery);
    }
}