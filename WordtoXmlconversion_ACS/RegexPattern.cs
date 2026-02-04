using System;
using System.Collections.Generic;
using System.Text;

namespace WordtoXmlconversion
{
     public static class RegexPattern
    {

        public static string ptnKeywordHead = @"^(jel|pub\s*chem|msc|mathematic(s)? subject|Schlüsselwörter|psycinfo|(key(\s)?(\-)?(\s)?word))(\s+)?(code|classification)?(s)?(\s)?(\.|\:\-|\-\:|\-|\u2014|\u2013|\:)(\s)?";
    }
}
