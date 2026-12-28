using EncurtadorLinks.Dtos;
using EncurtadorLinks.Services;
using Microsoft.AspNetCore.Mvc;

namespace EncurtadorLinks.Controllers
{
    [ApiController]
    [Route("api/links")]
    public class LinksController : ControllerBase
    {
        private readonly LinkService _linkService;

        public LinksController(LinkService linkService)
        {
            _linkService = linkService;
        }

        [HttpPost]
        public async Task<IActionResult> CriarLink(CriacaoLink criacaoLink, CancellationToken cancellation) {
            if (!ValidacaoUrl.UrlEhValida(criacaoLink.Url)) {
                ModelState.AddModelError(nameof(criacaoLink.Url), "Informe uma URL completa, começando com http:// ou https://");
                return ValidationProblem(ModelState);
            }
            var link = await _linkService.CriarLink(criacaoLink.Url, cancellation);
            return Ok(); //provisório

        }
    }
}
