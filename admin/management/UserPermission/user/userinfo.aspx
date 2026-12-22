<%@ Page Language="vb" AutoEventWireup="false" Inherits="admin.UserInfo" MasterPageFile="~/MPadminMain.master"
    CodeFile="UserInfo.aspx.vb" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="/../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
                size="1">&nbsp;Management&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif"
                    border="0"><font face="arial" size="1">&nbsp;User </font></font>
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
                        <td class="smlheading" valign="top" width="18%">
                            Login Name
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            First Name
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Middle Name
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Last Name
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:TextBox ID="txtuser" CssClass="fr2" MaxLength="20" Width="75px" runat="server"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtfname" CssClass="fr2" MaxLength="20" Width="75px" runat="server"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtmname" CssClass="fr2" MaxLength="20" Width="75px" runat="server"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtlname" CssClass="fr2" MaxLength="20" Width="75px" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="10%">
                            Agency
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Branch
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Group Name
                        </td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:DropDownList ID="ddlAgency" runat="server" CssClass="fr2" DataTextField="agencyname"
                                DataValueField="agencyid" AutoPostBack="true">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlgroup" runat="server" CssClass="fr2" DataTextField="groupname"
                                DataValueField="groupid">
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif"
                                AlternateText="Search"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">
            </td>
        </tr>
        <tr>
            <td height="1" colspan="2" bgcolor="#000000" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">
            </td>
        </tr>
        <tr>
            <td height="300" valign="top" colspan="2" bgcolor="#ffffff" width="100%">
                <asp:DataGrid ID="dguser" runat="server" Width="100%" DataKeyField="userid" HeaderStyle-BackColor="#eeeeee"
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
                            <ItemStyle CssClass="grid-edit-column" VerticalAlign="Top" Width="7%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" runat="server" NavigateUrl='editusermas.aspx?flg=1' ImageUrl="../../../images/new.gif"
                                    Visible='<%#Session("IsAddAllowed")%>'></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.userid")%>'></asp:Label>
                                <asp:HyperLink ID="hledit" runat="server" Visible='<%#Session("IsEditAllowed")%>'
                                    ImageUrl="../../../images/icon-pencil.gif"></asp:HyperLink>
                                <img src="/images/0x0.gif" width="3" border="0">
                                <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                    Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete"
                                    CausesValidation="False" ID="cmddel"></asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Linkbutton1" runat="server" Text='Employee Name' CommandArgument="Imagebutton1"
                                    CommandName="fname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="Imagebutton1" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="Imagebutton1" CausesValidation="False" CommandName="fname"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label1" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "empname")%>'
                                    runat="server" />
                                <asp:Label ID="Label2" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.empname") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbuser" runat="server" Text='Login Name' CommandArgument="ibuser"
                                    CommandName="username" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibuser" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibuser" CausesValidation="False" CommandName="username"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbluser" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "username")%>'
                                    runat="server" />
                                <asp:Label ID="hdnuser" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.username") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbranch" runat="server" Text='Branch ' CommandArgument="ibbranch"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbranch" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibbranch" CausesValidation="False" CommandName="branchname"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbranch" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                    runat="server" />
                                <asp:Label ID="hdnbranch" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbgroup" runat="server" Text='Group Name' CommandArgument="ibgroup"
                                    CommandName="groupname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibgroup" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibgroup" CausesValidation="False" CommandName="groupname"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblgroup" Width="120px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "groupname")%>'
                                    runat="server" />
                                <asp:Label ID="hdngroup" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.groupname") %>'
                                    Visible="False" />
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
    </table>
</asp:Content>
