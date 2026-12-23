<%@ Page Language="VB"  EnableEventValidation="false" AutoEventWireup="false" CodeFile="StopWin.aspx.vb" Inherits="STOPS_StopWin" %>
<%@ Register TagPrefix="BA" TagName="STOP" Src="~/UserControls/StopEntry.ascx" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Stop Add/Edit</title>
     <LINK id="LINK1" href="../Css/Styles.css" type="text/css"  runat=server rel="stylesheet">
         <!-- #Include virtual="../js/global.js" -->
</head>
<body topmargin="0" leftmargin="0" >
    <form id="form1" runat="server" >    
     <table width="100%" cellspacing="0" cellpadding="0" >
     <tr>
        <td valign=top >
            <BA:STOP  runat=server  ID="bastopid"/>   
        </td>
     </tr>     
     </table>
    </form>
</body>
</html>
