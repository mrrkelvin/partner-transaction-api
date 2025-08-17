using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;
using Newtonsoft.Json.Linq;

namespace PartnerTransactionAPI.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private log4net.ILog _logger;

        public LoggingMiddleware(RequestDelegate next)
        {
            _next = next;
            _logger = LogManager.GetLogger(typeof(LoggingMiddleware));
        }

        public async Task Invoke(HttpContext context)
        {
            context.Request.EnableBuffering();

            using (var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true))
            {
                var body = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;

                var sanitized = SanitizeRequest(body);

                _logger.Info($"REQUEST: {sanitized}");
            }

            var originalBody = context.Response.Body;
            using var newBody = new MemoryStream();
            context.Response.Body = newBody;

            await _next(context);

            newBody.Seek(0, SeekOrigin.Begin);
            using var reader2 = new StreamReader(newBody);
            var responseBody = await reader2.ReadToEndAsync();

            _logger.Info($"RESPONSE: {responseBody}");

            newBody.Seek(0, SeekOrigin.Begin);
            await newBody.CopyToAsync(originalBody);
        }

        private string SanitizeRequest(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return json;
            }

            if (!json.TrimStart().StartsWith("{"))
            {
                return json;
            }

            var jObj = JObject.Parse(json);

            if (jObj.TryGetValue("partnerpassword", out var pwdToken))
            {
                var encrypted = Encrypt(pwdToken?.ToString());
                jObj["partnerpassword"] = encrypted;
            }

            return jObj.ToString(Newtonsoft.Json.Formatting.None);
        }

        private string Encrypt(string? plain)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(plain ?? ""));
        }
    }
}