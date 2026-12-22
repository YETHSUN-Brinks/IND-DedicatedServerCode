<%@ Page Language="vb" AutoEventWireup="false" Inherits="admin.Login" CodeFile="Login.aspx.vb" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html>
<head>
    <title>Login</title>
    <meta content="Microsoft Visual Studio.NET 7.0" name="GENERATOR">
    <meta content="Visual Basic 7.0" name="CODE_LANGUAGE">
    <meta content="JavaScript" name="vs_defaultClientScript">
    <meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
    <link href="css/styles.css" type="text/css" rel="stylesheet">
</head>
<script language="javascript" type="text/javascript">
        function Funvalid()
        {
                var UserName = document.getElementById("txtUserid").value;
                var Password = document.getElementById("txtPassword").value;
                var alpha = /^[a-zA-Z\s-, ]+$/;  

                if(UserName.match(' '))
                {
                    alert('Space Not Allowed  in UserName');
                    return false;
                }
                else if  (/[^a-zA-Z0-9\-\/]/.test(UserName))
                {
                    alert('Special Characters are Not Allowed in UserName ');       
                    return false;
                }
                else if  (UserName.match('-'))
                {
                    alert('Special Characters are Not Allowed in UserName');       
                    return false;
                }

                if(Password.match(' '))
                {
                    alert('Space Not Allowed  in Password');
                    return false;
                }
                
                return true;
        }
	
</script>
<body leftmargin="0" topmargin="0" rightmargin="0">
    <form id="frmlogin" method="post" runat="server">
        <table height="447" cellspacing="0" cellpadding="0" width="100%" border="0">
            <tbody>
                <tr>
                    <td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
                        height="58">
                        <!--#Include Virtual="includes/litop.inc" -->
                    </td>
                </tr>
                <tr>
                    <td bgcolor="#0066cc" colspan="2" height="1">
                        <img height="1" src="../../../images/0x0.gif" border="0"></td>
                </tr>
                <tr>
                    <td valign="top" width="100%" bgcolor="#8caee1" colspan="2" height="1">
                        <table cellspacing="0" cellpadding="0" width="100%" border="0">
                            <tr>
                                <td valign="middle" align="center">
                                    <font face="arial" size="2"><b><asp:Label runat="server" ID="lblserver" Visible="false"></asp:Label></b></font></td>
                                <td align="right">
                                    <font face="arial" color="#000000" size="2">&nbsp;<%=FormatDateTime(Today, DateFormat.LongDate)%></font></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td bgcolor="#0066cc" colspan="2" height="1">
                        <img height="1" src="images/0x0.gif" border="0"></td>
                </tr>
                <tr>
                    <td width="354" colspan="2">
                        <img height="5" alt="" hspace="0" src="images/0x0.gif" width="1" border="0"></td>
                </tr>
                <tr>
                    <td valign="top" align="center" colspan="2">
                        <table cellspacing="0" cellpadding="1" width="390" bgcolor="#eeeeee" border="0">
                            <tbody>
                                <tr>
                                    <td align="center" bgcolor="#8caee1">
                                        <table height="1" cellspacing="0" cellpadding="1" width="100%" align="center" border="0">
                                            <tr>
                                                <td style="height: 17px">
                                                    <font face="arial" size="2"><b>Sign On</b></font></td>
                                            </tr>
                                            <tr>
                                                <td align="center" bgcolor="#ffffff">
                                                    <table cellspacing="0" cellpadding="0" width="356" align="center" border="0">
                                                        <tbody>
                                                            <tr>
                                                                <td class="logo" align="center" width="354" colspan="2">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td class="logo" align="center" width="354" colspan="2">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" width="354" colspan="2">
                                                                    &nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td class="logo" align="center" width="354" colspan="2">
                                                                    Sign On</td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" width="354" colspan="2">
                                                                    &nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td class="liHead" align="center" width="354" colspan="2">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td class="litxt" valign="top" nowrap align="right" width="163" style="height: 21px">
                                                                    <b>User Name:</b></td>
                                                                <td width="189">
                                                                    <input class="fr2" id="txtUserid" type="text" maxlength="30" width="205" height="24"
                                                                        runat="server" name="txtUserid" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td width="354" colspan="2">
                                                                    <img height="5" alt="" hspace="0" src="images/0x0.gif" width="1" border="0"></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="litxt" valign="top" align="right" width="163">
                                                                    <b>Password:</b>
                                                                </td>
                                                                <td width="189">
                                                                    <input class="fr2" id="txtPassword" type="password" maxlength="14" runat="server" name="txtPassword">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td width="354" colspan="2">
                                                                    <img height="5" alt="" hspace="0" src="images/0x0.gif" width="1" border="0"></td>
                                                            </tr>
                                                            <tr>
                                                                <td width="354" colspan="2">
                                                                    <img height="5" alt="" hspace="0" src="../../../images/0x0.gif" width="1" border="0"></td>
                                                            </tr>
                                                            <tr>
                                                                <td width="163">
                                                                    &nbsp;</td>
                                                                <td width="189">
                                                                    <input type="submit" id="lblogin" onclick="return Funvalid();" value="Sign In" runat="server">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" width="354" colspan="2">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" width="354" colspan="2">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" width="100%" colspan="2">
                                                                    <asp:Panel ID="pnlerr" runat="server">
                                                                        <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                            <tr>
                                                                                <td valign="top" align="left">
                                                                                    <font face="tahoma" color="#ff3300" size="2">
                                                                                        <asp:Label ID="lblerrmessage" runat="server"></asp:Label></font></td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="center" width="100%" colspan="2">
                    </td>
                </tr>
            </tbody>
        </table>
    </form>
</body>
</html>
