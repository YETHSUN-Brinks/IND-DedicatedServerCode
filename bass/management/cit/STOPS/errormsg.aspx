<%@ Page Language="VB" AutoEventWireup="false" CodeFile="errormsg.aspx.vb" Inherits="errormsg" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Session Timeout</title>
    <link id="Link1" href="../../../Css/Styles.css" type="text/css" runat="server" rel="stylesheet" />
</head>
<body leftMargin="0" topMargin="0" rightMargin="0">
    <form id="form1" runat="server">
    <table cellpadding="0" height="100%" cellspacing="0" border="0" width="100%">
        <tr>
            <td>     &nbsp;</td>
        </tr>
        <tr>
            <th>
                
            </th>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr><tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="center"   >
                <asp:Label ID="lblerrormessage" runat="server" Font-Size="Large" Font-Bold="true" ForeColor="red"></asp:Label>
                </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr><tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="center">
            <asp:Button ID="btnclose" Text="Close" runat="server" OnClientClick="javascript:window.close();" />
                </td>
        </tr>
        <tr height="100%">
            <td align="center">
                <br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br />
                <asp:Label ID="lblcr" Font-Names="arial" Font-Size="Smaller" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    
    </form>
</body>
</html>
