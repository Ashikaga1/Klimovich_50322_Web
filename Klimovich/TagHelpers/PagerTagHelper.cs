using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.AspNetCore.Routing;
using System.Text.Encodings.Web;

namespace Klimovich.TagHelpers
{
    public class PagerTagHelper : TagHelper
    {
        private readonly LinkGenerator _linkGenerator;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PagerTagHelper(LinkGenerator linkGenerator, IHttpContextAccessor httpContextAccessor)
        {
            _linkGenerator = linkGenerator;
            _httpContextAccessor = httpContextAccessor;
        }

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string? Category { get; set; }
        public bool Admin { get; set; } = false;

        private int Prev => CurrentPage == 1 ? 1 : CurrentPage - 1;
        private int Next => CurrentPage == TotalPages ? TotalPages : CurrentPage + 1;

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";
            output.AddClass("row", HtmlEncoder.Default);

            var nav = new TagBuilder("nav");
            nav.Attributes.Add("aria-label", "pagination");

            var ul = new TagBuilder("ul");
            ul.AddCssClass("pagination");

            ul.InnerHtml.AppendHtml(CreateListItem(Category, Prev,
                "<span aria-hidden=\"true\">&laquo;</span>"));

            for (var i = 1; i <= TotalPages; i++)
                ul.InnerHtml.AppendHtml(CreateListItem(Category, i, string.Empty));

            ul.InnerHtml.AppendHtml(CreateListItem(Category, Next,
                "<span aria-hidden=\"true\">&raquo;</span>"));

            nav.InnerHtml.AppendHtml(ul);
            output.Content.AppendHtml(nav);
        }

        private TagBuilder CreateListItem(string? category, int pageNo, string? innerText)
        {
            var li = new TagBuilder("li");
            li.AddCssClass("page-item");
            if (pageNo == CurrentPage && string.IsNullOrEmpty(innerText))
                li.AddCssClass("active");

            var a = new TagBuilder("a");
            a.AddCssClass("page-link");

            var routeData = new { pageno = pageNo, category = category };
            string url;

            if (Admin)
                url = _linkGenerator.GetPathByPage(_httpContextAccessor.HttpContext,
                    page: "./Index", values: routeData)!;
            else
                url = _linkGenerator.GetPathByAction("Index", "Product", routeData)!;

            a.Attributes.Add("href", url);

            var text = string.IsNullOrEmpty(innerText) ? pageNo.ToString() : innerText;
            a.InnerHtml.AppendHtml(text);

            li.InnerHtml.AppendHtml(a);
            return li;
        }
    }
}