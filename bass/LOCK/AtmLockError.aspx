<%@ Page Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="AtmLockError.aspx.vb" Inherits="LOCK_AtmLockError" title="Untitled Page" %>
<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Branch&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Lock Error</font>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="10%">
                            Branch Name
                        </td>
                        <td class="smlheading" valign="top" width="15%">
                            Atm Id
                        </td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" DataValueField="branchid" DataTextField="branchname"
                                runat="server">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtatmid" runat="server" CssClass="fr2" MaxLength="100"> 	</asp:TextBox>
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../images/search1.gif" AlternateText="Search"
                                AccessKey="S"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
            </td>
            <tr>
                <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
            </tr>
        <tr>
            <td height="1" colspan="2" bgcolor="#000000" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
        </tr>
        <tr>
            <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                <asp:DataGrid ID="dgatm" runat="server" Width="100%" DataKeyField="dailyrunatmid"
                    HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="False">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbranchname" runat="server" Text='Branch Name' CommandArgument="ibbranchname"
                                    CommandName="branchname" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibbranchname" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                    Visible="false" CommandArgument="ibbranchname" CausesValidation="False" CommandName="branchname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbllbbranchname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbtelephone" runat="server" Text='Atm Id' CommandArgument="ibtelephone"
                                    CommandName="atmnumber" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibtelephone" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                    Visible="false" CommandArgument="ibtelephone" CausesValidation="False" CommandName="atmnumber"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label4" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbcityname" runat="server" Text='Run No' CommandArgument="ibcityname"
                                    CommandName="runno" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibcityname" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                    Visible="false" CommandArgument="ibcityname" CausesValidation="False" CommandName="runno"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label5" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.runno")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbstatename" runat="server" Text='Run Date' CommandArgument="ibstatename"
                                    CommandName="fromdate" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibstatename" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                    Visible="false" CommandArgument="ibstatename" CausesValidation="False" CommandName="fromdate"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label6" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.rundate")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Linkbutton1" runat="server" Text='Error No/Description' CommandArgument="ibstatename"
                                    CommandName="fromdate" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="Imagebutton1" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                    Visible="false" CommandArgument="ibstatename" CausesValidation="False" CommandName="fromdate"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text="Error" Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" width="100%">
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
                <!--#Include virtual="../includes/hotkeylist.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
