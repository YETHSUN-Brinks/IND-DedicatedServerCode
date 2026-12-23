<%@ Reference Control="~/usercontrols/pagecount.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MPBASSMain.master"
    Inherits="BASS.BurialBranchMapping" CodeFile="BurialBranchMapping.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../default.aspx" title="Home">Home</a></font>&nbsp;<img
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
                            Branch
                        </td>
                        <td class="smlheading" valign="top" width="18%">
                            Bank Name
                        </td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlBankName" runat="server" CssClass="fr2" DataTextField="bankname"
                                DataValueField="burialbankid">
                            </asp:DropDownList>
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
                <%--<asp:GridView ID="gvBurialBranch" runat="server" AutoGenerateColumns="false" Width="100%">--%>
                <asp:GridView ID="gvBurialBranch" runat="server" Width="100%" 
                    HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                    BorderWidth="0 px" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana"
                    AllowSorting="True" BorderColor="#ffffff" AllowPaging="True" PageSize="20" ShowHeaderWhenEmpty="true">
                    <HeaderStyle Font-Bold="True" BackColor="Gray" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <RowStyle HorizontalAlign="left" Width="120px" VerticalAlign="Top" CssClass="grid-first-item normalTextSmaller"/>
                    <AlternatingRowStyle cssclass="grid-alternate-item normalTextSmaller"></AlternatingRowStyle>
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                    <tr>
                                        <td width="10%" align="left">
                                            <asp:HyperLink ID="hladd" AccessKey="A" runat="server" NavigateUrl='editBurialBranchMapping.aspx?flg=1'
                                                Visible='<%# Session("IsAddAllowed")%>' ImageUrl="../images/new.gif" Text="Add"></asp:HyperLink>
                                        </td>
                                        <td width="45%" valign="top">
                                            <asp:LinkButton ID="lnkBranchName" runat="server" Text='Branch' CommandArgument="ibGAN"
                                                CommandName="BranchName" OnClick="SortMe"></asp:LinkButton>
                                        </td>
                                        <td width="45%" valign="top">
                                            <asp:LinkButton ID="lnkBankName" runat="server" Text='Bank Name' CommandArgument="ibGAN"
                                                CommandName="BankName" OnClick="SortMe"></asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                    <tr>
                                        <td width="10%" align="left">
                                            <asp:ImageButton ID="imgEdit" ImageUrl="~/Images/icon-pencil.gif" runat="server" Visible='<%# Session("IsEditAllowed")%>' 
                                                CommandArgument='<%# CType(Container,GridViewRow).RowIndex %>' CommandName="btnEdit" />
                                        </td>
                                        <td width="45%" valign="top">
                                            <asp:Label ID="lblBranchid" runat="server" Visible="false" Text='<%# DataBinder.Eval(Container,"DataItem.branchid")%>'></asp:Label>
                                            <asp:Label ID="lblBranch" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.BranchName")%>'></asp:Label>
                                        </td>
                                        <td width="45%" valign="top">
                                            <asp:Label ID="lblBankNameid" runat="server" Visible="false" Text='<%# DataBinder.Eval(Container,"DataItem.burialBankID")%>'></asp:Label>
                                            <asp:Label ID="lblBankName" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.BankName")%>'></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <asp:Label ID="lblBranchIDselected" Visible="false" runat="server" Text=""></asp:Label>
                <asp:Label ID="lblBankIDselected" Visible="false" runat="server" Text=""></asp:Label>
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
