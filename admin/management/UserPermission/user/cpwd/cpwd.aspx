<%@ Page Language="vb" AutoEventWireup="false" Inherits="Admin.cpwd" MasterPageFile="~/MPAdminMain.master"
    CodeFile="cpwd.aspx.vb" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;e-Security</font>&nbsp;<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial"
                    size="1">&nbsp;User Access</font>&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                        border="0"><font face="arial" size="1">&nbsp;<font face="arial" size="1">&nbsp;Change
                            Password</font></font>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">

    <script language="javascript">

			function checkpwd(opwd,npwd,cpwd)
			{
				//var opwd = document.getElementById("txtopwd");
				
				//var npwd = document.getElementById("txtnpwd");
				
				//var cpwd = document.getElementById("txtcpwd");
							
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

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2" style="height: 10px">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">User<font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:TextBox ID="txtuser" runat="server" CssClass="fr2"></asp:TextBox><asp:RequiredFieldValidator
                    ID="rfvpwd" runat="server" EnableClientScript="True" Display="Dynamic" CssClass="normalTextSmallerBold"
                    ErrorMessage="Please enter the user name" ControlToValidate="txtuser"></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Old Password<font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:TextBox ID="txtopwd" runat="server" CssClass="fr2" TextMode="Password"></asp:TextBox><asp:RequiredFieldValidator
                    ID="rfvopwd" runat="server" EnableClientScript="True" Display="Dynamic" CssClass="normalTextSmallerBold"
                    ErrorMessage="Please enter the old password" ControlToValidate="txtopwd"></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">New Password<font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:TextBox ID="txtnpwd" runat="server" CssClass="fr2" TextMode="Password" MaxLength="8"></asp:TextBox><asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator1" runat="server" EnableClientScript="True" Display="Dynamic"
                    CssClass="normalTextSmallerBold" ErrorMessage="Please enter the new password"
                    ControlToValidate="txtnpwd"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="regularexppass" runat="server" EnableClientScript="True"
                    CssClass="normalTextSmallerBold" ErrorMessage="Password is invalid" ControlToValidate="txtnpwd"
                    ValidationExpression="^.*(?=^.{6,8}$)(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[`~!@#$%^&*()_+}{:;'?/>.<,]).*$"></asp:RegularExpressionValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Confirm Password<font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:TextBox ID="txtcpwd" runat="server" CssClass="fr2" TextMode="Password" MaxLength="8"></asp:TextBox><asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator2" runat="server" EnableClientScript="True" Display="Dynamic"
                    CssClass="normalTextSmallerBold" ErrorMessage="Please enter the confirm password"
                    ControlToValidate="txtcpwd"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" EnableClientScript="True"
                    CssClass="normalTextSmallerBold" ErrorMessage="Password is invalid" ControlToValidate="txtcpwd"
                    ValidationExpression="^.*(?=^.{6,8}$)(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[`~!@#$%^&*()_+}{:;'?/>.<,]).*$"></asp:RegularExpressionValidator></td>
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
                    <asp:ListItem Text="Password must contain atleast one special character from ( !@# )"></asp:ListItem>
                    <asp:ListItem Text="Password must have minimum 6 characters, not more than 8 characters"></asp:ListItem>

                </asp:BulletedList>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    EnableClientScript="True" DisplayMode="BulletList" HeaderText="We have found following Errors"
                    ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="12%">
                            &nbsp;</td>
                        <td valign="top" align="right" width="23%">
                            &nbsp;<input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td valign="top" align="left" width="5%">
                            <input onclick="cancelme('../../../../default.aspx')" type="button" value="Cancel">
                        </td>
                        <td>
                            &nbsp;</td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" colspan="2" height="215">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;</td>
        </tr>
    </table>
</asp:Content>
