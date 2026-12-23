<%@ Reference Control="~/usercontrols/pagecount.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MPBASSMain.master"
    Inherits="BASS.BurialBranchMaster" CodeFile="BurialBranchMaster.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Branch<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Location<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                        border="0">&nbsp;Branch Customer Allocation</font>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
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
                            State
                        </td>
                        <td class="smlheading" valign="top" width="18%">
                            Burial Bank
                        </td>
                        <td class="smlheading" valign="top" width="18%">
                            Location
                        </td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:DropDownList ID="ddlState" runat="server" CssClass="fr2" DataTextField="statename"
                                DataValueField="stateid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlBankName" runat="server" CssClass="fr2" DataTextField="bankname"
                                DataValueField="burialbankid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtLocation" runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" AccessKey="S" ImageUrl="../images/search1.gif"
                                AlternateText="Search"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="300" valign="top" colspan="2" bgcolor="#ffffff">
                <asp:GridView ID="gvBurialBranch" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderWidth="0 px"
                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True" PageSize="20" ShowHeaderWhenEmpty="true">
                    <HeaderStyle Height="30px" Font-Bold="True" BackColor="Gray" CssClass="grid-header" VerticalAlign="Middle" HorizontalAlign="Left"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <RowStyle Height="25px" HorizontalAlign="left" Width="120px" VerticalAlign="Middle" CssClass="grid-first-item normalTextSmaller" />
                    <AlternatingRowStyle CssClass="grid-alternate-item normalTextSmaller"></AlternatingRowStyle>
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <asp:ImageButton ID="imgAdd" AccessKey="A" ImageUrl="../Images/new.gif" runat="server" Height="20px" ToolTip="Add New"
                                     Visible='<%# Session("IsAddAllowed")%>' PostBackUrl="~/BurialBranchMaster/editBurialBranchMaster.aspx?flg=1" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:ImageButton ID="imgEdit" ImageUrl="../Images/icon-pencil.gif" runat="server" ToolTip="Edit Record"
                                    Visible='<%# Session("IsEditAllowed")%>'
                                    CommandArgument='<%# CType(Container,GridViewRow).RowIndex %>' CommandName="btnEdit" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField SortExpression="location" HeaderText="Location">
                            <ItemTemplate>
                                <asp:Label ID="lblburialbankbranchid" runat="server" Visible="false" Text='<%# DataBinder.Eval(Container,"DataItem.burialbankbranchid")%>'></asp:Label>
                                <asp:Label ID="lblLocation" CssClass="" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.location")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField SortExpression="statename" HeaderText="State Name">
                            <ItemTemplate>
                                <asp:Label ID="lblStateid" runat="server" Visible="false" Text='<%# DataBinder.Eval(Container,"DataItem.stateid")%>'></asp:Label>
                                <asp:Label ID="lblState" CssClass="" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.statename")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField SortExpression="BankName" HeaderText="Bank Name">
                            <ItemTemplate>
                                <asp:Label ID="lblBurialBankID" runat="server" Visible="false" Text='<%# DataBinder.Eval(Container,"DataItem.burialbankid")%>'></asp:Label>
                                <asp:Label ID="lblBankname" CssClass="" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.Bankname")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField SortExpression="Solid" HeaderText="SOL ID">
                            <ItemTemplate>
                                <asp:Label ID="lblSolid" CssClass="" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.solid")%>'></asp:Label>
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
                <!--#Include virtual="../includes/hotkeylist.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
