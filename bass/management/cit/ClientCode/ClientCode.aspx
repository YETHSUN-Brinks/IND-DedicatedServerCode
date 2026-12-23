<%@ Page Title="Client Code" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="ClientCode.aspx.vb" Inherits="management_cit_ClientCode_ClientCode" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Master<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Client Code</font>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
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
                        <td class="smlheading" valign="top" width="18%">
                            Service Customer
                        </td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:DropDownList ID="ddlBilltocustomer" runat="server" CssClass="fr2" DataTextField="billtocustomer"
                                DataValueField="billtocustomerid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlcustomer" runat="server" CssClass="fr2" DataTextField="customername"
                                DataValueField="customerid">
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" AccessKey="S" ImageUrl="~/Images/search1.gif"
                                AlternateText="Search"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="300" valign="top" colspan="2" bgcolor="#ffffff">
                <asp:GridView ID="gvClientCodes" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderWidth="0 px"
                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True" PageSize="20" ShowHeaderWhenEmpty="true">
                    <HeaderStyle Height="30px" Font-Bold="True" BackColor="Gray" CssClass="grid-header"
                        VerticalAlign="Middle" HorizontalAlign="Left"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <RowStyle Height="25px" HorizontalAlign="left" Width="120px" VerticalAlign="Middle"
                        CssClass="grid-first-item normalTextSmaller" />
                    <AlternatingRowStyle CssClass="grid-alternate-item normalTextSmaller"></AlternatingRowStyle>
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <asp:ImageButton ID="imgAdd" AccessKey="A" ImageUrl="~/Images/new.gif" runat="server"
                                    Height="20px" ToolTip="Add New" Visible='<%# Session("IsAddAllowed")%>' PostBackUrl="~/ClientCode/editClientCode.aspx?flg=1" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:ImageButton ID="imgEdit" ImageUrl="~/Images/icon-pencil.gif" runat="server"
                                    ToolTip="Edit Record" Visible='<%# Session("IsEditAllowed")%>' CommandArgument='<%# CType(Container,GridViewRow).RowIndex %>'
                                    CommandName="btnEdit" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField SortExpression="BilltoCustomer" HeaderText="BilltoCustomer">
                            <ItemTemplate>
                                <asp:Label ID="lblBillTocustomer" CssClass="" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.billtocustomer")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField SortExpression="customername" HeaderText="Customer">
                            <ItemTemplate>
                                <asp:Label ID="lblCustomer" CssClass="" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.customername")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField SortExpression="ClientCode" HeaderText="Client Code">
                            <ItemTemplate>
                                <asp:Label ID="lblClientCodeID" runat="server" Visible="false" Text='<%# DataBinder.Eval(Container,"DataItem.ClientCodeID")%>'></asp:Label>
                                <asp:Label ID="lblClientCode" CssClass="" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.ClientCode")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="10%" colspan="5">
                            &nbsp;
                        </td>
                        <td width="60%">
                            <asp:Label ID="lblpagecount" runat="server" CssClass="normalTextSmaller"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="center">
                <!--#Include virtual="../../../includes/hotkeylist.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
