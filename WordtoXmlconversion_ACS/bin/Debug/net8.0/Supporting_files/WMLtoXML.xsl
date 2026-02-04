<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
      xmlns:mml="http://www.w3.org/1998/Math/MathML"
      xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"
      xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"
      xmlns:wp="http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing"
      xmlns:m="http://schemas.openxmlformats.org/officeDocument/2006/math"
      xmlns:wpc="http://schemas.microsoft.com/office/word/2010/wordprocessingCanvas"
      xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
      xmlns:o="urn:schemas-microsoft-com:office:office"
      xmlns:v="urn:schemas-microsoft-com:vml"
      xmlns:wp14="http://schemas.microsoft.com/office/word/2010/wordprocessingDrawing"
      xmlns:w10="urn:schemas-microsoft-com:office:word"
      xmlns:w14="http://schemas.microsoft.com/office/word/2010/wordml"
      xmlns:wpg="http://schemas.microsoft.com/office/word/2010/wordprocessingGroup"
      xmlns:wpi="http://schemas.microsoft.com/office/word/2010/wordprocessingInk"
      xmlns:wne="http://schemas.microsoft.com/office/word/2006/wordml"
      xmlns:wps="http://schemas.microsoft.com/office/word/2010/wordprocessingShape">
  <!--xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl"-->
  <xsl:output method="xml" indent="no" version="1.0" encoding="utf-8" omit-xml-declaration="yes"/>
  <!--xsl:preserve-space elements="list-of-element-names"/-->
  <!--xsl:strip-space elements="list-of-element-names"/-->

  <xsl:param name="EmphasisType" select="1"/>
  <xsl:param name="TableAlignmentType" select="1"/>

  <xsl:template match="w:sectPr"/>

  <xsl:template match="root">
    <article>
      <xsl:apply-templates/>
    </article>
  </xsl:template>

  <xsl:template match="w:document">
    <content>
      <xsl:apply-templates select="w:body"/>
    </content>
  </xsl:template>

  <xsl:template match="w:body">
    <xsl:apply-templates/>
  </xsl:template>

  <!--smartTagPr-->

  <!--Content Controls-->
  <xsl:template match="w:sdt">
    <!--
    <xsl:variable name="tag">
      <xsl:choose>
        <xsl:when test="w:sdtPr/w:tag/@w:val">
          <xsl:value-of select="w:sdtPr/w:tag/@w:val"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:text>cc</xsl:text>
        </xsl:otherwise>
      </xsl:choose>
    </xsl:variable>
    <xsl:element name="{$tag}">
    -->
    <xsl:element name="S3GCC">
      <xsl:if test="w:sdtPr/w:id/@w:val">
        <xsl:attribute name="id">
          <xsl:value-of select="w:sdtPr/w:id/@w:val"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="w:sdtPr/w:alias/@w:val">
        <xsl:attribute name="altId">
          <xsl:value-of select="w:sdtPr/w:alias/@w:val"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="w:sdtPr/w:tag/@w:val">
        <xsl:attribute name="tag">
          <xsl:value-of select="w:sdtPr/w:tag/@w:val"/>
        </xsl:attribute>
      </xsl:if>
      <!--
      <xsl:if test="w:sdtPr/w:rPr/w:lang/@w:val">
        <xsl:attribute name="language">
          <xsl:value-of select="w:sdtPr/w:rPr/w:lang/@w:val"/>
        </xsl:attribute>
      </xsl:if>
      -->
      <!-- 14613
      <xsl:choose>
        <xsl:when test="w:sdtPr/w:rPr/w:lang/@w:val">
          <xsl:attribute name="language">
            <xsl:value-of select="w:sdtPr/w:rPr/w:lang/@w:val"/>
          </xsl:attribute>
        </xsl:when>
        <xsl:when test="w:sdtPr/w:rPr/w:lang/@w:eastAsia">
          <xsl:attribute name="language">
            <xsl:value-of select="w:sdtPr/w:rPr/w:lang/@w:eastAsia"/>
          </xsl:attribute>
        </xsl:when>
      </xsl:choose>
      -->
      <xsl:choose>
        <xsl:when test="w:sdtContent/w:p/w:pPr/w:rPr/w:lang/@w:val">
          <xsl:attribute name="language">
            <xsl:value-of select="w:sdtContent/w:p/w:pPr/w:rPr/w:lang/@w:val"/>
          </xsl:attribute>
        </xsl:when>
        <xsl:when test="w:sdtContent/w:r/w:rPr/w:lang/@w:val">
          <xsl:attribute name="language">
            <xsl:value-of select="w:sdtContent/w:r/w:rPr/w:lang/@w:val"/>
          </xsl:attribute>
        </xsl:when>
      </xsl:choose>
      <xsl:apply-templates/>
    </xsl:element>
  </xsl:template>

  <xsl:template match="w:sdtPr | w:sdtEndPr"/>

  <xsl:template match="w:sdtContent">
    <xsl:apply-templates/>
  </xsl:template>

  <!--footnote & endnotes-->
  <xsl:template match="w:footnotes">
    <notes type="footnotes">
      <xsl:apply-templates/>
    </notes>
  </xsl:template>

  <xsl:template match="w:endnotes">
    <notes type="endnotes">
      <xsl:apply-templates/>
    </notes>
  </xsl:template>

  <xsl:template match="w:footnote[@w:type='separator'] | w:endnote[@w:type='separator']" />

  <xsl:template match="w:footnote[@w:type='continuationSeparator'] | w:endnote[@w:type='continuationSeparator']" />

  <xsl:template match="w:footnote[@w:type='continuationNotice'] | w:endnote[@w:type='continuationNotice']" />

  <xsl:template match="w:footnote">
    <note>
      <xsl:if test="@w:id">
        <xsl:attribute name="id">
          <xsl:text>footnote</xsl:text>
          <xsl:value-of select="@w:id"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:apply-templates/>
    </note>
  </xsl:template>

  <xsl:template match="w:endnote">
    <note>
      <xsl:if test="@w:id">
        <xsl:attribute name="id">
          <xsl:text>endnote</xsl:text>
          <xsl:value-of select="@w:id"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:apply-templates/>
    </note>
  </xsl:template>

  <xsl:template match="w:footnoteRef | w:endnoteRef"/>

  <!--comments-->
  <xsl:template match="w:comments">
    <comments>
      <xsl:apply-templates/>
    </comments>
  </xsl:template>

  <xsl:template match="w:comment">
    <comment>
      <xsl:if test="@w:author">
        <xsl:attribute name="author">
          <xsl:value-of select="@w:author"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="@w:id">
        <xsl:attribute name="id">
          <xsl:text>comment</xsl:text>
          <xsl:value-of select="@w:id"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:apply-templates/>
    </comment>
  </xsl:template>

  <xsl:template match="w:annotationRef"/>

  <!--Table-->
  <xsl:template match="w:tbl">
    <tgroup>
      <xsl:attribute name="cols">
        <xsl:value-of select="count(w:tblGrid/w:gridCol)"/>
      </xsl:attribute>
      <xsl:if test="w:tblPr/w:bidiVisual">
        <xsl:attribute name="direction">
          <xsl:text>right_to_left</xsl:text>
        </xsl:attribute>
      </xsl:if>
      <!--insideH & insideV-->
      <!--
      <xsl:attribute name="frame">
        <xsl:choose>
          <xsl:when test="w:tblBorders/w:top[not(@w:val='none')] and w:tblBorders/w:bottom[not(@w:val='none')] and w:tblBorders/w:right[not(@w:val='none')] and w:tblBorders/w:left[not(@w:val='none')]">
            <xsl:text>all</xsl:text>
          </xsl:when>
          <xsl:when test="w:tblBorders/w:top[not(@w:val='none')] and w:tblBorders/w:bottom[not(@w:val='none')]">
            <xsl:text>topbot</xsl:text>
          </xsl:when>
          <xsl:when test="w:tblBorders/w:right[not(@w:val='none')] and w:tblBorders/w:left[not(@w:val='none')]">
            <xsl:text>sides</xsl:text>
          </xsl:when>
          <xsl:when test="w:tblBorders/w:top[not(@w:val='none')]">
            <xsl:text>top</xsl:text>
          </xsl:when>
          <xsl:when test="w:tblBorders/w:bottom[not(@w:val='none')]">
            <xsl:text>bottom</xsl:text>
          </xsl:when>
          <xsl:otherwise>
            <xsl:text>none</xsl:text>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:attribute>
      -->
      <xsl:if test="w:tblPr/w:tblBorders/w:top/@w:val">
        <xsl:attribute name="border_top">
          <xsl:value-of select="w:tblPr/w:tblBorders/w:top/@w:val"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="w:tblPr/w:tblBorders/w:bottom/@w:val">
        <xsl:attribute name="border_bottom">
          <xsl:value-of select="w:tblPr/w:tblBorders/w:bottom/@w:val"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="w:tblPr/w:tblBorders/w:left/@w:val">
        <xsl:attribute name="border_left">
          <xsl:value-of select="w:tblPr/w:tblBorders/w:left/@w:val"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="w:tblPr/w:tblBorders/w:right/@w:val">
        <xsl:attribute name="border_right">
          <xsl:value-of select="w:tblPr/w:tblBorders/w:right/@w:val"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="w:tblPr/w:tblBorders/w:insideH/@w:val">
        <xsl:attribute name="border_horizontal">
          <xsl:value-of select="w:tblPr/w:tblBorders/w:insideH/@w:val"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="w:tblPr/w:tblBorders/w:insideV/@w:val">
        <xsl:attribute name="border_vertical">
          <xsl:value-of select="w:tblPr/w:tblBorders/w:insideV/@w:val"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:for-each select="w:tblGrid/w:gridCol">
        <colspec>
          <xsl:attribute name="align">
            <xsl:text>left</xsl:text>
          </xsl:attribute>
          <xsl:attribute name="colname">
            <xsl:text>col</xsl:text>
            <xsl:value-of select="position()"/>
          </xsl:attribute>
          <xsl:attribute name="colnum">
            <xsl:value-of select="position()"/>
          </xsl:attribute>
          <xsl:if test="@w:w">
            <xsl:attribute name="width">
              <xsl:value-of select="@w:w"/>
            </xsl:attribute>
          </xsl:if>
        </colspec>
      </xsl:for-each>
      <!--
      <xsl:if test="w:tr[descendant::w:tcPr/w:shd[@w:fill='00CCFF']]">
        <thead>
          <xsl:apply-templates select="w:tr[descendant::w:tcPr/w:shd[@w:fill='00CCFF']]"/>
        </thead>
      </xsl:if>
      <xsl:if test="w:tr[descendant::w:tcPr/w:shd[@w:fill!='00CCFF']] | w:tr[not(descendant::w:tcPr/w:shd)]">
        <tbody>
          <xsl:apply-templates select="w:tr[descendant::w:tcPr/w:shd[@w:fill!='00CCFF']] | w:tr[not(descendant::w:tcPr/w:shd)]"/>
        </tbody>
      </xsl:if>
      -->
      <xsl:apply-templates select="w:tr"/>
    </tgroup>
  </xsl:template>

  <xsl:template match="w:tbl/w:tblPr"/>

  <xsl:template match="w:tbl/w:tblGrid"/>

  <xsl:template match="w:tr">
    <row>
      <!--xsl:call-template name="row.separator"/-->
      <xsl:apply-templates/>
    </row>
  </xsl:template>

  <xsl:template match="w:tr/w:trPr"/>

  <xsl:template name="row.separator">
    <xsl:variable name="numofcol" select="count(w:tc)"/>
    <xsl:variable name="numofrowsep" select="count(w:tc/w:tcPr/w:tcBorders/w:bottom[not(@w:val='none') and not(@w:val='nil')])"/>
    <xsl:variable name="numofcolsep" select="count(w:tc/w:tcPr/w:tcBorders/w:right[not(@w:val='none') and not(@w:val='nil')])"/>
    <xsl:variable name="isrowsep" select="count(w:tblPrEx/w:tblBorders/w:insideH[not(@w:val='none') and not(@w:val='nil')])"/>
    <xsl:variable name="iscolsep" select="count(w:tblPrEx/w:tblBorders/w:insideV[not(@w:val='none') and not(@w:val='nil')])"/>
    <xsl:if test="($numofcol = $numofrowsep) or ($isrowsep > 0)">
      <xsl:attribute name="rowsep">1</xsl:attribute>
    </xsl:if>
    <xsl:if test="($numofcol = $numofcolsep) or ($iscolsep > 0)">
      <xsl:attribute name="colsep">1</xsl:attribute>
    </xsl:if>
  </xsl:template>

  <xsl:template match="w:tc">
    <entry>
      <xsl:call-template name="cell.rowspan"/>
      <xsl:call-template name="cell.colspan"/>
      <xsl:call-template name="cell.separator"/>
      <xsl:call-template name="cell.alignment"/>
      <xsl:call-template name="cell.valign"/>
      <xsl:call-template name="cell.fill"/>
      <xsl:call-template name="cell.frame"/>
      <xsl:apply-templates/>
    </entry>
  </xsl:template>

  <xsl:template match="w:tc/w:tcPr | w:tblPrEx"/>

  <xsl:template name="cell.rowspan">
    <xsl:if test="w:tcPr[w:vMerge/@w:val='restart']">
      <xsl:attribute name="rowspan">yes</xsl:attribute>
      <xsl:attribute name="morerows">yes</xsl:attribute>
    </xsl:if>
    <xsl:if test="w:tcPr[w:vMerge[not(@w:val)]]">
      <xsl:attribute name="rowspan">no</xsl:attribute>
      <xsl:attribute name="morerows">no</xsl:attribute>
    </xsl:if>
  </xsl:template>

  <xsl:template name="cell.colspan">
    <xsl:variable name="span" select="w:tcPr/w:gridSpan/@w:val"/>
    <xsl:variable name="column-number" select="count(preceding-sibling::w:tc[not(w:tcPr/w:gridSpan)]) + sum(preceding-sibling::w:tc/w:tcPr/w:gridSpan/@w:val) + 1"/>
    <xsl:attribute name="colnum">
      <xsl:value-of select="$column-number"/>
    </xsl:attribute>
    <xsl:attribute name="colname">
      <xsl:text>col</xsl:text>
      <xsl:value-of select="$column-number"/>
    </xsl:attribute>
    <xsl:if test="$span &gt; 0">
      <xsl:attribute name="namest">
        <xsl:text>col</xsl:text>
        <xsl:value-of select="$column-number"/>
      </xsl:attribute>
      <xsl:attribute name="nameend">
        <xsl:text>col</xsl:text>
        <xsl:value-of select="$column-number + $span - 1"/>
      </xsl:attribute>
    </xsl:if>
    <xsl:if test="$span &gt; 1">
      <xsl:attribute name="colspan">
        <xsl:value-of select="$span"/>
      </xsl:attribute>
    </xsl:if>
  </xsl:template>

  <xsl:template name="cell.separator">
    <xsl:if test="w:tcPr/w:tcBorders/w:bottom[@w:val='double']">
      <xsl:attribute name="rowsep">1</xsl:attribute>
    </xsl:if>
    <xsl:if test="w:tcPr/w:tcBorders/w:right[@w:val='double']">
      <xsl:attribute name="colsep">1</xsl:attribute>
    </xsl:if>
    <!--
    <xsl:variable name="numofcol" select="count(ancestor::w:tr/w:tc)"/>
    <xsl:variable name="numofrowsep" select="count(ancestor::w:tr/w:tc/w:tcPr/w:tcBorders/w:bottom[@w:val='double'])"/>
    <xsl:variable name="numofcolsep" select="count(ancestor::w:tr/w:tc/w:tcPr/w:tcBorders/w:right[@w:val='double'])"/>
    <xsl:if test="$numofcol != $numofrowsep">
      <xsl:if test="w:tcPr/w:tcBorders/w:bottom[@w:val='double']">
        <xsl:attribute name="rowsep">1</xsl:attribute>
      </xsl:if>
    </xsl:if>
    <xsl:if test="$numofcol != $numofcolsep">
      <xsl:if test="w:tcPr/w:tcBorders/w:right[@w:val='double']">
        <xsl:attribute name="colsep">1</xsl:attribute>
      </xsl:if>
    </xsl:if>
    -->
  </xsl:template>

  <xsl:template name="cell.alignment">
    <xsl:choose>
      <xsl:when test="w:p/w:pPr/w:jc[@w:val='center'] | w:sdt/w:sdtContent/w:p/w:pPr/w:jc[@w:val='center']| w:sdt/w:sdtContent/w:sdt/w:sdtContent/w:p/w:pPr/w:jc[@w:val='center']">
        <xsl:attribute name="align">center</xsl:attribute>
      </xsl:when>
      <xsl:when test="w:p/w:pPr/w:jc[@w:val='right'] | w:sdt/w:sdtContent/w:p/w:pPr/w:jc[@w:val='right']">
        <xsl:attribute name="align">right</xsl:attribute>
      </xsl:when>
      <xsl:when test="w:p/w:pPr/w:jc[@w:val='both'] | w:sdt/w:sdtContent/w:p/w:pPr/w:jc[@w:val='both']">
        <xsl:attribute name="align">justify</xsl:attribute>
      </xsl:when>
      <xsl:otherwise>
        <xsl:attribute name="align">left</xsl:attribute>
      </xsl:otherwise>
    </xsl:choose>
    <xsl:if test="$TableAlignmentType='1'">
      <xsl:choose>
        <!--w:p/w:r/w:rPr/w:color-->
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='0000FF'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='0000FF']">
          <xsl:attribute name="align">center</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='666699'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='666699']">
          <xsl:attribute name="align">right</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='993300'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='993300']">
          <xsl:attribute name="align">justify</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='000080'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='000080']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">.</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='333300'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='333300']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">,</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='003300'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='003300']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">=</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='800000'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='800000']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">&#x00B7;</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='003366'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='003366']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">&#x2212;</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='008000'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='008000']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">&#x2013;</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='333399'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='333399']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">+</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='FF6600'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='FF6600']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">&#x00B1;</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='993366'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='993366']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">[space]</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='FF0000'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='FF0000']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">&#x00D7;</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='800080'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='800080']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">(</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='FF00FF'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='FF00FF']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">/</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='3366FF'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='3366FF']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">[</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='FF99CC'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='FF99CC']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">&#x00F7;</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='FF99CC'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='FF99CC']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">&#x00F7;</xsl:attribute>
        </xsl:when>
        <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='339966'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='339966']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">&#x200b;</xsl:attribute>
        </xsl:when>
          <xsl:when test="w:p/w:pPr/w:rPr/w:color[@w:val='808000'] | w:sdt/w:sdtContent/w:p/w:pPr/w:rPr/w:color[@w:val='808000']">
          <xsl:attribute name="align">char</xsl:attribute>
          <xsl:attribute name="char">&#x002D;</xsl:attribute>
        </xsl:when>
        <!--<xsl:otherwise>
        <xsl:attribute name="align">left</xsl:attribute>
      </xsl:otherwise>-->
      </xsl:choose>
    </xsl:if>
  </xsl:template>

  <xsl:template name="cell.valign">
    <xsl:choose>
      <xsl:when test="w:tcPr/w:vAlign[@w:val='center']">
        <xsl:attribute name="valign">middle</xsl:attribute>
      </xsl:when>
      <xsl:when test="w:tcPr/w:vAlign[@w:val='bottom']">
        <xsl:attribute name="valign">bottom</xsl:attribute>
      </xsl:when>
      <xsl:otherwise>
        <xsl:attribute name="valign">top</xsl:attribute>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <xsl:template name="cell.fill">
    <xsl:if test="w:tcPr/w:shd/@w:fill">
      <xsl:attribute name="fill">
        <xsl:value-of select="w:tcPr/w:shd/@w:fill"/>
      </xsl:attribute>
    </xsl:if>
  </xsl:template>

  <xsl:template name="cell.frame">
    <xsl:if test="w:tcPr/w:tcBorders/w:top/@w:val">
      <xsl:attribute name="border_top">
        <xsl:value-of select="w:tcPr/w:tcBorders/w:top/@w:val"/>
      </xsl:attribute>
    </xsl:if>
    <xsl:if test="w:tcPr/w:tcBorders/w:bottom/@w:val">
      <xsl:attribute name="border_bottom">
        <xsl:value-of select="w:tcPr/w:tcBorders/w:bottom/@w:val"/>
      </xsl:attribute>
    </xsl:if>
    <xsl:if test="w:tcPr/w:tcBorders/w:left/@w:val">
      <xsl:attribute name="border_left">
        <xsl:value-of select="w:tcPr/w:tcBorders/w:left/@w:val"/>
      </xsl:attribute>
    </xsl:if>
    <xsl:if test="w:tcPr/w:tcBorders/w:right/@w:val">
      <xsl:attribute name="border_right">
        <xsl:value-of select="w:tcPr/w:tcBorders/w:right/@w:val"/>
      </xsl:attribute>
    </xsl:if>
    <xsl:if test="w:tcPr/w:tcBorders/w:insideH/@w:val">
      <xsl:attribute name="border_horizontal">
        <xsl:value-of select="w:tcPr/w:tcBorders/w:insideH/@w:val"/>
      </xsl:attribute>
    </xsl:if>
    <xsl:if test="w:tcPr/w:tcBorders/w:insideV/@w:val">
      <xsl:attribute name="border_vertical">
        <xsl:value-of select="w:tcPr/w:tcBorders/w:insideV/@w:val"/>
      </xsl:attribute>
    </xsl:if>
  </xsl:template>

  <!--Paragraph-->
  <xsl:template match="w:p">
    <xsl:choose>
      <xsl:when test="w:pPr/w:numPr[w:numId[@w:val='0']]">
        <xsl:call-template name="p"/>
      </xsl:when>
      <xsl:when test="w:pPr/w:numPr[w:numId or w:ilvl or w:numFmt]">
        <list-item>
          <xsl:attribute name="level">
            <xsl:choose>
              <xsl:when test="w:pPr/w:numPr/w:ilvl/@w:val">
                <xsl:value-of select="w:pPr/w:numPr/w:ilvl/@w:val"/>
              </xsl:when>
              <xsl:otherwise>
                <xsl:text>0</xsl:text>
              </xsl:otherwise>
            </xsl:choose>
          </xsl:attribute>
          <xsl:choose>
            <xsl:when test="w:pPr/w:numPr/w:numFmt/@w:val">
              <xsl:attribute name="format">
                <xsl:value-of select="w:pPr/w:numPr/w:numFmt/@w:val"/>
              </xsl:attribute>
				<xsl:if test="w:pPr/w:numPr/w:lvlText/@w:val">
					<xsl:attribute name="text">
						<xsl:value-of select="w:pPr/w:numPr/w:lvlText/@w:val"/>
					</xsl:attribute>
				</xsl:if>
              <xsl:if test="w:pPr/w:numPr/w:numFmt[@w:val='bullet']">
                <xsl:if test="w:pPr/w:numPr/w:lvlText/@w:val">
                  <xsl:attribute name="text">
                    <xsl:value-of select="w:pPr/w:numPr/w:lvlText/@w:val"/>
                  </xsl:attribute>
                </xsl:if>
                <!--
                <xsl:if test="w:pPr/w:numPr/w:rPr/w:rFonts/@w:ascii">
                  <xsl:attribute name="font">
                    <xsl:value-of select="w:pPr/w:numPr/w:rPr/w:rFonts/@w:ascii"/>
                  </xsl:attribute>
                </xsl:if>
                -->
                <xsl:choose>
                  <xsl:when test="w:pPr/w:numPr/w:rPr/w:rFonts[@w:hint='cs']/@w:cs">
                    <xsl:attribute name="font">
                      <xsl:value-of select="w:pPr/w:numPr/w:rPr/w:rFonts/@w:cs"/>
                    </xsl:attribute>
                  </xsl:when>
                  <xsl:when test="w:pPr/w:numPr/w:rPr/w:rFonts[@w:hint='eastAsia']/@w:eastAsia">
                    <xsl:attribute name="font">
                      <xsl:value-of select="w:pPr/w:numPr/w:rPr/w:rFonts/@w:eastAsia"/>
                    </xsl:attribute>
                  </xsl:when>
                  <xsl:when test="w:pPr/w:numPr/w:rPr/w:rFonts/@w:ascii">
                    <xsl:attribute name="font">
                      <xsl:value-of select="w:pPr/w:numPr/w:rPr/w:rFonts/@w:ascii"/>
                    </xsl:attribute>
                  </xsl:when>
                </xsl:choose>
              </xsl:if>
            </xsl:when>
            <xsl:otherwise>
              <xsl:attribute name="format">
                <xsl:text>bullet</xsl:text>
              </xsl:attribute>
              <xsl:attribute name="text">
                <xsl:text>&#x2022;</xsl:text>
              </xsl:attribute>
              <xsl:attribute name="font">
                <xsl:text>Times New Roman</xsl:text>
              </xsl:attribute>
            </xsl:otherwise>
          </xsl:choose>
          <xsl:if test="w:pPr/w:numPr/w:pPr/w:ind/@w:left">
            <xsl:attribute name="left_ind">
              <xsl:value-of select="w:pPr/w:numPr/w:pPr/w:ind/@w:left"/>
            </xsl:attribute>
          </xsl:if>
          <xsl:if test="w:pPr/w:numPr/w:pPr/w:ind/@w:right">
            <xsl:attribute name="right_ind">
              <xsl:value-of select="w:pPr/w:numPr/w:pPr/w:ind/@w:right"/>
            </xsl:attribute>
          </xsl:if>
          <xsl:choose>
            <xsl:when test="w:pPr/w:numPr/w:pPr/w:ind/@w:firstLine">
              <xsl:attribute name="first_ind">
                <xsl:value-of select="w:pPr/w:numPr/w:pPr/w:ind/@w:firstLine"/>
              </xsl:attribute>
            </xsl:when>
            <xsl:when test="w:pPr/w:numPr/w:pPr/w:ind/@w:hanging">
              <xsl:attribute name="first_ind">
                <xsl:text>-</xsl:text>
                <xsl:value-of select="w:pPr/w:numPr/w:pPr/w:ind/@w:hanging"/>
              </xsl:attribute>
            </xsl:when>
          </xsl:choose>
          <xsl:call-template name="p"/>
        </list-item>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="p"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <xsl:template name="p">
    <p>
      <xsl:attribute name="style">
        <xsl:choose>
          <xsl:when test="w:pPr/w:pStyle/@w:val">
            <xsl:value-of select="w:pPr/w:pStyle/@w:val"/>
          </xsl:when>
          <xsl:otherwise>
            <xsl:text></xsl:text>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:attribute>
      <xsl:if test="w:pPr/w:ind/@w:left">
        <xsl:attribute name="left_ind">
          <xsl:value-of select="w:pPr/w:ind/@w:left"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="w:pPr/w:ind/@w:right">
        <xsl:attribute name="right_ind">
          <xsl:value-of select="w:pPr/w:ind/@w:right"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:choose>
        <xsl:when test="w:pPr/w:ind/@w:firstLine">
          <xsl:attribute name="first_ind">
            <xsl:value-of select="w:pPr/w:ind/@w:firstLine"/>
          </xsl:attribute>
        </xsl:when>
        <xsl:when test="w:pPr/w:ind/@w:hanging">
          <xsl:attribute name="first_ind">
            <xsl:text>-</xsl:text>
            <xsl:value-of select="w:pPr/w:ind/@w:hanging"/>
          </xsl:attribute>
        </xsl:when>
      </xsl:choose>
      <!--
      <xsl:if test="w:bookmarkStart/@w:name">
        <xsl:attribute name="id">
          <xsl:value-of select="w:bookmarkStart/@w:name"/>
        </xsl:attribute>
      </xsl:if>
      -->
      <xsl:if test="w:pPr/w:jc/@w:val">
        <xsl:attribute name="text_align">
          <xsl:value-of select="w:pPr/w:jc/@w:val"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="w:pPr/w:rPr/w:lang/@w:val">
        <xsl:attribute name="language">
          <xsl:value-of select="w:pPr/w:rPr/w:lang/@w:val"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:choose>
        <xsl:when test="w:pPr/w:rPr/w:del">
          <xsl:attribute name="delta">
            <xsl:text>del</xsl:text>
          </xsl:attribute>
        </xsl:when>
        <xsl:when test="w:pPr/w:rPr/w:ins">
          <xsl:attribute name="delta">
            <xsl:text>ins</xsl:text>
          </xsl:attribute>
        </xsl:when>
      </xsl:choose>
      <xsl:apply-templates/>
    </p>
  </xsl:template>

  <xsl:template match="w:p/w:pPr | w:ins/w:pPr | w:del/w:pPr"/>

  <xsl:template match="w:customXmlInsRangeStart | w:customXmlInsRangeEnd"/>
  <!--
  <xsl:template match="w:customXmlDelRangeStart | w:customXmlDelRangeEnd"/>
  -->

  <xsl:template match="w:customXmlDelRangeStart">
    <DELstart>
      <xsl:if test="@w:id">
        <xsl:attribute name="id">
          <xsl:value-of select="@w:id"/>
        </xsl:attribute>
      </xsl:if>
    </DELstart>
    <DEL>
      <xsl:apply-templates/>
    </DEL>
  </xsl:template>

  <xsl:template match="w:customXmlDelRangeEnd">
    <DEL>
      <xsl:apply-templates/>
    </DEL>
    <DELend>
      <xsl:if test="@w:id">
        <xsl:attribute name="id">
          <xsl:value-of select="@w:id"/>
        </xsl:attribute>
      </xsl:if>
    </DELend>
  </xsl:template>

  <xsl:template match="w:del/w:r/w:fldChar | w:del/w:r/w:delInstrText"/>

  <xsl:template match="w:del">
    <DEL>
	<xsl:if test="@w:author">
		<xsl:attribute name="author">
		<xsl:value-of select="@w:author"/>
		</xsl:attribute>
	</xsl:if>
      <xsl:apply-templates/>
    </DEL>
  </xsl:template>

  <xsl:template match="w:ins">
    <INS>
	<xsl:if test="@w:author">
		<xsl:attribute name="author">
		<xsl:value-of select="@w:author"/>
		</xsl:attribute>
	</xsl:if>
      <xsl:apply-templates/>
    </INS>
  </xsl:template>

  <xsl:template match="w:r">
    <xsl:choose>
      <xsl:when test="w:rPr/w:vanish[not(@w:val='0') and not(@w:val='false') and not(@w:val='off')]">
        <HIDDEN>
          <xsl:call-template name="emphasis"/>
        </HIDDEN>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="emphasis"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <xsl:template match="w:r/w:rPr | w:ins/w:rPr | w:del/w:rPr | w:r/w:lastRenderedPageBreak"/>

  <!--w:delText | w:instrText-->
  <xsl:template match="w:t">
    <xsl:apply-templates/>
  </xsl:template>

  <xsl:template match="w:delText | w:instrText">
    <TEXT>
      <xsl:apply-templates/>
    </TEXT>
  </xsl:template>

  <xsl:template match="w:noBreakHyphen">
    <xsl:text>&#x2011;</xsl:text>
  </xsl:template>

  <xsl:template match="w:tab">
    <tab>
      <xsl:apply-templates/>
    </tab>
    <!--
    <xsl:text>&#x9;</xsl:text>
    -->
  </xsl:template>

  <!--
  <xsl:template match="w:br[@w:type='page']">
    <xsl:apply-templates/>
  </xsl:template>
  -->

  <xsl:template match="w:br">
    <break>
      <xsl:if test="@w:type">
        <xsl:attribute name="type">
          <xsl:value-of select="@w:type"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:apply-templates/>
    </break>
  </xsl:template>

  <xsl:template match="w:sym">
    <symbol>
      <xsl:if test="@w:font">
        <xsl:attribute name="font">
          <xsl:value-of select="@w:font"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="@w:char">
        <xsl:text disable-output-escaping="yes">&amp;#x</xsl:text>
        <xsl:value-of select="@w:char"/>
        <xsl:text>;</xsl:text>
      </xsl:if>
    </symbol>
    <!--
    <mml:math display="inline" alttext="symbol">
      <mml:mtext mathvariant="normal">
        <xsl:if test="@w:font">
          <xsl:attribute name="fontfamily">
            <xsl:value-of select="@w:font"/>
          </xsl:attribute>
        </xsl:if>
        <xsl:if test="@w:char">
          <xsl:text disable-output-escaping="yes">&amp;#x</xsl:text>
          <xsl:value-of select="@w:char"/>
          <xsl:text>;</xsl:text>
        </xsl:if>
      </mml:mtext>
    </mml:math>
    -->
    <!--
    <symbol>
      <xsl:if test="@w:font">
        <xsl:attribute name="font">
          <xsl:value-of select="@w:font"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="@w:char">
        <xsl:attribute name="char">
          <xsl:value-of select="@w:char"/>
        </xsl:attribute>
      </xsl:if>
    </symbol>
    -->
  </xsl:template>

  <xsl:template match="w:hyperlink">
    <xref>
      <xsl:attribute name="ref-type">hyperlink</xsl:attribute>
      <xsl:if test="@w:anchor">
        <xsl:attribute name="refId">
          <xsl:value-of select="@w:anchor"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="@r:id">
        <xsl:attribute name="id">
          <xsl:value-of select="@r:id"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="@w:href">
        <xsl:attribute name="href">
          <xsl:value-of select="@w:href"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="@w:tgtFrame">
        <xsl:attribute name="target">
          <xsl:value-of select="@w:tgtFrame"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="@w:tooltip">
        <xsl:attribute name="tooltip">
          <xsl:value-of select="@w:tooltip"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:apply-templates/>
    </xref>
  </xsl:template>

  <xsl:template match="w:bookmarkStart">
    <bookmark>
      <xsl:if test="@w:id">
        <xsl:attribute name="id">
          <xsl:value-of select="@w:id"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="@w:name">
        <xsl:attribute name="name">
          <xsl:value-of select="@w:name"/>
        </xsl:attribute>
      </xsl:if>
    </bookmark>
  </xsl:template>

  <!--<xsl:template match="w:bookmarkEnd"/>-->

  <xsl:template match="w:bookmarkEnd">
    <bookmark-end>
      <xsl:if test="@w:id">
        <xsl:attribute name="id">
          <xsl:value-of select="@w:id"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="@w:name">
        <xsl:attribute name="name">
          <xsl:value-of select="@w:name"/>
        </xsl:attribute>
      </xsl:if>
    </bookmark-end>
  </xsl:template>

  <xsl:template match="w:commentReference">
    <xref>
      <xsl:attribute name="ref-type">comment</xsl:attribute>
      <xsl:if test="@w:id">
        <xsl:attribute name="refId">
          <xsl:text>comment</xsl:text>
          <xsl:value-of select="@w:id"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:apply-templates/>
    </xref>
  </xsl:template>

  <xsl:template match="w:commentRangeStart | w:commentRangeEnd"/>

  <xsl:template match="w:footnoteReference">
    <xref>
      <xsl:attribute name="ref-type">footnote</xsl:attribute>
      <xsl:if test="@w:id">
        <xsl:attribute name="refId">
          <xsl:text>footnote</xsl:text>
          <xsl:value-of select="@w:id"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:apply-templates/>
    </xref>
  </xsl:template>

  <xsl:template match="w:endnoteReference">
    <xref>
      <xsl:attribute name="ref-type">endnote</xsl:attribute>
      <xsl:if test="@w:id">
        <xsl:attribute name="refId">
          <xsl:text>endnote</xsl:text>
          <xsl:value-of select="@w:id"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:apply-templates/>
    </xref>
  </xsl:template>

  <xsl:template match="w:smartTagPr"/>

  <xsl:template match="w:smartTag | w:proofErr">
    <xsl:apply-templates/>
  </xsl:template>

  <!--30076-->
  <xsl:template match="mc:AlternateContent | mc:Choice | mc:Fallback">
    <xsl:choose>
      <xsl:when test="mc:Choice">
        <xsl:apply-templates select="mc:Choice[1]"/>
      </xsl:when>
      <xsl:when test="mc:Fallback">
        <xsl:apply-templates select="mc:Fallback"/>
      </xsl:when>
      <xsl:otherwise>
        <inline-graphic>
          <xsl:apply-templates/>
        </inline-graphic>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <xsl:template match="mc:Choice | mc:Fallback">
    <xsl:apply-templates/>
  </xsl:template>

  <xsl:template match="w:drawing">
	  <inline-graphic>
		  <xsl:choose>
			  <xsl:when test="wp:anchor/wp:docPr/@descr">
				  <xsl:attribute name="href">
					  <xsl:value-of select="wp:anchor/wp:docPr/@descr"/>
				  </xsl:attribute>
			  </xsl:when>
			  <xsl:when test="wp:inline/wp:docPr/@descr">
				  <xsl:attribute name="href">
					  <xsl:value-of select="wp:inline/wp:docPr/@descr"/>
				  </xsl:attribute>
			  </xsl:when>
		  </xsl:choose>
		  <xsl:if test="wp:anchor/wp:docPr/@title | wp:inline/wp:docPr/@title">
			  <xsl:attribute name="Mathtype7">
				  <xsl:value-of select="wp:inline/wp:docPr/@title"/>
			  </xsl:attribute>
		  </xsl:if>
	  </inline-graphic>
  </xsl:template>

  <!--fields-->
  <!--xsl:template match="w:fldChar"/-->

  <xsl:template match="w:object | w:pict">
    <xsl:choose>
      <xsl:when test="v:shape">
        <xsl:apply-templates select="v:shape"/>
      </xsl:when>
      <xsl:otherwise>
        <inline-graphic/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <xsl:template match="v:shapetype | v:fill"/>

  <xsl:template match="v:shape">
    <xsl:choose>
      <xsl:when test="v:textbox">
        <xsl:apply-templates select="v:textbox"/>
      </xsl:when>
      <xsl:when test="v:imagedata">
        <xsl:apply-templates select="v:imagedata"/>
      </xsl:when>
      <xsl:when test="o:OLEObject">
        <xsl:apply-templates select="o:OLEObject"/>
      </xsl:when>
      <xsl:otherwise>
        <inline-graphic/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!--imagedata-->
  <xsl:template match="v:imagedata | o:OLEObject">
    <inline-graphic>
      <xsl:if test="@r:id">
        <xsl:attribute name="rid">
          <xsl:value-of select="@r:id"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="@w:href">
        <xsl:attribute name="src">
          <xsl:value-of select="@w:href"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="@ProgID">
        <xsl:attribute name="pid">
          <xsl:value-of select="@ProgID"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="@o:title">
        <xsl:attribute name="alt">
          <xsl:value-of select="@o:title"/>
        </xsl:attribute>
      </xsl:if>
    </inline-graphic>
  </xsl:template>

  <!--textbox-->
  <xsl:template match="v:textbox">
    <textbox>
      <xsl:apply-templates/>
    </textbox>
  </xsl:template>

  <xsl:template match="w:txbxContent">
    <textbox-content>
      <xsl:apply-templates/>
    </textbox-content>
  </xsl:template>

  <!--math-->
  <xsl:template match="m:oMathPara">
    <display>
      <xsl:attribute name="type">
        <xsl:text>math</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates/>
    </display>
  </xsl:template>

  <xsl:template match="m:oMathParaPr"/>

  <!--emphasis-->
  <xsl:template name="emphasis">
    <xsl:call-template name="rtl"/>
  </xsl:template>

  <!--rtl-->
  <xsl:template name="rtl">
    <xsl:choose>
      <xsl:when test="w:rPr/w:rtl">
        <R2L>
          <xsl:call-template name="style"/>
        </R2L>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="style"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!--char style-->
  <xsl:template name="style">
    <xsl:choose>
      <xsl:when test="w:rPr/w:rStyle/@w:val">
        <span>
          <xsl:attribute name="style">
            <xsl:value-of select="w:rPr/w:rStyle/@w:val"/>
          </xsl:attribute>
          <xsl:call-template name="shading"/>
        </span>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="shading"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!--shading-->
  <xsl:template name="shading">
    <xsl:choose>
      <xsl:when test="w:rPr/w:shd/@w:fill">
        <shading>
          <xsl:attribute name="fill">
            <xsl:value-of select="w:rPr/w:shd/@w:fill"/>
          </xsl:attribute>
          <xsl:call-template name="script"/>
        </shading>
      </xsl:when>
      <xsl:when test="w:rPr/w:highlight/@w:val">
        <shading>
          <xsl:attribute name="fill">
            <xsl:value-of select="w:rPr/w:highlight/@w:val"/>
          </xsl:attribute>
          <xsl:call-template name="script"/>
        </shading>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="script"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!--script-->
  <xsl:template name="script">
    <xsl:choose>
      <xsl:when test="w:rPr/w:vertAlign[@w:val='subscript']">
        <sub>
          <xsl:if test="w:rPr/w:rStyle[@w:val='pre-subscript']">
            <xsl:attribute name="loc">pre</xsl:attribute>
          </xsl:if>
          <xsl:call-template name="EmphasisZero"/>
        </sub>
      </xsl:when>
      <xsl:when test="w:rPr/w:vertAlign[@w:val='superscript']">
        <sup>
          <xsl:if test="w:rPr/w:rStyle[@w:val='pre-superscript']">
            <xsl:attribute name="loc">pre</xsl:attribute>
          </xsl:if>
          <xsl:call-template name="EmphasisZero"/>
        </sup>
      </xsl:when>
      <xsl:when test="w:rPr/w:position[@w:val &lt; 0]">
        <sub>
          <xsl:if test="w:rPr/w:rStyle[@w:val='pre-subscript']">
            <xsl:attribute name="loc">pre</xsl:attribute>
          </xsl:if>
          <xsl:call-template name="EmphasisZero"/>
        </sub>
      </xsl:when>
      <xsl:when test="w:rPr/w:position[@w:val &gt; 0]">
        <sup>
          <xsl:if test="w:rPr/w:rStyle[@w:val='pre-superscript']">
            <xsl:attribute name="loc">pre</xsl:attribute>
          </xsl:if>
          <xsl:call-template name="EmphasisZero"/>
        </sup>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="EmphasisZero"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!--EmphasisType-->

  <xsl:template name="EmphasisZero">
    <xsl:choose>
      <xsl:when test="$EmphasisType='1'">
        <xsl:call-template name="EmphasisOne"/>
      </xsl:when>
      <xsl:when test="$EmphasisType='2'">
        <xsl:call-template name="EmphasisTwo"/>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="EmphasisOne"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <xsl:template name="EmphasisOne">
    <xsl:call-template name="underline"/>
  </xsl:template>

  <!--
    20093
    @w:val and not(@w:val='0') and not(@w:val='none') and not(@w:val='off')
    changed to
    not(@w:val='0') and not(@w:val='none') and not(@w:val='off')
    
    20123
    not(@w:val='') - added
    -->

  <xsl:template name="EmphasisTwo">
    <emp>
      <!-- 20123 & 20137 - @w:val required for underline -->
      <xsl:if test="w:rPr/w:u[@w:val and not(@w:val='0') and not(@w:val='none') and not(@w:val='off') and not(@w:val='')]">
        <xsl:attribute name="underline">
          <xsl:value-of select="w:rPr/w:u/@w:val"/>
        </xsl:attribute>
      </xsl:if>
      <xsl:choose>
        <xsl:when test="w:rPr/w:dstrike[not(@w:val='0') and not(@w:val='none') and not(@w:val='off') and not(@w:val='')]">
          <xsl:attribute name="strike">
            <xsl:text>double</xsl:text>
          </xsl:attribute>
        </xsl:when>
        <xsl:when test="w:rPr/w:strike[not(@w:val='0') and not(@w:val='none') and not(@w:val='off') and not(@w:val='')]">
          <xsl:attribute name="strike">
            <xsl:text>single</xsl:text>
          </xsl:attribute>
        </xsl:when>
      </xsl:choose>
      <xsl:if test="w:rPr/w:b[not(@w:val='0') and not(@w:val='none') and not(@w:val='off') and not(@w:val='')]">
        <xsl:attribute name="weight">
          <xsl:text>bold</xsl:text>
        </xsl:attribute>
      </xsl:if>
      <xsl:if test="w:rPr/w:i[not(@w:val='0') and not(@w:val='none') and not(@w:val='off') and not(@w:val='')]">
        <xsl:attribute name="style">
          <xsl:text>italic</xsl:text>
        </xsl:attribute>
      </xsl:if>
      <xsl:choose>
        <xsl:when test="w:rPr/w:caps[not(@w:val='0') and not(@w:val='none') and not(@w:val='off') and not(@w:val='')]">
          <xsl:attribute name="variant">
            <xsl:text>caps</xsl:text>
          </xsl:attribute>
        </xsl:when>
        <xsl:when test="w:rPr/w:smallCaps[not(@w:val='0') and not(@w:val='none') and not(@w:val='off') and not(@w:val='')]">
          <xsl:attribute name="variant">
            <xsl:text>small-caps</xsl:text>
          </xsl:attribute>
        </xsl:when>
      </xsl:choose>
      <!--
      <xsl:if test="w:rPr/w:rFonts[@w:ascii]">
        <xsl:attribute name="font">
          <xsl:value-of select="w:rPr/w:rFonts/@w:ascii"/>
        </xsl:attribute>
      </xsl:if>
      -->
      <xsl:choose>
        <xsl:when test="w:rPr/w:rFonts[@w:hint='cs']/@w:cs">
          <xsl:attribute name="font">
            <xsl:value-of select="w:rPr/w:rFonts/@w:cs"/>
          </xsl:attribute>
        </xsl:when>
        <xsl:when test="w:rPr/w:rFonts[@w:hint='eastAsia']/@w:eastAsia">
          <xsl:attribute name="font">
            <xsl:value-of select="w:rPr/w:rFonts/@w:eastAsia"/>
          </xsl:attribute>
        </xsl:when>
        <xsl:when test="w:rPr/w:rFonts/@w:ascii">
          <xsl:attribute name="font">
            <xsl:value-of select="w:rPr/w:rFonts/@w:ascii"/>
          </xsl:attribute>
        </xsl:when>
      </xsl:choose>
      <xsl:call-template name="color"/>
    </emp>
  </xsl:template>

  <!--underline-->
  <xsl:template name="underline">
    <xsl:choose>
      <xsl:when test="w:rPr/w:u[@w:val and not(@w:val='0') and not(@w:val='none') and not(@w:val='off') and not(@w:val='')]">
        <underline>
          <xsl:attribute name="style">
            <xsl:value-of select="w:rPr/w:u/@w:val"/>
          </xsl:attribute>
          <xsl:call-template name="dstrike"/>
        </underline>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="dstrike"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!--strike-->
  <xsl:template name="dstrike">
    <xsl:choose>
      <xsl:when test="w:rPr/w:dstrike[not(@w:val='0') and not(@w:val='none') and not(@w:val='off') and not(@w:val='')]">
        <strike style="double">
          <xsl:call-template name="strike"/>
        </strike>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="strike"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <xsl:template name="strike">
    <xsl:choose>
      <xsl:when test="w:rPr/w:strike[not(@w:val='0') and not(@w:val='none') and not(@w:val='off') and not(@w:val='')]">
        <strike>
          <xsl:call-template name="overline"/>
        </strike>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="overline"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!--overline-->
  <xsl:template name="overline">
    <xsl:call-template name="bold"/>
  </xsl:template>

  <!--bold-->
  <xsl:template name="bold">
    <xsl:choose>
      <xsl:when test="w:rPr/w:b[not(@w:val='0') and not(@w:val='none') and not(@w:val='off') and not(@w:val='')]">
        <bold>
          <xsl:call-template name="italic"/>
        </bold>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="italic"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!--italic-->
  <xsl:template name="italic">
    <xsl:choose>
      <xsl:when test="w:rPr/w:i[not(@w:val='0') and not(@w:val='none') and not(@w:val='off') and not(@w:val='')]">
        <italic>
          <xsl:call-template name="caps"/>
        </italic>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="caps"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!--allcaps-->
  <xsl:template name="caps">
    <xsl:choose>
      <xsl:when test="w:rPr/w:caps[not(@w:val='0') and not(@w:val='none') and not(@w:val='off') and not(@w:val='')]">
        <caps>
          <xsl:call-template name="sc"/>
        </caps>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="sc"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!--sc-->
  <xsl:template name="sc">
    <xsl:choose>
      <xsl:when test="w:rPr/w:smallCaps[not(@w:val='0') and not(@w:val='none') and not(@w:val='off') and not(@w:val='')]">
        <sc>
          <xsl:call-template name="font"/>
        </sc>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="font"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!--sans-serif, serif, monospace and other fonts-->
  <xsl:template name="font">
    <!--
    <xsl:choose>
      <xsl:when test="w:rPr/w:rFonts[@w:ascii]">
        <font>
          <xsl:attribute name="name">
            <xsl:value-of select="w:rPr/w:rFonts/@w:ascii"/>
          </xsl:attribute>
          <xsl:call-template name="color"/>
        </font>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="color"/>
      </xsl:otherwise>
    </xsl:choose>
    -->
    <xsl:choose>
      <xsl:when test="w:rPr/w:rFonts[@w:hint='cs']/@w:cs">
        <font>
          <xsl:attribute name="name">
            <xsl:value-of select="w:rPr/w:rFonts/@w:cs"/>
          </xsl:attribute>
          <xsl:call-template name="color"/>
        </font>
      </xsl:when>
      <xsl:when test="w:rPr/w:rFonts[@w:hint='eastAsia']/@w:eastAsia">
        <font>
          <xsl:attribute name="name">
            <xsl:value-of select="w:rPr/w:rFonts/@w:eastAsia"/>
          </xsl:attribute>
          <xsl:call-template name="color"/>
        </font>
      </xsl:when>
      <xsl:when test="w:rPr/w:rFonts/@w:ascii">
        <font>
          <xsl:attribute name="name">
            <xsl:value-of select="w:rPr/w:rFonts/@w:ascii"/>
          </xsl:attribute>
          <xsl:call-template name="color"/>
        </font>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="color"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!--color-->
  <xsl:template name="color">
    <xsl:choose>
      <xsl:when test="w:rPr/w:color/@w:val">
        <color>
          <xsl:attribute name="code">
            <xsl:value-of select="w:rPr/w:color/@w:val"/>
          </xsl:attribute>
          <xsl:call-template name="outline"/>
        </color>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="outline"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!--outline-->
  <xsl:template name="outline">
    <xsl:choose>
      <xsl:when test="w:rPr/w:outline[not(@w:val='0') and not(@w:val='none') and not(@w:val='off') and not(@w:val='')]">
        <outline>
          <xsl:call-template name="text"/>
        </outline>
      </xsl:when>
      <!--<xsl:when test="w:rPr/w14:textOutline">
        <outline>
          <xsl:call-template name="text"/>
        </outline>
      </xsl:when>-->
      <xsl:otherwise>
        <xsl:call-template name="text"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!--rtl-->
  <!--
  <xsl:template name="rtl">
    <xsl:choose>
      <xsl:when test="w:rPr/w:rtl">
        <R2L>
          <xsl:call-template name="text"/>
        </R2L>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="text"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>
  -->

  <xsl:template name="text">
    <xsl:apply-templates/>
  </xsl:template>

  <!--all-->
  <xsl:template match="mml:*">
    <xsl:element name="mml:{local-name()}">
      <!-- go process attributes and children -->
      <xsl:apply-templates select="@*|node()"/>
    </xsl:element>
  </xsl:template>

  <xsl:template match="@* | node()">
    <xsl:copy>
      <xsl:apply-templates select="@* | node()"/>
    </xsl:copy>
  </xsl:template>

  <!-- Added for CUP-->
  <xsl:template match="*">
    <xsl:element name="{local-name()}">
      <!-- go process attributes and children -->
      <xsl:apply-templates select="@*|node()"/>
    </xsl:element>
  </xsl:template>

  <xsl:template match="@*">
    <xsl:attribute name="{local-name()}">
      <xsl:value-of select="."/>
    </xsl:attribute>
  </xsl:template>

</xsl:stylesheet>
