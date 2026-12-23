<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.atmEntrance" CodeFile="atmEntrance.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="Content2" runat="server"> 
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Atm
                &nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Atm Entrance</font>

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
                        <td class="smlheading" valign="top" width="20%" align="left">
                            Entrance</td>
                        <td class="smlheading" valign="top" width="20%" align="left">
                            Remarks</td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:TextBox ID="txtatmEntrance" runat="server" CssClass="fr2"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2"></asp:TextBox>
                        </td>
                        <td>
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
                <asp:DataGrid ID="dgatmEntrance" DataKeyField="atmEntranceid" runat="server" Width="100%"
                    HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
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
                                <asp:HyperLink ID="hladd" AccessKey="A" runat="server" NavigateUrl='editatmEntrance.aspx?flg=1'
                                    ImageUrl="../../../images/new.gif" Visible='<%#Session("IsAddAllowed")%>'></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.atmEntranceid")%>'></asp:Label>
                                <asp:HyperLink ID="hledit" AccessKey="E" runat="server" Visible='<%#Session("IsEditAllowed")%>'
                                    ImageUrl="../../../images/icon-pencil.gif"></asp:HyperLink>
                                <img src="/images/0x0.gif" width="3" border="0">
                                <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                    Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete"
                                    CausesValidation="False" ID="cmddel"></asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="46.5%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="46.5%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbatmEntrance" runat="server" Text='ATM Entrance' CommandArgument="ibAtmEntrance"
                                    CommandName="atmEntrance" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibatmEntrance" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibatmEntrance" CausesValidation="False" CommandName="atmEntrance"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label3" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmEntrance")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="46.5%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="46.5%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbremarks" runat="server" Text='Remarks' CommandArgument="ibremarks"
                                    CommandName="remarks" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibremarks" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibremarks" CausesValidation="False" CommandName="remarks"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label4" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.remarks")%>'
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
                <asp:ValidationSummary ID="vsmessage" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="List" EnableClientScript="True" HeaderText="We have found following Errors."
                    ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td align="center" colspan="2" width="100%">
                <!--#Include virtual="../../../includes/hotkeylist.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
