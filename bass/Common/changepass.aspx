<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.changepass" CodeFile="changepass.aspx.vb" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html>
<head>
    <title>Login</title>
    <meta content="Microsoft Visual Studio.NET 7.0" name="GENERATOR">
    <meta content="Visual Basic 7.0" name="CODE_LANGUAGE">
    <meta content="JavaScript" name="vs_defaultClientScript">
    <meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
    <link href="../css/styles.css" type="text/css" rel="stylesheet">
</head>

<script language="javascript" type="text/javascript">
	function cancelme(pageurl,flg)
	{
	    if (flg==2)		
	    {window.location.href=pageurl;}
	    else
	    {window.location.href=pageurl;}
	}
	function checkpwd()
			{
				var opwd = document.getElementById("txtopwd");
				
				var npwd = document.getElementById("txtnpwd");
				
				var cpwd = document.getElementById("txtcpwd");
				
				if (opwd.value == npwd.value)   
				{
					alert('Please change the passwords,Old Password and New Password cannot be same');
					return false;
				}
				if (npwd.value != cpwd.value)
				{
					alert('Please enter the Confirm Password same as New Password');
					return false;
				}
				if (Page_ClientValidate()==true) {return true}
		        else {return false}
			}
</script>

<body leftmargin="0" topmargin="0" rightmargin="0">
    <form id="frmlogin" method="post" runat="server">
        <table height="447" cellspacing="0" cellpadding="0" width="100%" border="0">
            <tbody>
                <tr>
                    <td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
                        height="58">
                        <!--#Include Virtual="../includes/litop.inc" -->
                    </td>
                </tr>
                <tr>
                    <td bgcolor="#0066cc" colspan="2" height="1">
                        <img height="1" src="../images/0x0.gif" border="0"></td>
                </tr>
                <tr>
                    <td valign="top" width="100%" bgcolor="#8caee1" colspan="2" height="1">
                        <table cellspacing="0" cellpadding="0" width="100%" border="0">
                            <tr>
                                <td valign="middle">
                                    <font face="arial" size="2"><b>&nbsp;</b></font></td>
                                <td align="right">
                                    <font face="arial" color="#000000" size="2">&nbsp;<%=FormatDateTime(Today, DateFormat.LongDate)%></font></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td bgcolor="#0066cc" colspan="2" height="1">
                        <img height="1" src="../images/0x0.gif" border="0"></td>
                </tr>
                <tr>
                    <td width="354" colspan="2">
                        <img height="5" alt="" hspace="0" src="../images/0x0.gif" width="1" border="0"></td>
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
                                                    <font face="arial" size="2"><b>Change Password</b></font></td>
                                            </tr>
                                            <tr>
                                                <td align="center" bgcolor="#ffffff">
                                                    <table cellspacing="0" cellpadding="0" width="500" align="center" border="0">
                                                        <tbody>
                                                            <tr>
                                                                <td width="254" colspan="2" align="left">
                                                                    <span class="normalTextSmallerBold">
                                                                        <asp:Label ID="lblwaring" runat="server"></asp:Label></span></td>
                                                            </tr>
                                                            <tr>
                                                                <td width="254" colspan="2">
                                                                    <img height="5" alt="" hspace="0" src="../images/0x0.gif" width="1" border="0"></td>
                                                            </tr>
                                                            <tr>
                                                                <td width="254" colspan="2">
                                                                    <img height="5" alt="" hspace="0" src="../Images/0x0.GIF" width="1" border="0"></td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="middle" align="left" width="120">
                                                                    <span class="normalTextSmallerBold">User Name:</span></td>
                                                                <td width="350">
                                                                    <asp:TextBox ID="txtuser" runat="server" CssClass="fr2"></asp:TextBox><asp:RequiredFieldValidator
                                                                        ID="rfvpwd" runat="server" EnableClientScript="True" Display="Dynamic" CssClass="normalTextSmallerBold"
                                                                        ErrorMessage="Please enter the user name" ControlToValidate="txtuser"></asp:RequiredFieldValidator></td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="middle" align="left" width="120">
                                                                    <span class="normalTextSmallerBold">Old Password:<font color="red"><b>*</b></font></span></td>
                                                                <td width="350">
                                                                    <asp:TextBox ID="txtopwd" runat="server" CssClass="fr2" TextMode="Password"></asp:TextBox><asp:RequiredFieldValidator
                                                                        ID="rfvopwd" runat="server" EnableClientScript="True" Display="Dynamic" CssClass="normalTextSmallerBold"
                                                                        ErrorMessage="Please enter the old password" ControlToValidate="txtopwd"></asp:RequiredFieldValidator></td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="middle" align="left" width="120">
                                                                    <span class="normalTextSmallerBold">New Password:<font color="red"><b>*</b></font></span></td>
                                                                <td width="350">
                                                                    <asp:TextBox ID="txtnpwd" runat="server" CssClass="fr2" TextMode="Password" MaxLength="8"></asp:TextBox><asp:RequiredFieldValidator
                                                                        ID="Requiredfieldvalidator1" runat="server" EnableClientScript="True" Display="Dynamic"
                                                                        CssClass="normalTextSmallerBold" ErrorMessage="Please enter the new password" ControlToValidate="txtnpwd"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                                                                            ID="regularexppass" runat="server" EnableClientScript="True" CssClass="normalTextSmallerBold"
                                                                            ErrorMessage="Password is invalid" ControlToValidate="txtnpwd" ValidationExpression="^.*(?=^.{6,8}$)(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[`~!@#$%^&*()_+}{:;'?/>.<,]).*$"></asp:RegularExpressionValidator></td>
                                                                            <asp:RequiredFieldValidator
                                                                        ID="Requiredfieldvalidator3" runat="server" EnableClientScript="True" Display="Dynamic"
                                                                        CssClass="normalTextSmallerBold" ErrorMessage="Please enter the new password" ControlToValidate="txtnpwd"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                                                                            ID="RegularExpressionValidator2n" runat="server" EnableClientScript="True" CssClass="normalTextSmallerBold"
                                                                            ErrorMessage="Password is invalid" ControlToValidate="txtnpwd" ValidationExpression="^.*(?=^.{8,14}$)(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[`~!@#$%^&*()_+}{:;'?/>.<,]).*$"></asp:RegularExpressionValidator></td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="middle" align="left" width="120">
                                                                    <span class="normalTextSmallerBold">Confirm Password:<font color="red"><b>*</b></font></span></td>
                                                                <td width="350">
                                                                    <asp:TextBox ID="txtcpwd" runat="server" CssClass="fr2" TextMode="Password" MaxLength="8"></asp:TextBox><asp:RequiredFieldValidator
                                                                        ID="Requiredfieldvalidator2" runat="server" EnableClientScript="True" Display="Dynamic"
                                                                        CssClass="normalTextSmallerBold" ErrorMessage="Please enter the confirm password" ControlToValidate="txtcpwd"></asp:RequiredFieldValidator>
                                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1c" runat="server" EnableClientScript="True"
                                                                        CssClass="normalTextSmallerBold" ErrorMessage="Password is invalid" ControlToValidate="txtcpwd"
                                                                        ValidationExpression="^.*(?=^.{6,8}$)(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[`~!@#$%^&*()_+}{:;'?/>.<,]).*$"></asp:RegularExpressionValidator></td>
                                                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" EnableClientScript="True"
                                                                        CssClass="normalTextSmallerBold" ErrorMessage="Password is invalid" ControlToValidate="txtcpwd"
                                                                        ValidationExpression="^.*(?=^.{8,14}$)(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[`~!@#$%^&*()_+}{:;'?/>.<,]).*$"></asp:RegularExpressionValidator></td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" align="left" width="25%">
                                                                    <span class="normalTextSmallerBold">Password Policy</span></td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="2">
                                                                    <asp:BulletedList ID="blist" ForeColor="red" runat="server" CssClass="normalTextSmallerBold">
                                                                        <asp:ListItem Text="Password must contain atleast one upper case and one lower case character (e.g. a-z, A-Z)"></asp:ListItem>
                                                                        <asp:ListItem Text="Password must contain atleast one digit (e.g. 0-9) "></asp:ListItem>
                                                                        <asp:ListItem Text="Password must contain atleast one special character e.g. ( !@#$% )"></asp:ListItem>
                                                                        <asp:ListItem Text="Password must have minimum 6 characters, not more than 8 characters"></asp:ListItem>
                                                                        <asp:ListItem Text="Old Password and New Password cannot be same"></asp:ListItem>

                                                                    </asp:BulletedList>
                                                                    <asp:BulletedList ID="BulletedList1" ForeColor="red" runat="server" CssClass="normalTextSmallerBold" Visible="false">
                                                                        <asp:ListItem Text="Password must contain atleast one upper case and one lower case character (e.g. a-z, A-Z)"></asp:ListItem>
                                                                        <asp:ListItem Text="Password must contain atleast one digit (e.g. 0-9) "></asp:ListItem>
                                                                        <asp:ListItem Text="Password must contain atleast one special character e.g. ( !@#$% )"></asp:ListItem>
                                                                        <asp:ListItem Text="Password must have minimum 8 characters, not more than 14 characters"></asp:ListItem>
                                                                        <asp:ListItem Text="Old Password and New Password cannot be same"></asp:ListItem>
                                                                    </asp:BulletedList>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td width="254" colspan="2">
                                                                    <img height="5" alt="" hspace="0" src="../images/0x0.gif" width="1" border="0"></td>
                                                            </tr>
                                                            <tr>
                                                                <td width="254" colspan="2">
                                                                    <img height="5" alt="" hspace="0" src="../images/0x0.gif" width="1" border="0"></td>
                                                            </tr>
                                                            <tr>
                                                                <td width="254" colspan="2">
                                                                    <img height="5" alt="" hspace="0" src="../images/0x0.gif" width="1" border="0"></td>
                                                            </tr>
                                                            <tr>
                                                                <td width="254" colspan="2">
                                                                    <img height="5" alt="" hspace="0" src="../images/0x0.gif" width="1" border="0"></td>
                                                            </tr>
                                                            <tr>
                                                                <td width="120">
                                                                    &nbsp; &nbsp; &nbsp; &nbsp;
                                                                </td>
                                                                <td width="250">
                                                                    <input id="lbsubmit" type="submit" runat="server" value="Yes" style="width: 118px"
                                                                        name="lbsubmit" />
                                                                    &nbsp;
                                                                    <input type="button" id="cancelno" value="No" causesvalidation="false" runat="server"
                                                                        style="width: 102px"></td>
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
                                                                                        <asp:Label ID="lblmessage" runat="server"></asp:Label></font></td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                 <%--   <table cellspacing="0" cellpadding="0" width="500" align="center" border="0">
                                                        <tr>
                                                            <td>
                                                                <span class="normalTextSmallerBold">Old Password and New Password cannot be same</span>
                                                            </td>
                                                        </tr>
                                                    </table>--%>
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
