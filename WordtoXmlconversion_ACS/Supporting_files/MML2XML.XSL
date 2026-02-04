<?xml version="1.0" encoding="UTF-8"?>
<!--Copyright © 2011-2014 SPi Global, Chennai, India-->
<!--Version #: 3.1 - modified: 2017-11-10 by Hariharan C.-->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:mml="http://www.w3.org/1998/Math/MathML">
  <!--exclude-result-prefixes="mml"-->
  <xsl:output method="xml" indent="no" version="1.0" encoding="utf-8" omit-xml-declaration="yes"/>

  <xsl:param name="EmphasisType" select="1"/>
  <xsl:param name="OperatorSpace" select="'&#x2009;'"/>

  <xsl:template match="/">
    <Spice3G action="normalize">
      <xsl:apply-templates select="//mml:math"/>
    </Spice3G>
  </xsl:template>

  <xsl:template match="mml:math">
    <xsl:apply-templates/>
  </xsl:template>

  <xsl:template match="mml:msub">
    <xsl:choose>
      <xsl:when test="@subscriptshift">
        <xsl:element name="mml:{local-name(.)}">
          <xsl:copy-of select="@*"/>
          <xsl:call-template name="ApplyText"/>
        </xsl:element>
      </xsl:when>
      <xsl:otherwise>
        <xsl:choose>
          <xsl:when test="@mathcolor">
            <color>
              <xsl:attribute name="code">
                <xsl:value-of select="@mathcolor"/>
              </xsl:attribute>
              <xsl:apply-templates select="*[1]"/>
            </color>
          </xsl:when>
          <xsl:otherwise>
            <xsl:apply-templates select="*[1]"/>
          </xsl:otherwise>
        </xsl:choose>
        <sub>
          <xsl:choose>
            <xsl:when test="@mathcolor">
              <color>
                <xsl:attribute name="code">
                  <xsl:value-of select="@mathcolor"/>
                </xsl:attribute>
                <xsl:apply-templates select="*[2]"/>
              </color>
            </xsl:when>
            <xsl:otherwise>
              <xsl:apply-templates select="*[2]"/>
            </xsl:otherwise>
          </xsl:choose>
        </sub>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>
  <xsl:template match="mml:msup">
    <xsl:choose>
      <xsl:when test="@superscriptshift">
        <xsl:element name="mml:{local-name(.)}">
          <xsl:copy-of select="@*"/>
          <xsl:call-template name="ApplyText"/>
        </xsl:element>
      </xsl:when>
      <xsl:otherwise>
        <xsl:choose>
          <xsl:when test="@mathcolor">
            <color>
              <xsl:attribute name="code">
                <xsl:value-of select="@mathcolor"/>
              </xsl:attribute>
              <xsl:apply-templates select="*[1]"/>
            </color>
          </xsl:when>
          <xsl:otherwise>
            <xsl:apply-templates select="*[1]"/>
          </xsl:otherwise>
        </xsl:choose>
        <sup>
          <xsl:choose>
            <xsl:when test="@mathcolor">
              <color>
                <xsl:attribute name="code">
                  <xsl:value-of select="@mathcolor"/>
                </xsl:attribute>
                <xsl:apply-templates select="*[2]"/>
              </color>
            </xsl:when>
            <xsl:otherwise>
              <xsl:apply-templates select="*[2]"/>
            </xsl:otherwise>
          </xsl:choose>
        </sup>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>
  <xsl:template match="mml:msubsup">
    <xsl:choose>
      <xsl:when test="@superscriptshift">
        <xsl:element name="mml:{local-name(.)}">
          <xsl:copy-of select="@*"/>
          <xsl:call-template name="ApplyText"/>
        </xsl:element>
      </xsl:when>
      <xsl:otherwise>
        <xsl:choose>
          <xsl:when test="@mathcolor">
            <color>
              <xsl:attribute name="code">
                <xsl:value-of select="@mathcolor"/>
              </xsl:attribute>
              <xsl:apply-templates select="*[1]"/>
            </color>
          </xsl:when>
          <xsl:otherwise>
            <xsl:apply-templates select="*[1]"/>
          </xsl:otherwise>
        </xsl:choose>
        <stack>
          <sub>
            <xsl:choose>
              <xsl:when test="@mathcolor">
                <color>
                  <xsl:attribute name="code">
                    <xsl:value-of select="@mathcolor"/>
                  </xsl:attribute>
                  <xsl:apply-templates select="*[2]"/>
                </color>
              </xsl:when>
              <xsl:otherwise>
                <xsl:apply-templates select="*[2]"/>
              </xsl:otherwise>
            </xsl:choose>
          </sub>
          <sup>
            <xsl:choose>
              <xsl:when test="@mathcolor">
                <color>
                  <xsl:attribute name="code">
                    <xsl:value-of select="@mathcolor"/>
                  </xsl:attribute>
                  <xsl:apply-templates select="*[3]"/>
                </color>
              </xsl:when>
              <xsl:otherwise>
                <xsl:apply-templates select="*[3]"/>
              </xsl:otherwise>
            </xsl:choose>
          </sup>
        </stack>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>
  <xsl:template match="mml:mspace">
    <space>
      <xsl:attribute name="width">
        <xsl:value-of select="@width"/>
      </xsl:attribute>
      <xsl:call-template name="ApplyText"/>
    </space>
  </xsl:template>
  <!--MultiScripts-->
  <xsl:template match="mml:mmultiscripts">
    <xsl:variable name="cndPrescriptStrict" select="count(mml:mprescripts[1]/following-sibling::*[not(self::mml:none)])"/>
    <xsl:variable name="cndSuperScript" select="count(*[not(preceding-sibling::mml:mprescripts) and not(self::mml:mprescripts) and ((position() mod 2) = 1) and not(self::mml:none)]) - 1"/>
    <xsl:variable name="cndSubScript" select="count(*[not(preceding-sibling::mml:mprescripts) and not(self::mml:mprescripts) and ((position() mod 2) = 0)  and not(self::mml:none)])"/>
    <xsl:variable name="cndScriptStrict" select="$cndSuperScript + $cndSubScript"/>
    <xsl:variable name="cndScript" select="count(*[not(preceding-sibling::mml:mprescripts) and not(self::mml:mprescripts)]) - 1"/>
    <xsl:choose>
      <xsl:when test="$cndPrescriptStrict &lt;= 0 and $cndScriptStrict &lt;= 0">
        <xsl:apply-templates select="*[1]"/>
      </xsl:when>
      <xsl:when test="$cndPrescriptStrict &lt;= 0">
        <xsl:choose>
          <xsl:when test="$cndSuperScript &gt; 0 and $cndSubScript &gt; 0">
            <xsl:apply-templates select="child::*[1]"/>
            <xsl:call-template name="CreateScripts">
              <xsl:with-param name="ndScripts" select="*[position() &gt; 1]"/>
            </xsl:call-template>
          </xsl:when>
          <xsl:when test="$cndSubScript &gt; 0">
            <xsl:apply-templates select="child::*[1]"/>
            <sub>
              <xsl:apply-templates select="*[position() &gt; 1]"/>
            </sub>
          </xsl:when>
          <xsl:otherwise>
            <xsl:apply-templates select="child::*[1]"/>
            <sup>
              <xsl:apply-templates select="*[position() &gt; 1]"/>
            </sup>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:when>
      <xsl:when test="$cndScriptStrict &lt;= 0">
        <xsl:call-template name="CreatePreScripts">
          <xsl:with-param name="ndScripts" select="mml:mprescripts[1]/following-sibling::*"/>
        </xsl:call-template>
        <xsl:apply-templates select="child::*[1]"/>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="CreatePreScripts">
          <xsl:with-param name="ndScripts" select="mml:mprescripts[1]/following-sibling::*"/>
        </xsl:call-template>
        <xsl:choose>
          <xsl:when test="$cndSuperScript &gt; 0 and $cndSubScript &gt; 0">
            <xsl:apply-templates select="child::*[1]"/>
            <xsl:call-template name="CreateScripts">
              <xsl:with-param name="ndScripts" select="*[(position() &gt; 1) and (position() &lt;= ($cndScript + 1))]"/>
            </xsl:call-template>
          </xsl:when>
          <xsl:when test="$cndSubScript &gt; 0">
            <xsl:apply-templates select="child::*[1]"/>
            <sub>
              <xsl:apply-templates select="*[position() &gt; 1 and (position() &lt;= ($cndScript + 1))]"/>
            </sub>
          </xsl:when>
          <xsl:otherwise>
            <xsl:apply-templates select="child::*[1]"/>
            <sup>
              <xsl:apply-templates select="*[position() &gt; 1 and (position() &lt;= ($cndScript + 1))]"/>
            </sup>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>
  <xsl:template name="CreateScripts">
    <xsl:param name="ndScripts"/>
    <stack>
      <sub>
        <xsl:apply-templates select="$ndScripts[(position() mod 2) = 1]"/>
      </sub>
      <sup>
        <xsl:apply-templates select="$ndScripts[(position() mod 2) = 0]"/>
      </sup>
    </stack>
  </xsl:template>
  <xsl:template name="CreatePreScripts">
    <xsl:param name="ndScripts"/>
    <stack>
      <sub loc="pre">
        <xsl:apply-templates select="$ndScripts[(position() mod 2) = 1]"/>
      </sub>
      <sup loc="pre">
        <xsl:apply-templates select="$ndScripts[(position() mod 2) = 0]"/>
      </sup>
    </stack>
  </xsl:template>
  <!--MultiScripts-->
  <xsl:template match="mml:mfenced">
    <xsl:variable name="c_separators">
      <xsl:choose>
        <xsl:when test="@separators">
          <xsl:value-of select="translate(@separators,' ','')"/>
        </xsl:when>
        <xsl:when test="@mml:separators">
          <xsl:value-of select="translate(@mml:separators,' ','')"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:text>,</xsl:text>
        </xsl:otherwise>
      </xsl:choose>
    </xsl:variable>
    <xsl:choose>
      <xsl:when test="@open">
        <xsl:choose>
          <xsl:when test="@mathcolor">
            <color>
              <xsl:attribute name="code">
                <xsl:value-of select="@mathcolor"/>
              </xsl:attribute>
              <xsl:value-of select="@open"/>
            </color>
          </xsl:when>
          <xsl:otherwise>
            <xsl:value-of select="@open"/>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:when>
      <xsl:when test="@mml:open">
        <xsl:choose>
          <xsl:when test="@mathcolor">
            <color>
              <xsl:attribute name="code">
                <xsl:value-of select="@mathcolor"/>
              </xsl:attribute>
              <xsl:value-of select="@mml:open"/>
            </color>
          </xsl:when>
          <xsl:otherwise>
            <xsl:value-of select="@mml:open"/>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:when>
      <xsl:otherwise>
        <xsl:choose>
          <xsl:when test="@mathcolor">
            <color>
              <xsl:attribute name="code">
                <xsl:value-of select="@mathcolor"/>
              </xsl:attribute>
              <xsl:text>(</xsl:text>
            </color>
          </xsl:when>
          <xsl:otherwise>
            <xsl:text>(</xsl:text>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:otherwise>
    </xsl:choose>
    <xsl:for-each select="*">
      <!--
			<xsl:if test="position() != 1">
				<xsl:value-of select="$c_separators"/>
			</xsl:if>
			<xsl:apply-templates select="."/>
      -->
      <xsl:apply-templates select="."/>
      <xsl:if test="not(position() = last())">
        <xsl:choose>
          <xsl:when test="position() > string-length($c_separators)">
            <xsl:value-of select="substring($c_separators, string-length($c_separators))"/>
          </xsl:when>
          <xsl:otherwise>
            <xsl:value-of select="substring($c_separators, position(), 1)"/>
          </xsl:otherwise>
        </xsl:choose>
        <xsl:text>&#x2009;</xsl:text>
      </xsl:if>
    </xsl:for-each>
    <xsl:choose>
      <xsl:when test="@close">
        <xsl:choose>
          <xsl:when test="@mathcolor">
            <color>
              <xsl:attribute name="code">
                <xsl:value-of select="@mathcolor"/>
              </xsl:attribute>
              <xsl:value-of select="@close"/>
            </color>
          </xsl:when>
          <xsl:otherwise>
            <xsl:value-of select="@close"/>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:when>
      <xsl:when test="@mml:close">
        <xsl:choose>
          <xsl:when test="@mathcolor">
            <color>
              <xsl:attribute name="code">
                <xsl:value-of select="@mathcolor"/>
              </xsl:attribute>
              <xsl:value-of select="@mml:close"/>
            </color>
          </xsl:when>
          <xsl:otherwise>
            <xsl:value-of select="@mml:close"/>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:when>
      <xsl:otherwise>
        <xsl:choose>
          <xsl:when test="@mathcolor">
            <color>
              <xsl:attribute name="code">
                <xsl:value-of select="@mathcolor"/>
              </xsl:attribute>
              <xsl:text>)</xsl:text>
            </color>
          </xsl:when>
          <xsl:otherwise>
            <xsl:text>)</xsl:text>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>
  <xsl:template match="mml:mi">
    <xsl:choose>
      <xsl:when test="@mathvariant">
        <!--normal | bold | italic | bold-italic | double-struck | bold-fraktur | script | bold-script | fraktur | sans-serif | bold-sans-serif | sans-serif-italic | sans-serif-bold-italic | monospace-->
        <xsl:choose>
          <xsl:when test="@mathvariant='normal'">
            <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
          </xsl:when>
          <xsl:when test="@mathvariant='bold'">
            <xsl:choose>
              <xsl:when test="$EmphasisType = '1'">
                <bold>
                  <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
                </bold>
              </xsl:when>
              <xsl:otherwise>
                <emp weight="bold">
                  <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
                </emp>
              </xsl:otherwise>
            </xsl:choose>
          </xsl:when>
          <xsl:when test="@mathvariant='italic'">
            <xsl:choose>
              <xsl:when test="$EmphasisType = '1'">
                <italic>
                  <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
                </italic>
              </xsl:when>
              <xsl:otherwise>
                <emp style="italic">
                  <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
                </emp>
              </xsl:otherwise>
            </xsl:choose>
          </xsl:when>
          <xsl:when test="@mathvariant='bold-italic'">
            <xsl:choose>
              <xsl:when test="$EmphasisType = '1'">
                <bold>
                  <italic>
                    <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
                  </italic>
                </bold>
              </xsl:when>
              <xsl:otherwise>
                <emp weight="bold" style="italic">
                  <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
                </emp>
              </xsl:otherwise>
            </xsl:choose>
          </xsl:when>
          <xsl:otherwise>
            <xsl:element name="mml:{local-name(.)}">
              <xsl:copy-of select="@*"/>
              <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
            </xsl:element>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:when>
      <xsl:otherwise>
        <xsl:choose>
          <xsl:when test="string-length() &gt; 1">
            <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
          </xsl:when>
          <xsl:otherwise>
            <xsl:choose>
              <xsl:when test="$EmphasisType = '1'">
                <italic>
                  <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
                </italic>
              </xsl:when>
              <xsl:otherwise>
                <emp style="italic">
                  <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
                </emp>
              </xsl:otherwise>
            </xsl:choose>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>
  <xsl:template match="mml:mo">
    <xsl:choose>
      <xsl:when test="@accent">
        <xsl:call-template name="RomanText"/>
      </xsl:when>
      <xsl:when test="@separator">
        <xsl:call-template name="RomanText"/>
        <xsl:value-of select="$OperatorSpace"/>
      </xsl:when>
      <xsl:when test="@stretchy">
        <xsl:call-template name="RomanText"/>
      </xsl:when>
      <xsl:when test="not(following-sibling::*) or not(preceding-sibling::*)">
        <xsl:call-template name="RomanText"/>
      </xsl:when>
      <xsl:when test="translate(.,'()[]{}/\~-|&#x2016;&#x22EE;&#x22EF;&#x22F0;&#x22F1;&#x2026;','/////////////////')='/'"><!--Spirit #:60060 - remove the unicode &#x2026; Spirit #:64453 -  uncomment the code-->
        <xsl:call-template name="RomanText"/>
      </xsl:when>
      <xsl:when test="translate(.,'.,;','...')='.'">
        <xsl:call-template name="RomanText"/>
        <xsl:text xml:space="preserve"> </xsl:text>
      </xsl:when>
      <!--
      <xsl:when test="translate(.,',',',')=','">
        <xsl:call-template name="RomanText"/>
        <xsl:text>&#x2009;</xsl:text>
      </xsl:when>
      -->
      <xsl:otherwise>
        <xsl:value-of select="$OperatorSpace"/>
        <xsl:call-template name="RomanText"/>
        <xsl:value-of select="$OperatorSpace"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>
  <xsl:template match="mml:mtext | mml:mn">
    <xsl:call-template name="RomanText"/>
  </xsl:template>
  <xsl:template name="RomanText">
    <xsl:choose>
      <xsl:when test="@mathvariant">
        <!--normal | bold | italic | bold-italic | double-struck | bold-fraktur | script | bold-script | fraktur | sans-serif | bold-sans-serif | sans-serif-italic | sans-serif-bold-italic | monospace-->
        <xsl:choose>
          <xsl:when test="@mathvariant='normal'">
            <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
          </xsl:when>
          <xsl:when test="@mathvariant='bold'">
            <xsl:choose>
              <xsl:when test="$EmphasisType = '1'">
                <bold>
                  <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
                </bold>
              </xsl:when>
              <xsl:otherwise>
                <emp weight="bold">
                  <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
                </emp>
              </xsl:otherwise>
            </xsl:choose>
          </xsl:when>
          <xsl:when test="@mathvariant='italic'">
            <xsl:choose>
              <xsl:when test="$EmphasisType = '1'">
                <italic>
                  <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
                </italic>
              </xsl:when>
              <xsl:otherwise>
                <emp style="italic">
                  <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
                </emp>
              </xsl:otherwise>
            </xsl:choose>
          </xsl:when>
          <xsl:when test="@mathvariant='bold-italic'">
            <xsl:choose>
              <xsl:when test="$EmphasisType = '1'">
                <bold>
                  <italic>
                    <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
                  </italic>
                </bold>
              </xsl:when>
              <xsl:otherwise>
                <emp weight="bold" style="italic">
                  <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
                </emp>
              </xsl:otherwise>
            </xsl:choose>
          </xsl:when>
          <xsl:otherwise>
            <xsl:element name="mml:{local-name(.)}">
              <xsl:copy-of select="@*"/>
              <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
            </xsl:element>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="ApplyText"/><!--Spirit #: 66144-->
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>
  <!--Fraction-->
  <xsl:template match="mml:mfrac[not(@bevelled='true')]">
    <fraction>
      <numer>
        <xsl:apply-templates select="*[1]"/>
      </numer>
      <denom>
        <xsl:apply-templates select="*[2]"/>
      </denom>
    </fraction>
  </xsl:template>
  <xsl:template name="ApplyText">
    <xsl:choose>
      <xsl:when test="@mathcolor">
        <color>
        <xsl:attribute name="code">
          <xsl:value-of select="@mathcolor"/>
        </xsl:attribute>
      <xsl:apply-templates/>
      </color>          
      </xsl:when>
      <xsl:otherwise>
        <xsl:apply-templates/>      
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>  
  <!--Miscellaneous-->
  <xsl:template match="mml:*">
    <xsl:element name="mml:{local-name(.)}">
      <xsl:copy-of select="@*"/>
      <xsl:apply-templates/>
    </xsl:element>
  </xsl:template>
  <xsl:template match="*">
    <xsl:element name="{local-name(.)}">
      <xsl:copy-of select="@*"/>
      <xsl:apply-templates/>
    </xsl:element>
  </xsl:template>
  <xsl:template match="text()|@*">
    <xsl:value-of select="."/>
  </xsl:template>
  <xsl:template match="processing-instruction()|comment()"/>
</xsl:stylesheet>