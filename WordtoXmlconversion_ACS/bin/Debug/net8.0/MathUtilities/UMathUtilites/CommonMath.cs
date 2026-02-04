using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace WordtoXmlconversion.UMathUtilites
{
    public class CommonMath
    {
        protected string _key = string.Empty;
        public string Argument
        {
            set { this._key = value; }
        }

        protected string _common_text = "where|we|was|to|therefore|the|subject|out|or|oil|of|not|non|median|lbs|is|in|if|get|ft|for|equal|and|an";
        public string CommonText
        {
            get { return this._common_text; }
            set { this._common_text = value; }
        }

        protected Dictionary<string, string> _stretchys = new Dictionary<string, string>()
            {
                { "\u0028", "\u0029" },
                { "\u005B", "\u005D" },
                { "\u007B", "\u007D" },
                { "\u2308", "\u2309" },
                { "\u230A", "\u230B" },
                { "\u2329", "\u232A" },
                { "\u27E6", "\u27E7" },
                { "\u27E8", "\u27E9" },
                { "\u3008", "\u3009" },
                { "\u300A", "\u300B" },
                { "\u300C", "\u300D" },
                { "\u300E", "\u300F" },
                { "\u3010", "\u3011" },
                { "\u3014", "\u3015" },
                { "\u3016", "\u3017" },
                { "\u3018", "\u3019" },
                { "\u301A", "\u301B" },
                { "\uFF08", "\uFF09" }
            };

        // https://www.w3.org/TR/MathML3/appendixc.html
        public static Regex _stretchable = new Regex(@"^(\u0028|\u0029|\u005B|\u005D|\u005E|\u005F|\u007B|\u007C|\u007C\u007C|\u007C\u007C\u007C|\u007D|\u007E|\u00AF|\u02C6|\u02C7|\u02C9|\u02CD|\u02DC|\u02F7|\u0302|\u2016|\u203E|\u2044|\u2190|\u2191|\u2192|\u2193|\u2194|\u2195|\u2196|\u2197|\u2198|\u2199|\u219C|\u219D|\u219E|\u219F|\u21A0|\u21A1|\u21A2|\u21A3|\u21A4|\u21A5|\u21A6|\u21A7|\u21A8|\u21A9|\u21AA|\u21AB|\u21AC|\u21AD|\u21AF|\u21B0|\u21B1|\u21B2|\u21B3|\u21B4|\u21B5|\u21B9|\u21BC|\u21BD|\u21BE|\u21BF|\u21C0|\u21C1|\u21C2|\u21C3|\u21C4|\u21C5|\u21C6|\u21C7|\u21C8|\u21C9|\u21CA|\u21CB|\u21CC|\u21D0|\u21D1|\u21D2|\u21D3|\u21D4|\u21D5|\u21D6|\u21D7|\u21D8|\u21D9|\u21DA|\u21DB|\u21DC|\u21DD|\u21E0|\u21E1|\u21E2|\u21E3|\u21E4|\u21E5|\u21E6|\u21E7|\u21E8|\u21E9|\u21EA|\u21EB|\u21EC|\u21ED|\u21EE|\u21EF|\u21F0|\u21F3|\u21F5|\u21F6|\u21FD|\u21FE|\u21FF|\u2215|\u221A|\u2308|\u2309|\u230A|\u230B|\u2329|\u232A|\u23B4|\u23B5|\u23DC|\u23DD|\u23DE|\u23DF|\u23E0|\u23E1|\u2772|\u2773|\u27E6|\u27E7|\u27E8|\u27E9|\u27EA|\u27EB|\u27EC|\u27ED|\u27EE|\u27EF|\u27F0|\u27F1|\u27F5|\u27F6|\u27F7|\u27F8|\u27F9|\u27FA|\u27FB|\u27FC|\u27FD|\u27FE|\u27FF|\u290A|\u290B|\u290C|\u290D|\u290E|\u290F|\u2910|\u2912|\u2913|\u2921|\u2922|\u294E|\u294F|\u2950|\u2951|\u2952|\u2953|\u2954|\u2955|\u2956|\u2957|\u2958|\u2959|\u295A|\u295B|\u295C|\u295D|\u295E|\u295F|\u2960|\u2961|\u296E|\u296F|\u2980|\u2983|\u2984|\u2985|\u2986|\u2987|\u2988|\u2989|\u298A|\u298B|\u298C|\u298D|\u298E|\u298F|\u2990|\u2991|\u2992|\u2993|\u2994|\u2995|\u2996|\u2997|\u2998|\u29FC|\u29FD|\u2B45|\u2B46)$");

        public const string _stretchy_o = @"\u0028|\u005B|\u007B|\u2308|\u230A|\u2329|\u27E6|\u27E8|\u3008|\u300A|\u300C|\u300E|\u3010|\u3014|\u3016|\u3018|\u301A|\uFF08";
        public const string _stretchy_c = @"\u0029|\u005D|\u007D|\u2309|\u230B|\u232A|\u27E7|\u27E9|\u3009|\u300B|\u300D|\u300F|\u3011|\u3014|\u3017|\u3019|\u301B|\uFF09";
        public const string _stretchy_p = CommonMath._stretchy_o + @"|\u007C|\u2016|" + CommonMath._stretchy_c; // dont add '/'

        public const string _int = @"\u222B|\u222C|\u222D|\u222E|\u222F|\u2230|\u2231|\u2232|\u2233";
        public const string _prod_sum = @"\u220F|\u2210|\u2211|\u22C0|\u22C1|\u22C2|\u22C3";
        public const string _prod_sum_int = CommonMath._int + "|" + CommonMath._prod_sum;

        public const string _space = @"\u0020\u00A0\u2002\u2003\u2004\u2005\u2006\u2007\u2008\u2009\u200A\u200B";
        public const string _trigonometry = "var|tanh|tan|sym|supp|sup|sinh|sinc|sin|sign|sgn|seg|sech|sec|Re|rank|rand|ran|projlim|Pr|norm|mod|minimize|Minimize|min|Min|MIN|maximize|Maximize|max|Max|MAX|logh|log|ln|limsup|liminf|lim|lg|lcm|ker|Ker|int|injlim|inf|Im|hom|grad|gcd|ext|exp|esssup|essinf|erfc|erf|dom|div|dim|diag|det|deg|curl|csch|csc|cov|coth|cot|cosh|cosech|cosec|cos|char|card|arg|arctanh|arctan|arcsinh|arcsin|arcsech|arcsec|arcsch|arcoth|arcosh|arcosech|arccsc|arccot|arccosec|arccos";
        // don't update below -- https://www.sharelatex.com/learn/Operators#!#Introduction
        public const string _tex_function = "tanh|tan|sup|sinh|sin|sec|min|max|log|ln|limsup|liminf|lim|lg|ker|hom|gcd|exp|dim|det|deg|csc|coth|cot|cosh|cos|arg|arctan|arcsin|Pr";

        public CommonMath()
        {
        }

        protected bool IsAuthenticated()
        {
            switch (this._key)
            {
                case @"$p!C3":
                case @"$HpA!6c!E36":
                    return true;

                default:
                    return false;
            }
        }

        public static bool TryGetSpaceString(float em, out string space)
        {
            space = string.Empty;
            if (em < 0F)
            {
                return false;
            }
            else
            {
                while (em > 0F)
                {
                    if (em >= 1F)
                    {
                        space += "\u2003";
                        em -= 1F;
                    }
                    else if (em >= 0.5F)
                    {
                        space += "\u2002";
                        em -= 0.5F;
                    }
                    else if (em >= 0.25F)
                    {
                        space += "\u00A0";
                        em -= 0.25F;
                    }
                    else if (em >= 0.12F)
                    {
                        space += "\u2009";
                        em -= 0.12F;
                    }
                    else
                    {
                        space += "\u2009";
                        break;
                    }
                }
                return true;
            }
        }

        public static bool TryGetSpaceLength(string space, out float em)
        {
            em = 0F;
            for (int j = space.Length - 1; j >= 0; j--)
            {
                if (space[j] == '\u0020') { em += 0.25F; }
                else if (space[j] == '\u00A0') { em += 0.25F; }
                else if (space[j] == '\u2002') { em += 0.5F; }
                else if (space[j] == '\u2003') { em += 1F; }
                else if (space[j] == '\u2004') { em += 0.33F; }
                else if (space[j] == '\u2005') { em += 0.25F; }
                else if (space[j] == '\u2006') { em += 0.17F; }
                else if (space[j] == '\u2007') { em += 0.15F; }
                else if (space[j] == '\u2008') { em += 0.12F; }
                else if (space[j] == '\u2009') { em += 0.12F; }
                else if (space[j] == '\u200A') { em += 0.1F; }
                else if (space[j] == '\u200B') { em += 0F; }
                else { return false; }
            }
            return true;
        }

        public Dictionary<string, string> GetSymbols(string math, string pattern = @"[^\t\r\n \u0021-\u007E]")
        {
            Dictionary<string, string> symbols = new Dictionary<string, string>();
            foreach (Match match in Regex.Matches(math, pattern))
            {
                if (!symbols.ContainsKey(match.Value))
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (int i in WordtoXmlconversion.Strings.StringToInt(match.Value)) sb.AppendFormat("x{0:X5}", i);
                    symbols.Add(match.Value, sb.ToString());
                }
            }
            return symbols;
        }

    }
}
