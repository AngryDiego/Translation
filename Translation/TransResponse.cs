using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Translation
{
    public class TranslationResult
    {
        public string? text { get; set; }
        public string? detectedSourceLanguange { get; set; }
    }

    public class TranslationResponse
    {
        public List<TranslationResult>? translations { get; set; }
    }

}
