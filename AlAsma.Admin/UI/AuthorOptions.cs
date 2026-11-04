using System.Collections.Generic;
using System.Linq;
using AlAsma.Admin.DTOs.Author;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AlAsma.Admin.UI
{
    /// <summary>Builds the author drop-down used by the sale / operation forms ("name · code" so both can be searched).</summary>
    public static class AuthorOptions
    {
        public static SelectList From(IEnumerable<AuthorListDto> authors)
        {
            return new SelectList(
                authors.Select(a => new { a.Id, Label = $"{a.Name} · {a.Code}" }),
                "Id",
                "Label");
        }
    }
}
