<%@ Page Language="vb" AutoEventWireup="false" Inherits="admin.resetpassword" MasterPageFile="~/MPadminMain.master"
    CodeFile="resetpassword.aspx.vb" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="/../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
                size="1">&nbsp;Management&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif"
                    border="0"><font face="arial" size="1">&nbsp;User </font></font>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">

    

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2" style="height: 10px">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextsmallerBold">Branch<font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlbranch" AutoPostBack="True" runat="server" CssClass="fr2"
                    DataTextField="branchname" DataValueField="branchid">
                </asp:DropDownList>
                &nbsp;&nbsp;<asp:RangeValidator ID="rvbranch" runat="server" CssClass="normalTextSmallerBold"
                    MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlbranch" ErrorMessage="Please Select Branch"
                    Type="Integer"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextsmallerBold">User<font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlemp" runat="server" CssClass="fr2" DataTextField="username"
                    DataValueField="userid">
                </asp:DropDownList>
                &nbsp;&nbsp; <a href="javascript:GetUrl('../../../management/branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')">
                    <%--<img alt="Add New Employee" src="../../../images/new.gif" border="0">--%></a>
                <asp:RangeValidator ID="Rangevalidator1" runat="server" CssClass="normalTextSmallerBold"
                    MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlemp" ErrorMessage="Please Select Employee"
                    Type="Integer"></asp:RangeValidator>
            </td>
        </tr>
        <%--<tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Group<font color="red"><b>*</b></font></span></td>
            <td valign="top" >
                <asp:DropDownList ID="ddlgroup" runat="server" CssClass="fr2" DataTextField="groupname"
                    DataValueField="groupid">
                </asp:DropDownList>&nbsp;&nbsp; <a href="javascript:GetUrl('../../../management/UserPermission/group/editGroup.aspx?flg=3&amp;su=')">
                    <img alt="Add New Group" src="../../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="rvgroup" runat="server" CssClass="normalTextSmallerBold"
                    MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlgroup" ErrorMessage="Please Select Group"
                    Type="Integer"></asp:RangeValidator></td>
        </tr>--%>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">New Password<font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtnpwd" runat="server" CssClass="fr2" TextMode="Password"></asp:TextBox>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" EnableClientScript="True"
                    Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter the password"
                    ControlToValidate="txtnpwd"></asp:RequiredFieldValidator>
                <%--<asp:RegularExpressionValidator ID="regularexppass" runat="server" EnableClientScript="True"
                                            CssClass="normalTextSmallerBold" ErrorMessage="Password is invalid" ControlToValidate="txtnpwd"
                                            ValidationExpression="^.*(?=^.{6,8}$)(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[`~!@#$%^&*()_+}{:;'?/>.<,]).*$"></asp:RegularExpressionValidator>--%>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Confirm Password<font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtcpwd" runat="server" CssClass="fr2" TextMode="Password"></asp:TextBox>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator2" runat="server" EnableClientScript="True"
                    Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter the password"
                    ControlToValidate="txtcpwd"></asp:RequiredFieldValidator>
                    
                     <asp:CompareValidator ID="CompareValidator2" Runat="server" CssClass="normalTextSmallerBold"
                     ControlToValidate = "txtcpwd"  Enabled="true" ControlToCompare="txtnpwd" Type="String"
                     Operator="Equal" ErrorMessage=" Password fields must match." Display="Dynamic"></asp:CompareValidator>
                                
                <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" EnableClientScript="True"
                                            CssClass="normalTextSmallerBold" ErrorMessage="Password is invalid" ControlToValidate="txtcpwd"
                                            ValidationExpression="^.*(?=^.{6,8}$)(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[`~!@#$%^&*()_+}{:;'?/>.<,]).*$">
                                        </asp:RegularExpressionValidator>--%>
            </td>
        </tr>
        <%--<tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Password Policy</span></td>
        </tr>--%>
        <%--<tr>
            <td colspan="2">
                <asp:BulletedList ID="blist" ForeColor="red" runat="server" CssClass="normalTextSmallerBold">
                    <asp:ListItem Text="Password must contain atleast one upper case and one lower case character (e.g. a-z, A-Z)"></asp:ListItem>
                    <asp:ListItem Text="Password must contain atleast one digit (e.g. 0-9) "></asp:ListItem>
                    <asp:ListItem Text="Password must contain atleast one special character e.g. ( !@# )"></asp:ListItem>
                    <asp:ListItem Text="Password must have minimum 6 characters, not more than 8 characters"></asp:ListItem>
                </asp:BulletedList>
            </td>
        </tr>--%>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    EnableClientScript="True" DisplayMode="BulletList" HeaderText="We have found following Errors"
                    ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgVendor" Visible="False" CssClass="normalTextSmaller" runat="server"
                        Text="Please select Vendor Name"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" Visible="False" CssClass="normalTextSmaller" runat="server"
                        Text="Please select Product Name"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="22%">
                            &nbsp;
                        </td>
                        <td valign="top" align="right" width="10%">
                            <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td valign="top" align="left" width="10%">
                            <input id="btnclose" runat="server" causesvalidation="false" accesskey="c" type="button" value="Cancel">
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" height="215">
                <%--<span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>--%>
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Add : <b>ALT+S </b>
                </span>&nbsp; <span class="normalTextSmaller"><font color="red"><b></b></font>Cancel
                    : <b>ALT+C </b></span>&nbsp;
            </td>
        </tr>
        <tr>
            <td>
            </td>
        </tr>
    </table>
</asp:Content>
