<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<xsl:stylesheet xmlns:xs="http://www.w3.org/2001/XMLSchema"
                xmlns:xsd="http://www.w3.org/2001/XMLSchema"
                xmlns:saxon="http://saxon.sf.net/"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:schold="http://www.ascc.net/xml/schematron"
                xmlns:iso="http://purl.oclc.org/dsdl/schematron"
                xmlns:xhtml="http://www.w3.org/1999/xhtml"
                xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                xmlns:xi="http://www.w3.org/2001/XInclude"
                xmlns:atict="http://www.arbortext.com/namespace/atict"
                xmlns:core="http://www.lexisnexis.com/namespace/sslrp/core"
                xmlns:header="http://www.lexisnexis.com/namespace/uk/header"
                xmlns:lnb-prec="http://www.lexisnexis.com/namespace/uk/precedent"
                xmlns:lnb-prec-cp="http://www.lexisnexis.com/namespace/uk/precedent-cp"
                xmlns:lnci="http://www.lexisnexis.com/namespace/common/lnci"
                xmlns:res="http://www.lexisnexis.com/namespace/resourceset"
                xmlns:doc="urn:x-lexisnexis:content:documentlevelmetadata:mastering:1"
                xmlns:classify="urn:x-lexisnexis:content:classify:mastering:1"
                version="2.0"><!--Implementers: please note that overriding process-prolog or process-root is 
    the preferred method for meta-stylesheets to use where possible. -->
   <xsl:param name="archiveDirParameter"/>
   <xsl:param name="archiveNameParameter"/>
   <xsl:param name="fileNameParameter"/>
   <xsl:param name="fileDirParameter"/>
   <xsl:variable name="document-uri">
      <xsl:value-of select="document-uri(/)"/>
   </xsl:variable>

   <!--PHASES-->


   <!--PROLOG-->
   <xsl:output xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
               method="xml"
               omit-xml-declaration="no"
               standalone="yes"
               indent="yes"
               encoding="utf-8"/>

   <!--XSD TYPES FOR XSLT2-->


   <!--KEYS AND FUNCTIONS-->


   <!--DEFAULT RULES-->


   <!--MODE: SCHEMATRON-SELECT-FULL-PATH-->
   <!--This mode can be used to generate an ugly though full XPath for locators-->
   <xsl:template match="*" mode="schematron-select-full-path">
      <xsl:apply-templates select="." mode="schematron-get-full-path"/>
   </xsl:template>

   <!--MODE: SCHEMATRON-FULL-PATH-->
   <!--This mode can be used to generate an ugly though full XPath for locators-->
   <xsl:template match="*" mode="schematron-get-full-path">
      <xsl:apply-templates select="parent::*" mode="schematron-get-full-path"/>
      <xsl:text>/</xsl:text>
      <xsl:choose>
         <xsl:when test="namespace-uri()=''">
            <xsl:value-of select="name()"/>
         </xsl:when>
         <xsl:otherwise>
            <xsl:text>*:</xsl:text>
            <xsl:value-of select="local-name()"/>
            <xsl:text>[namespace-uri()='</xsl:text>
            <xsl:value-of select="namespace-uri()"/>
            <xsl:text>']</xsl:text>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:variable name="preceding"
                    select="count(preceding-sibling::*[local-name()=local-name(current())                                   and namespace-uri() = namespace-uri(current())])"/>
      <xsl:text>[</xsl:text>
      <xsl:value-of select="1+ $preceding"/>
      <xsl:text>]</xsl:text>
   </xsl:template>
   <xsl:template match="@*" mode="schematron-get-full-path">
      <xsl:apply-templates select="parent::*" mode="schematron-get-full-path"/>
      <xsl:text>/</xsl:text>
      <xsl:choose>
         <xsl:when test="namespace-uri()=''">@<xsl:value-of select="name()"/>
         </xsl:when>
         <xsl:otherwise>
            <xsl:text>@*[local-name()='</xsl:text>
            <xsl:value-of select="local-name()"/>
            <xsl:text>' and namespace-uri()='</xsl:text>
            <xsl:value-of select="namespace-uri()"/>
            <xsl:text>']</xsl:text>
         </xsl:otherwise>
      </xsl:choose>
   </xsl:template>

   <!--MODE: SCHEMATRON-FULL-PATH-2-->
   <!--This mode can be used to generate prefixed XPath for humans-->
   <xsl:template match="node() | @*" mode="schematron-get-full-path-2">
      <xsl:for-each select="ancestor-or-self::*">
         <xsl:text>/</xsl:text>
         <xsl:value-of select="name(.)"/>
         <xsl:if test="preceding-sibling::*[name(.)=name(current())]">
            <xsl:text>[</xsl:text>
            <xsl:value-of select="count(preceding-sibling::*[name(.)=name(current())])+1"/>
            <xsl:text>]</xsl:text>
         </xsl:if>
      </xsl:for-each>
      <xsl:if test="not(self::*)">
         <xsl:text/>/@<xsl:value-of select="name(.)"/>
      </xsl:if>
   </xsl:template>
   <!--MODE: SCHEMATRON-FULL-PATH-3-->
   <!--This mode can be used to generate prefixed XPath for humans 
	(Top-level element has index)-->
   <xsl:template match="node() | @*" mode="schematron-get-full-path-3">
      <xsl:for-each select="ancestor-or-self::*">
         <xsl:text>/</xsl:text>
         <xsl:value-of select="name(.)"/>
         <xsl:if test="parent::*">
            <xsl:text>[</xsl:text>
            <xsl:value-of select="count(preceding-sibling::*[name(.)=name(current())])+1"/>
            <xsl:text>]</xsl:text>
         </xsl:if>
      </xsl:for-each>
      <xsl:if test="not(self::*)">
         <xsl:text/>/@<xsl:value-of select="name(.)"/>
      </xsl:if>
   </xsl:template>

   <!--MODE: GENERATE-ID-FROM-PATH -->
   <xsl:template match="/" mode="generate-id-from-path"/>
   <xsl:template match="text()" mode="generate-id-from-path">
      <xsl:apply-templates select="parent::*" mode="generate-id-from-path"/>
      <xsl:value-of select="concat('.text-', 1+count(preceding-sibling::text()), '-')"/>
   </xsl:template>
   <xsl:template match="comment()" mode="generate-id-from-path">
      <xsl:apply-templates select="parent::*" mode="generate-id-from-path"/>
      <xsl:value-of select="concat('.comment-', 1+count(preceding-sibling::comment()), '-')"/>
   </xsl:template>
   <xsl:template match="processing-instruction()" mode="generate-id-from-path">
      <xsl:apply-templates select="parent::*" mode="generate-id-from-path"/>
      <xsl:value-of select="concat('.processing-instruction-', 1+count(preceding-sibling::processing-instruction()), '-')"/>
   </xsl:template>
   <xsl:template match="@*" mode="generate-id-from-path">
      <xsl:apply-templates select="parent::*" mode="generate-id-from-path"/>
      <xsl:value-of select="concat('.@', name())"/>
   </xsl:template>
   <xsl:template match="*" mode="generate-id-from-path" priority="-0.5">
      <xsl:apply-templates select="parent::*" mode="generate-id-from-path"/>
      <xsl:text>.</xsl:text>
      <xsl:value-of select="concat('.',name(),'-',1+count(preceding-sibling::*[name()=name(current())]),'-')"/>
   </xsl:template>

   <!--MODE: GENERATE-ID-2 -->
   <xsl:template match="/" mode="generate-id-2">U</xsl:template>
   <xsl:template match="*" mode="generate-id-2" priority="2">
      <xsl:text>U</xsl:text>
      <xsl:number level="multiple" count="*"/>
   </xsl:template>
   <xsl:template match="node()" mode="generate-id-2">
      <xsl:text>U.</xsl:text>
      <xsl:number level="multiple" count="*"/>
      <xsl:text>n</xsl:text>
      <xsl:number count="node()"/>
   </xsl:template>
   <xsl:template match="@*" mode="generate-id-2">
      <xsl:text>U.</xsl:text>
      <xsl:number level="multiple" count="*"/>
      <xsl:text>_</xsl:text>
      <xsl:value-of select="string-length(local-name(.))"/>
      <xsl:text>_</xsl:text>
      <xsl:value-of select="translate(name(),':','.')"/>
   </xsl:template>
   <!--Strip characters-->
   <xsl:template match="text()" priority="-1"/>

   <!--SCHEMA SETUP-->
   <xsl:template match="/">
      <svrl:schematron-output xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                              title="Editorial Precedents Schematron"
                              schemaVersion="">
         <xsl:comment>
            <xsl:value-of select="$archiveDirParameter"/>   
		 <xsl:value-of select="$archiveNameParameter"/>  
		 <xsl:value-of select="$fileNameParameter"/>  
		 <xsl:value-of select="$fileDirParameter"/>
         </xsl:comment>
         <svrl:ns-prefix-in-attribute-values uri="http://www.w3.org/2001/XMLSchema-instance" prefix="xsi"/>
         <svrl:ns-prefix-in-attribute-values uri="http://www.w3.org/2001/XInclude" prefix="xi"/>
         <svrl:ns-prefix-in-attribute-values uri="http://www.arbortext.com/namespace/atict" prefix="atict"/>
         <svrl:ns-prefix-in-attribute-values uri="http://www.lexisnexis.com/namespace/sslrp/core" prefix="core"/>
         <svrl:ns-prefix-in-attribute-values uri="http://www.lexisnexis.com/namespace/uk/header" prefix="header"/>
         <svrl:ns-prefix-in-attribute-values uri="http://www.lexisnexis.com/namespace/uk/precedent"
                                             prefix="lnb-prec"/>
         <svrl:ns-prefix-in-attribute-values uri="http://www.lexisnexis.com/namespace/uk/precedent-cp"
                                             prefix="lnb-prec-cp"/>
         <svrl:ns-prefix-in-attribute-values uri="http://www.lexisnexis.com/namespace/common/lnci" prefix="lnci"/>
         <svrl:ns-prefix-in-attribute-values uri="http://www.lexisnexis.com/namespace/resourceset" prefix="res"/>
         <svrl:ns-prefix-in-attribute-values uri="urn:x-lexisnexis:content:documentlevelmetadata:mastering:1"
                                             prefix="doc"/>
         <svrl:ns-prefix-in-attribute-values uri="urn:x-lexisnexis:content:classify:mastering:1" prefix="classify"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-namespace-absence-fatal-content-architecture</xsl:attribute>
            <xsl:attribute name="name">Unnecessary namespaces</xsl:attribute>
            <svrl:text>Checks for namespaces that have been deprecated or should not be present in precedent XML</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M18"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-opt-alt-blocks-fatal</xsl:attribute>
            <xsl:attribute name="name">Optional and Alternative Content</xsl:attribute>
            <svrl:text>Rules that apply to use of alternative and optional block level markup.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M19"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-related-content-pod-fatal</xsl:attribute>
            <xsl:attribute name="name">Related Content Pod</xsl:attribute>
            <svrl:text>Expected context and components for the related content pod.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M20"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-change-tracking-fatal</xsl:attribute>
            <xsl:attribute name="name">Change Tracking</xsl:attribute>
            <svrl:text>Warning to alert Editors that there is change tracking present.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M21"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-fatal</xsl:attribute>
            <xsl:attribute name="name">Clause group</xsl:attribute>
            <svrl:text>Expected placement and content of clause groups.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M22"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-std-levels-fatal</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-clause-group-std-levels-fatal</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M23"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-recitals-fatal</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-clause-group-recitals-fatal</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M24"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-fatal</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-clause-fatal</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M25"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-party-group-fatal</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-party-group-fatal</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M26"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-party-group-levels-fatal</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-party-group-levels-fatal</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M27"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-party-fatal</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-party-fatal</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M28"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-heading-fatal</xsl:attribute>
            <xsl:attribute name="name">Heading</xsl:attribute>
            <svrl:text>Rules that apply to all headings.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M29"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-table-fatal</xsl:attribute>
            <xsl:attribute name="name">Table</xsl:attribute>
            <svrl:text>Expected context and components for a table.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M30"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-def-list-table-fatal</xsl:attribute>
            <xsl:attribute name="name">Table Definitions List</xsl:attribute>
            <svrl:text>Expected context and components for a table definitions list.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M31"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-def-list-block-fatal</xsl:attribute>
            <xsl:attribute name="name">Block Definitions List</xsl:attribute>
            <svrl:text>Expected context and components for a block definitions list.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M32"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-def-list-fatal</xsl:attribute>
            <xsl:attribute name="name">Definition List</xsl:attribute>
            <svrl:text>Expected context and components for a definition list.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M33"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-list-ordered-def-sub-list-fatal</xsl:attribute>
            <xsl:attribute name="name">Definition Sub-list</xsl:attribute>
            <svrl:text>Expected context and components for an ordered list within a definition description.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M34"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-list-bulleted-fatal</xsl:attribute>
            <xsl:attribute name="name">Bulleted List</xsl:attribute>
            <svrl:text>Rules that apply to use of bulleted lists.</svrl:text>
            <svrl:text>See list-bulleted-levels.incl for rules that test conditions specific to the depth of a list.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M35"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-list-bulleted-bullets-fatal</xsl:attribute>
            <xsl:attribute name="name">Bulleted List Levels</xsl:attribute>
            <svrl:text>Rules that test conditions specific to the depth of a list.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M36"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-list-bulleted-levels-fatal</xsl:attribute>
            <xsl:attribute name="name">Bulleted List Levels</xsl:attribute>
            <svrl:text>Rules that test conditions specific to the depth of a list.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M37"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-field-fatal</xsl:attribute>
            <xsl:attribute name="name">Field</xsl:attribute>
            <svrl:text>Rules that apply to use of field in general.</svrl:text>
            <svrl:text>See also: field-insert; field-option</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M38"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-field-ins-fatal</xsl:attribute>
            <xsl:attribute name="name">Insert</xsl:attribute>
            <svrl:text>Rules that apply to use of insert field.</svrl:text>
            <svrl:text>This rule: 1. checks the existence of square braces in preceding lnb-prec:text</svrl:text>
            <svrl:text>2. Checks the value in @type attribute of lnb-prec:field and determines whether it contains any number or • (bullet)</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M39"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-emphasis-fatal</xsl:attribute>
            <xsl:attribute name="name">Emphasis</xsl:attribute>
            <svrl:text>Rules that apply to use of emphasis in general.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M40"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-url-fatal</xsl:attribute>
            <xsl:attribute name="name">URL</xsl:attribute>
            <svrl:text>Expected context and components for a URL.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M41"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-group-fatal</xsl:attribute>
            <xsl:attribute name="name">Attachments</xsl:attribute>
            <svrl:text>Rules that apply to the attachments group.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M42"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-fatal</xsl:attribute>
            <xsl:attribute name="name">Attachment</xsl:attribute>
            <svrl:text>Rules that apply to all attachments (schedule, appendix, attestation clause).</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M43"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-schedule-fatal</xsl:attribute>
            <xsl:attribute name="name">Schedule</xsl:attribute>
            <svrl:text>Rules that apply to all schedules.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M44"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-appendix-fatal</xsl:attribute>
            <xsl:attribute name="name">Appendix</xsl:attribute>
            <svrl:text>Rules that apply to all appendices.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M45"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-attestation-fatal</xsl:attribute>
            <xsl:attribute name="name">Attestation clause</xsl:attribute>
            <svrl:text>Rules that apply to all attestation clauses.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M46"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-inclusion-fatal</xsl:attribute>
            <xsl:attribute name="name">Inclusion</xsl:attribute>
            <svrl:text>Rules that apply to all drafting notes.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M47"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-xref-fatal</xsl:attribute>
            <xsl:attribute name="name">Cross-reference</xsl:attribute>
            <svrl:text>Rules that apply to cross-references.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M48"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-term-fatal</xsl:attribute>
            <xsl:attribute name="name">Terms</xsl:attribute>
            <svrl:text>Rules generic to all types of term (document class, party and standard).</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M49"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-phrase-fatal</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-phrase-fatal</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M50"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-block-prec-intro-fatal</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-block-prec-intro-fatal</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M51"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-block-operative-part-fatal</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-block-operative-part-fatal</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M52"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-block-testimonium-fatal</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-block-testimonium-fatal</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M53"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-optional-body-fatal</xsl:attribute>
            <xsl:attribute name="name">Optional Body</xsl:attribute>
            <svrl:text>A precedent body is optional provided that there is an attachment.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M54"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC--litigation-party-group-fatal</xsl:attribute>
            <xsl:attribute name="name">ED-PREC--litigation-party-group-fatal</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M55"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-litigation-party-group-levels-fatal</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-litigation-party-group-levels-fatal</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M56"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-litigation-clause-group-prayer-fatal</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-litigation-clause-group-prayer-fatal</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M57"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-litigation-clause-group-prayer-levels-fatal</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-litigation-clause-group-prayer-levels-fatal</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M58"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-litigation-statement-of-truth-fatal</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-litigation-statement-of-truth-fatal</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M59"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-whitespace-fatal</xsl:attribute>
            <xsl:attribute name="name">Use of whitespace (manual padding)</xsl:attribute>
            <svrl:text>Generic whitespace checks</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M60"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-deprecated-elements-fatal</xsl:attribute>
            <xsl:attribute name="name">Deprecated elements</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M61"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-precedent-classification-fatal</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-precedent-classification-fatal</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M62"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-cover-page-error</xsl:attribute>
            <xsl:attribute name="name">Cover page</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M63"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-related-content-pod-error</xsl:attribute>
            <xsl:attribute name="name">Related Content Pod</xsl:attribute>
            <svrl:text>Expected context and components for the related content pod.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M64"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-mini-summary-error</xsl:attribute>
            <xsl:attribute name="name">Mini-summary</xsl:attribute>
            <svrl:text>Checks for presence of mini-summary and that it does not exceed 1000 characters.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M65"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-std-levels-error</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-clause-group-std-levels-error</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M66"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-error</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-clause-error</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M67"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-pi-error</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-clause-group-pi-error</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M68"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-party-group-error</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-party-group-error</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M69"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-table-error</xsl:attribute>
            <xsl:attribute name="name">Table</xsl:attribute>
            <svrl:text>Expected context and components for a table.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M70"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-field-ins-error</xsl:attribute>
            <xsl:attribute name="name">Insert</xsl:attribute>
            <svrl:text>Rules that apply to use of insert field.</svrl:text>
            <svrl:text>This rule: 1. checks the existence of square braces in preceding lnb-prec:text</svrl:text>
            <svrl:text>2. Checks the value in @type attribute of lnb-prec:field and determines whether it contains any number or • (bullet)</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M71"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-punctuation-error</xsl:attribute>
            <xsl:attribute name="name">Punctuation</xsl:attribute>
            <svrl:text>Checks for incorrect punctionation.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M72"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-inclusion-error</xsl:attribute>
            <xsl:attribute name="name">Inclusion</xsl:attribute>
            <svrl:text>Rules that apply to all drafting notes.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M73"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-2015-april-transition-error</xsl:attribute>
            <xsl:attribute name="name">Report deprecated markup and advise on a new markup</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M74"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC--litigation-party-group-error</xsl:attribute>
            <xsl:attribute name="name">ED-PREC--litigation-party-group-error</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M75"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-alt-titles-error</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-alt-titles-error</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M76"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-opt-alt-blocks-warning</xsl:attribute>
            <xsl:attribute name="name">Optional and Alternative Content</xsl:attribute>
            <svrl:text>Rules that apply to use of alternative and optional block level markup.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M77"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-grouped-optionals-warning</xsl:attribute>
            <xsl:attribute name="name">Grouped Optionals</xsl:attribute>
            <svrl:text>Rules that apply to elements with type='alt' and type='opt'.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M78"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-cover-page-warning</xsl:attribute>
            <xsl:attribute name="name">Cover page</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M79"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-mini-summary-warning</xsl:attribute>
            <xsl:attribute name="name">Mini-summary</xsl:attribute>
            <svrl:text>Checks for presence of mini-summary and that it does not exceed 1000 characters.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M80"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-recitals-warning</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-clause-group-recitals-warning</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M81"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-std-warning</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-clause-std-warning</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M82"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-table-warning</xsl:attribute>
            <xsl:attribute name="name">Table</xsl:attribute>
            <svrl:text>Expected context and components for a table.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M83"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-list-bulleted-warning</xsl:attribute>
            <xsl:attribute name="name">Bulleted List</xsl:attribute>
            <svrl:text>Rules that apply to use of bulleted lists.</svrl:text>
            <svrl:text>See list-bulleted-levels.incl for rules that test conditions specific to the depth of a list.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M84"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-field-warning</xsl:attribute>
            <xsl:attribute name="name">Field</xsl:attribute>
            <svrl:text>Rules that apply to use of field in general.</svrl:text>
            <svrl:text>See also: field-insert; field-option</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M85"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-field-type-warning</xsl:attribute>
            <xsl:attribute name="name">Deprecated use of field/@type</xsl:attribute>
            <svrl:text>Checking for deprecated use of @type='ins'.</svrl:text>
            <svrl:text>For @type=ins, no need for anything special, basically. Insert is impled.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M86"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-field-alt-warning</xsl:attribute>
            <xsl:attribute name="name">Inline option</xsl:attribute>
            <svrl:text>Rules that apply to use of alternative field inline.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M87"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-emphasis-warning</xsl:attribute>
            <xsl:attribute name="name">Emphasis</xsl:attribute>
            <svrl:text>Rules that apply to use of emphasis in general.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M88"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-group-warning</xsl:attribute>
            <xsl:attribute name="name">Attachments</xsl:attribute>
            <svrl:text>Rules that apply to the attachments group.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M89"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-warning</xsl:attribute>
            <xsl:attribute name="name">Attachment</xsl:attribute>
            <svrl:text>Rules that apply to all attachments (schedule, appendix, attestation clause).</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M90"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-schedule-warning</xsl:attribute>
            <xsl:attribute name="name">Schedule</xsl:attribute>
            <svrl:text>Rules that apply to all schedules.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M91"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-appendix-warning</xsl:attribute>
            <xsl:attribute name="name">Appendix</xsl:attribute>
            <svrl:text>Rules that apply to all appendices.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M92"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-inclusion-warning</xsl:attribute>
            <xsl:attribute name="name">Inclusion</xsl:attribute>
            <svrl:text>Rules that apply to all drafting notes.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M93"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-xref-warning</xsl:attribute>
            <xsl:attribute name="name">Cross-reference</xsl:attribute>
            <svrl:text>Rules that apply to cross-references.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M94"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-term-doc-class-warning</xsl:attribute>
            <xsl:attribute name="name">Document Class Terms</xsl:attribute>
            <svrl:text>Unique value, styling and title case.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M95"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-block-prec-intro-warning</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-block-prec-intro-warning</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M96"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-block-operative-part-warning</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-block-operative-part-warning</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M97"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-block-testimonium-warning</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-block-testimonium-warning</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M98"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-object-source-type-warning</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-object-source-type-warning</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M99"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-litigation-clause-group-prayer-warning</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-litigation-clause-group-prayer-warning</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M100"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-manual-toc-warning</xsl:attribute>
            <xsl:attribute name="name">Presence of manual table of contents</xsl:attribute>
            <svrl:text>Manual table of contents should be deprecated and removed in favour of auto TOCs generated through clause-group markup.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M101"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-auto-toc-info</xsl:attribute>
            <xsl:attribute name="name">Eligibility for automated Table of Contents</xsl:attribute>
            <svrl:text>An automatic TOC is encouraged if the below rules are satisfied: - a document of more than 1500 words (~7500 characters), - with more than 5 top-level clauses, - which all have non-empty title elements. However, discretion should be left to individual PAs to switch on and off auto TOCs.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M102"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-opt-alt-blocks</xsl:attribute>
            <xsl:attribute name="name">Optional and Alternative Content</xsl:attribute>
            <svrl:text>Rules that apply to use of alternative and optional block level markup.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M103"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-recitals</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-clause-group-recitals</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M104"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-pi</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-clause-group-pi</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M105"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-field</xsl:attribute>
            <xsl:attribute name="name">Field</xsl:attribute>
            <svrl:text>Rules that apply to use of field in general.</svrl:text>
            <svrl:text>See also: field-insert; field-option</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M106"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-group</xsl:attribute>
            <xsl:attribute name="name">Attachments</xsl:attribute>
            <svrl:text>Rules that apply to the attachments group.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M107"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-attestation</xsl:attribute>
            <xsl:attribute name="name">Attestation clause</xsl:attribute>
            <svrl:text>Rules that apply to all attestation clauses.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M108"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-term</xsl:attribute>
            <xsl:attribute name="name">Terms</xsl:attribute>
            <svrl:text>Rules generic to all types of term (document class, party and standard).</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M109"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-term-doc-class</xsl:attribute>
            <xsl:attribute name="name">Document Class Terms</xsl:attribute>
            <svrl:text>Unique value, styling and title case.</svrl:text>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M110"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-block-prec-intro</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-block-prec-intro</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M111"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-block-operative-part</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-block-operative-part</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M112"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-gen-prec-block-testimonium</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-gen-prec-block-testimonium</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M113"/>
         <svrl:active-pattern>
            <xsl:attribute name="document">
               <xsl:value-of select="document-uri(/)"/>
            </xsl:attribute>
            <xsl:attribute name="id">ED-PREC-litigation-clause-group-prayer</xsl:attribute>
            <xsl:attribute name="name">ED-PREC-litigation-clause-group-prayer</xsl:attribute>
            <xsl:apply-templates/>
         </svrl:active-pattern>
         <xsl:apply-templates select="/" mode="M114"/>
      </svrl:schematron-output>
   </xsl:template>

   <!--SCHEMATRON PATTERNS-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Editorial Precedents Schematron</svrl:text>
   <xsl:param name="lowercase" select="'abcdefghijklmnopqrstuvwxyz'"/>
   <xsl:param name="uppercase" select="'ABCDEFGHIJKLMNOPQRSTUVWXYZ'"/>
   <xsl:param name="brand"
              select="lnb-prec:precedent/header:metadata/header:metadata-item[@name='Brand (aka Source)']/upper-case(normalize-space(@value))"/>
   <xsl:param name="precedent-type"
              select="lnb-prec:precedent/header:metadata/header:metadata-item[@name='Precedent Type']/upper-case(normalize-space(@value))"/>
   <xsl:param name="download-restriction"
              select="lnb-prec:precedent/header:metadata/header:metadata-item[@name='Download restriction']/upper-case(normalize-space(@value))"/>
   <xsl:param name="is-third-party" select="not(empty($download-restriction))"/>

   <!--PATTERN ED-PREC-namespace-absence-fatal-content-architectureUnnecessary namespaces-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Unnecessary namespaces</svrl:text>

	  <!--RULE ED-PREC-namespace-absence-2baff357-a5aa-4265-b5e1-6a2185c7c19c-fatal-content-architecture-->
   <xsl:template match="/lnb-prec:precedent" priority="1000" mode="M18">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="/lnb-prec:precedent"
                       id="ED-PREC-namespace-absence-2baff357-a5aa-4265-b5e1-6a2185c7c19c-fatal-content-architecture"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:precedent[namespace::*[contains(., 'http://www.lexisnexis.com/namespace/uk/lnb')]]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:precedent[namespace::*[contains(., 'http://www.lexisnexis.com/namespace/uk/lnb')]]">
            <xsl:attribute name="id">ED-PREC-namespace-absence-1CR2RDFynz-content-architecture</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[CONTENT-ARCHITECTURE] <xsl:text/>
               <xsl:text/>'lnb' namespace declaration should not be present<xsl:text/>.<xsl:text/>
               <xsl:value-of select="name(.)"/>
               <xsl:text/>is using namespace with uri 'http://www.lexisnexis.com/namespace/uk/lnb' in error. Please notify LNG-UK Content Architecture (Content.Architecture@lexisnexis.co.uk). [ID: ED-PREC-namespace-absence-1CR2RDFynz]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:precedent[namespace::*[contains(., 'http://www.lexisnexis.com/namespace/sslrp/fn')]]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:precedent[namespace::*[contains(., 'http://www.lexisnexis.com/namespace/sslrp/fn')]]">
            <xsl:attribute name="id">ED-PREC-namespace-absence-1OEKF3MujU-content-architecture</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[CONTENT-ARCHITECTURE] <xsl:text/>
               <xsl:text/>'fn' namespace declaration should not be present<xsl:text/>.<xsl:text/>
               <xsl:value-of select="name(.)"/>
               <xsl:text/>is using namespace with uri 'http://www.lexisnexis.com/namespace/sslrp/fn' in error. Please notify LNG-UK Content Architecture (Content.Architecture@lexisnexis.co.uk). [ID: ED-PREC-namespace-absence-1OEKF3MujU]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:precedent[namespace::*[contains(., 'http://www.lexisnexis.com/namespace/uk/kh')]]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:precedent[namespace::*[contains(., 'http://www.lexisnexis.com/namespace/uk/kh')]]">
            <xsl:attribute name="id">ED-PREC-namespace-absence-VKT8FKjPNn-content-architecture</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[CONTENT-ARCHITECTURE] <xsl:text/>
               <xsl:text/>'kh' namespace declaration should not be present<xsl:text/>.<xsl:text/>
               <xsl:value-of select="name(.)"/>
               <xsl:text/>is using namespace with uri 'http://www.lexisnexis.com/namespace/uk/kh' in error. Please notify LNG-UK Content Architecture (Content.Architecture@lexisnexis.co.uk). [ID: ED-PREC-namespace-absence-VKT8FKjPNn]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:precedent[namespace::*[contains(., 'http://www.lexisnexis.com/namespace/sslrp/tr')]]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:precedent[namespace::*[contains(., 'http://www.lexisnexis.com/namespace/sslrp/tr')]]">
            <xsl:attribute name="id">ED-PREC-namespace-absence-1GV6MBR6X2-content-architecture</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[CONTENT-ARCHITECTURE] <xsl:text/>
               <xsl:text/>'tr' namespace declaration should not be present<xsl:text/>.<xsl:text/>
               <xsl:value-of select="name(.)"/>
               <xsl:text/>is using namespace with uri 'http://www.lexisnexis.com/namespace/sslrp/tr' in error. Please notify LNG-UK Content Architecture (Content.Architecture@lexisnexis.co.uk). [ID: ED-PREC-namespace-absence-1GV6MBR6X2]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M18"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M18"/>
   <xsl:template match="@*|node()" priority="-2" mode="M18">
      <xsl:apply-templates select="*" mode="M18"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-opt-alt-blocks-fatalOptional and Alternative Content-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Optional and Alternative Content</svrl:text>

	  <!--RULE ED-PREC-gen-prec-opt-alt-blocks-ef30cc92-b409-40c3-a15c-4993e459c677-fatal-->
   <xsl:template match="lnb-prec:*[@alt-key]" priority="1000" mode="M19">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:*[@alt-key]"
                       id="ED-PREC-gen-prec-opt-alt-blocks-ef30cc92-b409-40c3-a15c-4993e459c677-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::*/@alt-connector='or' and preceding-sibling::*[1]/@alt-key=self::*/@alt-key and preceding-sibling::*[1]/@alt-connector='and'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::*/@alt-connector='or' and preceding-sibling::*[1]/@alt-key=self::*/@alt-key and preceding-sibling::*[1]/@alt-connector='and'">
            <xsl:attribute name="id">ED-PREC-gen-prec-opt-alt-blocks-KN1GORURbl</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>found mis-matching Alternative connector<xsl:text/>. Found mixed AND and OR Alternative connector in one group. Please Review. [ID: ED-PREC-gen-prec-opt-alt-blocks-KN1GORURbl]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::*/@alt-connector='or' and following-sibling::*[1]/@alt-key=self::*/@alt-key and following-sibling::*[1]/@alt-connector='and'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::*/@alt-connector='or' and following-sibling::*[1]/@alt-key=self::*/@alt-key and following-sibling::*[1]/@alt-connector='and'">
            <xsl:attribute name="id">ED-PREC-gen-prec-opt-alt-blocks-LGMT6BUJIG</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>found mis-matching Alternative connector<xsl:text/>. Found mixed AND and OR Alternative connector in one group. Please Review. [ID: ED-PREC-gen-prec-opt-alt-blocks-LGMT6BUJIG]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::*/@alt-connector='or' and preceding-sibling::*[1]/@alt-key=self::*/@alt-key and preceding-sibling::*[1]/@alt-connector='and/or'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::*/@alt-connector='or' and preceding-sibling::*[1]/@alt-key=self::*/@alt-key and preceding-sibling::*[1]/@alt-connector='and/or'">
            <xsl:attribute name="id">ED-PREC-gen-prec-opt-alt-blocks-6QDNFIDstJ</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>found mis-matching Alternative connector<xsl:text/>. Found mixed AND/OR and OR Alternative connector in one group. Please Review. [ID: ED-PREC-gen-prec-opt-alt-blocks-6QDNFIDstJ]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::*/@alt-connector='or' and following-sibling::*[1]/@alt-key=self::*/@alt-key and following-sibling::*[1]/@alt-connector='and/or'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::*/@alt-connector='or' and following-sibling::*[1]/@alt-key=self::*/@alt-key and following-sibling::*[1]/@alt-connector='and/or'">
            <xsl:attribute name="id">ED-PREC-gen-prec-opt-alt-blocks-IKHD8RwDN4</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>found mis-matching Alternative connector<xsl:text/>. Found mixed AND/OR and OR Alternative connector in one group. Please Review. [ID: ED-PREC-gen-prec-opt-alt-blocks-IKHD8RwDN4]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::*/@alt-connector='and/or' and preceding-sibling::*[1]/@alt-key=self::*/@alt-key and preceding-sibling::*[1]/@alt-connector='and'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::*/@alt-connector='and/or' and preceding-sibling::*[1]/@alt-key=self::*/@alt-key and preceding-sibling::*[1]/@alt-connector='and'">
            <xsl:attribute name="id">ED-PREC-gen-prec-opt-alt-blocks-5R7EO06Oau</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>found mis-matching Alternative connector<xsl:text/>. Found mixed AND/OR and OR Alternative connector in one group. Please Review. [ID: ED-PREC-gen-prec-opt-alt-blocks-5R7EO06Oau]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::*/@alt-connector='and/or' and following-sibling::*[1]/@alt-key=self::*/@alt-key and following-sibling::*[1]/@alt-connector='and'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::*/@alt-connector='and/or' and following-sibling::*[1]/@alt-key=self::*/@alt-key and following-sibling::*[1]/@alt-connector='and'">
            <xsl:attribute name="id">ED-PREC-gen-prec-opt-alt-blocks-O6UH4KiGtw</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>found mis-matching Alternative connector<xsl:text/>. Found mixed AND/OR and OR Alternative connector in one group. Please Review. [ID: ED-PREC-gen-prec-opt-alt-blocks-O6UH4KiGtw]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="not(preceding-sibling::lnb-prec:*[@alt-key][@alt-key = current()/@alt-key]) and not(following-sibling::lnb-prec:*[@alt-key][@alt-key = current()/@alt-key])">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="not(preceding-sibling::lnb-prec:*[@alt-key][@alt-key = current()/@alt-key]) and not(following-sibling::lnb-prec:*[@alt-key][@alt-key = current()/@alt-key])">
            <xsl:attribute name="id">ED-PREC-gen-prec-opt-alt-blocks-1E8RI3DYP6</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>Alternative content with no Alternatives<xsl:text/>. An element has been marked up using the Alternative markup by has no siblings as Alternatives. Please Review. [ID: ED-PREC-gen-prec-opt-alt-blocks-1E8RI3DYP6]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M19"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M19"/>
   <xsl:template match="@*|node()" priority="-2" mode="M19">
      <xsl:apply-templates select="*" mode="M19"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-related-content-pod-fatalRelated Content Pod-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Related Content Pod</svrl:text>

	  <!--RULE ED-PREC-gen-prec-related-content-pod-ac9c2c85-bd54-40ad-b487-b02c8f84e577-fatal-->
   <xsl:template match="lnb-prec:related-content" priority="1000" mode="M20">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:related-content"
                       id="ED-PREC-gen-prec-related-content-pod-ac9c2c85-bd54-40ad-b487-b02c8f84e577-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:related-content[@class='further-reading' and (lnb-prec:url or lnci:cite)]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:related-content[@class='further-reading' and (lnb-prec:url or lnci:cite)]">
            <xsl:attribute name="id">ED-PREC-gen-prec-related-content-pod-1P6LAB7ysp</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>(related-content @class = 'further-reading') contains a child other than (references-block @class='further-reading')<xsl:text/>. Further reading links are only for [url] links to Lexis Library content and so must be additionally marked up within [references-block class='further-reading'] in order to be flagged for scanning by the Broken Links Checker. [ID: ED-PREC-gen-prec-related-content-pod-1P6LAB7ysp]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:related-content[@class='related-documents' and lnb-prec:url]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:related-content[@class='related-documents' and lnb-prec:url]">
            <xsl:attribute name="id">ED-PREC-gen-prec-related-content-pod-1Q3FJEIw1G</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>(url) within (related-content @type='related-documents)<xsl:text/>. The related-content/related-documents area should only contain links to internal PSL-authored content, FGMS forms or excerpts. [ID: ED-PREC-gen-prec-related-content-pod-1Q3FJEIw1G]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:related-content[@class='external-links' and *[not(self::lnb-prec:url)]]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:related-content[@class='external-links' and *[not(self::lnb-prec:url)]]">
            <xsl:attribute name="id">ED-PREC-gen-prec-related-content-pod-1GUMA06KjW</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>Related documents/external links area contains element besides (url)<xsl:text/>. An internal reference has been used within the related-content/external-documents area. [ID: ED-PREC-gen-prec-related-content-pod-1GUMA06KjW]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M20"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M20"/>
   <xsl:template match="@*|node()" priority="-2" mode="M20">
      <xsl:apply-templates select="*" mode="M20"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-change-tracking-fatalChange Tracking-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Change Tracking</svrl:text>

	  <!--RULE ED-PREC-gen-prec-change-tracking-12344ce-fatal-->
   <xsl:template match="atict:add" priority="1000" mode="M21">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="atict:add"
                       id="ED-PREC-gen-prec-change-tracking-12344ce-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="atict-found"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="atict-found">
               <xsl:attribute name="id">ED-PREC-gen-prec-change-tracking-1R9P4I5ida</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>hello billy Arbortext Change Tracking Markup is Present. Please remove by Accepting or Rejecting Change. [ID: ED-PREC-gen-prec-change-tracking-1R9P4I5ida]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M21"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M21"/>
   <xsl:template match="@*|node()" priority="-2" mode="M21">
      <xsl:apply-templates select="*" mode="M21"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-clause-group-fatalClause group-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Clause group</svrl:text>

	  <!--RULE ED-PREC-gen-prec-clause-group-1eae3b34-8390-44c4-a80d-16355bf4edd6-fatal-->
   <xsl:template match="lnb-prec:clause-group" priority="1000" mode="M22">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group"
                       id="ED-PREC-gen-prec-clause-group-1eae3b34-8390-44c4-a80d-16355bf4edd6-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="parent::lnb-prec:clause-group">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="parent::lnb-prec:clause-group">
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-1QO76LDAV5</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[clause-group] is not allowed as a child of another [clause-group]<xsl:text/>. Restructure this content. Potential quick fix: add a [clause] to wrap this [clause-group]. [ID: ED-PREC-gen-prec-clause-group-1QO76LDAV5]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="ancestor::lnb-prec:table">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="ancestor::lnb-prec:table">
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-C1QJRSgN61</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[clause group] is not allowed inside a table<xsl:text/>. [ID: ED-PREC-gen-prec-clause-group-C1QJRSgN61]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="lnb-prec:clause"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="lnb-prec:clause">
               <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-K8O7D76RCa</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>
                  <xsl:text/>a [clause-group] must contain at least one [clause]<xsl:text/>. [ID: ED-PREC-gen-prec-clause-group-K8O7D76RCa]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:clause-group[@number-type='disc']">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:clause-group[@number-type='disc']">
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-SB9N7COKcU</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[clause-group] uses deprecated @number-type='disc'<xsl:text/>. Please use clauses only for precedents, or [list-group @number-type="bullet"] for first-level bullets in drafting notes and letters. [ID: ED-PREC-gen-prec-clause-group-SB9N7COKcU]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:clause-group[@number-type='line']">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:clause-group[@number-type='line']">
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-P020MQpZQt</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[clause-group] uses deprecated @number-type='line'<xsl:text/>. Please use clauses only for precedents or [list-group number-type="line"] for second-level bullets in drafting notes and letters. [ID: ED-PREC-gen-prec-clause-group-P020MQpZQt]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:clause-group[@number-type='manual'][lnb-prec:clause/@number != '']">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:clause-group[@number-type='manual'][lnb-prec:clause/@number != '']">
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-N9SLB8Yz5k</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[clause-group] uses deprecated @number-type='manual'<xsl:text/>. For Third Party numbering please use @number-type='none', then every clause must have a valid @number. [ID: ED-PREC-gen-prec-clause-group-N9SLB8Yz5k]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M22"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M22"/>
   <xsl:template match="@*|node()" priority="-2" mode="M22">
      <xsl:apply-templates select="*" mode="M22"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-clause-group-std-levels-fatal-->


	  <!--RULE ED-PREC-gen-prec-clause-group-std-levels-f449d805-ed13-4132-94db-11f4ca2282dd-fatal-->
   <xsl:template match="lnb-prec:clause-group[not(parent::lnb-prec:clause)][not(ancestor::lnb-prec:precedent-front)][not(ancestor::lnb-prec:background)][not(@class = 'prayer')]"
                 priority="1005"
                 mode="M23">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group[not(parent::lnb-prec:clause)][not(ancestor::lnb-prec:precedent-front)][not(ancestor::lnb-prec:background)][not(@class = 'prayer')]"
                       id="ED-PREC-gen-prec-clause-group-std-levels-f449d805-ed13-4132-94db-11f4ca2282dd-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="self::lnb-prec:clause-group[@number-type = ('number', 'none')]"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="self::lnb-prec:clause-group[@number-type = ('number', 'none')]">
               <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-std-levels-Q3F3GSFfHb</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>
                  <xsl:text/>wrong number type<xsl:text/>. The value of the @number-type attribute on a level-1 [clause-group] is expected to be 'number' or 'none'. [ID: ED-PREC-gen-prec-clause-group-std-levels-Q3F3GSFfHb]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M23"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-clause-group-std-levels-a2502f7a-c7d2-4e1b-9e28-36e9ba12e911-fatal-->
   <xsl:template match="lnb-prec:clause-group[count(ancestor-or-self::lnb-prec:clause-group) = 2][not(ancestor::lnb-prec:precedent-front)][not(ancestor::lnb-prec:background)][not(ancestor-or-self::lnb-prec:clause-group/@class = 'prayer')]"
                 priority="1004"
                 mode="M23">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group[count(ancestor-or-self::lnb-prec:clause-group) = 2][not(ancestor::lnb-prec:precedent-front)][not(ancestor::lnb-prec:background)][not(ancestor-or-self::lnb-prec:clause-group/@class = 'prayer')]"
                       id="ED-PREC-gen-prec-clause-group-std-levels-a2502f7a-c7d2-4e1b-9e28-36e9ba12e911-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="self::lnb-prec:clause-group[@number-type = ('number', 'none')]"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="self::lnb-prec:clause-group[@number-type = ('number', 'none')]">
               <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-std-levels-CLICO7v9OJ</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>
                  <xsl:text/>wrong number type<xsl:text/>. The value of the @number-type attribute on a level-2 [clause-group] is expected to be 'number' or 'none'. [ID: ED-PREC-gen-prec-clause-group-std-levels-CLICO7v9OJ]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M23"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-clause-group-std-levels-4c6e7e86-7e37-4755-927e-af8b9d5feee9-fatal-->
   <xsl:template match="lnb-prec:clause-group[count(ancestor-or-self::lnb-prec:clause-group) = 3][not(ancestor::lnb-prec:precedent-front)][not(ancestor::lnb-prec:background)][not(ancestor-or-self::lnb-prec:clause-group/@class = 'prayer')]"
                 priority="1003"
                 mode="M23">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group[count(ancestor-or-self::lnb-prec:clause-group) = 3][not(ancestor::lnb-prec:precedent-front)][not(ancestor::lnb-prec:background)][not(ancestor-or-self::lnb-prec:clause-group/@class = 'prayer')]"
                       id="ED-PREC-gen-prec-clause-group-std-levels-4c6e7e86-7e37-4755-927e-af8b9d5feee9-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="self::lnb-prec:clause-group[@number-type = ('number', 'none')]"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="self::lnb-prec:clause-group[@number-type = ('number', 'none')]">
               <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-std-levels-1SQOTF8pne</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>
                  <xsl:text/>wrong number type<xsl:text/>. The value of the @number-type attribute on a level-3 [clause-group] is expected to be 'number' or 'none'. [ID: ED-PREC-gen-prec-clause-group-std-levels-1SQOTF8pne]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M23"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-clause-group-std-levels-9c9b7a53-5661-4b48-87cc-dc859cd870b9-fatal-->
   <xsl:template match="lnb-prec:clause-group[count(ancestor-or-self::lnb-prec:clause-group) = 4][not(ancestor::lnb-prec:precedent-front)][not(ancestor::lnb-prec:background)][not(ancestor-or-self::lnb-prec:clause-group/@class = 'prayer')]"
                 priority="1002"
                 mode="M23">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group[count(ancestor-or-self::lnb-prec:clause-group) = 4][not(ancestor::lnb-prec:precedent-front)][not(ancestor::lnb-prec:background)][not(ancestor-or-self::lnb-prec:clause-group/@class = 'prayer')]"
                       id="ED-PREC-gen-prec-clause-group-std-levels-9c9b7a53-5661-4b48-87cc-dc859cd870b9-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="self::lnb-prec:clause-group[@number-type = 'loweralpha']"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="self::lnb-prec:clause-group[@number-type = 'loweralpha']">
               <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-std-levels-QM4RJBWBj1</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>
                  <xsl:text/>wrong number type<xsl:text/>. The value of the @number-type attribute on a level-4 [clause-group] is expected to be 'loweralpha'. [ID: ED-PREC-gen-prec-clause-group-std-levels-QM4RJBWBj1]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M23"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-clause-group-std-levels-a9cfce3e-2231-4005-ab01-e491a85e0bdc-fatal-->
   <xsl:template match="lnb-prec:clause-group[count(ancestor-or-self::lnb-prec:clause-group) = 5][not(ancestor::lnb-prec:precedent-front)][not(ancestor::lnb-prec:background)][not(ancestor-or-self::lnb-prec:clause-group/@class = 'prayer')]"
                 priority="1001"
                 mode="M23">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group[count(ancestor-or-self::lnb-prec:clause-group) = 5][not(ancestor::lnb-prec:precedent-front)][not(ancestor::lnb-prec:background)][not(ancestor-or-self::lnb-prec:clause-group/@class = 'prayer')]"
                       id="ED-PREC-gen-prec-clause-group-std-levels-a9cfce3e-2231-4005-ab01-e491a85e0bdc-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="self::lnb-prec:clause-group[@number-type = 'lowerroman']"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="self::lnb-prec:clause-group[@number-type = 'lowerroman']">
               <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-std-levels-VIPC2PIaAW</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>
                  <xsl:text/>wrong number type<xsl:text/>. The value of the @number-type attribute on a level-5 [clause-group] is expected to be 'lowerroman'. [ID: ED-PREC-gen-prec-clause-group-std-levels-VIPC2PIaAW]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M23"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-clause-group-std-levels-f8071019-b4df-4db9-bd89-4217ad8c62cf-fatal-->
   <xsl:template match="lnb-prec:clause-group[count(ancestor-or-self::lnb-prec:clause-group) = 6][not(ancestor::lnb-prec:precedent-front)][not(ancestor::lnb-prec:background)][not(ancestor-or-self::lnb-prec:clause-group/@class = 'prayer')]"
                 priority="1000"
                 mode="M23">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group[count(ancestor-or-self::lnb-prec:clause-group) = 6][not(ancestor::lnb-prec:precedent-front)][not(ancestor::lnb-prec:background)][not(ancestor-or-self::lnb-prec:clause-group/@class = 'prayer')]"
                       id="ED-PREC-gen-prec-clause-group-std-levels-f8071019-b4df-4db9-bd89-4217ad8c62cf-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="self::lnb-prec:clause-group[@number-type = 'upperalpha']"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="self::lnb-prec:clause-group[@number-type = 'upperalpha']">
               <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-std-levels-7VN513crmq</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>
                  <xsl:text/>wrong number type<xsl:text/>. The value of the @number-type attribute on a level-6 [clause-group] is expected to be 'upperalpha'. [ID: ED-PREC-gen-prec-clause-group-std-levels-7VN513crmq]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M23"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M23"/>
   <xsl:template match="@*|node()" priority="-2" mode="M23">
      <xsl:apply-templates select="*" mode="M23"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-clause-group-recitals-fatal-->


	  <!--RULE ED-PREC-gen-prec-clause-group-recitals-fc44a86c-7d5c-4ee1-be5e-01d765c8bade-fatal-->
   <xsl:template match="lnb-prec:background" priority="1005" mode="M24">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:background"
                       id="ED-PREC-gen-prec-clause-group-recitals-fc44a86c-7d5c-4ee1-be5e-01d765c8bade-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:background[not(lnb-prec:title)]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:background[not(lnb-prec:title)]">
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-recitals-NPMP1ruHIF</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[background] has no [title]<xsl:text/>. [background] must have a title of either 'Background' or 'Recitals'. [ID: ED-PREC-gen-prec-clause-group-recitals-NPMP1ruHIF]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M24"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-clause-group-recitals-956b7377-4116-414a-940f-821c9319c252-fatal-->
   <xsl:template match="lnb-prec:background/lnb-prec:title"
                 priority="1004"
                 mode="M24">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:background/lnb-prec:title"
                       id="ED-PREC-gen-prec-clause-group-recitals-956b7377-4116-414a-940f-821c9319c252-fatal"/>
      <xsl:variable name="title-value" select="lower-case(normalize-space(.))"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:title[$title-value = '']">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:title[$title-value = '']">
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-recitals-1IPPM3FT9I</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>[background] has an empty [title]. [background] must have a title of either 'Background' or 'Recitals'. [ID: ED-PREC-gen-prec-clause-group-recitals-1IPPM3FT9I]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:title[$title-value != ''][not(starts-with($title-value, 'background'))][not(starts-with($title-value, 'recitals'))]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:title[$title-value != ''][not(starts-with($title-value, 'background'))][not(starts-with($title-value, 'recitals'))]">
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-recitals-1955DSUQ6x</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>Unexpected [title] for [background]. [background] must have a title of either 'Background' or 'Recitals'. [ID: ED-PREC-gen-prec-clause-group-recitals-1955DSUQ6x]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M24"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-clause-group-recitals-eeec971d-8fa8-484b-a238-327ed539e9fc-fatal-->
   <xsl:template match="lnb-prec:clause-group[parent::lnb-prec:background]"
                 priority="1003"
                 mode="M24">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group[parent::lnb-prec:background]"
                       id="ED-PREC-gen-prec-clause-group-recitals-eeec971d-8fa8-484b-a238-327ed539e9fc-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="(@number-type = 'upperalpha') or ($is-third-party and @number-type = 'none')"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="(@number-type = 'upperalpha') or ($is-third-party and @number-type = 'none')">
               <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-recitals-1FMAMGRsWq</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>a level-1 recitals [lnb-prec:clause-group] element should have a number-type='upperalpha' attribute [ID: ED-PREC-gen-prec-clause-group-recitals-1FMAMGRsWq]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M24"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-clause-group-recitals-8e617a9a-8f29-425c-8e56-d7878a1760b3-fatal-->
   <xsl:template match="lnb-prec:clause-group[ancestor::lnb-prec:background][count(ancestor-or-self::lnb-prec:clause-group) = 2]"
                 priority="1002"
                 mode="M24">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group[ancestor::lnb-prec:background][count(ancestor-or-self::lnb-prec:clause-group) = 2]"
                       id="ED-PREC-gen-prec-clause-group-recitals-8e617a9a-8f29-425c-8e56-d7878a1760b3-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="(@number-type = 'loweralpha')  or ($is-third-party and @number-type = 'none')"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="(@number-type = 'loweralpha') or ($is-third-party and @number-type = 'none')">
               <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-recitals-1HGO437jxM</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>a level-2 recitals [lnb-prec:clause-group] element should have a number-type='loweralpha' attribute [ID: ED-PREC-gen-prec-clause-group-recitals-1HGO437jxM]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M24"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-clause-group-recitals-94bd7ec3-609b-453b-817c-d937fef5a5df-fatal-->
   <xsl:template match="lnb-prec:clause-group[ancestor::lnb-prec:background][count(ancestor-or-self::lnb-prec:clause-group) = 3]"
                 priority="1001"
                 mode="M24">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group[ancestor::lnb-prec:background][count(ancestor-or-self::lnb-prec:clause-group) = 3]"
                       id="ED-PREC-gen-prec-clause-group-recitals-94bd7ec3-609b-453b-817c-d937fef5a5df-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="(@number-type = 'lowerroman')  or ($is-third-party and @number-type = 'none')"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="(@number-type = 'lowerroman') or ($is-third-party and @number-type = 'none')">
               <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-recitals-IFPQF7IA1Q</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>a level-3 recitals [lnb-prec:clause-group] element should have a number-type='lowerroman' attribute [ID: ED-PREC-gen-prec-clause-group-recitals-IFPQF7IA1Q]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M24"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-clause-group-recitals-21302f0d-d9aa-4dde-9f98-102f81c2e757-fatal-->
   <xsl:template match="lnb-prec:clause-group[ancestor::lnb-prec:background]"
                 priority="1000"
                 mode="M24">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group[ancestor::lnb-prec:background]"
                       id="ED-PREC-gen-prec-clause-group-recitals-21302f0d-d9aa-4dde-9f98-102f81c2e757-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="count(ancestor-or-self::lnb-prec:clause-group) &gt; 3">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="count(ancestor-or-self::lnb-prec:clause-group) &gt; 3">
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-recitals-1VM7J892al</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>recitals clause-group is more than three levels deep, the maximum supported by YourStyle. [ID: ED-PREC-gen-prec-clause-group-recitals-1VM7J892al]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M24"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M24"/>
   <xsl:template match="@*|node()" priority="-2" mode="M24">
      <xsl:apply-templates select="*" mode="M24"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-clause-fatal-->


	  <!--RULE ED-PREC-gen-prec-clause-8dc14495-b59b-494e-8967-4ff574b0461a-fatal-->
   <xsl:template match="lnb-prec:clause | lnb-prec:party-item"
                 priority="1000"
                 mode="M25">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause | lnb-prec:party-item"
                       id="ED-PREC-gen-prec-clause-8dc14495-b59b-494e-8967-4ff574b0461a-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="@id"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@id">
               <xsl:attribute name="id">ED-PREC-gen-prec-clause-1JF2UG1UBL</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>
                  <xsl:text/>[clause] is missing @id attribute<xsl:text/>. Select clause, press Ctrl+D and fillin "id:" field by pressing "Generate ID" button. Then confirm by pressing "OK" button. [ID: ED-PREC-gen-prec-clause-1JF2UG1UBL]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>

		    <!--REPORT fatal-->
      <xsl:if test="parent::*[@number-type = 'none'] and (not(@number) or normalize-space(@number) = '')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="parent::*[@number-type = 'none'] and (not(@number) or normalize-space(@number) = '')">
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-1DOEJ8QZ5s</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[clause] in a manually-numbered [clause-group] lacks a number<xsl:text/>. Please use auto-numbering house-style clause types only. If the number needs to be manually specified because the precedent is controlled by a third-party, every clause must have a valid @number. [ID: ED-PREC-gen-prec-clause-1DOEJ8QZ5s]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="@number and parent::*[not(@number-type = 'none')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="@number and parent::*[not(@number-type = 'none')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-1TOEJ8BfyS</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[clause] has a manual number<xsl:text/>. Please use auto-numbering house-style clause types only. If the number needs to be manually specified because the precedent is controlled by a third-party, [clause-group] element must have number-type='none'. [ID: ED-PREC-gen-prec-clause-1TOEJ8BfyS]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M25"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M25"/>
   <xsl:template match="@*|node()" priority="-2" mode="M25">
      <xsl:apply-templates select="*" mode="M25"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-party-group-fatal-->


	  <!--RULE ED-PREC-gen-prec-party-group-121107d7-efcd-4caf-a4f2-07cce5f118a5-fatal-->
   <xsl:template match="lnb-prec:party-group" priority="1001" mode="M26">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:party-group"
                       id="ED-PREC-gen-prec-party-group-121107d7-efcd-4caf-a4f2-07cce5f118a5-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="lnb-prec:party-item"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="lnb-prec:party-item">
               <xsl:attribute name="id">ED-PREC-gen-prec-party-group-4H7R57IBm9</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>A party group must contain at least one [party-item] element. [ID: ED-PREC-gen-prec-party-group-4H7R57IBm9]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>

		    <!--REPORT fatal-->
      <xsl:if test="not($is-third-party) and (not(@class = 'litigation') and not(ancestor::lnb-prec-cp:front) and not(ancestor::lnb-prec:party-group)              and (normalize-space(lnb-prec:title) = ''              or ((normalize-space(lnb-prec:title) != 'Parties' and lower-case(normalize-space(lnb-prec:title))='parties'))))">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="not($is-third-party) and (not(@class = 'litigation') and not(ancestor::lnb-prec-cp:front) and not(ancestor::lnb-prec:party-group) and (normalize-space(lnb-prec:title) = '' or ((normalize-space(lnb-prec:title) != 'Parties' and lower-case(normalize-space(lnb-prec:title))='parties'))))">
            <xsl:attribute name="id">ED-PREC-gen-prec-party-group-29SN6Cm5Fz</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>[party-group] must contain a [title] with the content 'Parties' with the correct case (not 'PARTIES'). [ID: ED-PREC-gen-prec-party-group-29SN6Cm5Fz]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="not($is-third-party) and (not(@class = 'litigation') and not(ancestor::lnb-prec-cp:front) and not(ancestor::lnb-prec:party-group)              and (normalize-space(lnb-prec:title) = ''             or (normalize-space(lnb-prec:title) != 'Parties' and lower-case(normalize-space(lnb-prec:title))!= 'parties')))">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="not($is-third-party) and (not(@class = 'litigation') and not(ancestor::lnb-prec-cp:front) and not(ancestor::lnb-prec:party-group) and (normalize-space(lnb-prec:title) = '' or (normalize-space(lnb-prec:title) != 'Parties' and lower-case(normalize-space(lnb-prec:title))!= 'parties')))">
            <xsl:attribute name="id">ED-PREC-gen-prec-party-group-29SN6Cm5Gz</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>[party-group] must contain a [title] with the content 'Parties'. [ID: ED-PREC-gen-prec-party-group-29SN6Cm5Gz]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M26"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-party-group-ae13d467-aea8-40d0-83a2-675692ecac37-fatal-->
   <xsl:template match="lnb-prec:block[not(ancestor::lnb-prec:inclusion)]"
                 priority="1000"
                 mode="M26">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:block[not(ancestor::lnb-prec:inclusion)]"
                       id="ED-PREC-gen-prec-party-group-ae13d467-aea8-40d0-83a2-675692ecac37-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:block[ancestor::lnb-prec:precedent-front][starts-with(lower-case(normalize-space(.)),'parties')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:block[ancestor::lnb-prec:precedent-front][starts-with(lower-case(normalize-space(.)),'parties')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-party-group-1PH5SD6HNK</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>text begins with the word 'parties' but is neither a [title] or within the [party-group]<xsl:text/>. If this text signifies a 'Parties' section it should be a [title] within a [party-group]. [ID: ED-PREC-gen-prec-party-group-1PH5SD6HNK]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M26"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M26"/>
   <xsl:template match="@*|node()" priority="-2" mode="M26">
      <xsl:apply-templates select="*" mode="M26"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-party-group-levels-fatal-->


	  <!--RULE ED-PREC-gen-prec-party-group-levels-770132f8-875e-4ef1-a00e-3281f21140d2-fatal-->
   <xsl:template match="lnb-prec:party-group[ancestor::lnb-prec:party-group]"
                 priority="1000"
                 mode="M27">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:party-group[ancestor::lnb-prec:party-group]"
                       id="ED-PREC-gen-prec-party-group-levels-770132f8-875e-4ef1-a00e-3281f21140d2-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="self::lnb-prec:party-group[ancestor::lnb-prec:party-group/@class = 'litigation']"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="self::lnb-prec:party-group[ancestor::lnb-prec:party-group/@class = 'litigation']">
               <xsl:attribute name="id">ED-PREC-gen-prec-party-group-levels-C2RID3oSqj</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>[party-group] elements may only be nested in litigation Precedents. If this is a litigation Precedent, please add @class = 'litigation' to the topmost [party-group] element. If this isn't a litigation Precedent, you must restructure your content so that this [party-group] is no longer nested or contact Content Architecture if you require nesting of party-groups in non-litigation Precedents (LNG-UKPrecedentsContentArchitecture@ReedElsevier.com). [ID: ED-PREC-gen-prec-party-group-levels-C2RID3oSqj]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M27"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M27"/>
   <xsl:template match="@*|node()" priority="-2" mode="M27">
      <xsl:apply-templates select="*" mode="M27"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-party-fatal-->


	  <!--RULE ED-PREC-gen-prec-party-8e4b8a92-c74e-4a09-8710-10621f7c6f5b-fatal-->
   <xsl:template match="lnb-prec:party[not(ancestor::lnb-prec:party-group)]"
                 priority="1000"
                 mode="M28">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:party[not(ancestor::lnb-prec:party-group)]"
                       id="ED-PREC-gen-prec-party-8e4b8a92-c74e-4a09-8710-10621f7c6f5b-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="@class='defining'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@class='defining'">
            <xsl:attribute name="id">ED-PREC-gen-prec-party-8YG9A41FVC</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>[party] with @class='defining' is only allowed in a party-group [ID: ED-PREC-gen-prec-party-8YG9A41FVC]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M28"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M28"/>
   <xsl:template match="@*|node()" priority="-2" mode="M28">
      <xsl:apply-templates select="*" mode="M28"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-heading-fatalHeading-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Heading</svrl:text>

	  <!--RULE ED-PREC-gen-prec-heading-07cf653e-e04e-4d7a-a05a-05ac64a65958-fatal-->
   <xsl:template match="lnb-prec:title" priority="1000" mode="M29">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:title"
                       id="ED-PREC-gen-prec-heading-07cf653e-e04e-4d7a-a05a-05ac64a65958-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:title[normalize-space(.) = '' and not(.//lnb-prec:xref)]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:title[normalize-space(.) = '' and not(.//lnb-prec:xref)]">
            <xsl:attribute name="id">ED-PREC-gen-prec-heading-M6NGOJUyHx</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>Title is blank<xsl:text/>. Remove this element or add content. [ID: ED-PREC-gen-prec-heading-M6NGOJUyHx]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="descendant::lnb-prec:inline-definition">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="descendant::lnb-prec:inline-definition">
            <xsl:attribute name="id">ED-PREC-gen-prec-heading-N7MFPKQzFy</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>Title contains inline definition<xsl:text/>. Inline definitions should not be created within titles. Please convert to a referring term, create a block definition, or remove the markup. [ID: ED-PREC-gen-prec-heading-N7MFPKQzFy]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M29"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M29"/>
   <xsl:template match="@*|node()" priority="-2" mode="M29">
      <xsl:apply-templates select="*" mode="M29"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-table-fatalTable-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Table</svrl:text>

	  <!--RULE ED-PREC-gen-prec-table-61ad10c8-5b9f-4803-adb0-7b2c4d3de4dd-fatal-->
   <xsl:template match="lnb-prec:table" priority="1001" mode="M30">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:table"
                       id="ED-PREC-gen-prec-table-61ad10c8-5b9f-4803-adb0-7b2c4d3de4dd-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:table[count(descendant::lnb-prec:entry) = count(descendant::lnb-prec:entry[normalize-space(.) = ''])]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:table[count(descendant::lnb-prec:entry) = count(descendant::lnb-prec:entry[normalize-space(.) = ''])]">
            <xsl:attribute name="id">ED-PREC-gen-prec-table-1Q33BKHzUk</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>table has no content<xsl:text/>. Add content or remove element - manual padding to create whitespace should also be avoided. [ID: ED-PREC-gen-prec-table-1Q33BKHzUk]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M30"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-table-cae85d37-fb99-4380-8c38-723d442f088e-fatal-->
   <xsl:template match="lnb-prec:colspec" priority="1000" mode="M30">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:colspec"
                       id="ED-PREC-gen-prec-table-cae85d37-fb99-4380-8c38-723d442f088e-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:colspec[@colname and (not(starts-with(@colname,'col')) or starts-with(@colname,'COLSPEC'))]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:colspec[@colname and (not(starts-with(@colname,'col')) or starts-with(@colname,'COLSPEC'))]">
            <xsl:attribute name="id">ED-PREC-gen-prec-table-17B3K1VQ03</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>@colname starts with 'COLSPEC' or does not begin with 'col'<xsl:text/>. This is an old-style naming convention for columns, which Arbortext should have corrected automatically. Try saving and re-checking the document. If that doesn't work, please contact your next-level support. [ID: ED-PREC-gen-prec-table-17B3K1VQ03]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:colspec[not(@colwidth) or normalize-space(@colwidth) = '']">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:colspec[not(@colwidth) or normalize-space(@colwidth) = '']">
            <xsl:attribute name="id">ED-PREC-gen-prec-table-1H263KAUVi</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>@colwidth not present or empty<xsl:text/>. A table column is missing the @colwidth attribute, which Arbortext should have corrected automatically. Try saving and re-checking the document. If that doesn't work, please contact your next-level support. [ID: ED-PREC-gen-prec-table-1H263KAUVi]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:colspec[not(contains(@colwidth,'*'))]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:colspec[not(contains(@colwidth,'*'))]">
            <xsl:attribute name="id">ED-PREC-gen-prec-table-1JM18NUPjT</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>@colwidth does not contain a ratio (*) value<xsl:text/>. Please change the width of each column in this table to ratio values (eg "1*", or 1x the size of the smallest column). [ID: ED-PREC-gen-prec-table-1JM18NUPjT]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M30"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M30"/>
   <xsl:template match="@*|node()" priority="-2" mode="M30">
      <xsl:apply-templates select="*" mode="M30"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-def-list-table-fatalTable Definitions List-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Table Definitions List</svrl:text>

	  <!--RULE ED-PREC-gen-prec-def-list-table-4f937036-7f6d-4242-88bc-6430d23469b5-fatal-->
   <xsl:template match="lnb-prec:table" priority="1000" mode="M31">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:table"
                       id="ED-PREC-gen-prec-def-list-table-4f937036-7f6d-4242-88bc-6430d23469b5-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:table[descendant::lnb-prec:entry/lnb-prec:table-definition][not($is-third-party)]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:table[descendant::lnb-prec:entry/lnb-prec:table-definition][not($is-third-party)]">
            <xsl:attribute name="id">ED-PREC-gen-prec-def-list-table-163AQDRzfd</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>Definition markup used in a table<xsl:text/>. Please use the [lnb-prec:definition] mark-up. [ID: ED-PREC-gen-prec-def-list-table-163AQDRzfd]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M31"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M31"/>
   <xsl:template match="@*|node()" priority="-2" mode="M31">
      <xsl:apply-templates select="*" mode="M31"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-def-list-block-fatalBlock Definitions List-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Block Definitions List</svrl:text>

	  <!--RULE ED-PREC-gen-prec-def-list-block-245f2ab3-4d14-4bf3-b0f6-268d95f91e14-fatal-->
   <xsl:template match="lnb-prec:definition" priority="1000" mode="M32">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:definition"
                       id="ED-PREC-gen-prec-def-list-block-245f2ab3-4d14-4bf3-b0f6-268d95f91e14-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="lnb-prec:list">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="lnb-prec:list">
            <xsl:attribute name="id">ED-PREC-gen-prec-def-list-block-18GA15RJbB</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>List Group mark-up used within Definitions<xsl:text/>. Please use Definition List mark-up where possible if you require lists within Definitions. [ID: ED-PREC-gen-prec-def-list-block-18GA15RJbB]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:definition[ancestor::lnb-prec:definition][count(parent::*/lnb-prec:definition) = 1]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:definition[ancestor::lnb-prec:definition][count(parent::*/lnb-prec:definition) = 1]">
            <xsl:attribute name="id">ED-PREC-gen-prec-def-list-block-S4JKSQDQjg</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>Unexpected lone sub-definition. Please restructure this content or alert the Content Architecture team if you believe this to be a valid use case (LNG-UKPrecedentsContentArchitecture@ReedElsevier.com). [ID: ED-PREC-gen-prec-def-list-block-S4JKSQDQjg]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M32"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M32"/>
   <xsl:template match="@*|node()" priority="-2" mode="M32">
      <xsl:apply-templates select="*" mode="M32"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-def-list-fatalDefinition List-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Definition List</svrl:text>

	  <!--RULE ED-PREC-gen-prec-def-list-4d68e7c5-360d-448f-97ae-94a21f0d5df4-fatal-->
   <xsl:template match="lnb-prec:definition" priority="1001" mode="M33">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:definition"
                       id="ED-PREC-gen-prec-def-list-4d68e7c5-360d-448f-97ae-94a21f0d5df4-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="concat(normalize-space(string-join(lnb-prec:block, '')), normalize-space(string-join(lnb-prec:def-list, ''))) = ''">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="concat(normalize-space(string-join(lnb-prec:block, '')), normalize-space(string-join(lnb-prec:def-list, ''))) = ''">
            <xsl:attribute name="id">ED-PREC-gen-prec-def-list-GFKL0DgKa3</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>Definition description is empty<xsl:text/> [ID: ED-PREC-gen-prec-def-list-GFKL0DgKa3]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M33"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-def-list-5fee890c-616a-4b06-9658-4aad42bc98c2-fatal-->
   <xsl:template match="lnb-prec:table-definition" priority="1000" mode="M33">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:table-definition"
                       id="ED-PREC-gen-prec-def-list-5fee890c-616a-4b06-9658-4aad42bc98c2-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="normalize-space(string-join(lnb-prec:table-def-text, '')) = ''">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="normalize-space(string-join(lnb-prec:table-def-text, '')) = ''">
            <xsl:attribute name="id">ED-PREC-gen-prec-def-list-1EH4A2Lx6g</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>Definition description is empty<xsl:text/> [ID: ED-PREC-gen-prec-def-list-1EH4A2Lx6g]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M33"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M33"/>
   <xsl:template match="@*|node()" priority="-2" mode="M33">
      <xsl:apply-templates select="*" mode="M33"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-list-ordered-def-sub-list-fatalDefinition Sub-list-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Definition Sub-list</svrl:text>

	  <!--RULE ED-PREC-gen-prec-list-ordered-def-sub-list-a4d64e7a-15c9-4832-8428-859ca22fbd5c-fatal-->
   <xsl:template match="lnb-prec:def-list" priority="1002" mode="M34">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:def-list"
                       id="ED-PREC-gen-prec-list-ordered-def-sub-list-a4d64e7a-15c9-4832-8428-859ca22fbd5c-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:def-list[count(ancestor::lnb-prec:def-list) &gt; 2]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:def-list[count(ancestor::lnb-prec:def-list) &gt; 2]">
            <xsl:attribute name="id">ED-PREC-gen-prec-list-ordered-def-sub-list-ABULHBCrJM</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>a definitions list is not allowed at nesting level<xsl:text/>
               <xsl:value-of select="count(ancestor::lnb-prec:def-list)"/>
               <xsl:text/>. Just two levels of nesting are allowed for definition lists. [ID: ED-PREC-gen-prec-list-ordered-def-sub-list-ABULHBCrJM]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:def-list[parent::lnb-prec:definition[ancestor::lnb-prec:definition]]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:def-list[parent::lnb-prec:definition[ancestor::lnb-prec:definition]]">
            <xsl:attribute name="id">ED-PREC-gen-prec-list-ordered-def-sub-list-1Q7GAM017M</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>a definitions list is not allowed as a child of a nested definition. [ID: ED-PREC-gen-prec-list-ordered-def-sub-list-1Q7GAM017M]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:def-list[not(ancestor::lnb-prec:def-list) and not(@number-type='loweralpha')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:def-list[not(ancestor::lnb-prec:def-list) and not(@number-type='loweralpha')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-list-ordered-def-sub-list-O8D75DgANI</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>this definition list must have a number-type of loweralpha [ID: ED-PREC-gen-prec-list-ordered-def-sub-list-O8D75DgANI]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:def-list[count(ancestor::lnb-prec:def-list) = 1 and not(@number-type='lowerroman')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:def-list[count(ancestor::lnb-prec:def-list) = 1 and not(@number-type='lowerroman')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-list-ordered-def-sub-list-94S6RCt3gt</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>this definition list must have a number-type of lowerroman [ID: ED-PREC-gen-prec-list-ordered-def-sub-list-94S6RCt3gt]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:def-list[count(ancestor::lnb-prec:def-list) = 2 and not(@number-type='upperalpha')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:def-list[count(ancestor::lnb-prec:def-list) = 2 and not(@number-type='upperalpha')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-list-ordered-def-sub-list-M185O2aRkj</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>this definition list must have a number-type of upperalpha [ID: ED-PREC-gen-prec-list-ordered-def-sub-list-M185O2aRkj]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M34"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-list-ordered-def-sub-list-74af9e70-5891-45a0-bbcf-ecdb58ea1d18-fatal-->
   <xsl:template match="lnb-prec:def-list/lnb-prec:def-listitem/lnb-prec:block/lnb-prec:text"
                 priority="1001"
                 mode="M34">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:def-list/lnb-prec:def-listitem/lnb-prec:block/lnb-prec:text"
                       id="ED-PREC-gen-prec-list-ordered-def-sub-list-74af9e70-5891-45a0-bbcf-ecdb58ea1d18-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="(substring(normalize-space(.), 1, 1) = ('•', '–', '—', '■', '□', '▪', '▫', '*'))              or starts-with(normalize-space(.),'o ')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="(substring(normalize-space(.), 1, 1) = ('•', '–', '—', '■', '□', '▪', '▫', '*')) or starts-with(normalize-space(.),'o ')">
            <xsl:attribute name="id">ED-PREC-gen-prec-list-ordered-def-sub-list-P6I27IkMQq</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>use of special characters for lists is not permitted, please remove [ID: ED-PREC-gen-prec-list-ordered-def-sub-list-P6I27IkMQq]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M34"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-list-ordered-def-sub-list-a751ef4f-33c9-4780-b41d-022d596df60e-fatal-->
   <xsl:template match="lnb-prec:definition" priority="1000" mode="M34">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:definition"
                       id="ED-PREC-gen-prec-list-ordered-def-sub-list-a751ef4f-33c9-4780-b41d-022d596df60e-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:definition[ancestor::lnb-prec:def-list]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:definition[ancestor::lnb-prec:def-list]">
            <xsl:attribute name="id">ED-PREC-gen-prec-list-ordered-def-sub-list-11KVNLLNyz</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>Sub definitions are not allowed as a child of a Definition List. [ID: ED-PREC-gen-prec-list-ordered-def-sub-list-11KVNLLNyz]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M34"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M34"/>
   <xsl:template match="@*|node()" priority="-2" mode="M34">
      <xsl:apply-templates select="*" mode="M34"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-list-bulleted-fatalBulleted List-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Bulleted List</svrl:text>

	  <!--RULE ED-PREC-gen-prec-list-bulleted-3dcfcd1c-ca94-40cf-bbaf-8e5bcedeb3bb-fatal-->
   <xsl:template match="lnb-prec:list/lnb-prec:listitem/lnb-prec:block/lnb-prec:text"
                 priority="1000"
                 mode="M35">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:list/lnb-prec:listitem/lnb-prec:block/lnb-prec:text"
                       id="ED-PREC-gen-prec-list-bulleted-3dcfcd1c-ca94-40cf-bbaf-8e5bcedeb3bb-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="(substring(normalize-space(.), 1, 1) = ('•', '–', '—', '■', '□', '▪', '▫', '*'))              or starts-with(normalize-space(.),'o ')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="(substring(normalize-space(.), 1, 1) = ('•', '–', '—', '■', '□', '▪', '▫', '*')) or starts-with(normalize-space(.),'o ')">
            <xsl:attribute name="id">ED-PREC-gen-prec-list-bulleted-50QBBAR5hT</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>use of special characters for lists is not permitted, please remove [ID: ED-PREC-gen-prec-list-bulleted-50QBBAR5hT]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M35"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M35"/>
   <xsl:template match="@*|node()" priority="-2" mode="M35">
      <xsl:apply-templates select="*" mode="M35"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-list-bulleted-bullets-fatalBulleted List Levels-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Bulleted List Levels</svrl:text>

	  <!--RULE ED-PREC-gen-prec-list-bulleted-levels-c01a0131-4843-4d3c-b3a4-993f87538d2e-fatal-->
   <xsl:template match="lnb-prec:list[not(parent::lnb-prec:listitem)]"
                 priority="1001"
                 mode="M36">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:list[not(parent::lnb-prec:listitem)]"
                       id="ED-PREC-gen-prec-list-bulleted-levels-c01a0131-4843-4d3c-b3a4-993f87538d2e-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="@number-type = 'disc'"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@number-type = 'disc'">
               <xsl:attribute name="id">ED-PREC-gen-prec-list-bulleted-bullets-1L5RL0VygU</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>
                  <xsl:text/>wrong bullet type<xsl:text/>. The value of the @number-type attribute on a level-1 bulleted [list] is expected to be 'disc'. [ID: ED-PREC-gen-prec-list-bulleted-bullets-1L5RL0VygU]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M36"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-list-bulleted-levels-c01a0131-4843-4d3c-b3a4-993f87538d2f-fatal-->
   <xsl:template match="lnb-prec:list" priority="1000" mode="M36">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:list"
                       id="ED-PREC-gen-prec-list-bulleted-levels-c01a0131-4843-4d3c-b3a4-993f87538d2f-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="not(@number-type = 'line') and (count(ancestor-or-self::lnb-prec:list[count(ancestor::lnb-prec:inclusion) = count(current()/ancestor::lnb-prec:inclusion)]) = 2)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="not(@number-type = 'line') and (count(ancestor-or-self::lnb-prec:list[count(ancestor::lnb-prec:inclusion) = count(current()/ancestor::lnb-prec:inclusion)]) = 2)">
            <xsl:attribute name="id">ED-PREC-gen-prec-list-bulleted-bullets-P9VIJD1KYd</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>wrong bullet type<xsl:text/>. The value of the @number-type attribute on a level-2 bulleted [list] is expected to be 'line'. [ID: ED-PREC-gen-prec-list-bulleted-bullets-P9VIJD1KYd]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M36"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M36"/>
   <xsl:template match="@*|node()" priority="-2" mode="M36">
      <xsl:apply-templates select="*" mode="M36"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-list-bulleted-levels-fatalBulleted List Levels-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Bulleted List Levels</svrl:text>

	  <!--RULE ED-PREC-gen-prec-list-bulleted-levels-585bb30d-3d3d-41df-a2b3-95a0684be838-fatal-->
   <xsl:template match="lnb-prec:list" priority="1000" mode="M37">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:list"
                       id="ED-PREC-gen-prec-list-bulleted-levels-585bb30d-3d3d-41df-a2b3-95a0684be838-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="count(ancestor-or-self::lnb-prec:list[count(ancestor::lnb-prec:inclusion) = count(current()/ancestor::lnb-prec:inclusion)]) &gt; 2">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="count(ancestor-or-self::lnb-prec:list[count(ancestor::lnb-prec:inclusion) = count(current()/ancestor::lnb-prec:inclusion)]) &gt; 2">
            <xsl:attribute name="id">ED-PREC-gen-prec-list-bulleted-levels-EAS7QMnGOb</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>bulleted lists may only be nested up to two levels deep (inclusive)<xsl:text/>. Level-<xsl:text/>
               <xsl:value-of select="count(ancestor-or-self::lnb-prec:list)"/>
               <xsl:text/>detected [ID: ED-PREC-gen-prec-list-bulleted-levels-EAS7QMnGOb]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M37"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M37"/>
   <xsl:template match="@*|node()" priority="-2" mode="M37">
      <xsl:apply-templates select="*" mode="M37"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-field-fatalField-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Field</svrl:text>

	  <!--RULE ED-PREC-gen-prec-field-66aa9fff-1ccb-47db-b471-1a47be0f2ee6-fatal-->
   <xsl:template match="lnb-prec:field" priority="1000" mode="M38">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:field"
                       id="ED-PREC-gen-prec-field-66aa9fff-1ccb-47db-b471-1a47be0f2ee6-fatal"/>
      <xsl:variable name="allowed-field-punctuation"
                    select="concat('  ,;:.?[](){}%…-–—*˚°+&amp;=@#€£’”', &#34;'&#34;)"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:field[@type='alt' or @alt-key]             [               preceding-sibling::*[1][self::lnb-prec:field[@type='alt' or @alt-key]]                                               [self::lnb-prec:field[@alt-key=following-sibling::lnb-prec:field/@alt-key]]               [following-sibling::node()[1][self::text()][normalize-space(.) = '']]                                             ]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:field[@type='alt' or @alt-key] [ preceding-sibling::*[1][self::lnb-prec:field[@type='alt' or @alt-key]] [self::lnb-prec:field[@alt-key=following-sibling::lnb-prec:field/@alt-key]] [following-sibling::node()[1][self::text()][normalize-space(.) = '']] ]">
            <xsl:attribute name="id">ED-PREC-gen-prec-field-1SQDFMVtSe</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>alternative fields must not be separated by spaces. [ID: ED-PREC-gen-prec-field-1SQDFMVtSe]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M38"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M38"/>
   <xsl:template match="@*|node()" priority="-2" mode="M38">
      <xsl:apply-templates select="*" mode="M38"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-field-ins-fatalInsert-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Insert</svrl:text>

	  <!--RULE ED-PREC-gen-prec-field-ins-239e8200-a7b0-4fe0-a7c9-6596a5e1eac5-fatal-->
   <xsl:template match="lnb-prec:field[not(@opt-key) and not(@alt-key)]"
                 priority="1000"
                 mode="M39">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:field[not(@opt-key) and not(@alt-key)]"
                       id="ED-PREC-gen-prec-field-ins-239e8200-a7b0-4fe0-a7c9-6596a5e1eac5-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="not(self::lnb-prec:field[@name=preceding-sibling::*/@name])  and                        not(@name=following-sibling::*/@name) and                        not(@name=ancestor::*/preceding-sibling::*//*/@name) and                        not(@name=ancestor::*/following-sibling::*//*/@name) and                        @name and not(@action)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="not(self::lnb-prec:field[@name=preceding-sibling::*/@name]) and not(@name=following-sibling::*/@name) and not(@name=ancestor::*/preceding-sibling::*//*/@name) and not(@name=ancestor::*/following-sibling::*//*/@name) and @name and not(@action)">
            <xsl:attribute name="id">ED-PREC-gen-prec-fillable-field-6660-a7b0-4fe0-a7c9-6596a5a1</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>[Insert] element is identified as a Fillable Field with no Siblings with a matching name. Please add additional Inserts with matching name attributes or remove the name attribute for this Insert. [ID: ED-PREC-gen-prec-fillable-field-6660-a7b0-4fe0-a7c9-6596a5a1]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="@action='true' and not(@name)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="@action='true' and not(@name)">
            <xsl:attribute name="id">ED-PREC-gen-prec-fillable-field-76a7d927</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>[Fillable Field] element has action='true' but no name. Attribute action='true' should only be present when name attribute is also present. [ID: ED-PREC-gen-prec-fillable-field-76a7d927]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="not(@type) and @name">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="not(@type) and @name">
            <xsl:attribute name="id">ED-PREC-gen-prec-fillable-field-783445f0</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>[Fillable Field] element requires both "name" and "type" to be present. If the insert field does not refer to a name, date, number or jurisdiction, please enter type="text" [ID: ED-PREC-gen-prec-fillable-field-783445f0]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="not(@action='true') and @name">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="not(@action='true') and @name">
            <xsl:attribute name="id">ED-PREC-gen-prec-fillable-field-78f32be3</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>[Fillable Field] element has a name attribute and the action attribute is not set to true. Fillable Fields must have action='true'. [ID: ED-PREC-gen-prec-fillable-field-78f32be3]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test=".=('insert number') and not(@type='number')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test=".=('insert number') and not(@type='number')">
            <xsl:attribute name="id">ED-PREC-gen-prec-fillable-field-7f901084</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>[Fillable Field] element contains the word "insert number" but does not have type attribute value of number. Please review. [ID: ED-PREC-gen-prec-fillable-field-7f901084]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test=".=('address') and not(@type='address')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test=".=('address') and not(@type='address')">
            <xsl:attribute name="id">ED-PREC-gen-prec-fillable-field-2dd5898e</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>[Fillable Field] element contains the word "address" but does not have type attribute value of address. Please review. [ID: ED-PREC-gen-prec-fillable-field-2dd5898e]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test=".=('insert address') and not(@type='address')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test=".=('insert address') and not(@type='address')">
            <xsl:attribute name="id">ED-PREC-gen-prec-fillable-field-dd229b97</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>[Fillable Field] element contains the word "insert address" but does not have type attribute value of address. Please review. [ID: ED-PREC-gen-prec-fillable-field-dd229b97]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test=".=('insert date') and not(@type='date')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test=".=('insert date') and not(@type='date')">
            <xsl:attribute name="id">ED-PREC-gen-prec-fillable-field-4bb71286</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>[Fillable Field] element contains the word "insert date" but does not have type attribute value of date. Please review. [ID: ED-PREC-gen-prec-fillable-field-4bb71286]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M39"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M39"/>
   <xsl:template match="@*|node()" priority="-2" mode="M39">
      <xsl:apply-templates select="*" mode="M39"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-emphasis-fatalEmphasis-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Emphasis</svrl:text>

	  <!--RULE ED-PREC-gen-prec-emphasis-0c171e29-348c-4ce3-ab44-50c772fd23fe-fatal-->
   <xsl:template match="lnb-prec:em" priority="1001" mode="M40">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:em"
                       id="ED-PREC-gen-prec-emphasis-0c171e29-348c-4ce3-ab44-50c772fd23fe-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:em[@class = 'caps'][upper-case(normalize-space(.)) = normalize-space(.)][not($is-third-party)]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:em[@class = 'caps'][upper-case(normalize-space(.)) = normalize-space(.)][not($is-third-party)]">
            <xsl:attribute name="id">ED-PREC-gen-prec-emphasis-6U632R8uJI</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>text within [em @class='caps'] has been typed in capital letters<xsl:text/>. 'all capitals' emphasis has been used to capitalise text, but the text within this has then also been typed manually in capitals. Please re-enter this text in sentence case. NOTE - if this is not a declarative phrase such as 'BETWEEN', 'THE PARTIES AGREE', etc., then please use the correct markup such as a party-group title. [ID: ED-PREC-gen-prec-emphasis-6U632R8uJI]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M40"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-emphasis-18f0f8c4-8fa3-446d-944d-0910c88a6066-fatal-->
   <xsl:template match="lnb-prec:text" priority="1000" mode="M40">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:text"
                       id="ED-PREC-gen-prec-emphasis-18f0f8c4-8fa3-446d-944d-0910c88a6066-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:text[contains(lower-case(normalize-space(.)), 'b e t w e e n')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:text[contains(lower-case(normalize-space(.)), 'b e t w e e n')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-emphasis-1E8DB6VUnb</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>Text 'B E T W E E N' written with spacing/capitals (deprecated)<xsl:text/>. If this text signifies a 'Parties' section it should be the word 'Parties' in [title] Markup within a [party-group]. [ID: ED-PREC-gen-prec-emphasis-1E8DB6VUnb]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M40"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M40"/>
   <xsl:template match="@*|node()" priority="-2" mode="M40">
      <xsl:apply-templates select="*" mode="M40"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-url-fatalURL-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">URL</svrl:text>

	  <!--RULE ED-PREC-gen-prec-url-b7403f56-0641-4fc6-ac4c-601b853442b6-fatal-->
   <xsl:template match="lnb-prec:url" priority="1000" mode="M41">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:url"
                       id="ED-PREC-gen-prec-url-b7403f56-0641-4fc6-ac4c-601b853442b6-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:url[@class='http'][starts-with(lower-case(normalize-space(@href)),'http')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:url[@class='http'][starts-with(lower-case(normalize-space(@href)),'http')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-url-1CISIEOqxN</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>URL href attribute starts 'http://'<xsl:text/>. Please delete the 'http://' prefix as it will be added automatically during fabrication. [ID: ED-PREC-gen-prec-url-1CISIEOqxN]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:url[normalize-space(@href) != ''][contains(@href, ' ')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:url[normalize-space(@href) != ''][contains(@href, ' ')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-url-HKSUK14YNN</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>URL contains spaces<xsl:text/>. Please ensure that any spaces in the 'href' attribute are entered as '%20'. [ID: ED-PREC-gen-prec-url-HKSUK14YNN]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M41"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M41"/>
   <xsl:template match="@*|node()" priority="-2" mode="M41">
      <xsl:apply-templates select="*" mode="M41"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-attachment-group-fatalAttachments-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Attachments</svrl:text>

	  <!--RULE ED-PREC-gen-prec-attachment-group-c0523ef0-e311-459e-b192-e9b9d64576d1-fatal-->
   <xsl:template match="lnb-prec:attachments" priority="1000" mode="M42">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:attachments"
                       id="ED-PREC-gen-prec-attachment-group-c0523ef0-e311-459e-b192-e9b9d64576d1-fatal"/>
      <xsl:variable name="last-schedule"
                    select="child::lnb-prec:attachment[@class = 'schedule'][last()]"/>
      <xsl:variable name="first-appendix"
                    select="child::lnb-prec:attachment[@class = 'appendix'][1]"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:attachments[preceding-sibling::lnb-prec:attachments]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:attachments[preceding-sibling::lnb-prec:attachments]">
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-group-17LGKKVXKS</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[attachments] group is used more than once<xsl:text/>. The document should contain only one [lnb-prec:attachments] element to group all of the attachment types together. [ID: ED-PREC-gen-prec-attachment-group-17LGKKVXKS]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M42"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M42"/>
   <xsl:template match="@*|node()" priority="-2" mode="M42">
      <xsl:apply-templates select="*" mode="M42"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-attachment-fatalAttachment-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Attachment</svrl:text>

	  <!--RULE ED-PREC-gen-prec-attachment-a1f1b9bb-f19e-4405-86df-57967b5ac52a-fatal-->
   <xsl:template match="lnb-prec:attachment[@manual-numbering='0' or not(@manual-numbering)]/*"
                 priority="1001"
                 mode="M43">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:attachment[@manual-numbering='0' or not(@manual-numbering)]/*"
                       id="ED-PREC-gen-prec-attachment-a1f1b9bb-f19e-4405-86df-57967b5ac52a-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:main-section[parent::lnb-prec:attachment[not(@class = ('schedule', 'appendix'))]]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:main-section[parent::lnb-prec:attachment[not(@class = ('schedule', 'appendix'))]]">
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-OD1GPANDKx</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>[main-section] in<xsl:text/>
               <xsl:value-of select="parent::lnb-prec:attachment/@class"/>
               <xsl:text/>[attachment]. Only Schedules or Appendices should be split up using [main-section] markup. [ID: ED-PREC-gen-prec-attachment-OD1GPANDKx]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M43"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-attachment-0d041422-5607-4d48-819c-773759ebd385-fatal-->
   <xsl:template match="lnb-prec:attachment[@class = ('schedule', 'appendix')]/lnb-prec:main-section/*"
                 priority="1000"
                 mode="M43">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:attachment[@class = ('schedule', 'appendix')]/lnb-prec:main-section/*"
                       id="ED-PREC-gen-prec-attachment-0d041422-5607-4d48-819c-773759ebd385-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:title[starts-with(lower-case(normalize-space(.)),'part')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:title[starts-with(lower-case(normalize-space(.)),'part')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-1CBD1ME3XC</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>attachment part [title] contains typed word 'Part'<xsl:text/>. The word 'Part' and its number should not be hard-coded into the section [title] element as it will be auto-generated in format 'Part x' by output systems. It should be removed and the actual prose title of the Part written instead. This information may already be present in the [subtitle] element, in which case the [subtitle] element should subsequently be deleted. [ID: ED-PREC-gen-prec-attachment-1CBD1ME3XC]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M43"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M43"/>
   <xsl:template match="@*|node()" priority="-2" mode="M43">
      <xsl:apply-templates select="*" mode="M43"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-attachment-schedule-fatalSchedule-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Schedule</svrl:text>

	  <!--RULE ED-PREC-gen-prec-attachment-schedule-1964eb98-88f6-490f-afde-bf3bf2881898-fatal-->
   <xsl:template match="lnb-prec:attachment[@class = 'schedule' and (@manual-numbering='0' or not(@manual-numbering))]/*"
                 priority="1001"
                 mode="M44">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:attachment[@class = 'schedule' and (@manual-numbering='0' or not(@manual-numbering))]/*"
                       id="ED-PREC-gen-prec-attachment-schedule-1964eb98-88f6-490f-afde-bf3bf2881898-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:title/lnb-prec:text[contains(lower-case(normalize-space(.)),'schedule')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:title/lnb-prec:text[contains(lower-case(normalize-space(.)),'schedule')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-schedule-1HBEE65MVB</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>attachment [title] contains typed word 'Schedule'<xsl:text/>. The word 'Schedule' and its number should not be hard-coded into the schedule [title] element as it will be auto-generated in format 'Schedule x' by output systems. It should be removed and the actual title of the Schedule written instead. This information may already be present in the [sub-title] element, in which case the [sub-title] element should subsequently be deleted. [ID: ED-PREC-gen-prec-attachment-schedule-1HBEE65MVB]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:main-section[count(parent::lnb-prec:attachment/lnb-prec:main-section) = 1]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:main-section[count(parent::lnb-prec:attachment/lnb-prec:main-section) = 1]">
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-schedule-10O6HAKK5O</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[main-section] used only once in an attachment<xsl:text/>. This is not necessary as there are no sections to split - use the schedule [title] mark-up to label this instead. [ID: ED-PREC-gen-prec-attachment-schedule-10O6HAKK5O]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M44"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-attachment-schedule-000d558f-4652-4176-81d3-78b97a171eab-fatal-->
   <xsl:template match="lnb-prec:attachment[@class = 'schedule' and (@manual-numbering='0' or not(@manual-numbering))]/lnb-prec:main-section/*"
                 priority="1000"
                 mode="M44">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:attachment[@class = 'schedule' and (@manual-numbering='0' or not(@manual-numbering))]/lnb-prec:main-section/*"
                       id="ED-PREC-gen-prec-attachment-schedule-000d558f-4652-4176-81d3-78b97a171eab-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:title[starts-with(lower-case(normalize-space(.)),'schedule')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:title[starts-with(lower-case(normalize-space(.)),'schedule')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-schedule-1D00L3JGrO</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>section title starts with typed word 'Schedule'<xsl:text/>. This text should be removed as it will be implied automatically. The narrative title should be typed here. [ID: ED-PREC-gen-prec-attachment-schedule-1D00L3JGrO]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M44"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M44"/>
   <xsl:template match="@*|node()" priority="-2" mode="M44">
      <xsl:apply-templates select="*" mode="M44"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-attachment-appendix-fatalAppendix-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Appendix</svrl:text>

	  <!--RULE ED-PREC-gen-prec-attachment-appendix-fa1ecf31-a639-4456-be7c-6c9935a71386-fatal-->
   <xsl:template match="lnb-prec:attachment[@class = 'appendix' and (@manual-numbering='0' or not(@manual-numbering))]/*"
                 priority="1001"
                 mode="M45">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:attachment[@class = 'appendix' and (@manual-numbering='0' or not(@manual-numbering))]/*"
                       id="ED-PREC-gen-prec-attachment-appendix-fa1ecf31-a639-4456-be7c-6c9935a71386-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:title[contains(lower-case(normalize-space(.)),'appendix')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:title[contains(lower-case(normalize-space(.)),'appendix')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-appendix-H2OTM1Wfy0</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>attachment [title] contains typed word 'Appendix'<xsl:text/>. The word 'Appendix' and its number should not be hard-coded into the appendix [title] element as it will be auto-generated in format 'Appendix x' by output systems. It should be removed and the actual title of the Appendix written instead. This information may already be present in the [sub-title] element, in which case the [sub-title] element should subsequently be deleted. [ID: ED-PREC-gen-prec-attachment-appendix-H2OTM1Wfy0]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M45"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-attachment-appendix-21e7b115-f5a6-48cd-a952-75f12e39ce10-fatal-->
   <xsl:template match="lnb-prec:attachment[@class = 'appendix' and (@manual-numbering='0' or not(@manual-numbering))]/lnb-prec:main-section/*"
                 priority="1000"
                 mode="M45">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:attachment[@class = 'appendix' and (@manual-numbering='0' or not(@manual-numbering))]/lnb-prec:main-section/*"
                       id="ED-PREC-gen-prec-attachment-appendix-21e7b115-f5a6-48cd-a952-75f12e39ce10-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:title[starts-with(lower-case(normalize-space(.)),'appendix')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:title[starts-with(lower-case(normalize-space(.)),'appendix')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-appendix-KH0Q78mYxI</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>section title starts with typed word 'Appendix'<xsl:text/>. This text should be removed as it will be implied automatically. The narrative title should be typed here. [ID: ED-PREC-gen-prec-attachment-appendix-KH0Q78mYxI]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M45"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M45"/>
   <xsl:template match="@*|node()" priority="-2" mode="M45">
      <xsl:apply-templates select="*" mode="M45"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-attachment-attestation-fatalAttestation clause-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Attestation clause</svrl:text>

	  <!--RULE ED-PREC-gen-prec-attachment-attestation-e5218f6b-3bcd-40fc-97d1-a681c9a8d9b5-fatal-->
   <xsl:template match="lnb-prec:block[ancestor::lnb-prec:precedent[1]/lnb-prec:body//lnb-prec:block[@class='testimonium']]"
                 priority="1000"
                 mode="M46">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:block[ancestor::lnb-prec:precedent[1]/lnb-prec:body//lnb-prec:block[@class='testimonium']]"
                       id="ED-PREC-gen-prec-attachment-attestation-e5218f6b-3bcd-40fc-97d1-a681c9a8d9b5-fatal"/>
      <xsl:variable name="block-text" select="lower-case(.)"/>

		    <!--REPORT fatal-->
      <xsl:if test="some $text in ('(signatures of (or on behalf of) the parties)',                            '(signatures of (on behalf of) the parties)',                            '(signatures on behalf of the parties)',                            '(signatures of the parties)',                            '(signatures on behalf of both parties)',                            '(signatures on behalf of (or common seals of) the parties)')             satisfies                self::lnb-prec:block[not(ancestor::lnb-prec:attachment[@class='attestation-clause'])][contains($block-text, $text)]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="some $text in ('(signatures of (or on behalf of) the parties)', '(signatures of (on behalf of) the parties)', '(signatures on behalf of the parties)', '(signatures of the parties)', '(signatures on behalf of both parties)', '(signatures on behalf of (or common seals of) the parties)') satisfies self::lnb-prec:block[not(ancestor::lnb-prec:attachment[@class='attestation-clause'])][contains($block-text, $text)]">
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-attestation-ISA04CDXTa</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>As this document has a testimonium the signatures must be in an attestation clause. [ID: ED-PREC-gen-prec-attachment-attestation-ISA04CDXTa]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M46"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M46"/>
   <xsl:template match="@*|node()" priority="-2" mode="M46">
      <xsl:apply-templates select="*" mode="M46"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-inclusion-fatalInclusion-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Inclusion</svrl:text>

	  <!--RULE ED-PREC-gen-prec-inclusion-d1188ee8-e9bb-4b15-8543-e2f89c32bcce-fatal-->
   <xsl:template match="lnb-prec:references-block[ancestor::lnb-prec:inclusion]"
                 priority="1001"
                 mode="M47">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:references-block[ancestor::lnb-prec:inclusion]"
                       id="ED-PREC-gen-prec-inclusion-d1188ee8-e9bb-4b15-8543-e2f89c32bcce-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:references-block[@class='further-reading']">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:references-block[@class='further-reading']">
            <xsl:attribute name="id">ED-PREC-gen-prec-inclusion-18G287CWTM</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>Further reading element present within drafting notes<xsl:text/>. This would not appear correctly online and perhaps should have been added to the document-level related-content area. [ID: ED-PREC-gen-prec-inclusion-18G287CWTM]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M47"/>
   </xsl:template>

	  <!--RULE ED-PREC-note-list-level-e08d5122-796e-44f1-a1f1-4d9b37a43262-fatal-->
   <xsl:template match="lnb-prec:note-list" priority="1000" mode="M47">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:note-list"
                       id="ED-PREC-note-list-level-e08d5122-796e-44f1-a1f1-4d9b37a43262-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="count(ancestor::lnb-prec:note-list) &gt; 1">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="count(ancestor::lnb-prec:note-list) &gt; 1">
            <xsl:attribute name="id">ED-PREC-note-list-level-2OMMBAAxoj</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>note list has<xsl:text/>
               <xsl:value-of select="count(ancestor::lnb-prec:note-list)+1"/>
               <xsl:text/>levels. Note list can have a maximum of 2 levels. [ID: ED-PREC-note-list-level-2OMMBAAxoj]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M47"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M47"/>
   <xsl:template match="@*|node()" priority="-2" mode="M47">
      <xsl:apply-templates select="*" mode="M47"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-xref-fatalCross-reference-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Cross-reference</svrl:text>

	  <!--RULE ED-PREC-gen-prec-xref-87096191-97eb-4dec-b697-354a3621655e-fatal-->
   <xsl:template match="lnb-prec:xref" priority="1000" mode="M48">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:xref"
                       id="ED-PREC-gen-prec-xref-87096191-97eb-4dec-b697-354a3621655e-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="@id-ref"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@id-ref">
               <xsl:attribute name="id">ED-PREC-gen-prec-xref-9BL20D3Vv0</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>
                  <xsl:text/>element [lnb-prec:xref] should have a id-ref attribute<xsl:text/>. [ID: ED-PREC-gen-prec-xref-9BL20D3Vv0]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="@type"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@type">
               <xsl:attribute name="id">ED-PREC-gen-prec-xref-7UFPEExDKo</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>
                  <xsl:text/>element [lnb-prec:xref] should have a type attribute<xsl:text/>. [ID: ED-PREC-gen-prec-xref-7UFPEExDKo]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M48"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M48"/>
   <xsl:template match="@*|node()" priority="-2" mode="M48">
      <xsl:apply-templates select="*" mode="M48"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-term-fatalTerms-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Terms</svrl:text>

	  <!--RULE ED-PREC-gen-prec-term-affb0969-7d98-435e-a3f4-88356881c467-fatal-->
   <xsl:template match="lnb-prec:term | lnb-prec:table-def-term | lnb-prec:party"
                 priority="1000"
                 mode="M49">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:term | lnb-prec:table-def-term | lnb-prec:party"
                       id="ED-PREC-gen-prec-term-affb0969-7d98-435e-a3f4-88356881c467-fatal"/>
      <xsl:variable name="term-value" select="lower-case(normalize-space(.))"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::*[(preceding-sibling::node()[1][substring(normalize-space(.), string-length(normalize-space(.)) - 1) = '&#34;'])                      or (following-sibling::node()[1][substring(normalize-space(.), 1, 1) = '&#34;'])][not($is-third-party)]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::*[(preceding-sibling::node()[1][substring(normalize-space(.), string-length(normalize-space(.)) - 1) = '&#34;']) or (following-sibling::node()[1][substring(normalize-space(.), 1, 1) = '&#34;'])][not($is-third-party)]">
            <xsl:attribute name="id">ED-PREC-gen-prec-term-14ECKQMLCY</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>Term is wrapped in quotes. These should be deleted as hard-coding quotes prevents YourStyle customers from being able to choose whether to use them and, if used, how to style them. [ID: ED-PREC-gen-prec-term-14ECKQMLCY]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M49"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M49"/>
   <xsl:template match="@*|node()" priority="-2" mode="M49">
      <xsl:apply-templates select="*" mode="M49"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-phrase-fatal-->


	  <!--RULE ED-PREC-gen-prec-phrase-4e9a976f-4dd1-44e6-8c08-bc057ae4ba48-fatal-->
   <xsl:template match="lnb-prec:phrase" priority="1000" mode="M50">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:phrase"
                       id="ED-PREC-gen-prec-phrase-4e9a976f-4dd1-44e6-8c08-bc057ae4ba48-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="self::lnb-prec:phrase[ancestor::lnb-prec:block[1][@class = ('introduction',  'operative-part', 'testimonium')]]"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="self::lnb-prec:phrase[ancestor::lnb-prec:block[1][@class = ('introduction', 'operative-part', 'testimonium')]]">
               <xsl:attribute name="id">ED-PREC-gen-prec-phrase-P53V4VvKx5</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>ingress mark-up ([phrase] element) must only be used within the introduction to the front, operative part or testimonium. [ID: ED-PREC-gen-prec-phrase-P53V4VvKx5]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M50"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M50"/>
   <xsl:template match="@*|node()" priority="-2" mode="M50">
      <xsl:apply-templates select="*" mode="M50"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-block-prec-intro-fatal-->


	  <!--RULE ED-PREC-gen-prec-block-prec-intro-c43535a9-ec8c-4131-a5ef-c8dfddfb07f2-fatal-->
   <xsl:template match="lnb-prec:block[@class = 'introduction']"
                 priority="1000"
                 mode="M51">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:block[@class = 'introduction']"
                       id="ED-PREC-gen-prec-block-prec-intro-c43535a9-ec8c-4131-a5ef-c8dfddfb07f2-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:block[preceding-sibling::lnb-prec:block[@class = 'introduction'][not(@alt-key = current()/@alt-key)]]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:block[preceding-sibling::lnb-prec:block[@class = 'introduction'][not(@alt-key = current()/@alt-key)]]">
            <xsl:attribute name="id">ED-PREC-gen-prec-block-prec-intro-Q9AT8S2RjL</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>this document already has an introductory paragraph. If another might be appropriate, it must be marked-up as an alternative. [ID: ED-PREC-gen-prec-block-prec-intro-Q9AT8S2RjL]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M51"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M51"/>
   <xsl:template match="@*|node()" priority="-2" mode="M51">
      <xsl:apply-templates select="*" mode="M51"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-block-operative-part-fatal-->


	  <!--RULE ED-PREC-gen-prec-block-operative-part-b6b00f16-b6b2-47f3-af65-c6111d8cda1d-fatal-->
   <xsl:template match="lnb-prec:block[@class = 'operative-part']"
                 priority="1000"
                 mode="M52">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:block[@class = 'operative-part']"
                       id="ED-PREC-gen-prec-block-operative-part-b6b00f16-b6b2-47f3-af65-c6111d8cda1d-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:block[parent::lnb-prec:body][preceding-sibling::*[not(self::lnb-prec:mini-summary) and not(self::lnb-prec:title)][not(@alt-key = current()/@alt-key)]]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:block[parent::lnb-prec:body][preceding-sibling::*[not(self::lnb-prec:mini-summary) and not(self::lnb-prec:title)][not(@alt-key = current()/@alt-key)]]">
            <xsl:attribute name="id">ED-PREC-gen-prec-block-operative-part-N125M0rTzE</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>the introduction to the operative part should begin the [body] of the document, preceded by only the [mini-summary]. [ID: ED-PREC-gen-prec-block-operative-part-N125M0rTzE]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:block[preceding-sibling::lnb-prec:block[@class = 'operative-part'][not(@alt-key = current()/@alt-key)]]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:block[preceding-sibling::lnb-prec:block[@class = 'operative-part'][not(@alt-key = current()/@alt-key)]]">
            <xsl:attribute name="id">ED-PREC-gen-prec-block-operative-part-1SC83NFbSd</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>this document already has an introduction to the operative part. If another might be appropriate, it must be marked-up as an alternative. [ID: ED-PREC-gen-prec-block-operative-part-1SC83NFbSd]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M52"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M52"/>
   <xsl:template match="@*|node()" priority="-2" mode="M52">
      <xsl:apply-templates select="*" mode="M52"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-block-testimonium-fatal-->


	  <!--RULE ED-PREC-gen-prec-block-testimonium-4cf5c328-faf3-462e-96b9-70f7cf1a744a-fatal-->
   <xsl:template match="lnb-prec:block[@class = 'testimonium']"
                 priority="1000"
                 mode="M53">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:block[@class = 'testimonium']"
                       id="ED-PREC-gen-prec-block-testimonium-4cf5c328-faf3-462e-96b9-70f7cf1a744a-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:block[preceding-sibling::lnb-prec:block[@class = 'testimonium'][not(@alt-key = current()/@alt-key)]]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:block[preceding-sibling::lnb-prec:block[@class = 'testimonium'][not(@alt-key = current()/@alt-key)]]">
            <xsl:attribute name="id">ED-PREC-gen-prec-block-testimonium-4VFQFBpbVZ</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>this document already has a testimonium. If another might be appropriate, it must be marked-up as an alternative. [ID: ED-PREC-gen-prec-block-testimonium-4VFQFBpbVZ]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M53"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M53"/>
   <xsl:template match="@*|node()" priority="-2" mode="M53">
      <xsl:apply-templates select="*" mode="M53"/>
   </xsl:template>

   <!--PATTERN ED-PREC-optional-body-fatalOptional Body-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Optional Body</svrl:text>

	  <!--RULE ED-PREC-optional-body-e4955b3e-f4ab-4b15-b24c-22179b14e78e-fatal-->
   <xsl:template match="lnb-prec:precedent/lnb-prec-cp:front"
                 priority="1000"
                 mode="M54">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:precedent/lnb-prec-cp:front"
                       id="ED-PREC-optional-body-e4955b3e-f4ab-4b15-b24c-22179b14e78e-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="not(following-sibling::lnb-prec:body) and not(following-sibling::lnb-prec:attachments) and not(following-sibling::lnb-prec:precedent-front)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="not(following-sibling::lnb-prec:body) and not(following-sibling::lnb-prec:attachments) and not(following-sibling::lnb-prec:precedent-front)">
            <xsl:attribute name="id">ED-PREC-optional-body-2EQI6NQ</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>There must be either a precedent-top, body or attachment element present. [ID: ED-PREC-optional-body-2EQI6NQ]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M54"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M54"/>
   <xsl:template match="@*|node()" priority="-2" mode="M54">
      <xsl:apply-templates select="*" mode="M54"/>
   </xsl:template>

   <!--PATTERN ED-PREC- -litigation-party-group-fatal-->


	  <!--RULE ED-PREC-precedent-litigation-party-group-922a807c-5cab-49cf-a666-b834cb538885-fatal-->
   <xsl:template match="lnb-prec:title[parent::lnb-prec:party-group/@class = 'litigation']"
                 priority="1000"
                 mode="M55">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:title[parent::lnb-prec:party-group/@class = 'litigation']"
                       id="ED-PREC-precedent-litigation-party-group-922a807c-5cab-49cf-a666-b834cb538885-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:title[count(ancestor::lnb-prec:party-group) = 1]/descendant::lnb-prec:party">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:title[count(ancestor::lnb-prec:party-group) = 1]/descendant::lnb-prec:party">
            <xsl:attribute name="id">ED-PREC-litigation-party-group-E08844uaGE</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>Please convert this title to a paragraph. [ID: ED-PREC-litigation-party-group-E08844uaGE]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M55"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M55"/>
   <xsl:template match="@*|node()" priority="-2" mode="M55">
      <xsl:apply-templates select="*" mode="M55"/>
   </xsl:template>

   <!--PATTERN ED-PREC-litigation-party-group-levels-fatal-->


	  <!--RULE ED-PREC-litigation-party-group-levels-09295730-7a16-4c4b-a252-867f74429b46-fatal-->
   <xsl:template match="lnb-prec:party-group[count(ancestor::lnb-prec:party-group[@class = 'litigation']) = 1]"
                 priority="1001"
                 mode="M56">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:party-group[count(ancestor::lnb-prec:party-group[@class = 'litigation']) = 1]"
                       id="ED-PREC-litigation-party-group-levels-09295730-7a16-4c4b-a252-867f74429b46-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:party-group[@class = 'litigation']">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:party-group[@class = 'litigation']">
            <xsl:attribute name="id">ED-PREC-litigation-party-group-levels-1BBV624jFd</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>Nested [party-group] elements must not have @class='litigation'. Only the level-1 [party-group] element may be set to @class='litigation'. [ID: ED-PREC-litigation-party-group-levels-1BBV624jFd]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:party-group[preceding-sibling::lnb-prec:party-group]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:party-group[preceding-sibling::lnb-prec:party-group]">
            <xsl:attribute name="id">ED-PREC-litigation-party-group-levels-1UIQ9HyKWg</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>Unexpected party group. A level-1 litigation [party-item] may contain only one [party-group]. Each group of parties should be nested within a new level-1 [party-item] element. [ID: ED-PREC-litigation-party-group-levels-1UIQ9HyKWg]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M56"/>
   </xsl:template>

	  <!--RULE ED-PREC-litigation-party-group-levels-a716bc84-953b-43e8-b07b-94dfd4dff9ee-fatal-->
   <xsl:template match="lnb-prec:party-group[count(ancestor::lnb-prec:party-group) &gt; 1]"
                 priority="1000"
                 mode="M56">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:party-group[count(ancestor::lnb-prec:party-group) &gt; 1]"
                       id="ED-PREC-litigation-party-group-levels-a716bc84-953b-43e8-b07b-94dfd4dff9ee-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:party-group">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:party-group">
            <xsl:attribute name="id">ED-PREC-litigation-party-group-levels-QV4S3STdZA</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>Level-<xsl:text/>
               <xsl:value-of select="count(ancestor-or-self::lnb-prec:party-group)"/>
               <xsl:text/>party-group. Litigation party-groups may currently only be nested up to two levels deep (inclusive). Please contact Content Architecture if you require additional levels (LNG-UKPrecedentsContentArchitecture@ReedElsevier.com). [ID: ED-PREC-litigation-party-group-levels-QV4S3STdZA]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M56"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M56"/>
   <xsl:template match="@*|node()" priority="-2" mode="M56">
      <xsl:apply-templates select="*" mode="M56"/>
   </xsl:template>

   <!--PATTERN ED-PREC-litigation-clause-group-prayer-fatal-->


	  <!--RULE ED-PREC-litigation-clause-group-prayer-ef2500f2-52a9-4fb8-884a-f3a67c3901fe-fatal-->
   <xsl:template match="*[@class = 'prayer']" priority="1000" mode="M57">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="*[@class = 'prayer']"
                       id="ED-PREC-litigation-clause-group-prayer-ef2500f2-52a9-4fb8-884a-f3a67c3901fe-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="not(self::lnb-prec:clause-group)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="not(self::lnb-prec:clause-group)">
            <xsl:attribute name="id">ED-PREC-litigation-clause-group-prayer-1PUCBAKFHm</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>This<xsl:text/>
               <xsl:value-of select="name(.)"/>
               <xsl:text/>has been marked up as the Prayer in error. Attribute @class='prayer' must only be used on a [clause-group]. [ID: ED-PREC-litigation-clause-group-prayer-1PUCBAKFHm]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M57"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M57"/>
   <xsl:template match="@*|node()" priority="-2" mode="M57">
      <xsl:apply-templates select="*" mode="M57"/>
   </xsl:template>

   <!--PATTERN ED-PREC-litigation-clause-group-prayer-levels-fatal-->


	  <!--RULE ED-PREC-litigation-clause-group-prayer-levels-2448b327-fb84-447d-9338-cc37f14a6693-fatal-->
   <xsl:template match="lnb-prec:clause-group[@class = 'prayer']"
                 priority="1002"
                 mode="M58">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group[@class = 'prayer']"
                       id="ED-PREC-litigation-clause-group-prayer-levels-2448b327-fb84-447d-9338-cc37f14a6693-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="self::lnb-prec:clause-group[@number-type = 'number']"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="self::lnb-prec:clause-group[@number-type = 'number']">
               <xsl:attribute name="id">ED-PREC-litigation-clause-group-prayer-levels-1QO5V9FsxW</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>Wrong number type. The value of the @number-type attribute on a level-1 prayer [clause-group] is expected to be 'number'. [ID: ED-PREC-litigation-clause-group-prayer-levels-1QO5V9FsxW]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M58"/>
   </xsl:template>

	  <!--RULE ED-PREC-litigation-clause-group-prayer-levels-34f6012d-d8c6-4d94-9ca4-64ed4ab43089-fatal-->
   <xsl:template match="lnb-prec:clause-group[@class = 'prayer']/lnb-prec:clause/lnb-prec:clause-group"
                 priority="1001"
                 mode="M58">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group[@class = 'prayer']/lnb-prec:clause/lnb-prec:clause-group"
                       id="ED-PREC-litigation-clause-group-prayer-levels-34f6012d-d8c6-4d94-9ca4-64ed4ab43089-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="self::lnb-prec:clause-group[@number-type = 'loweralpha']"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="self::lnb-prec:clause-group[@number-type = 'loweralpha']">
               <xsl:attribute name="id">ED-PREC-litigation-clause-group-prayer-levels-1P1PE5Bll9</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>Wrong number type. The value of the @number-type attribute on a level-2 prayer [clause-group] is expected to be 'loweralpha'. [ID: ED-PREC-litigation-clause-group-prayer-levels-1P1PE5Bll9]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M58"/>
   </xsl:template>

	  <!--RULE ED-PREC-litigation-clause-group-prayer-levels-8e37d0a7-4e82-421c-bb29-e0b9b31e55fe-fatal-->
   <xsl:template match="lnb-prec:clause-group[ancestor::lnb-prec:clause-group/@class = 'prayer']"
                 priority="1000"
                 mode="M58">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group[ancestor::lnb-prec:clause-group/@class = 'prayer']"
                       id="ED-PREC-litigation-clause-group-prayer-levels-8e37d0a7-4e82-421c-bb29-e0b9b31e55fe-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:clause-group[count(ancestor::lnb-prec:clause-group) &gt; 1]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:clause-group[count(ancestor::lnb-prec:clause-group) &gt; 1]">
            <xsl:attribute name="id">ED-PREC-litigation-clause-group-prayer-levels-1PMFKOIGTO</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>Level-<xsl:text/>
               <xsl:value-of select="count(ancestor-or-self::lnb-prec:clause-group)"/>
               <xsl:text/>detected. Prayer clauses may only be nested up to two levels deep (inclusive). [ID: ED-PREC-litigation-clause-group-prayer-levels-1PMFKOIGTO]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M58"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M58"/>
   <xsl:template match="@*|node()" priority="-2" mode="M58">
      <xsl:apply-templates select="*" mode="M58"/>
   </xsl:template>

   <!--PATTERN ED-PREC-litigation-statement-of-truth-fatal-->


	  <!--RULE ED-PREC-litigation-statement-of-truth-ed4cbf9b-96c4-4cc2-8555-f68d385b21a3-fatal-->
   <xsl:template match="lnb-prec:party-signature[@class = 'statement-of-truth']/lnb-prec:title"
                 priority="1001"
                 mode="M59">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:party-signature[@class = 'statement-of-truth']/lnb-prec:title"
                       id="ED-PREC-litigation-statement-of-truth-ed4cbf9b-96c4-4cc2-8555-f68d385b21a3-fatal"/>

		    <!--ASSERT fatal-->
      <xsl:choose>
         <xsl:when test="lnb-prec:text[. = 'Statement of Truth']"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="lnb-prec:text[. = 'Statement of Truth']">
               <xsl:attribute name="id">ED-PREC-litigation-statement-of-truth-1VM5DAEVP5</xsl:attribute>
               <xsl:attribute name="role">fatal</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX REQUIRED** <xsl:text/>Unexpected title value. Expected "Statement of Truth" but is "<xsl:text/>
                  <xsl:value-of select="lnb-prec:text"/>
                  <xsl:text/>". Please change this title to "Statement of Truth". [ID: ED-PREC-litigation-statement-of-truth-1VM5DAEVP5]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M59"/>
   </xsl:template>

	  <!--RULE ED-PREC-litigation-statement-of-truth-85ef6a6b-2be0-47c2-932c-96cbfcec35c4-fatal-->
   <xsl:template match="lnb-prec:party-signature" priority="1000" mode="M59">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:party-signature"
                       id="ED-PREC-litigation-statement-of-truth-85ef6a6b-2be0-47c2-932c-96cbfcec35c4-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:party-signature[not(@class = 'statement-of-truth')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:party-signature[not(@class = 'statement-of-truth')]">
            <xsl:attribute name="id">ED-PREC-litigation-statement-of-truth-R2TPMS25OK</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>[party-signature] must only be used to represent a Statement of Truth. Please ensure the @class attribute is set to 'statement-of-truth'. If this isn't intended to be a Statement of Truth, please contact Content Architecture with this exception (LNG-UKPrecedentsContentArchitecture@ReedElsevier.com). [ID: ED-PREC-litigation-statement-of-truth-R2TPMS25OK]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M59"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M59"/>
   <xsl:template match="@*|node()" priority="-2" mode="M59">
      <xsl:apply-templates select="*" mode="M59"/>
   </xsl:template>

   <!--PATTERN ED-PREC-whitespace-fatalUse of whitespace (manual padding)-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Use of whitespace (manual padding)</svrl:text>

	  <!--RULE ED-PREC-whitespace-c71d9bd7-abca-4a2a-ad50-aab3ca078f45-fatal-->
   <xsl:template match="lnb-prec:block" priority="1001" mode="M60">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:block"
                       id="ED-PREC-whitespace-c71d9bd7-abca-4a2a-ad50-aab3ca078f45-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:block[normalize-space(.) = '' and not(.//lnb-prec:xref)]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:block[normalize-space(.) = '' and not(.//lnb-prec:xref)]">
            <xsl:attribute name="id">ED-PREC-whitespace-HMGGIHjCv5</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[block] element is empty<xsl:text/>. Add content or remove element - manual padding to create whitespace should also be avoided. [ID: ED-PREC-whitespace-HMGGIHjCv5]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M60"/>
   </xsl:template>

	  <!--RULE ED-PREC-whitespace-dfc49226-0e2f-450a-ad0e-8fb867825c0a-fatal-->
   <xsl:template match="*" priority="1000" mode="M60">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="*"
                       id="ED-PREC-whitespace-dfc49226-0e2f-450a-ad0e-8fb867825c0a-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::*[not(self::lnb-prec:entry)][not(*) and not(@*)][normalize-space(.) = '']">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::*[not(self::lnb-prec:entry)][not(*) and not(@*)][normalize-space(.) = '']">
            <xsl:attribute name="id">ED-PREC-whitespace-64I38OrJZB</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>Element is empty<xsl:text/>. Add content or remove<xsl:text/>
               <xsl:value-of select="name(.)"/>
               <xsl:text/>element - manual padding to create whitespace should also be avoided. [ID: ED-PREC-whitespace-64I38OrJZB]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M60"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M60"/>
   <xsl:template match="@*|node()" priority="-2" mode="M60">
      <xsl:apply-templates select="*" mode="M60"/>
   </xsl:template>

   <!--PATTERN ED-PREC-deprecated-elements-fatalDeprecated elements-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Deprecated elements</svrl:text>

	  <!--RULE ED-PREC-deprecated-elements-1714236a-b024-4d32-9ec3-021e516a1588-fatal-->
   <xsl:template match="lnb-prec:address" priority="1006" mode="M61">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:address"
                       id="ED-PREC-deprecated-elements-1714236a-b024-4d32-9ec3-021e516a1588-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:address">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="self::lnb-prec:address">
            <xsl:attribute name="id">ED-PREC-deprecated-elements-10NBHUVRa2</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[address] element has been deprecated<xsl:text/>and should no longer be used. Please update this mark-up. [ID: ED-PREC-deprecated-elements-10NBHUVRa2]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M61"/>
   </xsl:template>

	  <!--RULE ED-PREC-deprecated-elements-b252dad9-b352-456a-8d35-98b2f4b7a73c-fatal-->
   <xsl:template match="lnb-prec:note" priority="1005" mode="M61">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:note"
                       id="ED-PREC-deprecated-elements-b252dad9-b352-456a-8d35-98b2f4b7a73c-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:note">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="self::lnb-prec:note">
            <xsl:attribute name="id">ED-PREC-deprecated-elements-1IMBC4EUvD</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[note] element has been deprecated<xsl:text/>and should no longer be used. Please update this mark-up. [ID: ED-PREC-deprecated-elements-1IMBC4EUvD]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M61"/>
   </xsl:template>

	  <!--RULE ED-PREC-deprecated-elements-84482362-172c-45c5-be57-d4ac8f4a3b4d-fatal-->
   <xsl:template match="lnb-prec:note-in-line" priority="1004" mode="M61">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:note-in-line"
                       id="ED-PREC-deprecated-elements-84482362-172c-45c5-be57-d4ac8f4a3b4d-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:note-in-line">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:note-in-line">
            <xsl:attribute name="id">ED-PREC-deprecated-elements-1IIVPVEaSC</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[note-in-line] element has been deprecated<xsl:text/>and should no longer be used. Please update this mark-up. [ID: ED-PREC-deprecated-elements-1IIVPVEaSC]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M61"/>
   </xsl:template>

	  <!--RULE ED-PREC-deprecated-elements-a3e97222-bfa5-4a5f-8532-198d994ccffc-fatal-->
   <xsl:template match="lnb-prec:name" priority="1003" mode="M61">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:name"
                       id="ED-PREC-deprecated-elements-a3e97222-bfa5-4a5f-8532-198d994ccffc-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:name">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="self::lnb-prec:name">
            <xsl:attribute name="id">ED-PREC-deprecated-elements-1E4I5V2GpP</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[name] element has been deprecated<xsl:text/>and should no longer be used. Please update this mark-up. [ID: ED-PREC-deprecated-elements-1E4I5V2GpP]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M61"/>
   </xsl:template>

	  <!--RULE ED-PREC-deprecated-elements-222be168-3589-4af9-9c3c-aa96106c7ff4-fatal-->
   <xsl:template match="lnb-prec:person-record" priority="1002" mode="M61">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:person-record"
                       id="ED-PREC-deprecated-elements-222be168-3589-4af9-9c3c-aa96106c7ff4-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:person-record">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:person-record">
            <xsl:attribute name="id">ED-PREC-deprecated-elements-2DHDEGuO6s</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[person-record] element has been deprecated<xsl:text/>and should no longer be used. Please update this mark-up. [ID: ED-PREC-deprecated-elements-2DHDEGuO6s]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M61"/>
   </xsl:template>

	  <!--RULE ED-PREC-deprecated-elements-72511cab-30ee-4331-8df3-280385291721-fatal-->
   <xsl:template match="lnb-prec:strike" priority="1001" mode="M61">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:strike"
                       id="ED-PREC-deprecated-elements-72511cab-30ee-4331-8df3-280385291721-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:strike">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="self::lnb-prec:strike">
            <xsl:attribute name="id">ED-PREC-deprecated-elements-R8OJ0DaT1J</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[strike] element has been deprecated<xsl:text/>and should no longer be used. Please update this mark-up. [ID: ED-PREC-deprecated-elements-R8OJ0DaT1J]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M61"/>
   </xsl:template>

	  <!--RULE ED-PREC-deprecated-elements-b093947e-92d7-44b2-b57f-064769ab6e37-fatal-->
   <xsl:template match="lnb-prec:back" priority="1000" mode="M61">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:back"
                       id="ED-PREC-deprecated-elements-b093947e-92d7-44b2-b57f-064769ab6e37-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="self::lnb-prec:back">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="self::lnb-prec:back">
            <xsl:attribute name="id">ED-PREC-deprecated-elements-16ESNN0P1T</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>
               <xsl:text/>[back] element has been deprecated<xsl:text/>and should no longer be used. Please remove this mark-up unless it's required in order to conform to a third-party specification. [ID: ED-PREC-deprecated-elements-16ESNN0P1T]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M61"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M61"/>
   <xsl:template match="@*|node()" priority="-2" mode="M61">
      <xsl:apply-templates select="*" mode="M61"/>
   </xsl:template>

   <!--PATTERN ED-PREC-precedent-classification-fatal-->


	  <!--RULE ED-PREC-precedent-classification-no-precedent-type-fatal-->
   <xsl:template match="/*[$precedent-type = '']" priority="1000" mode="M62">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="/*[$precedent-type = '']"
                       id="ED-PREC-precedent-classification-no-precedent-type-fatal"/>

		    <!--REPORT fatal-->
      <xsl:if test="true()">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="true()">
            <xsl:attribute name="id">ED-PREC-precedent-classification-no-precedent-type-1</xsl:attribute>
            <xsl:attribute name="role">fatal</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX REQUIRED** <xsl:text/>This Precedent is not classified. Please use ECHO to classify this precedent immediately. [ID: ED-PREC-precedent-classification-no-precedent-type-1]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M62"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M62"/>
   <xsl:template match="@*|node()" priority="-2" mode="M62">
      <xsl:apply-templates select="*" mode="M62"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-cover-page-errorCover page-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Cover page</svrl:text>

	  <!--RULE ED-PREC-gen-prec-cover-page-0770c415-2317-4ed2-aad0-1cdbcdc1d644-error-->
   <xsl:template match="lnb-prec-cp:front" priority="1000" mode="M63">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec-cp:front"
                       id="ED-PREC-gen-prec-cover-page-0770c415-2317-4ed2-aad0-1cdbcdc1d644-error"/>

		    <!--REPORT error-->
      <xsl:if test="lnb-prec:list">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="lnb-prec:list">
            <xsl:attribute name="id">ED-PREC-gen-prec-cover-page-68Q6F4cRtV</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>
               <xsl:text/>List is used in cover page<xsl:text/>. Lists are not valid cover page content. [ID: ED-PREC-gen-prec-cover-page-68Q6F4cRtV]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M63"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M63"/>
   <xsl:template match="@*|node()" priority="-2" mode="M63">
      <xsl:apply-templates select="*" mode="M63"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-related-content-pod-errorRelated Content Pod-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Related Content Pod</svrl:text>

	  <!--RULE ED-PREC-gen-prec-related-content-pod-ac9c2c85-bd54-40ad-b487-b02c8f84e577-error-->
   <xsl:template match="lnb-prec:related-content" priority="1000" mode="M64">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:related-content"
                       id="ED-PREC-gen-prec-related-content-pod-ac9c2c85-bd54-40ad-b487-b02c8f84e577-error"/>

		    <!--REPORT error-->
      <xsl:if test="self::lnb-prec:related-content[@class='recommended-by' and count(lnb-prec:object[@type='image'])!=1]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:related-content[@class='recommended-by' and count(lnb-prec:object[@type='image'])!=1]">
            <xsl:attribute name="id">ED-PREC-gen-prec-related-content-pod-HBTFPKZjSJ</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>
               <xsl:text/>image is missing<xsl:text/>. The 'recommended by' section must contain an image of the lawyer recommending, followed by the recommendations. [ID: ED-PREC-gen-prec-related-content-pod-HBTFPKZjSJ]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M64"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M64"/>
   <xsl:template match="@*|node()" priority="-2" mode="M64">
      <xsl:apply-templates select="*" mode="M64"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-mini-summary-errorMini-summary-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Mini-summary</svrl:text>

	  <!--RULE ED-PREC-gen-prec-mini-summary-f41d9f7a-2706-445f-909c-563186fd9975-error-->
   <xsl:template match="lnb-prec:mini-summary" priority="1000" mode="M65">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:mini-summary"
                       id="ED-PREC-gen-prec-mini-summary-f41d9f7a-2706-445f-909c-563186fd9975-error"/>

		    <!--REPORT error-->
      <xsl:if test="self::lnb-prec:mini-summary[string-length(.) &gt; 1000]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:mini-summary[string-length(.) &gt; 1000]">
            <xsl:attribute name="id">ED-PREC-gen-prec-mini-summary-D2GE32IZaP</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>
               <xsl:text/>the mini-summary is more than 1000 characters including spaces<xsl:text/>. Consider re-writing the mini-summary to fit within this limit. [ID: ED-PREC-gen-prec-mini-summary-D2GE32IZaP]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M65"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M65"/>
   <xsl:template match="@*|node()" priority="-2" mode="M65">
      <xsl:apply-templates select="*" mode="M65"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-clause-group-std-levels-error-->


	  <!--RULE ED-PREC-gen-prec-clause-group-std-levels-ea0b8957-9083-49e9-b829-ae7523b759cc-error-->
   <xsl:template match="lnb-prec:clause-group" priority="1000" mode="M66">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group"
                       id="ED-PREC-gen-prec-clause-group-std-levels-ea0b8957-9083-49e9-b829-ae7523b759cc-error"/>

		    <!--REPORT error-->
      <xsl:if test="self::lnb-prec:clause-group[count(ancestor-or-self::lnb-prec:clause-group) &gt; 6]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:clause-group[count(ancestor-or-self::lnb-prec:clause-group) &gt; 6]">
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-std-levels-L161G6SQa8</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>
               <xsl:text/>clauses may only be nested up to six levels deep (inclusive)<xsl:text/>. Level-<xsl:text/>
               <xsl:value-of select="count(ancestor-or-self::lnb-prec:clause-group)"/>
               <xsl:text/>detected. [ID: ED-PREC-gen-prec-clause-group-std-levels-L161G6SQa8]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M66"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M66"/>
   <xsl:template match="@*|node()" priority="-2" mode="M66">
      <xsl:apply-templates select="*" mode="M66"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-clause-error-->


	  <!--RULE ED-PREC-gen-prec-clause-8dc14495-b59b-494e-8967-4ff574b0461a-error-->
   <xsl:template match="lnb-prec:clause | lnb-prec:party-item"
                 priority="1000"
                 mode="M67">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause | lnb-prec:party-item"
                       id="ED-PREC-gen-prec-clause-8dc14495-b59b-494e-8967-4ff574b0461a-error"/>

		    <!--REPORT error-->
      <xsl:if test="@stop-contents">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@stop-contents">
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-6VKD3PPDsj</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>
               <xsl:text/>[clause] has a @stop-contents attribute<xsl:text/>. This will be ignored. Please delete it. [ID: ED-PREC-gen-prec-clause-6VKD3PPDsj]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M67"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M67"/>
   <xsl:template match="@*|node()" priority="-2" mode="M67">
      <xsl:apply-templates select="*" mode="M67"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-clause-group-pi-error-->


	  <!--RULE ED-PREC-gen-prec-clause-group-pi-a0163d02-93ed-490b-8719-8fd758051b51-error-->
   <xsl:template match="*[processing-instruction()[name() = 'yourstyle']]"
                 priority="1000"
                 mode="M68">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="*[processing-instruction()[name() = 'yourstyle']]"
                       id="ED-PREC-gen-prec-clause-group-pi-a0163d02-93ed-490b-8719-8fd758051b51-error"/>

		    <!--ASSERT error-->
      <xsl:choose>
         <xsl:when test="self::lnb-prec:clause[count(ancestor::lnb-prec:clause-group) = 2]"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="self::lnb-prec:clause[count(ancestor::lnb-prec:clause-group) = 2]">
               <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-pi-1M7J8BQaXF</xsl:attribute>
               <xsl:attribute name="role">error</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX ADVISED** <xsl:text/>Incorrectly placed [processing-instruction]. A custom title for Laytons in YourStyle must be a child of a level-2 [clause] element. If this [processing-instruction] isn't moved it won't be displayed on the product. [ID: ED-PREC-gen-prec-clause-group-pi-1M7J8BQaXF]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M68"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M68"/>
   <xsl:template match="@*|node()" priority="-2" mode="M68">
      <xsl:apply-templates select="*" mode="M68"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-party-group-error-->


	  <!--RULE ED-PREC-gen-prec-party-group-ae13d467-aea8-40d0-83a2-675692ecac37-error-->
   <xsl:template match="lnb-prec:block[not(ancestor::lnb-prec:inclusion)]"
                 priority="1000"
                 mode="M69">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:block[not(ancestor::lnb-prec:inclusion)]"
                       id="ED-PREC-gen-prec-party-group-ae13d467-aea8-40d0-83a2-675692ecac37-error"/>

		    <!--REPORT error-->
      <xsl:if test="self::lnb-prec:block[ancestor::lnb-prec:precedent-front[not(lnb-prec:party-group/@class='litigation')][starts-with(lower-case(normalize-space(.)),'between')]]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:block[ancestor::lnb-prec:precedent-front[not(lnb-prec:party-group/@class='litigation')][starts-with(lower-case(normalize-space(.)),'between')]]">
            <xsl:attribute name="id">ED-PREC-gen-prec-party-group-1HFUGEQwEM</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>
               <xsl:text/>text begins with the word 'between' but is neither a [title] or within the [party-group]<xsl:text/>. If this text signifies a 'Parties' section it should be the word 'Parties' and also a [title] within a [party-group]. [ID: ED-PREC-gen-prec-party-group-1HFUGEQwEM]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M69"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M69"/>
   <xsl:template match="@*|node()" priority="-2" mode="M69">
      <xsl:apply-templates select="*" mode="M69"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-table-errorTable-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Table</svrl:text>

	  <!--RULE ED-PREC-gen-prec-table-61ad10c8-5b9f-4803-adb0-7b2c4d3de4dd-error-->
   <xsl:template match="lnb-prec:table" priority="1001" mode="M70">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:table"
                       id="ED-PREC-gen-prec-table-61ad10c8-5b9f-4803-adb0-7b2c4d3de4dd-error"/>

		    <!--REPORT error-->
      <xsl:if test="not(descendant::lnb-prec:thead) and              descendant::lnb-prec:tbody/lnb-prec:row[1]/lnb-prec:entry[descendant::lnb-prec:em/@class = 'bf']">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="not(descendant::lnb-prec:thead) and descendant::lnb-prec:tbody/lnb-prec:row[1]/lnb-prec:entry[descendant::lnb-prec:em/@class = 'bf']">
            <xsl:attribute name="id">ED-PREC-gen-prec-table-QVB5U1cW4l</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>
               <xsl:text/>manual bold emphasis within first row of table body<xsl:text/>. This suggests that this row should be converted to a header row. [ID: ED-PREC-gen-prec-table-QVB5U1cW4l]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M70"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-table-d858e088-7916-4999-b656-bf6ec63c8c33-error-->
   <xsl:template match="lnb-prec:table/lnb-prec:thead/lnb-prec:row/lnb-prec:entry"
                 priority="1000"
                 mode="M70">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:table/lnb-prec:thead/lnb-prec:row/lnb-prec:entry"
                       id="ED-PREC-gen-prec-table-d858e088-7916-4999-b656-bf6ec63c8c33-error"/>

		    <!--REPORT error-->
      <xsl:if test="self::lnb-prec:entry[descendant::lnb-prec:em/@class = 'bf']">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:entry[descendant::lnb-prec:em/@class = 'bf']">
            <xsl:attribute name="id">ED-PREC-gen-prec-table-ORL4TObV1q</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>
               <xsl:text/>manual bold emphasis within a header row<xsl:text/>. There should be no local formatting within a table header row, as bold will be implied on output. [ID: ED-PREC-gen-prec-table-ORL4TObV1q]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M70"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M70"/>
   <xsl:template match="@*|node()" priority="-2" mode="M70">
      <xsl:apply-templates select="*" mode="M70"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-field-ins-errorInsert-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Insert</svrl:text>

	  <!--RULE ED-PREC-gen-prec-field-ins-239e8200-a7b0-4fe0-a7c9-6596a5e1eac5-error-->
   <xsl:template match="lnb-prec:field[not(@opt-key) and not(@alt-key)]"
                 priority="1000"
                 mode="M71">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:field[not(@opt-key) and not(@alt-key)]"
                       id="ED-PREC-gen-prec-field-ins-239e8200-a7b0-4fe0-a7c9-6596a5e1eac5-error"/>

		    <!--REPORT error-->
      <xsl:if test="self::lnb-prec:field[                         (preceding::text()[normalize-space(.) != ''][1]               [substring(normalize-space(.), string-length(normalize-space(.))) = '['])                 or  (following::text()[normalize-space(.) != ''][1][substring(normalize-space(.), 1, 1) = ']'])             ]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:field[ (preceding::text()[normalize-space(.) != ''][1] [substring(normalize-space(.), string-length(normalize-space(.))) = '[']) or (following::text()[normalize-space(.) != ''][1][substring(normalize-space(.), 1, 1) = ']']) ]">
            <xsl:attribute name="id">ED-PREC-gen-prec-field-ins-1OGSOAYYtU</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>
               <xsl:text/>[Insert] element is wrapped in square braces<xsl:text/>. Please remove them for consistency of house style. [ID: ED-PREC-gen-prec-field-ins-1OGSOAYYtU]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT error-->
      <xsl:if test=".=('number') and not(@type='number')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test=".=('number') and not(@type='number')">
            <xsl:attribute name="id">ED-PREC-gen-prec-fillable-field-ea02c2d4</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>[Fillable Field] element contains the word "number" but does not have type attribute value of number. Please review. [ID: ED-PREC-gen-prec-fillable-field-ea02c2d4]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT error-->
      <xsl:if test=".=('date') and not(@type='date')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test=".=('date') and not(@type='date')">
            <xsl:attribute name="id">ED-PREC-gen-prec-fillable-field-8b5b0ae3</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>[Fillable Field] element contains the word "date" but does not have type attribute value of date. Please review. [ID: ED-PREC-gen-prec-fillable-field-8b5b0ae3]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT error-->
      <xsl:if test=".=('insert name') and not(@type='name')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test=".=('insert name') and not(@type='name')">
            <xsl:attribute name="id">ED-PREC-gen-prec-fillable-field-6596a5a6</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>[Fillable Field] element contains the words "insert name" but does not have type attribute value of name. Please review. [ID: ED-PREC-gen-prec-fillable-field-6596a5a6]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT error-->
      <xsl:if test=".=('name') and not(@type='name')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test=".=('name') and not(@type='name')">
            <xsl:attribute name="id">ED-PREC-gen-prec-fillable-field-c1ffa2df</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>[Fillable Field] element contains the word "name" but does not have type attribute value of name. Please review. [ID: ED-PREC-gen-prec-fillable-field-c1ffa2df]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M71"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M71"/>
   <xsl:template match="@*|node()" priority="-2" mode="M71">
      <xsl:apply-templates select="*" mode="M71"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-punctuation-errorPunctuation-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Punctuation</svrl:text>

	  <!--RULE ED-PREC-gen-prec-punctuation-cf75138b-7224-417b-bbe9-a5c94bd775d2-error-->
   <xsl:template match="lnb-prec:text" priority="1000" mode="M72">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:text"
                       id="ED-PREC-gen-prec-punctuation-cf75138b-7224-417b-bbe9-a5c94bd775d2-error"/>

		    <!--REPORT error-->
      <xsl:if test="contains(.,'  ') and not(self::lnb-prec:text//lnb-prec:xref)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="contains(.,' ') and not(self::lnb-prec:text//lnb-prec:xref)">
            <xsl:attribute name="id">ED-PREC-gen-prec-punctuation-1Q3DJAKWyb</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>
               <xsl:text/>Text contains double spaces<xsl:text/>. Manual padding to create whitespace should be avoided. [ID: ED-PREC-gen-prec-punctuation-1Q3DJAKWyb]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT error-->
      <xsl:if test="(contains(.,' .') and not(self::lnb-prec:text//lnb-prec:xref)) and not($is-third-party and contains(.,' ..'))">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="(contains(.,' .') and not(self::lnb-prec:text//lnb-prec:xref)) and not($is-third-party and contains(.,' ..'))">
            <xsl:attribute name="id">ED-PREC-gen-prec-punctuation-175OGJBlV0</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>
               <xsl:text/>Text contains a full stop preceded by a space<xsl:text/>. this should be avoided. [ID: ED-PREC-gen-prec-punctuation-175OGJBlV0]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT error-->
      <xsl:if test="contains(.,' ,') and not(self::lnb-prec:text//lnb-prec:xref)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="contains(.,' ,') and not(self::lnb-prec:text//lnb-prec:xref)">
            <xsl:attribute name="id">ED-PREC-gen-prec-punctuation-5VE5JBoQdz</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>
               <xsl:text/>Text contains a comma preceded by a space<xsl:text/>. this should be avoided. [ID: ED-PREC-gen-prec-punctuation-5VE5JBoQdz]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT error-->
      <xsl:if test="contains(.,' :') and not(self::lnb-prec:text//lnb-prec:xref)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="contains(.,' :') and not(self::lnb-prec:text//lnb-prec:xref)">
            <xsl:attribute name="id">ED-PREC-gen-prec-punctuation-1T1LOF2Pqb</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>
               <xsl:text/>[text] contains a colon preceded by a space<xsl:text/>. this should be avoided. [ID: ED-PREC-gen-prec-punctuation-1T1LOF2Pqb]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT error-->
      <xsl:if test="contains(.,' ;') and not(self::lnb-prec:text//lnb-prec:xref)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="contains(.,' ;') and not(self::lnb-prec:text//lnb-prec:xref)">
            <xsl:attribute name="id">ED-PREC-gen-prec-punctuation-S0BH3AfL1g</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>
               <xsl:text/>[text] contains a semi colon preceded by a space<xsl:text/>. this should be avoided. [ID: ED-PREC-gen-prec-punctuation-S0BH3AfL1g]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M72"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M72"/>
   <xsl:template match="@*|node()" priority="-2" mode="M72">
      <xsl:apply-templates select="*" mode="M72"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-inclusion-errorInclusion-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Inclusion</svrl:text>

	  <!--RULE ED-PREC-gen-prec-inclusion-list-1-77ab18a1-aef1-4700-8f25-76fcabffc0fd-error-->
   <xsl:template match="lnb-prec:note-listitem[not(ancestor::lnb-prec:note-listitem)]"
                 priority="1001"
                 mode="M73">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:note-listitem[not(ancestor::lnb-prec:note-listitem)]"
                       id="ED-PREC-gen-prec-inclusion-list-1-77ab18a1-aef1-4700-8f25-76fcabffc0fd-error"/>

		    <!--REPORT error-->
      <xsl:if test="descendant::lnb-prec:text[not(count(ancestor::lnb-prec:note-listitem) &gt; 1)]/text()[1][matches(.,'^\([a-z|A-Z|1-9]+\).*')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="descendant::lnb-prec:text[not(count(ancestor::lnb-prec:note-listitem) &gt; 1)]/text()[1][matches(.,'^\([a-z|A-Z|1-9]+\).*')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-inclusion-list-1-14G087BWUM</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>Note text starts with bracketed numbers or characters, please remove as these are not required as numbering is automatic. [ID: ED-PREC-gen-prec-inclusion-list-1-14G087BWUM]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT error-->
      <xsl:if test="descendant::lnb-prec:text[not(count(ancestor::lnb-prec:note-listitem) &gt; 1)]/text()[1][matches(.,'^[a-z|A-Z|1-9]+\..*')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="descendant::lnb-prec:text[not(count(ancestor::lnb-prec:note-listitem) &gt; 1)]/text()[1][matches(.,'^[a-z|A-Z|1-9]+\..*')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-inclusion-list-1-63G097BXUG</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>Note text starts with numbers or characters, please remove as these are not required as numbering is automatic. [ID: ED-PREC-gen-prec-inclusion-list-1-63G097BXUG]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M73"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-inclusion-list-2-ef600a50-69c5-4b19-a101-b820d0428588-error-->
   <xsl:template match="lnb-prec:note-listitem[ancestor::lnb-prec:note-listitem]"
                 priority="1000"
                 mode="M73">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:note-listitem[ancestor::lnb-prec:note-listitem]"
                       id="ED-PREC-gen-prec-inclusion-list-2-ef600a50-69c5-4b19-a101-b820d0428588-error"/>

		    <!--REPORT error-->
      <xsl:if test="descendant::lnb-prec:text/text()[1][matches(.,'^\([a-z|A-Z|1-9]+\).*')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="descendant::lnb-prec:text/text()[1][matches(.,'^\([a-z|A-Z|1-9]+\).*')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-inclusion-list-2-15F087AWUZ</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>Note text starts with bracketed numbers or characters, please remove as these are not required as numbering is automatic. [ID: ED-PREC-gen-prec-inclusion-list-2-15F087AWUZ]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT error-->
      <xsl:if test="descendant::lnb-prec:text/text()[1][matches(.,'^[a-z|A-Z|1-9]+\..*')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="descendant::lnb-prec:text/text()[1][matches(.,'^[a-z|A-Z|1-9]+\..*')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-inclusion-list-2-64G187BHUG</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>Note text starts with numbers or characters, please remove as these are not required as numbering is automatic. [ID: ED-PREC-gen-prec-inclusion-list-2-64G187BHUG]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M73"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M73"/>
   <xsl:template match="@*|node()" priority="-2" mode="M73">
      <xsl:apply-templates select="*" mode="M73"/>
   </xsl:template>

   <!--PATTERN ED-PREC-2015-april-transition-errorReport deprecated markup and advise on a new markup-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Report deprecated markup and advise on a new markup</svrl:text>

	  <!--RULE ED-PREC-2015-april-transition-object-error-->
   <xsl:template match="lnb-prec:object" priority="1000" mode="M74">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:object"
                       id="ED-PREC-2015-april-transition-object-error"/>

		    <!--ASSERT error-->
      <xsl:choose>
         <xsl:when test="@server"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@server">
               <xsl:attribute name="id">ED-PREC-2015-april-transition-object-server</xsl:attribute>
               <xsl:attribute name="role">error</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX ADVISED** <xsl:text/>@server attribute is missing. Please add it. [ID: ED-PREC-2015-april-transition-object-server]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>

		    <!--ASSERT error-->
      <xsl:choose>
         <xsl:when test="@mode"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@mode">
               <xsl:attribute name="id">ED-PREC-2015-april-transition-object-mode</xsl:attribute>
               <xsl:attribute name="role">error</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX ADVISED** <xsl:text/>@mode attribute is missing. Please add it. [ID: ED-PREC-2015-april-transition-object-mode]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>

		    <!--REPORT error-->
      <xsl:if test="@type = 'opt'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@type = 'opt'">
            <xsl:attribute name="id">ED-PREC-2015-april-transition-object-type-opt</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>@type attribute is deprecated. Please remove it, copy value from @alt-key attribute to @opt-key attribute and then remove @alt-key attribute. [ID: ED-PREC-2015-april-transition-object-type-opt]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M74"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M74"/>
   <xsl:template match="@*|node()" priority="-2" mode="M74">
      <xsl:apply-templates select="*" mode="M74"/>
   </xsl:template>

   <!--PATTERN ED-PREC- -litigation-party-group-error-->


	  <!--RULE ED-PREC-precedent-litigation-party-group-922a807c-5cab-49cf-a666-b834cb538885-error-->
   <xsl:template match="lnb-prec:title[parent::lnb-prec:party-group/@class = 'litigation']"
                 priority="1000"
                 mode="M75">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:title[parent::lnb-prec:party-group/@class = 'litigation']"
                       id="ED-PREC-precedent-litigation-party-group-922a807c-5cab-49cf-a666-b834cb538885-error"/>

		    <!--REPORT error-->
      <xsl:if test="self::lnb-prec:title[not(parent::lnb-prec:inclusion)]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:title[not(parent::lnb-prec:inclusion)]">
            <xsl:attribute name="id">ED-PREC-litigation-party-group-1T0OEIFefW</xsl:attribute>
            <xsl:attribute name="role">error</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**FIX ADVISED** <xsl:text/>Unexpected title. If this is not a mistake please alert the Content Architecture team to this requirement (LNG-UKPrecedentsContentArchitecture@ReedElsevier.com). [ID: ED-PREC-litigation-party-group-1T0OEIFefW]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M75"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M75"/>
   <xsl:template match="@*|node()" priority="-2" mode="M75">
      <xsl:apply-templates select="*" mode="M75"/>
   </xsl:template>

   <!--PATTERN ED-PREC-alt-titles-error-->


	  <!--RULE ED-PREC-alt-titles-6d12c180-f403-4bdb-b27b-48f5d01fca4f-error-->
   <xsl:template match="lnb-prec:alttitle" priority="1000" mode="M76">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:alttitle"
                       id="ED-PREC-alt-titles-6d12c180-f403-4bdb-b27b-48f5d01fca4f-error"/>

		    <!--ASSERT error-->
      <xsl:choose>
         <xsl:when test="not(child::lnb-prec:text=preceding-sibling::lnb-prec:title/lnb-prec:text)"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="not(child::lnb-prec:text=preceding-sibling::lnb-prec:title/lnb-prec:text)">
               <xsl:attribute name="id">ED-PREC-alt-titles-29ACC0FT1J</xsl:attribute>
               <xsl:attribute name="role">error</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**FIX ADVISED** <xsl:text/>an alternative title must not be the same as the main document title. [ID: ED-PREC-alt-titles-29ACC0FT1J]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M76"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M76"/>
   <xsl:template match="@*|node()" priority="-2" mode="M76">
      <xsl:apply-templates select="*" mode="M76"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-opt-alt-blocks-warningOptional and Alternative Content-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Optional and Alternative Content</svrl:text>

	  <!--RULE ED-PREC-gen-prec-opt-alt-blocks-f265b427-70f2-46a7-b61b-1ef561c82043-warning-->
   <xsl:template match="lnb-prec:text[not(ancestor::lnb-prec:block[@class='pnum'])][not(ancestor::lnb-prec:inclusion)]"
                 priority="1000"
                 mode="M77">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:text[not(ancestor::lnb-prec:block[@class='pnum'])][not(ancestor::lnb-prec:inclusion)]"
                       id="ED-PREC-gen-prec-opt-alt-blocks-f265b427-70f2-46a7-b61b-1ef561c82043-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="starts-with(.,'[') or substring(., string-length(.)) = ']'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="starts-with(.,'[') or substring(., string-length(.)) = ']'">
            <xsl:attribute name="id">ED-PREC-gen-prec-opt-alt-blocks-7M4CHT1eZD</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>possible alternative or optional content<xsl:text/>. An identifier has been used that typically identifies Optional or Alternative content. Please review. [ID: ED-PREC-gen-prec-opt-alt-blocks-7M4CHT1eZD]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="starts-with(.,'OR ') or substring(., (string-length(.) - 2)) = ' OR' or substring(., (string-length(.) - 3)) = ' OR.'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="starts-with(.,'OR ') or substring(., (string-length(.) - 2)) = ' OR' or substring(., (string-length(.) - 3)) = ' OR.'">
            <xsl:attribute name="id">ED-PREC-gen-prec-opt-alt-blocks-NTJIM4vWw0</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>possible alternative content<xsl:text/>. An identifier has been used that typically identifies Alternative content. This could be alternative content which should be marked up as type = 'alt'. [ID: ED-PREC-gen-prec-opt-alt-blocks-NTJIM4vWw0]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M77"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M77"/>
   <xsl:template match="@*|node()" priority="-2" mode="M77">
      <xsl:apply-templates select="*" mode="M77"/>
   </xsl:template>

   <!--PATTERN ED-PREC-grouped-optionals-warningGrouped Optionals-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Grouped Optionals</svrl:text>

	  <!--RULE ED-PREC-grouped-optionals-c6758e0d-bef6-49cf-a725-7ed7943a1869-warning-->
   <xsl:template match="lnb-prec:*" priority="1000" mode="M78">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:*"
                       id="ED-PREC-grouped-optionals-c6758e0d-bef6-49cf-a725-7ed7943a1869-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="(@type='alt') and not(@alt-key)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="(@type='alt') and not(@alt-key)">
            <xsl:attribute name="id">ED-PREC-grouped-optionals-1DPH5MN</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>Missing alt-key attribute where attribute type='alt' exists. [ID: ED-PREC-grouped-optionals-1DPH5MN]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="(@type='alt') and @alt-key">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="(@type='alt') and @alt-key">
            <xsl:attribute name="id">ED-PREC-grouped-optionals-6T4PL9</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>Redundant attribute type='alt'. This is implied by presence of alt-key attribute. [ID: ED-PREC-grouped-optionals-6T4PL9]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="@type='opt'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@type='opt'">
            <xsl:attribute name="id">ED-PREC-grouped-optionals-1M7LMBO</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>Redundant attribute type='opt'. This should be replaced with opt-key attribute. [ID: ED-PREC-grouped-optionals-1M7LMBO]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="(@type='opt') and (@alt-key)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="(@type='opt') and (@alt-key)">
            <xsl:attribute name="id">ED-PREC-grouped-optionals-1G0ORAM</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>Redundant attribute type='opt'. This should be replaced with opt-key attribute. [ID: ED-PREC-grouped-optionals-1G0ORAM]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="@alt-key=''">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@alt-key=''">
            <xsl:attribute name="id">ED-PREC-grouped-optionals-1CR4UTT</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>Attribute alt-key is missing a key value. [ID: ED-PREC-grouped-optionals-1CR4UTT]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M78"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M78"/>
   <xsl:template match="@*|node()" priority="-2" mode="M78">
      <xsl:apply-templates select="*" mode="M78"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-cover-page-warningCover page-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Cover page</svrl:text>

	  <!--RULE ED-PREC-gen-prec-cover-page-0770c415-2317-4ed2-aad0-1cdbcdc1d644-warning-->
   <xsl:template match="lnb-prec-cp:front" priority="1000" mode="M79">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec-cp:front"
                       id="ED-PREC-gen-prec-cover-page-0770c415-2317-4ed2-aad0-1cdbcdc1d644-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="@word-display='yes' and lnb-prec:date[not(lnb-prec:field)]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="@word-display='yes' and lnb-prec:date[not(lnb-prec:field)]">
            <xsl:attribute name="id">ED-PREC-gen-prec-cover-page-1TV5A3DzXl</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>The cover page lacks a prompt for the cover date<xsl:text/>. Consider inserting an [lnb-prec:field] element into the [lnb-prec-cp:front]/[lnb-prec:date] element. [ID: ED-PREC-gen-prec-cover-page-1TV5A3DzXl]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M79"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M79"/>
   <xsl:template match="@*|node()" priority="-2" mode="M79">
      <xsl:apply-templates select="*" mode="M79"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-mini-summary-warningMini-summary-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Mini-summary</svrl:text>

	  <!--RULE ED-PREC-gen-prec-mini-summary-ac3c9ee5-566c-47a1-8037-98ce53e240cc-warning-->
   <xsl:template match="lnb-prec:body" priority="1000" mode="M80">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:body"
                       id="ED-PREC-gen-prec-mini-summary-ac3c9ee5-566c-47a1-8037-98ce53e240cc-warning"/>

		    <!--ASSERT warning-->
      <xsl:choose>
         <xsl:when test="lnb-prec:mini-summary[normalize-space(.) != '']"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="lnb-prec:mini-summary[normalize-space(.) != '']">
               <xsl:attribute name="id">ED-PREC-gen-prec-mini-summary-AQCLI1nTOA</xsl:attribute>
               <xsl:attribute name="role">warning</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**WARNING** <xsl:text/>
                  <xsl:text/>document lacks a mini-summary<xsl:text/>. [ID: ED-PREC-gen-prec-mini-summary-AQCLI1nTOA]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M80"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M80"/>
   <xsl:template match="@*|node()" priority="-2" mode="M80">
      <xsl:apply-templates select="*" mode="M80"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-clause-group-recitals-warning-->


	  <!--RULE ED-PREC-gen-prec-clause-group-recitals-d97bd2ea-008d-4ec5-b0d8-4d80e28fd48f-warning-->
   <xsl:template match="lnb-prec:text" priority="1000" mode="M81">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:text"
                       id="ED-PREC-gen-prec-clause-group-recitals-d97bd2ea-008d-4ec5-b0d8-4d80e28fd48f-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="self::lnb-prec:text[not(ancestor::lnb-prec:inclusion)][not(ancestor::lnb-prec:background)][not(parent::lnb-prec:title/parent::lnb-prec-cp:front)][contains(lower-case(normalize-space(.)), 'recitals')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:text[not(ancestor::lnb-prec:inclusion)][not(ancestor::lnb-prec:background)][not(parent::lnb-prec:title/parent::lnb-prec-cp:front)][contains(lower-case(normalize-space(.)), 'recitals')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-group-recitals-1JLKSPHIgi</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>text begins with word 'recitals' but isn't in [background]. If this text signifies a 'Recitals' section it should be within [background]. [ID: ED-PREC-gen-prec-clause-group-recitals-1JLKSPHIgi]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M81"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M81"/>
   <xsl:template match="@*|node()" priority="-2" mode="M81">
      <xsl:apply-templates select="*" mode="M81"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-clause-std-warning-->


	  <!--RULE ED-PREC-gen-prec-clause-std-421198e3-4f96-4ca1-b3fe-da606a5879b3-warning-->
   <xsl:template match="lnb-prec:clause" priority="1000" mode="M82">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause"
                       id="ED-PREC-gen-prec-clause-std-421198e3-4f96-4ca1-b3fe-da606a5879b3-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="self::lnb-prec:clause[count(ancestor::lnb-prec:clause-group) = 1][not(lnb-prec:title[normalize-space(.) != ''])][not(ancestor::lnb-prec:background)][not(ancestor::lnb-prec:clause-group/@class = 'prayer')][not(ancestor::lnb-prec:attachment)]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:clause[count(ancestor::lnb-prec:clause-group) = 1][not(lnb-prec:title[normalize-space(.) != ''])][not(ancestor::lnb-prec:background)][not(ancestor::lnb-prec:clause-group/@class = 'prayer')][not(ancestor::lnb-prec:attachment)]">
            <xsl:attribute name="id">ED-PREC-gen-prec-clause-std-105VRN14be</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>First-level clause does not have a title<xsl:text/>. Automated Table of Contents and Outline view in Word will not display correctly unless these are present for every first-level clause. Title the clauses or use main-section title for grouping clauses if necessary. [ID: ED-PREC-gen-prec-clause-std-105VRN14be]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M82"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M82"/>
   <xsl:template match="@*|node()" priority="-2" mode="M82">
      <xsl:apply-templates select="*" mode="M82"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-table-warningTable-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Table</svrl:text>

	  <!--RULE ED-PREC-gen-prec-table-61ad10c8-5b9f-4803-adb0-7b2c4d3de4dd-warning-->
   <xsl:template match="lnb-prec:table" priority="1000" mode="M83">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:table"
                       id="ED-PREC-gen-prec-table-61ad10c8-5b9f-4803-adb0-7b2c4d3de4dd-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="count(ancestor::lnb-prec:clause-group) &gt; 3">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="count(ancestor::lnb-prec:clause-group) &gt; 3">
            <xsl:attribute name="id">ED-PREC-gen-prec-table-6T74L6KeVV</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>a table is not allowed in a level-<xsl:text/>
               <xsl:value-of select="count(ancestor::lnb-prec:clause-group)"/>
               <xsl:text/>clause. Level-3 is the highest level currently supported. [ID: ED-PREC-gen-prec-table-6T74L6KeVV]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M83"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M83"/>
   <xsl:template match="@*|node()" priority="-2" mode="M83">
      <xsl:apply-templates select="*" mode="M83"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-list-bulleted-warningBulleted List-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Bulleted List</svrl:text>

	  <!--RULE ED-PREC-gen-prec-list-bulleted-de3cd704-641a-45ab-bcb2-0aa23173ea91-warning-->
   <xsl:template match="lnb-prec:block" priority="1000" mode="M84">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:block"
                       id="ED-PREC-gen-prec-list-bulleted-de3cd704-641a-45ab-bcb2-0aa23173ea91-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="preceding-sibling::*[1][self::lnb-prec:listitem]             and following-sibling::*[1][self::lnb-prec:listitem]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="preceding-sibling::*[1][self::lnb-prec:listitem] and following-sibling::*[1][self::lnb-prec:listitem]">
            <xsl:attribute name="id">ED-PREC-gen-prec-list-bulleted-11EMAPH8Tr</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>paragraph sandwiched between list items<xsl:text/>. Best practice is to avoid orphan paragraphs between list items. [ID: ED-PREC-gen-prec-list-bulleted-11EMAPH8Tr]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M84"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M84"/>
   <xsl:template match="@*|node()" priority="-2" mode="M84">
      <xsl:apply-templates select="*" mode="M84"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-field-warningField-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Field</svrl:text>

	  <!--RULE ED-PREC-gen-prec-field-efe81ede-9eac-4935-a2dd-c8131a70700b-warning-->
   <xsl:template match="lnb-prec:em" priority="1000" mode="M85">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:em"
                       id="ED-PREC-gen-prec-field-efe81ede-9eac-4935-a2dd-c8131a70700b-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="self::lnb-prec:em[not(ancestor::lnb-prec:field)][not(ancestor::lnb-prec:inclusion)][starts-with(translate(normalize-space(.), $uppercase, $lowercase),'insert')][not($is-third-party)]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:em[not(ancestor::lnb-prec:field)][not(ancestor::lnb-prec:inclusion)][starts-with(translate(normalize-space(.), $uppercase, $lowercase),'insert')][not($is-third-party)]">
            <xsl:attribute name="id">ED-PREC-gen-prec-field-NAHJTLdOjK</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>the word 'insert' is marked-up using [emphasis] instead of [insert] (or both)<xsl:text/>. This suggests it is an instruction/insert which needs only be marked up semantically with the [insert] element. [ID: ED-PREC-gen-prec-field-NAHJTLdOjK]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M85"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M85"/>
   <xsl:template match="@*|node()" priority="-2" mode="M85">
      <xsl:apply-templates select="*" mode="M85"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-field-type-warningDeprecated use of field/@type-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Deprecated use of field/@type</svrl:text>

	  <!--RULE ED-PREC-gen-prec-field-type-c4a91c5c-3367-4eb7-9c62-647787f8377e-warning-->
   <xsl:template match="lnb-prec:field" priority="1000" mode="M86">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:field"
                       id="ED-PREC-gen-prec-field-type-c4a91c5c-3367-4eb7-9c62-647787f8377e-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="self::lnb-prec:field[@type = 'ins']">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:field[@type = 'ins']">
            <xsl:attribute name="id">ED-PREC-gen-prec-field-type-C0UJ12</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>Deprecated usage<xsl:text/>. The use of a [field] of type 'ins' to indicate an insertable field is redundant. [ID: ED-PREC-gen-prec-field-type-C0UJ12]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M86"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M86"/>
   <xsl:template match="@*|node()" priority="-2" mode="M86">
      <xsl:apply-templates select="*" mode="M86"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-field-alt-warningInline option-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Inline option</svrl:text>

	  <!--RULE ED-PREC-gen-prec-field-alt-95247ebc-7d09-449b-95a7-df0f49336140-warning-->
   <xsl:template match="lnb-prec:field[@type = 'opt']" priority="1001" mode="M87">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:field[@type = 'opt']"
                       id="ED-PREC-gen-prec-field-alt-95247ebc-7d09-449b-95a7-df0f49336140-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="contains(preceding-sibling::text()[1],'OR') or contains(following-sibling::text()[1],'OR') or contains(following-sibling::text()[1],' / ') or contains(preceding-sibling::text()[1],' / ')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="contains(preceding-sibling::text()[1],'OR') or contains(following-sibling::text()[1],'OR') or contains(following-sibling::text()[1],' / ') or contains(preceding-sibling::text()[1],' / ')">
            <xsl:attribute name="id">ED-PREC-gen-prec-field-alt-13HP0TEthX</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>possible alternative content<xsl:text/>. A [field] of type 'opt' is preceded or followed by an alternative connector word. This could be alternative content which should be marked up as type = 'alt'. [ID: ED-PREC-gen-prec-field-alt-13HP0TEthX]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="contains(.,'OR') or contains(.,' / ')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="contains(.,'OR') or contains(.,' / ')">
            <xsl:attribute name="id">ED-PREC-gen-prec-field-alt-16NU292pB3</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>possible alternative content<xsl:text/>. A [field] of type 'opt' contains an alternative connector word. This could be alternative content which should be marked up as type = 'alt'. [ID: ED-PREC-gen-prec-field-alt-16NU292pB3]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M87"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-field-alt-78e77062-eada-4acb-a7b5-f52c83e49c98-warning-->
   <xsl:template match="lnb-prec:field[@type = 'alt']" priority="1000" mode="M87">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:field[@type = 'alt']"
                       id="ED-PREC-gen-prec-field-alt-78e77062-eada-4acb-a7b5-f52c83e49c98-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="contains(.,'OR') or contains(.,' / ')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="contains(.,'OR') or contains(.,' / ')">
            <xsl:attribute name="id">ED-PREC-gen-prec-field-alt-55O1R8oDUo</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>possible manual connectors<xsl:text/>. A [field] of type 'alt' automatically generates the connectors. Please remove any manually entered connectors such as 'OR'. [ID: ED-PREC-gen-prec-field-alt-55O1R8oDUo]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M87"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M87"/>
   <xsl:template match="@*|node()" priority="-2" mode="M87">
      <xsl:apply-templates select="*" mode="M87"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-emphasis-warningEmphasis-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Emphasis</svrl:text>

	  <!--RULE ED-PREC-gen-prec-emphasis-0845a969-9da5-4094-a861-028ccd95f9cc-warning-->
   <xsl:template match="lnb-prec:em[not(@class = 'caps')]"
                 priority="1000"
                 mode="M88">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:em[not(@class = 'caps')]"
                       id="ED-PREC-gen-prec-emphasis-0845a969-9da5-4094-a861-028ccd95f9cc-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="ancestor::lnb-prec:em[not(@class = 'caps')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="ancestor::lnb-prec:em[not(@class = 'caps')]">
            <xsl:attribute name="id">ED-PREC-gen-prec-emphasis-1OBH43Sr9f</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>One [emphasis] element nested within another<xsl:text/>. One emphasis type has been used within another, when both could be better specified by a single [emphasis] element - only one will be retained in the Word version. [ID: ED-PREC-gen-prec-emphasis-1OBH43Sr9f]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M88"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M88"/>
   <xsl:template match="@*|node()" priority="-2" mode="M88">
      <xsl:apply-templates select="*" mode="M88"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-attachment-group-warningAttachments-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Attachments</svrl:text>

	  <!--RULE ED-PREC-gen-prec-attachment-group-c0523ef0-e311-459e-b192-e9b9d64576d1-warning-->
   <xsl:template match="lnb-prec:attachments" priority="1001" mode="M89">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:attachments"
                       id="ED-PREC-gen-prec-attachment-group-c0523ef0-e311-459e-b192-e9b9d64576d1-warning"/>
      <xsl:variable name="last-schedule"
                    select="child::lnb-prec:attachment[@class = 'schedule'][last()]"/>
      <xsl:variable name="first-appendix"
                    select="child::lnb-prec:attachment[@class = 'appendix'][1]"/>

		    <!--REPORT warning-->
      <xsl:if test="$last-schedule &gt;&gt; $first-appendix">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="$last-schedule &gt;&gt; $first-appendix">
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-group-88O92WwxBR</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>schedules must be positioned before appendices [ID: ED-PREC-gen-prec-attachment-group-88O92WwxBR]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M89"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-attachment-group-b7eefa56-e5af-4458-a636-68a4bac90d49-warning-->
   <xsl:template match="lnb-prec:attachments/*" priority="1000" mode="M89">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:attachments/*"
                       id="ED-PREC-gen-prec-attachment-group-b7eefa56-e5af-4458-a636-68a4bac90d49-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="self::lnb-prec:attachment[@class = 'attestation-clause']               [preceding-sibling::lnb-prec:attachment/@class != 'attestation-clause']               [following-sibling::lnb-prec:attachment/@class != 'attestation-clause']">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:attachment[@class = 'attestation-clause'] [preceding-sibling::lnb-prec:attachment/@class != 'attestation-clause'] [following-sibling::lnb-prec:attachment/@class != 'attestation-clause']">
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-group-1459ADBI6b</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>Incorrectly positioned attestation clause<xsl:text/>. Attestation clauses can be positioned first or last in the Attachments block. [ID: ED-PREC-gen-prec-attachment-group-1459ADBI6b]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M89"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M89"/>
   <xsl:template match="@*|node()" priority="-2" mode="M89">
      <xsl:apply-templates select="*" mode="M89"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-attachment-warningAttachment-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Attachment</svrl:text>

	  <!--RULE ED-PREC-gen-prec-attachment-79634588-4a39-4a67-80ac-ee740b8b9aea-warning-->
   <xsl:template match="lnb-prec:attachment[@class = 'schedule']"
                 priority="1001"
                 mode="M90">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:attachment[@class = 'schedule']"
                       id="ED-PREC-gen-prec-attachment-79634588-4a39-4a67-80ac-ee740b8b9aea-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="preceding-sibling::lnb-prec:attachment[@class ='appendix']">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="preceding-sibling::lnb-prec:attachment[@class ='appendix']">
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-15O4M7VKR7</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>Appendices should follow Schedules where possible. [ID: ED-PREC-gen-prec-attachment-15O4M7VKR7]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M90"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-attachment-a1f1b9bb-f19e-4405-86df-57967b5ac52a-warning-->
   <xsl:template match="lnb-prec:attachment[@manual-numbering='0' or not(@manual-numbering)]/*"
                 priority="1000"
                 mode="M90">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:attachment[@manual-numbering='0' or not(@manual-numbering)]/*"
                       id="ED-PREC-gen-prec-attachment-a1f1b9bb-f19e-4405-86df-57967b5ac52a-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="self::lnb-prec:subtitle">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="self::lnb-prec:subtitle">
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-7TG9C41VVC</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>[subtitle] element is present within an attachment. Please check that the subtitle is still necessary. 'Schedule/Part/Appendix x' are implied automatically, so in most cases [title] should be the narrative title and [subtitle] should be deleted. [ID: ED-PREC-gen-prec-attachment-7TG9C41VVC]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="some $text in ('this agreement', 'this deed', 'this guarantee') satisfies               some $caps in self::lnb-prec:block[parent::lnb-prec:attachment[@class='schedule']]/descendant::lnb-prec:em[@class='caps']                 satisfies contains(lower-case(normalize-space($caps)), $text)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="some $text in ('this agreement', 'this deed', 'this guarantee') satisfies some $caps in self::lnb-prec:block[parent::lnb-prec:attachment[@class='schedule']]/descendant::lnb-prec:em[@class='caps'] satisfies contains(lower-case(normalize-space($caps)), $text)">
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-1DSEFOU</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>The word 'this deed' or 'this guarantee' or 'this agreement' has been found within an Attachment with @class='schedule'. Please check that all Schedules that contain this word could be a Precedent appearing within an Attachment, and should ideally be marked up as a precedent. [ID: ED-PREC-gen-prec-attachment-1DSEFOU]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M90"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M90"/>
   <xsl:template match="@*|node()" priority="-2" mode="M90">
      <xsl:apply-templates select="*" mode="M90"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-attachment-schedule-warningSchedule-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Schedule</svrl:text>

	  <!--RULE ED-PREC-gen-prec-attachment-schedule-a764d4f4-f889-414b-9830-26cfdcc7a73e-warning-->
   <xsl:template match="lnb-prec:title[not(ancestor::lnb-prec:attachment/@class = 'schedule')][not(ancestor::lnb-prec:inclusion)][not(ancestor::lnb-prec-cp:front)]"
                 priority="1000"
                 mode="M91">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:title[not(ancestor::lnb-prec:attachment/@class = 'schedule')][not(ancestor::lnb-prec:inclusion)][not(ancestor::lnb-prec-cp:front)]"
                       id="ED-PREC-gen-prec-attachment-schedule-a764d4f4-f889-414b-9830-26cfdcc7a73e-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="contains(lower-case(normalize-space(.)), 'schedule')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="contains(lower-case(normalize-space(.)), 'schedule')">
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-schedule-1CTBF1UEkO</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>The word 'schedule' has been found within a title that's not part of a Schedule<xsl:text/>. Please check that all Schedules have been marked-up using [attachment/@class = 'schedule']. [ID: ED-PREC-gen-prec-attachment-schedule-1CTBF1UEkO]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M91"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M91"/>
   <xsl:template match="@*|node()" priority="-2" mode="M91">
      <xsl:apply-templates select="*" mode="M91"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-attachment-appendix-warningAppendix-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Appendix</svrl:text>

	  <!--RULE ED-PREC-gen-prec-attachment-appendix-01044389-0f9f-47e0-ab94-d9ee9a199377-warning-->
   <xsl:template match="lnb-prec:title[not(ancestor::lnb-prec:attachment/@class = 'appendix')][not(ancestor::lnb-prec:inclusion)]"
                 priority="1000"
                 mode="M92">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:title[not(ancestor::lnb-prec:attachment/@class = 'appendix')][not(ancestor::lnb-prec:inclusion)]"
                       id="ED-PREC-gen-prec-attachment-appendix-01044389-0f9f-47e0-ab94-d9ee9a199377-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="contains(lower-case(normalize-space(.)), 'appendix')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="contains(lower-case(normalize-space(.)), 'appendix')">
            <xsl:attribute name="id">ED-PREC-gen-prec-attachment-appendix-FSU3QNn8KY</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>The word 'appendix' has been found within a title that's not part of an Appendix<xsl:text/>. Please check that all Appendices have been marked-up using [attachment/@class = 'appendix']. [ID: ED-PREC-gen-prec-attachment-appendix-FSU3QNn8KY]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M92"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M92"/>
   <xsl:template match="@*|node()" priority="-2" mode="M92">
      <xsl:apply-templates select="*" mode="M92"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-inclusion-warningInclusion-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Inclusion</svrl:text>

	  <!--RULE ED-PREC-note-manual-numbering-d0ae97a0-9517-4d2e-ad50-cb021cd102ec-warning-->
   <xsl:template match="lnb-prec:block[ancestor::lnb-prec:inclusion]"
                 priority="1000"
                 mode="M93">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:block[ancestor::lnb-prec:inclusion]"
                       id="ED-PREC-note-manual-numbering-d0ae97a0-9517-4d2e-ad50-cb021cd102ec-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="self::lnb-prec:block[not(parent::lnb-prec:entry)][not(ancestor::lnb-prec:note-listitem)][normalize-space(.) != ''][contains('0123456789', substring(., 1, 1))]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:block[not(parent::lnb-prec:entry)][not(ancestor::lnb-prec:note-listitem)][normalize-space(.) != ''][contains('0123456789', substring(., 1, 1))]">
            <xsl:attribute name="id">ED-PREC-note-manual-numbering-2FMJMQLaBZ</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>[block] begins with a number<xsl:text/>. This suggests a manually numbered list, which should be changed to a note list using [note-listitem] markup. [ID: ED-PREC-note-manual-numbering-2FMJMQLaBZ]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="self::lnb-prec:block[not(parent::lnb-prec:entry)][not(ancestor::lnb-prec:note-listitem)][normalize-space(.) != ''][starts-with(normalize-space(.), '(') and contains(substring(normalize-space(.), 1, 4), ')')]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:block[not(parent::lnb-prec:entry)][not(ancestor::lnb-prec:note-listitem)][normalize-space(.) != ''][starts-with(normalize-space(.), '(') and contains(substring(normalize-space(.), 1, 4), ')')]">
            <xsl:attribute name="id">ED-PREC-note-manual-numbering-2OMMBAAxoj</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>[block] begins with a round bracket<xsl:text/>. This suggests a manually numbered list, which should be changed to a note list using [note-listitem] markup. [ID: ED-PREC-note-manual-numbering-2OMMBAAxoj]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M93"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M93"/>
   <xsl:template match="@*|node()" priority="-2" mode="M93">
      <xsl:apply-templates select="*" mode="M93"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-xref-warningCross-reference-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Cross-reference</svrl:text>

	  <!--RULE ED-PREC-gen-prec-xref-409ee7f3-63ad-49a6-8b5f-e2d8dd808c6d-warning-->
   <xsl:template match="lnb-prec:text" priority="1000" mode="M94">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:text"
                       id="ED-PREC-gen-prec-xref-409ee7f3-63ad-49a6-8b5f-e2d8dd808c6d-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="some $text in ('Schedule ', 'the Schedule', 'The Schedule') satisfies contains(., $text)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="some $text in ('Schedule ', 'the Schedule', 'The Schedule') satisfies contains(., $text)">
            <xsl:attribute name="id">ED-PREC-gen-prec-xref-UK82FCkSwO</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>text contains a possible reference to a Schedule. Please review and replace with an internal Cross Reference [lnb-prec:xref].<xsl:text/>. [ID: ED-PREC-gen-prec-xref-UK82FCkSwO]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="contains(.,'Appendix')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="contains(.,'Appendix')">
            <xsl:attribute name="id">ED-PREC-gen-prec-xref-3KTQ53Wc79</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>text contains a possible reference to an Appendix. Please review and replace with an internal Cross Reference [lnb-prec:xref].<xsl:text/>. [ID: ED-PREC-gen-prec-xref-3KTQ53Wc79]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M94"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M94"/>
   <xsl:template match="@*|node()" priority="-2" mode="M94">
      <xsl:apply-templates select="*" mode="M94"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-term-doc-class-warningDocument Class Terms-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Document Class Terms</svrl:text>

	  <!--RULE ED-PREC-gen-prec-term-doc-class-157d475e-bee8-4298-a53c-146c28b3f455-warning-->
   <xsl:template match="lnb-prec:term[@class = 'document-class']"
                 priority="1001"
                 mode="M95">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:term[@class = 'document-class']"
                       id="ED-PREC-gen-prec-term-doc-class-157d475e-bee8-4298-a53c-146c28b3f455-warning"/>
      <xsl:variable name="first-term"
                    select="self::lnb-prec:term/ancestor::*[self::*[not(parent::*)] or self::lnb-prec:attachment[@class = 'schedule']][1]/descendant::lnb-prec:term[@class = 'document-class'][1]/."/>
      <xsl:variable name="ignored-words" select="('', 'of')"/>

		    <!--ASSERT warning-->
      <xsl:choose>
         <xsl:when test="self::lnb-prec:term[lower-case(.) = lower-case($first-term)]"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="self::lnb-prec:term[lower-case(.) = lower-case($first-term)]">
               <xsl:attribute name="id">ED-PREC-gen-prec-term-doc-class-10DH1Q5CyF</xsl:attribute>
               <xsl:attribute name="role">warning</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**WARNING** <xsl:text/>the document class term must contain the same value (<xsl:text/>
                  <xsl:value-of select="$first-term"/>
                  <xsl:text/>) throughout the document. [ID: ED-PREC-gen-prec-term-doc-class-10DH1Q5CyF]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>

		    <!--REPORT warning-->
      <xsl:if test="self::lnb-prec:term[parent::lnb-prec:em or child::lnb-prec:em]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:term[parent::lnb-prec:em or child::lnb-prec:em]">
            <xsl:attribute name="id">ED-PREC-gen-prec-term-doc-class-47L6655vBe</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>a document class term must not have any style applied. [ID: ED-PREC-gen-prec-term-doc-class-47L6655vBe]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--ASSERT warning-->
      <xsl:choose>
         <xsl:when test="self::lnb-prec:term[contains($uppercase,substring(normalize-space(.),1,1))]"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="self::lnb-prec:term[contains($uppercase,substring(normalize-space(.),1,1))]">
               <xsl:attribute name="id">ED-PREC-gen-prec-term-doc-class-1G1F735d93</xsl:attribute>
               <xsl:attribute name="role">warning</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**WARNING** <xsl:text/>document class terms must be written in title case. [ID: ED-PREC-gen-prec-term-doc-class-1G1F735d93]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>

		    <!--REPORT warning-->
      <xsl:if test="not($is-third-party) and                         (some $word in tokenize(., '\s+')[not(. = $ignored-words)]                            satisfies not(matches($word, '^\p{Lu}.*')))">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="not($is-third-party) and (some $word in tokenize(., '\s+')[not(. = $ignored-words)] satisfies not(matches($word, '^\p{Lu}.*')))">
            <xsl:attribute name="id">ED-PREC-gen-prec-term-doc-class-1DLTASJ3SJ</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>document class terms must be written in title case. [ID: ED-PREC-gen-prec-term-doc-class-1DLTASJ3SJ]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M95"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-term-doc-class-cc8b1c3d-a055-4af8-b6cf-560bece25176-warning-->
   <xsl:template match="lnb-prec:text[not(ancestor::lnb-prec:inclusion)][not(descendant::lnb-prec:term[@class='document-class'])]"
                 priority="1000"
                 mode="M95">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:text[not(ancestor::lnb-prec:inclusion)][not(descendant::lnb-prec:term[@class='document-class'])]"
                       id="ED-PREC-gen-prec-term-doc-class-cc8b1c3d-a055-4af8-b6cf-560bece25176-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="contains(., 'This Agreement')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="contains(., 'This Agreement')">
            <xsl:attribute name="id">ED-PREC-gen-prec-term-doc-class-1M9RB21Ank</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>Possible Document Class Term<xsl:text/>. If this term refers to a Document Class Term then please identify it using the Document Class Term Markup. [ID: ED-PREC-gen-prec-term-doc-class-1M9RB21Ank]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="contains(., 'This Deed')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="contains(., 'This Deed')">
            <xsl:attribute name="id">ED-PREC-gen-prec-term-doc-class-241HL5ns1I</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>Possible Document Class Term<xsl:text/>. If this term refers to a Document Class Term then please identify it using the Document Class Term Markup. [ID: ED-PREC-gen-prec-term-doc-class-241HL5ns1I]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M95"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M95"/>
   <xsl:template match="@*|node()" priority="-2" mode="M95">
      <xsl:apply-templates select="*" mode="M95"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-block-prec-intro-warning-->


	  <!--RULE ED-PREC-gen-prec-block-prec-intro-c43535a9-ec8c-4131-a5ef-c8dfddfb07f2-warning-->
   <xsl:template match="lnb-prec:block[@class = 'introduction']"
                 priority="1001"
                 mode="M96">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:block[@class = 'introduction']"
                       id="ED-PREC-gen-prec-block-prec-intro-c43535a9-ec8c-4131-a5ef-c8dfddfb07f2-warning"/>

		    <!--ASSERT warning-->
      <xsl:choose>
         <xsl:when test="self::lnb-prec:block[parent::lnb-prec:precedent-front or ancestor::lnb-prec:attachment[@class = 'schedule']]"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="self::lnb-prec:block[parent::lnb-prec:precedent-front or ancestor::lnb-prec:attachment[@class = 'schedule']]">
               <xsl:attribute name="id">ED-PREC-gen-prec-block-prec-intro-1HEKSGQD7j</xsl:attribute>
               <xsl:attribute name="role">warning</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**WARNING** <xsl:text/>this [block] has been marked-up as the introduction to a Precedent but it isn't located where expected, within the [front]. Please consider moving if possible. [ID: ED-PREC-gen-prec-block-prec-intro-1HEKSGQD7j]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>

		    <!--REPORT warning-->
      <xsl:if test="self::lnb-prec:block[parent::lnb-prec:precedent-front][preceding-sibling::*[not(@alt-key = current()/@alt-key)]]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:block[parent::lnb-prec:precedent-front][preceding-sibling::*[not(@alt-key = current()/@alt-key)]]">
            <xsl:attribute name="id">ED-PREC-gen-prec-block-prec-intro-QNGFRRROQU</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>it is advised the introduction to the Precedent is the first block of content within the [front] of the document. [ID: ED-PREC-gen-prec-block-prec-intro-QNGFRRROQU]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M96"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-block-prec-intro-ad09eda8-2880-4193-bf71-037f3ea20ffc-warning-->
   <xsl:template match="lnb-prec:block[not(@class = 'introduction')]"
                 priority="1000"
                 mode="M96">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:block[not(@class = 'introduction')]"
                       id="ED-PREC-gen-prec-block-prec-intro-ad09eda8-2880-4193-bf71-037f3ea20ffc-warning"/>
      <xsl:variable name="phrase" select="lower-case(normalize-space(.))"/>

		    <!--REPORT warning-->
      <xsl:if test="some $text in ('this agreement is made',                              'this deed is made',                            'this license is made',                            'this deedagreement is made',                            'this lease is made',                            'this assignment is made',                            'this factoring agreement is made',                            'this agreement dated •',                            'this agreement dated date',                            'this debenture is made',                            'this deed of guarantee and indemnity is made')             satisfies starts-with($phrase, $text)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="some $text in ('this agreement is made', 'this deed is made', 'this license is made', 'this deedagreement is made', 'this lease is made', 'this assignment is made', 'this factoring agreement is made', 'this agreement dated •', 'this agreement dated date', 'this debenture is made', 'this deed of guarantee and indemnity is made') satisfies starts-with($phrase, $text)">
            <xsl:attribute name="id">ED-PREC-gen-prec-block-prec-intro-VQTFGTZhqc</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>the wording of this paragraph suggests that it is likely to be the introduction to the Precedent. If it is, please set the @class of this [block] to 'introduction'. [ID: ED-PREC-gen-prec-block-prec-intro-VQTFGTZhqc]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="contains(.,'This Agreement is made')">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="contains(.,'This Agreement is made')">
            <xsl:attribute name="id">ED-PREC-gen-prec-block-prec-intro-1UE4O0VLYQ</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>Declarative text 'This Agreement is made' indicates an "Introduction Phrase"<xsl:text/>. If this is an introduction Phrase then please remove and re-apply using the Phrasing Button or the Tag Templates. [ID: ED-PREC-gen-prec-block-prec-intro-1UE4O0VLYQ]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M96"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M96"/>
   <xsl:template match="@*|node()" priority="-2" mode="M96">
      <xsl:apply-templates select="*" mode="M96"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-block-operative-part-warning-->


	  <!--RULE ED-PREC-gen-prec-block-operative-part-b6b00f16-b6b2-47f3-af65-c6111d8cda1d-warning-->
   <xsl:template match="lnb-prec:block[@class = 'operative-part']"
                 priority="1001"
                 mode="M97">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:block[@class = 'operative-part']"
                       id="ED-PREC-gen-prec-block-operative-part-b6b00f16-b6b2-47f3-af65-c6111d8cda1d-warning"/>

		    <!--ASSERT warning-->
      <xsl:choose>
         <xsl:when test="self::lnb-prec:block[parent::lnb-prec:body or ancestor::lnb-prec:attachment[@class = 'schedule']]"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="self::lnb-prec:block[parent::lnb-prec:body or ancestor::lnb-prec:attachment[@class = 'schedule']]">
               <xsl:attribute name="id">ED-PREC-gen-prec-block-operative-part-JTOHTDzmfm</xsl:attribute>
               <xsl:attribute name="role">warning</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**WARNING** <xsl:text/>this [block] has been marked-up as the introduction to the operative part but it isn't located where expected, within the [body] or a schedule. If this is intentional, please alert the Content Architecture team to this exception (LNG-UKPrecedentsContentArchitecture@ReedElsevier.com). [ID: ED-PREC-gen-prec-block-operative-part-JTOHTDzmfm]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M97"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-block-operative-part-51586228-fe24-4648-b3a2-f52d06c1c4bb-warning-->
   <xsl:template match="lnb-prec:block[not(@class = 'operative-part')][not(ancestor::lnb-prec:clause)]"
                 priority="1000"
                 mode="M97">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:block[not(@class = 'operative-part')][not(ancestor::lnb-prec:clause)]"
                       id="ED-PREC-gen-prec-block-operative-part-51586228-fe24-4648-b3a2-f52d06c1c4bb-warning"/>
      <xsl:variable name="phrase" select="lower-case(normalize-space(.))"/>

		    <!--REPORT warning-->
      <xsl:if test="some $text in ('it is hereby agreed',                            'it is agreed',                            'now this deed witnesses',                            'it is therefore mutually agreed by the parties',                            'now it is agreed',                            'the parties agree',                            'this deed witness')             satisfies starts-with($phrase, $text)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="some $text in ('it is hereby agreed', 'it is agreed', 'now this deed witnesses', 'it is therefore mutually agreed by the parties', 'now it is agreed', 'the parties agree', 'this deed witness') satisfies starts-with($phrase, $text)">
            <xsl:attribute name="id">ED-PREC-gen-prec-block-operative-part-1PKM5ATGad</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>the wording of this paragraph suggests that it is likely to be the introduction to the operative part. If it is, please set the @class of this [block] to 'operative-part'. [ID: ED-PREC-gen-prec-block-operative-part-1PKM5ATGad]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M97"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M97"/>
   <xsl:template match="@*|node()" priority="-2" mode="M97">
      <xsl:apply-templates select="*" mode="M97"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-block-testimonium-warning-->


	  <!--RULE ED-PREC-gen-prec-block-testimonium-27c24117-892f-4314-9da1-ebef65ad4f0c-warning-->
   <xsl:template match="lnb-prec:block[not(@class = 'testimonium')]"
                 priority="1000"
                 mode="M98">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:block[not(@class = 'testimonium')]"
                       id="ED-PREC-gen-prec-block-testimonium-27c24117-892f-4314-9da1-ebef65ad4f0c-warning"/>
      <xsl:variable name="phrase"
                    select="lower-case(normalize-space(string-join(.//text()[not(ancestor::lnb-prec:table)],'')))"/>

		    <!--REPORT warning-->
      <xsl:if test="some $text in ('agreed by the parties',                            'in witness of which the parties have executed',                            'executed as a deed',                            'as witness etc',                            'this deed has been executed')             satisfies starts-with($phrase, $text)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="some $text in ('agreed by the parties', 'in witness of which the parties have executed', 'executed as a deed', 'as witness etc', 'this deed has been executed') satisfies starts-with($phrase, $text)">
            <xsl:attribute name="id">ED-PREC-gen-prec-block-testimonium-1AEAP5Fzvh</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>the wording of this paragraph suggests that it is likely to be the testimonium. If it is, please set the @class of this [block] to 'testimonium'. [ID: ED-PREC-gen-prec-block-testimonium-1AEAP5Fzvh]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M98"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M98"/>
   <xsl:template match="@*|node()" priority="-2" mode="M98">
      <xsl:apply-templates select="*" mode="M98"/>
   </xsl:template>

   <!--PATTERN ED-PREC-object-source-type-warning-->


	  <!--RULE ED-PREC-object-source-type-fe9a439d-62fd-4122-9167-014d40b3e128-warning-->
   <xsl:template match="lnb-prec:object[@type][not(@mode)]"
                 priority="1001"
                 mode="M99">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:object[@type][not(@mode)]"
                       id="ED-PREC-object-source-type-fe9a439d-62fd-4122-9167-014d40b3e128-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="@type='pdf'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@type='pdf'">
            <xsl:attribute name="id">ED-PREC-object-source-type-1AVGVIE</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>Object has attribute type='pdf' but is missing mode='hyperlinked' [ID: ED-PREC-object-source-type-1AVGVIE]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="@type='image'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@type='image'">
            <xsl:attribute name="id">ED-PREC-object-source-type-ICJS5D</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>Object has attribute type='image' but is missing mode='inline' [ID: ED-PREC-object-source-type-ICJS5D]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="@type='word-doc'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@type='word-doc'">
            <xsl:attribute name="id">ED-PREC-object-source-type-1R1JCI4</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>Object has attribute type='word-doc' but is missing mode='hyperlinked' [ID: ED-PREC-object-source-type-1R1JCI4]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="@type='excel'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@type='excel'">
            <xsl:attribute name="id">ED-PREC-object-source-type-ODNDLT</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>Object has attribute type='excel' but is missing mode='hyperlinked' [ID: ED-PREC-object-source-type-ODNDLT]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="@type='powerpoint'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@type='powerpoint'">
            <xsl:attribute name="id">ED-PREC-object-source-type-LFKC81</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>Object has attribute type='powerpoint' but is missing mode='hyperlinked' [ID: ED-PREC-object-source-type-LFKC81]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M99"/>
   </xsl:template>

	  <!--RULE ED-PREC-object-source-type-ce3d65f4-9cc4-4a3b-bd01-5e1b20038dd3-warning-->
   <xsl:template match="lnb-prec:object[@type][not(@server)]"
                 priority="1000"
                 mode="M99">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:object[@type][not(@server)]"
                       id="ED-PREC-object-source-type-ce3d65f4-9cc4-4a3b-bd01-5e1b20038dd3-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="@type='pdf'">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="@type='pdf'">
            <xsl:attribute name="id">ED-PREC-object-source-type-2BWHWJF</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>Object is missing server attribute. Should have server='fgms' or server='echo'. [ID: ED-PREC-object-source-type-2BWHWJF]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M99"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M99"/>
   <xsl:template match="@*|node()" priority="-2" mode="M99">
      <xsl:apply-templates select="*" mode="M99"/>
   </xsl:template>

   <!--PATTERN ED-PREC-litigation-clause-group-prayer-warning-->


	  <!--RULE ED-PREC-litigation-clause-group-prayer-839a559e-7ab5-4b90-b40b-709b94c617df-warning-->
   <xsl:template match="lnb-prec:clause-group[@class = 'prayer']"
                 priority="1002"
                 mode="M100">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group[@class = 'prayer']"
                       id="ED-PREC-litigation-clause-group-prayer-839a559e-7ab5-4b90-b40b-709b94c617df-warning"/>
      <xsl:variable name="ingress-value" select="normalize-space(lnb-prec:block[1])"/>

		    <!--ASSERT warning-->
      <xsl:choose>
         <xsl:when test="ancestor::*[self::lnb-prec:precedent or not(parent::*)]//lnb-prec:party[ancestor::lnb-prec:party-item][starts-with($ingress-value, concat('And the ', ., ' claims'))]"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                test="ancestor::*[self::lnb-prec:precedent or not(parent::*)]//lnb-prec:party[ancestor::lnb-prec:party-item][starts-with($ingress-value, concat('And the ', ., ' claims'))]">
               <xsl:attribute name="id">ED-PREC-litigation-clause-group-prayer-10PPBVP0dW</xsl:attribute>
               <xsl:attribute name="role">warning</xsl:attribute>
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>
                  <xsl:text/>**WARNING** <xsl:text/>Unexpected wording for the Prayer. This [clause-group] has been marked up as the Prayer, but lacks the standard introductory phrase for a prayer, eg. 'And the [party] claims'. If this isn't the Prayer, please remove or change the value of the @class on this [clause-group]. If this is the Prayer, check that the party shortname (eg. Claimants, Defendant) has been marked-up correctly at the top of the document. [ID: ED-PREC-litigation-clause-group-prayer-10PPBVP0dW]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M100"/>
   </xsl:template>

	  <!--RULE ED-PREC-litigation-clause-group-prayer-e6889336-1662-43c4-8d3b-53ad971aa443-warning-->
   <xsl:template match="lnb-prec:clause-group[not(@class = 'prayer')][lnb-prec:block]"
                 priority="1001"
                 mode="M100">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:clause-group[not(@class = 'prayer')][lnb-prec:block]"
                       id="ED-PREC-litigation-clause-group-prayer-e6889336-1662-43c4-8d3b-53ad971aa443-warning"/>
      <xsl:variable name="ingress-value"
                    select="lower-case(normalize-space(lnb-prec:block[1]))"/>

		    <!--REPORT warning-->
      <xsl:if test="ancestor::*[self::lnb-prec:precedent or not(parent::*)]//lnb-prec:party[ancestor::lnb-prec:party-item][starts-with($ingress-value, concat('and the ', lower-case(.), ' claims'))]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="ancestor::*[self::lnb-prec:precedent or not(parent::*)]//lnb-prec:party[ancestor::lnb-prec:party-item][starts-with($ingress-value, concat('and the ', lower-case(.), ' claims'))]">
            <xsl:attribute name="id">ED-PREC-litigation-clause-group-prayer-18H27QQrtI</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>The wording of the lead-in to this [clause-group] suggests that it is likely to be the Prayer. If it is, please set the @class of this [clause-group] to 'prayer'. [ID: ED-PREC-litigation-clause-group-prayer-18H27QQrtI]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M100"/>
   </xsl:template>

	  <!--RULE ED-PREC-litigation-clause-group-prayer-f7db745e-f53e-46d6-8906-46b9d914dcd2-warning-->
   <xsl:template match="lnb-prec:text[not(parent::lnb-prec:block/parent::lnb-prec:clause-group)]"
                 priority="1000"
                 mode="M100">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:text[not(parent::lnb-prec:block/parent::lnb-prec:clause-group)]"
                       id="ED-PREC-litigation-clause-group-prayer-f7db745e-f53e-46d6-8906-46b9d914dcd2-warning"/>
      <xsl:variable name="ingress-value" select="lower-case(normalize-space(.))"/>

		    <!--REPORT warning-->
      <xsl:if test="ancestor::*[self::lnb-prec:precedent or not(parent::*)]//lnb-prec:party[ancestor::lnb-prec:party-item][starts-with($ingress-value, concat('and the ', lower-case(.), ' claims'))]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="ancestor::*[self::lnb-prec:precedent or not(parent::*)]//lnb-prec:party[ancestor::lnb-prec:party-item][starts-with($ingress-value, concat('and the ', lower-case(.), ' claims'))]">
            <xsl:attribute name="id">ED-PREC-litigation-clause-group-prayer-AO3VCBn8Cy</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>The wording of this paragraph suggests that it is likely to be the lead-in to the Prayer. The Prayer is expected to be marked-up as a [clause-group] with the value of the @class attribute set to 'prayer'. If this is the Prayer, please correct this mark-up. [ID: ED-PREC-litigation-clause-group-prayer-AO3VCBn8Cy]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M100"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M100"/>
   <xsl:template match="@*|node()" priority="-2" mode="M100">
      <xsl:apply-templates select="*" mode="M100"/>
   </xsl:template>

   <!--PATTERN ED-PREC-manual-toc-warningPresence of manual table of contents-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Presence of manual table of contents</svrl:text>

	  <!--RULE ED-PREC-manual-toc-46268ea2-7a99-4eac-b599-db012c9f6fd3-warning-->
   <xsl:template match="lnb-prec:table" priority="1000" mode="M101">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:table"
                       id="ED-PREC-manual-toc-46268ea2-7a99-4eac-b599-db012c9f6fd3-warning"/>

		    <!--REPORT warning-->
      <xsl:if test="self::lnb-prec:table[ancestor::lnb-prec-cp:front or ancestor::lnb-prec:precedent-front][descendant::lnb-prec:row[1 or 2]/descendant::lnb-prec:text[starts-with(lower-case(normalize-space(.)),'content') or starts-with(lower-case(normalize-space(.)),'table')]]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:table[ancestor::lnb-prec-cp:front or ancestor::lnb-prec:precedent-front][descendant::lnb-prec:row[1 or 2]/descendant::lnb-prec:text[starts-with(lower-case(normalize-space(.)),'content') or starts-with(lower-case(normalize-space(.)),'table')]]">
            <xsl:attribute name="id">ED-PREC-manual-toc-161H9KNYhI</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>the first or second [row] in [table] begins 'table' or 'contents'<xsl:text/>. This suggests a manual Table of Contents (TOC) when it should instead be automatically generated as a result of setting work-toc="yes". [ID: ED-PREC-manual-toc-161H9KNYhI]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="self::lnb-prec:table[ancestor::lnb-prec-cp:front or ancestor::lnb-prec:precedent-front][descendant::lnb-prec:row[1 or 2]/descendant::lnb-prec:text[contains('0123456789', substring(normalize-space(.), 1, 1))]]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:table[ancestor::lnb-prec-cp:front or ancestor::lnb-prec:precedent-front][descendant::lnb-prec:row[1 or 2]/descendant::lnb-prec:text[contains('0123456789', substring(normalize-space(.), 1, 1))]]">
            <xsl:attribute name="id">ED-PREC-manual-toc-9OPNG27AFk</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>the first or second [row] in [table] begins with a number<xsl:text/>. This suggests a manual Table of Contents (TOC) when it should instead by automatically generated as a result of setting work-toc="yes". [ID: ED-PREC-manual-toc-9OPNG27AFk]</svrl:text>
         </svrl:successful-report>
      </xsl:if>

		    <!--REPORT warning-->
      <xsl:if test="self::lnb-prec:table[ancestor::lnb-prec-cp:front or ancestor::lnb-prec:precedent-front][descendant::lnb-prec:row[1 or 2]/descendant::lnb-prec:text[1][starts-with(normalize-space(.),'(') and contains(substring(normalize-space(.), 1, 10), ')')]]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec:table[ancestor::lnb-prec-cp:front or ancestor::lnb-prec:precedent-front][descendant::lnb-prec:row[1 or 2]/descendant::lnb-prec:text[1][starts-with(normalize-space(.),'(') and contains(substring(normalize-space(.), 1, 10), ')')]]">
            <xsl:attribute name="id">ED-PREC-manual-toc-18SCS2OsmC</xsl:attribute>
            <xsl:attribute name="role">warning</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**WARNING** <xsl:text/>
               <xsl:text/>the first or second [row] in [table] begins with a number<xsl:text/>. This suggests a manual Table of Contents (TOC) when it should instead be automatically generated as a result of setting word-toc="yes". [ID: ED-PREC-manual-toc-18SCS2OsmC]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M101"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M101"/>
   <xsl:template match="@*|node()" priority="-2" mode="M101">
      <xsl:apply-templates select="*" mode="M101"/>
   </xsl:template>

   <!--PATTERN ED-PREC-auto-toc-infoEligibility for automated Table of Contents-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Eligibility for automated Table of Contents</svrl:text>

	  <!--RULE ED-PREC-auto-toc-a3f4fe9c-64bb-49fd-a7a6-f901ef8ba2e5-info-->
   <xsl:template match="lnb-prec-cp:front[not(ancestor::lnb-prec:precedent/ancestor::lnb-prec:precedent)]"
                 priority="1000"
                 mode="M102">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec-cp:front[not(ancestor::lnb-prec:precedent/ancestor::lnb-prec:precedent)]"
                       id="ED-PREC-auto-toc-a3f4fe9c-64bb-49fd-a7a6-f901ef8ba2e5-info"/>

		    <!--REPORT info-->
      <xsl:if test="self::lnb-prec-cp:front[not(@word-toc = 'yes')][count(lnb-prec:body/lnb-prec:clause-group/lnb-prec:clause) &gt;= 5 or count(ancestor::lnb-prec:precedent/lnb-prec:attachments/lnb-prec:attachment) &gt;= 5]">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                                 test="self::lnb-prec-cp:front[not(@word-toc = 'yes')][count(lnb-prec:body/lnb-prec:clause-group/lnb-prec:clause) &gt;= 5 or count(ancestor::lnb-prec:precedent/lnb-prec:attachments/lnb-prec:attachment) &gt;= 5]">
            <xsl:attribute name="id">ED-PREC-auto-toc-DBPQITP8kD</xsl:attribute>
            <xsl:attribute name="role">info</xsl:attribute>
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>**RECOMMENDATION** <xsl:text/>
               <xsl:text/>This document appears to be eligible for an automatically-generated table of contents<xsl:text/>. Consider setting the word-toc attribute on the [cover] element to "yes". [ID: ED-PREC-auto-toc-DBPQITP8kD]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M102"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M102"/>
   <xsl:template match="@*|node()" priority="-2" mode="M102">
      <xsl:apply-templates select="*" mode="M102"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-opt-alt-blocksOptional and Alternative Content-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Optional and Alternative Content</svrl:text>

	  <!--RULE ED-PREC-gen-prec-opt-alt-blocks-592567a622-->
   <xsl:template match="lnb-prec:*[not(self::lnb-prec:field)][not(@alt-key)]     [preceding-sibling::lnb-prec:*[1][not(self::lnb-prec:field)][@alt-key]]                 [following-sibling::lnb-prec:*[1][not(self::lnb-prec:field)][@alt-key]]                 [preceding-sibling::lnb-prec:*[1][not(self::lnb-prec:field)]/@alt-key=following-sibling::lnb-prec:*[1][not(self::lnb-prec:field)]/@alt-key]"
                 priority="1001"
                 mode="M103">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:*[not(self::lnb-prec:field)][not(@alt-key)]     [preceding-sibling::lnb-prec:*[1][not(self::lnb-prec:field)][@alt-key]]                 [following-sibling::lnb-prec:*[1][not(self::lnb-prec:field)][@alt-key]]                 [preceding-sibling::lnb-prec:*[1][not(self::lnb-prec:field)]/@alt-key=following-sibling::lnb-prec:*[1][not(self::lnb-prec:field)]/@alt-key]"
                       id="ED-PREC-gen-prec-opt-alt-blocks-592567a622"
                       role="fatal"/>

		    <!--ASSERT -->
      <xsl:choose>
         <xsl:when test="split-alt"/>
         <xsl:otherwise>
            <svrl:failed-assert xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="split-alt">
               <xsl:attribute name="location">
                  <xsl:apply-templates select="." mode="schematron-select-full-path"/>
               </xsl:attribute>
               <svrl:text>found a split alternative<xsl:text/>
                  <xsl:text/>. Element<xsl:text/>
                  <xsl:value-of select="name()"/>
                  <xsl:text/>is placed in a set of grouped alternatives but lacks an alt-key. Please add an alt-key and possibly a grouping-key [ID: ED-PREC-gen-prec-opt-alt-blocks-592567a622]</svrl:text>
            </svrl:failed-assert>
         </xsl:otherwise>
      </xsl:choose>
      <xsl:apply-templates select="*" mode="M103"/>
   </xsl:template>

	  <!--RULE ED-PREC-gen-prec-opt-alt-blocks-5043249ed0-->
   <xsl:template match="lnb-prec:*[@grouping-key]" priority="1000" mode="M103">
      <svrl:fired-rule xmlns:svrl="http://purl.oclc.org/dsdl/svrl"
                       context="lnb-prec:*[@grouping-key]"
                       id="ED-PREC-gen-prec-opt-alt-blocks-5043249ed0"
                       role="fatal"/>

		    <!--REPORT -->
      <xsl:if test="not(@alt-key)">
         <svrl:successful-report xmlns:svrl="http://purl.oclc.org/dsdl/svrl" test="not(@alt-key)">
            <xsl:attribute name="location">
               <xsl:apply-templates select="." mode="schematron-select-full-path"/>
            </xsl:attribute>
            <svrl:text>
               <xsl:text/>found a grouping-key without an alt-key<xsl:text/>. Element<xsl:text/>
               <xsl:value-of select="name()"/>
               <xsl:text/>has a grouping-key but lacks an alt-key. Please either remove the grouping-key or add an alt-key [ID: ED-PREC-gen-prec-opt-alt-blocks-5043249ed0]</svrl:text>
         </svrl:successful-report>
      </xsl:if>
      <xsl:apply-templates select="*" mode="M103"/>
   </xsl:template>
   <xsl:template match="text()" priority="-1" mode="M103"/>
   <xsl:template match="@*|node()" priority="-2" mode="M103">
      <xsl:apply-templates select="*" mode="M103"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-clause-group-recitals-->
   <xsl:template match="text()" priority="-1" mode="M104"/>
   <xsl:template match="@*|node()" priority="-2" mode="M104">
      <xsl:apply-templates select="*" mode="M104"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-clause-group-pi-->
   <xsl:template match="text()" priority="-1" mode="M105"/>
   <xsl:template match="@*|node()" priority="-2" mode="M105">
      <xsl:apply-templates select="*" mode="M105"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-fieldField-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Field</svrl:text>
   <xsl:template match="text()" priority="-1" mode="M106"/>
   <xsl:template match="@*|node()" priority="-2" mode="M106">
      <xsl:apply-templates select="*" mode="M106"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-attachment-groupAttachments-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Attachments</svrl:text>
   <xsl:template match="text()" priority="-1" mode="M107"/>
   <xsl:template match="@*|node()" priority="-2" mode="M107">
      <xsl:apply-templates select="*" mode="M107"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-attachment-attestationAttestation clause-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Attestation clause</svrl:text>
   <xsl:template match="text()" priority="-1" mode="M108"/>
   <xsl:template match="@*|node()" priority="-2" mode="M108">
      <xsl:apply-templates select="*" mode="M108"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-termTerms-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Terms</svrl:text>
   <xsl:template match="text()" priority="-1" mode="M109"/>
   <xsl:template match="@*|node()" priority="-2" mode="M109">
      <xsl:apply-templates select="*" mode="M109"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-term-doc-classDocument Class Terms-->
   <svrl:text xmlns:svrl="http://purl.oclc.org/dsdl/svrl">Document Class Terms</svrl:text>
   <xsl:template match="text()" priority="-1" mode="M110"/>
   <xsl:template match="@*|node()" priority="-2" mode="M110">
      <xsl:apply-templates select="*" mode="M110"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-block-prec-intro-->
   <xsl:template match="text()" priority="-1" mode="M111"/>
   <xsl:template match="@*|node()" priority="-2" mode="M111">
      <xsl:apply-templates select="*" mode="M111"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-block-operative-part-->
   <xsl:template match="text()" priority="-1" mode="M112"/>
   <xsl:template match="@*|node()" priority="-2" mode="M112">
      <xsl:apply-templates select="*" mode="M112"/>
   </xsl:template>

   <!--PATTERN ED-PREC-gen-prec-block-testimonium-->
   <xsl:template match="text()" priority="-1" mode="M113"/>
   <xsl:template match="@*|node()" priority="-2" mode="M113">
      <xsl:apply-templates select="*" mode="M113"/>
   </xsl:template>

   <!--PATTERN ED-PREC-litigation-clause-group-prayer-->
   <xsl:template match="text()" priority="-1" mode="M114"/>
   <xsl:template match="@*|node()" priority="-2" mode="M114">
      <xsl:apply-templates select="*" mode="M114"/>
   </xsl:template>
</xsl:stylesheet>
