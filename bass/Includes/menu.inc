<script>
	var url = '<%=Application("APPLICATION_PATH")%>'
</script>
<script type='text/javascript'>function Go(){return}</script>

    <%if Session("Groupid")=1   then%>
        <script type='text/javascript' src='<%=Application("APPLICATION_PATH")%>/js/1menu.js'> </script>
    <%ElseIf Session("Groupid")=2   then%>
        <script type='text/javascript' src='<%=Application("APPLICATION_PATH")%>/js/2menu.js'> </script>
    <%ElseIf Session("Groupid")=3   then%>
        <script type='text/javascript' src='<%=Application("APPLICATION_PATH")%>/js/3menu.js'> </script>
    <%ElseIf Session("Groupid")=28   then%>
        <script type='text/javascript' src='<%=Application("APPLICATION_PATH")%>/js/28menu.js'> </script>
    <%ElseIf Session("Groupid")=29   then%>
        <script type='text/javascript' src='<%=Application("APPLICATION_PATH")%>/js/29menu.js'> </script>
    <%ElseIf Session("Groupid")=30   then%>
        <script type='text/javascript' src='<%=Application("APPLICATION_PATH")%>/js/30menu.js'> </script>
    <%ElseIf Session("Groupid")=31   then%>
        <script type='text/javascript' src='<%=Application("APPLICATION_PATH")%>/js/31menu.js'> </script>
    <%ElseIf Session("Groupid")=38   then%>
        <script type='text/javascript' src='<%=Application("APPLICATION_PATH")%>/js/38menu.js'> </script>
    <%end If%>

<script type='text/javascript' src='<%=Application("APPLICATION_PATH")%>/js/menu_com.js'></script>
<noscript>Your browser does not support script</noscript>
