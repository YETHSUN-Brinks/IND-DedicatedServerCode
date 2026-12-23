<%@ Reference Control="~/usercontrols/pagecount.ascx" %>

<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="SLATypeList.aspx.vb" Inherits="BASS.management_SLA_SLATypeList" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="server">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Branch<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;SLA List</font>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0">
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="20%">
                            Billing Customer
                        </td>
                        <td class="smlheading" valign="top" width="20%">
                            Service Customer
                        </td>
                        <td class="smlheading" valign="top" width="20%">
                            SLA Type
                        </td>
                        <td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:DropDownList ID="ddlBillTocust" runat="server" CssClass="fr2" DataTextField="billtocustomer"
                                DataValueField="billtocustomerid" AutoPostBack="true">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlServiceCust" runat="server" CssClass="fr2" DataTextField="customername"
                                DataValueField="customerid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtSLAtype" runat="server" CssClass="fr2"></asp:TextBox>
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../images/search1.gif"
                                AlternateText="Search" AccessKey="S"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
            </td>
            <tr>
                <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">
                </td>
            </tr>
            <%--<tr>
                <td height="1" colspan="2" bgcolor="#000000" valign="top">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1" />
                </td>
            </tr>--%>
            <tr>
                <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                    <asp:DataGrid ID="dgsla" DataKeyField="SLAid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                        EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                        CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                        BorderColor="#ffffff" AllowPaging="True">
                        <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                        <PagerStyle CssClass="smlheading"></PagerStyle>
                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle CssClass="grid-edit-column" Width="7%"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:HyperLink ID="hladd" runat="server" NavigateUrl='SLAedit.aspx?flg=1&lnk=SLAlist.aspx'
                                        ImageUrl="../../images/new.gif" Visible='<%#Session("IsAddAllowed")%>' AccessKey="a"></asp:HyperLink>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.slaid")%>'></asp:Label>
                                    <asp:HyperLink ID="hledit" runat="server" Visible='<%#Session("IsEditAllowed")%>'
                                        ImageUrl="../../images/icon-pencil.gif" AccessKey="e"></asp:HyperLink>
                                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
                                    <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../images/icon-delete.gif"
                                        Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete"
                                        CausesValidation="False" ID="cmddel"></asp:ImageButton>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Center" Width="23%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="23%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbbilltoCust" runat="server" Text='Billing Customer' CommandArgument="ibbilltoCust"
                                        CommandName="billtoCust" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibbilltocustomer" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                        Visible="False" CommandArgument="ibbilltoCust" CausesValidation="False" CommandName="billtoCust"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblbilltoCust" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "billtoCust")%>'
                                        Visible="True" />
                                    <asp:Label ID="hdnbilltoCust" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.billtoCust")%>'
                                        Visible="False" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Center" Width="23%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="23%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="LbServiceCust" runat="server" Text='Service Customer' CommandArgument="IbServiceCust"
                                        CommandName="ServiceCust" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="IbServiceCust" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                        Visible="False" CommandArgument="IbServiceCust" CausesValidation="False" CommandName="ServiceCust"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbServiceCust" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ServiceCust")%>'
                                        Visible="True" />
                                    <asp:Label ID="hdnServiceCust" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.ServiceCust")%>'
                                        Visible="False" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Center" Width="23%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="23%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbSLAtype" runat="server" Text='SLA Type' CommandArgument="ibSLAType"
                                        CommandName="SLAtype" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibSLAtype" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="False" CommandArgument="ibSLAtype" CausesValidation="False" CommandName="SLAtype"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label3" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SLAtype")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                        </Columns>
                    </asp:DataGrid>
                </td>
            </tr>
            <tr>
                <td valign="top" colspan="2" width="100%">
                    <BA:PagePosition ID="PagePosition" Visible="True" runat="server" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:ValidationSummary ID="vsmessage" runat="server" DisplayMode="List" EnableClientScript="True"
                        HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary>
                </td>
            </tr>
            <tr>
                <td valign="top" colspan="2" align="center">
                    <!--#Include virtual="../../includes/hotkeylist.inc"-->
                </td>
            </tr>
    </table>
</asp:Content>
