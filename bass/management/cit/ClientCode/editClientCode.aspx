<%@ Page Title="Edit Client Code" Language="VB" MasterPageFile="~/MPBASSMain.master"
    AutoEventWireup="false" CodeFile="editClientCode.aspx.vb" Inherits="management_cit_ClientCode_editClientCode" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Master<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Client Code</font>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table class="tan-border" cellspacing="0" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server" Text="Edit Client Code"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" style="width:100px">
                <span class="normalTextSmallerBold">Billing Customer <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" colspan="2">
                <asp:DropDownList ID="ddlBilltocustomer" runat="server" AutoPostBack="true" DataValueField="billtocustomerid"
                    DataTextField="BillTocustomer" CssClass="fr2">
                </asp:DropDownList>
                <asp:RangeValidator ID="RngddlBilltocustomer" runat="server" CssClass="normalTextSmaller"
                    Type="integer" MaximumValue="999999" MinimumValue="1" ControlToValidate="ddlBilltocustomer"
                    ErrorMessage="Please select Billing Customer " Display="Dynamic"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <span class="normalTextSmallerBold">Service Customer <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee" colspan="2">
                <asp:DropDownList ID="ddlCustomer" runat="server" AutoPostBack="true" DataValueField="CustomerID"
                    DataTextField="Customername" CssClass="fr2">
                </asp:DropDownList>
                <asp:RangeValidator ID="RngddlCustomer" runat="server" CssClass="normalTextSmaller"
                    Type="integer" MaximumValue="999999" MinimumValue="1" ControlToValidate="ddlCustomer"
                    ErrorMessage="Please select Service Customer " Display="Dynamic"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblLocation" runat="server">Client Code</asp:Label><font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" colspan="2" style="vertical-align: top">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <table width="100%">
                            <tr>
                                <td style="width:150px">
                                    <span class="normalTextSmallerbold">Client Code</span>
                                </td>
                                <td>
                                    <span class="normalTextSmallerbold">ICash ID</span>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:TextBox ID="txtClientCode" runat="server" CssClass="fr2" MaxLength="200"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtICashID" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox>
                                    <asp:Button ID="btnAddClientCode" runat="server" Text="Add" CausesValidation="false" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" bgcolor="#eeeeee">
                                    <asp:ListBox ID="lstcustomerid" runat="server" Height="200px" Width="300px"></asp:ListBox>
                                    <asp:Button ID="btnRemoveClientCode" runat="server" Text="Remove" CausesValidation="false" />
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Modified On </asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td colspan="3">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="3">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                            &nbsp;
                        </td>
                        <td valign="top" align="left" width="8%">
                            <asp:Button ID="btnSubmit" runat="server" Text="Submit" AccessKey="s" />
                        </td>
                        <td valign="top" align="left" width="10%">
                            <asp:Button ID="btnClose" runat="server" Text="Close" AccessKey="c" CausesValidation="false" />
                        </td>
                        <td width="42%">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="3">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="3">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="center">
                <!--#Include virtual="../../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
        <tr>
            <td align="center" width="100%" colspan="2">
                <!--#include File="../../../includes/footer.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
