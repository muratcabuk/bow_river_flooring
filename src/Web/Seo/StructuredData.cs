using System.Text.Json;
using System.Text.Json.Nodes;
using BowRiver.Web.Company;

namespace BowRiver.Web.Seo;

/// <summary>Builds the LocalBusiness JSON-LD block that every page carries.</summary>
public static class StructuredData
{
    // The default encoder escapes <, > and &, so the JSON is safe inside a <script> element.
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = false };

    public static string LocalBusiness(CompanyOptions company, SiteUrls urls, string homeUrl)
    {
        ArgumentNullException.ThrowIfNull(company);
        ArgumentNullException.ThrowIfNull(urls);

        var sameAs = new JsonArray();
        foreach (var url in new[] { company.FacebookUrl, company.InstagramUrl })
        {
            if (!string.IsNullOrWhiteSpace(url))
            {
                sameAs.Add(url);
            }
        }

        var areaServed = new JsonArray();
        foreach (var place in company.AreaServed)
        {
            areaServed.Add(new JsonObject { ["@type"] = "City", ["name"] = place });
        }

        var json = new JsonObject
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "HomeAndConstructionBusiness",
            ["@id"] = urls.BaseUrl + "/#business",
            ["name"] = company.Name,
            ["url"] = homeUrl,
            ["logo"] = urls.Asset("img/brand/company-logo.svg"),
            ["image"] = urls.Asset("img/photos/showroom-1302.webp"),
            ["telephone"] = company.PhoneDial,
            ["email"] = company.Email,
            ["hasMap"] = company.MapUrl,
            ["address"] = new JsonObject
            {
                ["@type"] = "PostalAddress",
                ["streetAddress"] = company.StreetAddress,
                ["addressLocality"] = company.Locality,
                ["addressRegion"] = company.Region,
                ["postalCode"] = company.PostalCode,
                ["addressCountry"] = company.CountryCode,
            },
            ["areaServed"] = areaServed,
        };

        if (sameAs.Count > 0)
        {
            json["sameAs"] = sameAs;
        }

        return json.ToJsonString(Options);
    }
}
