<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editAtmAccessGrp" CodeFile="editAtmAccessGrp.aspx.vb" MasterPageFile="~/MPBASSMain.master" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
                size="1">&nbsp;Management&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif"
                    border="0"><font face="arial" size="1">&nbsp;ATM&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif"
                        border="0">&nbsp;Edit Access.Group</font></font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Accessory Group <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtaccname" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator1" runat="server" Display="Dynamic" CssClass="normalTextSmaller"
                    ErrorMessage="Please Enter Accessory Group" ControlToValidate="txtaccname"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Description <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtaccdesc" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                    ID="rfvatmmodel" runat="server" Display="Dynamic" CssClass="normalTextSmaller"
                    ErrorMessage="Please Enter Accessory Description " ControlToValidate="txtaccdesc"></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span></td>
            <td valign="top">
                <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2" MaxLength="500" Rows='4'
                    Width='320' TextMode="MultiLine"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Modified On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    EnableClientScript="True" ShowSummary="True" HeaderText="We have found following Errors"
                    DisplayMode="BulletList"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please select Vendor Name"
                        Visible="False"></asp:Label></font></td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                        Visible="False"></asp:Label></font></td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                            &nbsp;</td>
                        <td valign="top" align="left" width="8%">
                            <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server"
                                accesskey="s"></td>
                        <td valign="top" align="left" width="15%">
                            <input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server"
                                accesskey="e">
                        <td valign="top" align="left" width="10%">
                            <input id="btnclose" runat="server" type="button" value="Cancel" accesskey="c" name="btnclose">
                        </td>
                        <td width="42%">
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
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;</td>
        </tr>
        <tr>
            <td align="center" colspan="2" width="100%">
                <!--#Include virtual="../../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
