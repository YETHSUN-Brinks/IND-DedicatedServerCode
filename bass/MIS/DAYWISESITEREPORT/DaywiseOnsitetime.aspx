<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.Service" CodeFile="DaywiseOnsitetime.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;MIS&nbsp;</font>
            <img
            alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Daywise Report&nbsp;</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server">Daywise Report</asp:Label></td>
        </tr>
        <tr>
            <td valign="top" width="100%" colspan="2">
                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Branch<font color="red"> <b></b></font></span>
                        </td>
                        <td valign="top" width="62%">
                            <asp:CheckBoxList ID="Chklbranch" runat="server" CssClass="normalTextSmaller" DataTextField="branchname"
                                DataValueField="branchid" RepeatColumns="4">
                            </asp:CheckBoxList>
                        </td>
                        <td valign="middle" width="13%">
                            <asp:CheckBox ID="Chkallbranch" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                                onclick="javascript:SelectAll(this.checked,this.id,'Chklbranch');"></asp:CheckBox></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">From Date <font color="red"><b>*</b></font></span></td>
            <td style="height: 21px" valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtfromdate" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvfromdate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter date" ControlToValidate="txtfromdate"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revfromdate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005" ControlToValidate="txtfromdate"
                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">To Date <font color="red"><b>*</b></font></span></td>
            <td style="height: 21px" valign="top">
                <asp:TextBox ID="txttodate" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvtodate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter date" ControlToValidate="txttodate">
                </asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revtodate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005" ControlToValidate="txttodate"
                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">On Site From Time(HH:MM)<font color="red"><b></b></font></span></td>
            <td style="height: 21px" valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtfromtime" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:RegularExpressionValidator ID="rxv" ControlToValidate="txtfromtime" CssClass="normalTextSmaller" runat="server"
            Display="Dynamic" ErrorMessage="Please Enter Proper Time HH:MM" ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])">
           </asp:RegularExpressionValidator>
               <%-- <asp:RangeValidator ID="rvfromtime" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter from time Time in minutes" ControlToValidate="txtfromtime"
                    MaximumValue="1000" MinimumValue="1" Type="Integer">
                </asp:RangeValidator>--%>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">On Site To Time(HH:MM)<font color="red"><b></b></font></span></td>
            <td style="height: 21px" valign="top">
                <asp:TextBox ID="txttotime" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="txttotime" CssClass="normalTextSmaller" runat="server"
            Display="Dynamic" ErrorMessage="Please Enter Proper Time HH:MM" ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])">
           </asp:RegularExpressionValidator>
             <%--   <asp:RangeValidator ID="rvtotime" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter to time Time in minutes" ControlToValidate="txttotime"
                    MaximumValue="1000" MinimumValue="1" Type="Integer">
                </asp:RangeValidator>--%>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
            </td>
            <td style="height: 21px" valign="top" bgcolor="#eeeeee">
            <asp:RadioButton ID="pretime" runat="server" Text="Premise Time" GroupName="time" 
                    class="normalTextSmallerbold" Checked="True"   />
            <asp:RadioButton ID="traveltime" runat="server" Text="Travel Time" GroupName="time" class="normalTextSmallerbold"   />
            </td>
        </tr>

        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Report Type</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" >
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
                                    name="btnclose" onclick="cancelme('../../default.aspx');"></td>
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
                <!--#Include virtual="../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
