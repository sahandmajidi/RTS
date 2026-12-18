using System.Globalization;
using Entities.Common.Locations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Web.Common.Locations;

/// <summary>Renders a reusable province and city selector for enum-backed model properties.</summary>
[HtmlTargetElement("iran-location", Attributes = "province-for,city-for")]
public sealed class IranLocationTagHelper : TagHelper
{
    [HtmlAttributeName("province-for")]
    public ModelExpression ProvinceFor { get; set; } = null!;

    [HtmlAttributeName("city-for")]
    public ModelExpression CityFor { get; set; } = null!;

    [ViewContext, HtmlAttributeNotBound]
    public ViewContext ViewContext { get; set; } = null!;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";
        output.Attributes.SetAttribute("class", "row g-3");
        output.Attributes.SetAttribute("data-iran-location", "");
        var provinceName = ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName(ProvinceFor.Name);
        var cityName = ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName(CityFor.Name);
        var provinceValue = Value(provinceName, ProvinceFor.Model);
        var cityValue = Value(cityName, CityFor.Model);
        output.Content.AppendHtml(Field(provinceName, "استان", "province", provinceValue,
            IranLocations.Provinces.Select(p => ((int)p.Key, p.Value, (int?)null))));
        output.Content.AppendHtml(Field(cityName, "شهر", "city", cityValue,
            IranLocations.Cities.Select(c => ((int)c.Id, c.Name, (int?)c.Province))));
        var script = new TagBuilder("script");
        script.Attributes["src"] = $"{ViewContext.HttpContext.Request.PathBase}/_content/Web.Common/js/iran-locations.js";
        script.Attributes["defer"] = "defer";
        output.Content.AppendHtml(script);
    }

    private string? Value(string name, object? model)
    {
        if (ViewContext.ViewData.ModelState.TryGetValue(name, out var state) && state.AttemptedValue != null)
            return state.AttemptedValue;
        return model is null ? null : Convert.ToInt32(model, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
    }

    private TagBuilder Field(string name, string labelText, string kind, string? value,
        IEnumerable<(int Id, string Name, int? Province)> items)
    {
        var container = new TagBuilder("div");
        container.AddCssClass("col-md-6");
        var id = TagBuilder.CreateSanitizedId(name, "_");
        var label = new TagBuilder("label");
        label.Attributes["for"] = id;
        label.AddCssClass("form-label");
        label.InnerHtml.Append(labelText);
        container.InnerHtml.AppendHtml(label);
        var select = new TagBuilder("select");
        select.Attributes["name"] = name;
        select.Attributes["id"] = id;
        select.Attributes[$"data-location-{kind}"] = "";
        select.AddCssClass("form-select");
        var empty = new TagBuilder("option");
        empty.Attributes["value"] = "";
        empty.InnerHtml.Append($"انتخاب {labelText}");
        select.InnerHtml.AppendHtml(empty);
        foreach (var item in items)
        {
            var option = new TagBuilder("option");
            option.Attributes["value"] = item.Id.ToString(CultureInfo.InvariantCulture);
            if (item.Province.HasValue) option.Attributes["data-province"] = item.Province.Value.ToString(CultureInfo.InvariantCulture);
            if (option.Attributes["value"] == value) option.Attributes["selected"] = "selected";
            option.InnerHtml.Append(item.Name);
            select.InnerHtml.AppendHtml(option);
        }
        container.InnerHtml.AppendHtml(select);
        var validation = new TagBuilder("span");
        validation.AddCssClass("text-danger");
        validation.Attributes["data-valmsg-for"] = name;
        validation.Attributes["data-valmsg-replace"] = "true";
        if (ViewContext.ViewData.ModelState.TryGetValue(name, out var state) && state.Errors.Count > 0)
            validation.InnerHtml.Append(state.Errors[0].ErrorMessage);
        container.InnerHtml.AppendHtml(validation);
        return container;
    }
}
