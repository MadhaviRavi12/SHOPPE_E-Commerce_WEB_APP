using System;
using System.Linq;
using System.Net.Http.Formatting;
using System.Web.Http;
using System.Web.Http.Cors;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Shoppe_WebAPI_Server
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
           
            var cors = new EnableCorsAttribute(
                origins: "https://localhost:44385",   // TODO: put YOUR MVC client URL here
                headers: "*",
                methods: "*"
            )
            {
                SupportsCredentials = true // optional; safe to leave true for local dev
            };
            config.EnableCors(cors);

            // ----------------------------------------------------------------
            // 2) Routing: Use attribute-based routes first
            // ----------------------------------------------------------------
            config.MapHttpAttributeRoutes();

            // Optional: a conventional fallback route (kept minimal)
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // ----------------------------------------------------------------
            // 3) Formatters: Prefer JSON and remove XML
            // ----------------------------------------------------------------
            // Remove XML so that browsers/Postman get JSON by default
            var xml = config.Formatters.XmlFormatter;
            if (xml != null)
                config.Formatters.Remove(xml);

            // Configure JSON (Newtonsoft.Json)
            var json = config.Formatters.OfType<JsonMediaTypeFormatter>().FirstOrDefault();
            if (json != null)
            {
                json.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
                json.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
                json.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc; // keep UTC on the wire
                json.SerializerSettings.Formatting = Formatting.None; // compact; switch to Indented for debugging
                // If you ever see self-referencing loops (EF proxies), you can add:
                // json.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            }

            // ----------------------------------------------------------------
            // 4) Error detail policy (dev vs prod)
            // ----------------------------------------------------------------
#if DEBUG
            config.IncludeErrorDetailPolicy = IncludeErrorDetailPolicy.Always;   // helpful during development
#else
            config.IncludeErrorDetailPolicy = IncludeErrorDetailPolicy.Never;    // hide internals in production
#endif

            // ----------------------------------------------------------------
            // 5) (Optional) Message handlers, filters, etc.
            // ----------------------------------------------------------------
            // e.g., global filters: config.Filters.Add(new AuthorizeAttribute());
            // e.g., custom handlers: config.MessageHandlers.Add(new YourHandler());
        }
    }
}