using System.Net;
using System.Text.Json;
using EgyptianId;
using EgyptianId.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Primitives;

namespace EgyptianId.Integrations.Tests;

/// <summary>Tests added for the v2.0.0 fixes in the integration packages.</summary>
public class IntegrationV2Tests
{
    private const string Valid = "29902140100115";

    // --- JSON converter with an explicit reference date ---------------------

    [Fact]
    public void JsonConverter_with_an_explicit_today_rejects_a_future_birth_date()
    {
        var options = new JsonSerializerOptions();
        options.Converters.Add(new NationalIdInfoJsonConverter(new DateOnly(2026, 11, 26)));

        // Born 2027-03-01, which is in the future relative to the given today.
        Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<NationalIdInfo>("\"32703010100115\"", options));

        var info = JsonSerializer.Deserialize<NationalIdInfo>($"\"{Valid}\"", options);

        Assert.Equal(Valid, info?.Number);
    }

    // --- Model binder: explicit today + multiple values --------------------

    private static DefaultModelBindingContext ContextFor(string? value, DateOnly? today = null)
    {
        var query = value is null
            ? new QueryCollection()
            : new QueryCollection(new Dictionary<string, StringValues> { ["id"] = value });

        return new DefaultModelBindingContext
        {
            ActionContext = new ActionContext { HttpContext = new DefaultHttpContext() },
            BindingSource = BindingSource.Query,
            FieldName = "id",
            ModelName = "id",
            IsTopLevelObject = true,
            ModelMetadata = new EmptyModelMetadataProvider().GetMetadataForType(typeof(NationalIdInfo)),
            ModelState = new ModelStateDictionary(),
            ValueProvider = new QueryStringValueProvider(BindingSource.Query, query, System.Globalization.CultureInfo.InvariantCulture)
        };
    }

    private static DefaultModelBindingContext ContextForMultipleValues(string[] values, DateOnly? today = null)
    {
        var query = new QueryCollection(new Dictionary<string, StringValues> { ["id"] = new StringValues(values) });

        return new DefaultModelBindingContext
        {
            ActionContext = new ActionContext { HttpContext = new DefaultHttpContext() },
            BindingSource = BindingSource.Query,
            FieldName = "id",
            ModelName = "id",
            IsTopLevelObject = true,
            ModelMetadata = new EmptyModelMetadataProvider().GetMetadataForType(typeof(NationalIdInfo)),
            ModelState = new ModelStateDictionary(),
            ValueProvider = new QueryStringValueProvider(BindingSource.Query, query, System.Globalization.CultureInfo.InvariantCulture)
        };
    }

    [Fact]
    public async Task ModelBinder_with_an_explicit_today_uses_it_for_the_future_check()
    {
        // Born 2026-11-27, Cairo.
        const string bornTomorrow = "32611270100115";

        var before = ContextFor(bornTomorrow);
        await new NationalIdInfoModelBinder(new DateOnly(2026, 11, 26)).BindModelAsync(before);
        Assert.False(before.Result.IsModelSet);
        Assert.Contains("in the future", Assert.Single(before.ModelState["id"]!.Errors).ErrorMessage);

        var onTheDay = ContextFor(bornTomorrow);
        await new NationalIdInfoModelBinder(new DateOnly(2026, 11, 27)).BindModelAsync(onTheDay);
        Assert.True(onTheDay.Result.IsModelSet);
    }

    [Fact]
    public async Task ModelBinder_uses_the_first_value_when_several_are_supplied()
    {
        var context = ContextForMultipleValues(new[] { Valid, "123" });

        await new NationalIdInfoModelBinder().BindModelAsync(context);

        Assert.True(context.Result.IsModelSet);
        Assert.Equal(Valid, Assert.IsType<NationalIdInfo>(context.Result.Model).Number);
    }

    [Fact]
    public void AddEgyptianId_with_a_today_registers_a_provider()
    {
        var options = new MvcOptions();

        var returned = options.AddEgyptianId(new DateOnly(2026, 11, 26));

        Assert.Same(options, returned);
        Assert.IsType<NationalIdInfoModelBinderProvider>(options.ModelBinderProviders[0]);
    }

    // --- Real minimal API binding (not just TryParse) ----------------------

    [Fact]
    public async Task MinimalApi_binds_a_valid_id_and_rejects_an_invalid_one()
    {
        var builder = WebApplication.CreateBuilder();
        var app = builder.Build();
        app.MapGet("/citizens/{id}", (NationalIdInfo id) => Results.Ok(new { birthDate = id.BirthDate, age = id.Age }));
        app.Urls.Add("http://127.0.0.1:0");
        await app.StartAsync();

        try
        {
            using var client = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };

            var ok = await client.GetAsync($"/citizens/{Valid}");
            Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
            Assert.Contains("1999-02-14", await ok.Content.ReadAsStringAsync());

            var bad = await client.GetAsync("/citizens/123");
            Assert.Equal(HttpStatusCode.BadRequest, bad.StatusCode);
        }
        finally
        {
            await app.StopAsync();
            await app.DisposeAsync();
        }
    }
}
