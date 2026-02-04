<?xml version="1.0" encoding="UTF-8"?>
<!-- ============================================================= -->
<!--                    SET UP W3C XINCLUDE                        -->
<!-- ============================================================= -->
<!--                    MAKE PREFIX EQUAL "xi"                     -->
<!ENTITY % XInclude.prefix         
                        "xi"                                        >    
<!ENTITY % XInclude.pfx         
                        "%XInclude.prefix;:"                        >   

<!--                    SET UP NAMESPACE FOR SCHEMA                -->
<!ENTITY % XInclude.xmlns "http://www.w3.org/2001/XInclude"  >


<!--                    DEFINE XMLNS ATTRIBUTE FOR XINCLUDE        -->
<!ENTITY % XInclude.xmlns.attrib
     "xmlns:%XInclude.prefix;  CDATA          #FIXED '%XInclude.xmlns;'" >


<!-- ============================================================= -->
<!--                    DEFINE XINCLUDE ELEMENTS AND ATTRIBUTES    -->
<!-- ============================================================= -->
<!ENTITY % XInclude.elem-name.include "%XInclude.pfx;include"  >
<!ENTITY % XInclude.elem-name.fallback "%XInclude.pfx;fallback"  >
<!ENTITY % XInclude.include.mdl "%XInclude.pfx;fallback?"  >

<!ELEMENT %XInclude.elem-name.include; (%XInclude.include.mdl;) >
<!ATTLIST %XInclude.elem-name.include;
    %XInclude.xmlns.attrib;
    href            CDATA       #IMPLIED
    parse           (xml|text)  "xml"
    xpointer        CDATA       #IMPLIED
    encoding        CDATA       #IMPLIED
    accept          CDATA       #IMPLIED
    accept-language CDATA       #IMPLIED>

<!ELEMENT %XInclude.elem-name.fallback; ANY>
<!ATTLIST %XInclude.elem-name.fallback;
    %XInclude.xmlns.attrib; >
