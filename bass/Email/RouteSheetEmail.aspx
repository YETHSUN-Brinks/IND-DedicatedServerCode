<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.RouteSheet" CodeFile="RouteSheetEmail.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;<a title="Home" href="../default.aspx">Home</a></font>&nbsp;<img alt=""
            hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;RouteSheet&nbsp;</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server">Print Out Route Sheet </asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Run Date <font color="red"><b>*</b></font></span></td>
            <td style="height: 21px" valign="top">
                <asp:TextBox ID="rundate" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvrundate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter date" ControlToValidate="rundate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005"
                        ControlToValidate="rundate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Branch<font color="red"> <b>*</b></font></span></td>
            <td style="height: 19px" valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack="true" CssClass="fr2"
                    DataTextField="branchname" DataValueField="branchid">
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Run No<font color="red"> <b>*</b></font></span></td>
            <td valign="top">
                <asp:checkboxlist ID="ddlrunno" runat="server" CssClass="normalTextSmaller" DataTextField="runno"
                    DataValueField="dailyrunid" RepeatDirection="Horizontal" RepeatColumns="5">
                </asp:checkboxlist>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">View In</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlview" runat="server" CssClass="fr2">
                    <asp:ListItem>PDF</asp:ListItem>
                    <asp:ListItem>HTML</asp:ListItem>
                    <asp:ListItem>Excel</asp:ListItem>
                </asp:DropDownList>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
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
                        <td width="24%">
                            &nbsp;</td>
                        <td valign="top" align="left">
                            <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server"
                                style="width: 92px; height: 24px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                                    id="btnclose" style="width: 92px; height: 24px" accesskey="C" type="button" value="Cancel"
                                    name="btnclose" onclick="cancelme('../default.aspx');"></td>
                        <td valign="top" align="left">
                        </td>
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
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <!--#Include virtual="../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
