<!-- ============================================================= -->
<!--  MODULE:    ACS Tagset - ACS Namespace setup module           -->
<!--  VERSION:   1.03                                              -->
<!--  DATE:      March, 2010                                       -->
<!--                                                               -->
<!-- Defines the ACS Namespace setup.                              -->
<!--                                                               -->
<!-- ============================================================= -->

<!-- ============================================================= -->
<!--                    PUBLIC DOCUMENT TYPE DEFINITION            -->
<!--                        TYPICAL INVOCATION                     -->
<!--
"-//ACS//DTD ACS XML DTD Suite ACS NS Setup v1.03 20100329//EN"
Delivered as file "acs-namespace-prefx-setup.mod"                  -->
<!-- ============================================================= -->

<!-- ============================================================= -->
<!--                    ACS NAMESPACE                              -->
<!--                    Declaration for the ACS namespace          -->
<!-- ============================================================= -->

<!--                    MAKE ACS PREFIX PARAMETER ENTITY HAPPEN    -->
<!ENTITY % ACS.prefixed "INCLUDE"                                   >

<!ENTITY % ACS.prefix  "ACS"   										>

<!--                    SET UP "pfx"                               -->
<![%ACS.prefixed;[
<!ENTITY % ACS.pfx      "%ACS.prefix;:"                             >
]]>


<!ENTITY % ACS.xmlns.attrib  
	"xmlns:%ACS.prefix; CDATA   
	#FIXED 'http://namespace.acs.org/2008/acs'"                     >
