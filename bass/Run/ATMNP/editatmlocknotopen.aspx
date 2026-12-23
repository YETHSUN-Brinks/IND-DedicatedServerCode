<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.EditAtmLockNotOpen" CodeFile="EditAtmLockNotOpen.aspx.vb"  MasterPageFile="~/MPBASSMain.master"%>
<asp:Content ContentPlaceHolderID=CPH1 runat=server  ID="c1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Lock&nbsp;</font><IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" runat="server" ID="Content1">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <asp:Label ID="lblbranch" CssClass="normalTextSmallerBold" Text="Branch" Visible="True"
                    runat="server"></asp:Label>
            </td>
            <td valign="top" width="75%">
                <asp:DropDownList ID="ddlbranch" runat="server" DataTextField="branchname" AutoPostBack="True"
                    DataValueField="branchid" CssClass="fr2">
                </asp:DropDownList>&nbsp;
                <asp:RangeValidator ID="Rangevalidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select branch " ControlToValidate="ddlbranch"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Customer <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlcustomer" AutoPostBack="True" runat="server" CssClass="fr2"
                    DataTextField="customername" DataValueField="customerid">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('<%=Application("APPLICATION_PATH")%>/management/branch/bcust/editbranchcustomer.aspx?flg=3&amp;su=')">
                    <img alt="Add New Customer" src="../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="reqcustomer" ControlToValidate="ddlcustomer" runat="server"
                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Customer Name"
                    MaximumValue="99999" MinimumValue="1"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Atm <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlatm" runat="server" CssClass="fr2" DataTextField="atmnumber"
                    DataValueField="atmid">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('<%=Application("APPLICATION_PATH")%>/management/atm/atm/editatm.aspx?flg=3&amp;su=')">
                    <img alt="Add New Atm" src="../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="Rangevalidator2" ControlToValidate="ddlatm" runat="server"
                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Select Atm"
                    MaximumValue="99999" MinimumValue="1"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">From Date<font color="red"> <b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtfromdate" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator26" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter date" ControlToValidate="txtfromdate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper from date Ex. 01/02/2005"
                        ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">To Date<font color="red"> <b>*</b></font></span></td>
            <td valign="top">
                <asp:TextBox ID="txttodate" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator1" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter date" ControlToValidate="txttodate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="Regularexpressionvalidator1" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter proper to date Ex. 01/02/2005" ControlToValidate="txttodate"
                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2" MaxLength="250" TextMode="MultiLine"
                    Rows="4" Width="320"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" Enabled="False" MaxLength="40"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" Enabled="False" MaxLength="40"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                        </td>
                        <td valign="top" align="left" width="15%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td valign="top" align="left" width="10%">
                            <input accesskey="c" type="button" onclick="cancelme('atmlocknotopen.aspx')" value="Cancel">
                        </td>
                        <td width="50%">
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
                <table>
                    <tr>
                        <td valign="top" align="left">
                            <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
                            <asp:Label ID="lblquery" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblmsg" runat="server" Font-Bold="True" ForeColor="#ff0033"></asp:Label>&nbsp;
                            <input id="checkprocess" runat="server" type="hidden" name="checkprocess">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
