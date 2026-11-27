using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace schoolEvents.Utilities
{
    public class Functions
    {
        public static string TitleSlugGeneration(string type, string? title, long id)
        {
            return type + "-" + SlugGenerator.SlugGenerator.GenerateSlug(title) + "-" + id.ToString() + ".html";
        }
    }
}