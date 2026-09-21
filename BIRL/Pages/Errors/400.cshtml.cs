using Microsoft.AspNetCore.Diagnostics;

namespace BIRL.Pages.Errors
{
    public class _400Model : PageModel
    {
        private readonly ILogger _logger;
        public string RequestUrl { get; set; }

        public _400Model(ILogger<_400Model> logger)
        {
            _logger = logger;
        }
        public void OnGet()
        {
            var feature =
     HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
            RequestUrl = feature?.OriginalPath;

            _logger.LogError(400, "Bad request: {page}", RequestUrl);
        }
    }
}
