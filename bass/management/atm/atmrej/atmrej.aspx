<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.atmrej" CodeFile="atmrej.aspx.vb"  MasterPageFile="~/MPBASSMain.master"%>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
   &nbsp;&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;Management&nbsp;</font><img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial"
                    size="1">&nbsp;ATM&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                        border="0"><font face="arial" size="1">ATM Rejected</font></font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="20%">
                            Atm Id</td>
                        <td class="smlheading" valign="top" width="20%" align="left">
                            Branch</td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top" width="20%">
                            <asp:TextBox ID="txtatmid" runat="server" CssClass="fr4"></asp:TextBox>
                        </td>
                        <td valign="top" width="20%">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr4" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td width="60%">
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif"
                                AlternateText="Search" AccessKey="s"></asp:ImageButton>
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
                <asp:DataGrid ID="dgatm" DataKeyField="atmdetailid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff"
                    AllowPaging="True">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column"></ItemStyle>
                            <HeaderTemplate>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.atmdetailid")%>'></asp:Label>
                                <asp:HyperLink ID="hledit" AccessKey="p" runat="server" NavigateUrl='<%#GetUrl(DataBinder.Eval(Container, "DataItem.atmdetailid"),DataBinder.Eval(Container, "DataItem.statusid"))%>'
                                    Visible='<%#Session("IsEditAllowed")%>' ImageUrl="../../../images/icon-pencil.gif"></asp:HyperLink>
                                <img src="/images/0x0.gif" width="3" border="0">
                                <asp:ImageButton runat="server" AccessKey="c" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                    Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Cancel" CausesValidation="False"
                                    ID="cmddel" CommandName="Delete"></asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbranch" runat="server" Text='Branch' CommandArgument="ibbranch"
                                    CommandName="branchname" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibbranch" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibbranch" CausesValidation="False" CommandName="branchname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label4" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbatmid" runat="server" Text='Atm ID' CommandArgument="ibatmid"
                                    CommandName="atmnumber" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibatmid" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibatmid" CausesValidation="False" CommandName="atmnumber"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbstatus" runat="server" Text='Status' CommandArgument="ibstatus"
                                    CommandName="statusname" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibstatus" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="lbstatus" CausesValidation="False" CommandName="statusname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label3" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.statusname")%>'
                                    Visible="True" />
                                <asp:Label ID="lblstatusid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.statusid")%>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbreason" runat="server" Text='Reason' CommandArgument="ibreason"
                                    CommandName="RejectedReason" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibreason" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="lbreason" CausesValidation="False" CommandName="RejectedReason"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label5" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.RejectedReason")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Linkbutton1" runat="server" Text='Remarks' CommandArgument="ibreason"
                                    CommandName="Remarks" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="Imagebutton1" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="lbreason" CausesValidation="False" CommandName="Remarks"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label2" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Remarks")%>'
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
                <asp:ValidationSummary ID="vsmessage" runat="server" DisplayMode="List" CssClass="normalTextSmaller"
                    EnableClientScript="True" HeaderText="We have found following Errors." ShowSummary="True">
                </asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please enter ATM Handed Over date in (dd-mm-yyyy)"
                        Visible="False"></asp:Label></font></td>
        </tr>
        <tr>
            <td colspan="2" width="100%">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
</asp:Content>
