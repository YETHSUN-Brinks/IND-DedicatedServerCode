<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.atmRejReason" CodeFile="atmRejReason.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
 <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Stop HandOver/TakeOver<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Reject Reason</font> 
                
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
                            Reject Reason</td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:TextBox ID="txtatmReason" runat="server" CssClass="fr2"></asp:TextBox>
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
            <td>
                <asp:DataList ID="dgatmReason" runat="server" BorderColor="#ffffff" Font-Names="verdana"
                    CellSpacing="0" CellPadding="2" BorderStyle="None" ShowFooter="true" EnableViewState="True"
                    HeaderStyle-BackColor="#eeeeee" HeaderStyle-ForeColor="#ffffff" Width="100%"
                    DataKeyField="rejectedreasonid">
                    <HeaderStyle CssClass="grid-header" Font-Bold="True"></HeaderStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item" BackColor="#eeeeee"></AlternatingItemStyle>
                    <HeaderTemplate>
                        <table cellspacing="2" cellpadding="1" width="100%" border="0">
                            <tr>
                                <td width="15%">
                                    <asp:HyperLink ID="hladd" AccessKey="A" runat="server" NavigateUrl='editatmRejReason.aspx?flg=1'
                                        ImageUrl="../../../images/new.gif" Visible='<%#Session("IsAddAllowed")%>'></asp:HyperLink></td>
                                <td width="40%">
                                    <asp:LinkButton ID="lbatmReason" runat="server" Text='ATM Reject Reason' CommandArgument="ibatmReason"
                                        CommandName="rejectedreason" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibatmReason" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" OnClick="SortMe" CommandArgument="ibatmReason" CausesValidation="False"
                                        CommandName="rejectedreason"></asp:ImageButton>
                                </td>
                                <td width="40%">
                                    <asp:LinkButton ID="lbremarks" runat="server" Text='Remarks' CommandArgument="ibremarks"
                                        CommandName="remarks" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibremarks" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" OnClick="SortMe" CommandArgument="ibremarks" CausesValidation="False"
                                        CommandName="remarks"></asp:ImageButton>
                                </td>
                            </tr>
                        </table>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <table cellspacing="2" cellpadding="1" width="100%" border="0">
                            <tr>
                                <td width="15%">
                                    <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.rejectedreasonid")%>'></asp:Label>
                                    <asp:HyperLink ID="hledit" AccessKey="E" runat="server" Visible='<%#Session("IsEditAllowed")%>'
                                        ImageUrl="../../../images/icon-pencil.gif"></asp:HyperLink>
                                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
                                    <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                        Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete"
                                        CausesValidation="False" ID="cmddel"></asp:ImageButton>
                                </td>
                                <td width="40%">
                                    <asp:Label ID="Label3" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.rejectedreason")%>'
                                        Visible="False" />
                                    <asp:LinkButton runat="server" ID="lbreason" Text='<%# DataBinder.Eval(Container, "DataItem.rejectedreason")%>'
                                        CommandName="select"></asp:LinkButton>
                                </td>
                                <td width="40%">
                                    <asp:Label ID="lblremarks" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.remarks")%>'
                                        Visible="True" />
                                </td>
                            </tr>
                        </table>
                    </ItemTemplate>
                    <SelectedItemTemplate>
                        <table cellspacing="2" cellpadding="1" class="normalTextSmaller" width="100%" border="0">
                            <tr>
                                <td width="15%">
                                    <asp:Label ID="hdnlbllocid1" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.rejectedreasonid")%>'></asp:Label>
                                    <asp:HyperLink ID="hledit1" AccessKey="E" runat="server" Visible='<%#Session("IsEditAllowed")%>'
                                        ImageUrl="../../../images/icon-pencil.gif"></asp:HyperLink>
                                    <img src="/images/0x0.gif" width="3" border="0">
                                    <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                        Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete"
                                        CausesValidation="False" ID="cmddel1"></asp:ImageButton>
                                </td>
                                <td width="40%">
                                    <asp:LinkButton runat="server" ID="lblatmreason" Text='<%# DataBinder.Eval(Container, "DataItem.rejectedreason")%>'></asp:LinkButton>
                                </td>
                                <td width="40%">
                                    <asp:Label runat="server" ID="lblrem" Text='<%# DataBinder.Eval(Container, "DataItem.remarks")%>'></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="15%">
                                </td>
                                <td colspan="2">
                                    <table cellspacing="2" cellpadding="1" width="100%" bgcolor="#ffffff" border="0">
                                        <tr>
                                            <td valign="top" width="100%">
                                                <asp:DataList ID="dgatmReason1" runat="server" BorderColor="#ffffff" Font-Names="Verdana"
                                                    CellSpacing="0" OnItemDataBound="dgatmReason1_ItemDataBound" DataSource='<%# bindReject(DataBinder.Eval(Container.DataItem, "rejectedreasonid"))%>'
                                                    CellPadding="2" BorderStyle="Ridge" ShowFooter="True" Width="100%" HeaderStyle-BackColor="#eeeeee"
                                                    HeaderStyle-ForeColor="#ffffff" EnableViewState="True" GridLines="Both">
                                                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                                    <AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
                                                    <HeaderTemplate>
                                                        <table cellspacing="1" cellpadding="1" width="100%" border="0">
                                                            <tr>
                                                                <td width="15%">
                                                                    <asp:HyperLink ID="hladd1" AccessKey="A" runat="server" ImageUrl="../../../images/new.gif"
                                                                        NavigateUrl="<%# navigate%>" Visible='<%#Session("IsAddAllowed")%>'></asp:HyperLink>
                                                                    <asp:Label runat="server" ID="lblid" Visible="True" Text='<%#DataBinder.Eval(Container, "DataItem.rejectedreasonid")%>'></asp:Label>
                                                                </td>
                                                                <td width="40%">
                                                                    <asp:Label ID="lblchreason1" Text="Reason" runat="server"></asp:Label></td>
                                                                <td width="40%">
                                                                    <asp:Label ID="lblchremarks1" Text="Remarks" runat="server"></asp:Label></td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table cellspacing="2" class="normalTextSmaller" cellpadding="1" width="100%" border="0">
                                                            <tr>
                                                                <td width="15%">
                                                                    <asp:HyperLink ID="hledit2" AccessKey="A" runat="server" NavigateUrl='editatmRejReason.aspx?flg=1'
                                                                        ImageUrl="../../../images/icon-pencil.gif" Visible='<%#Session("IsAddAllowed")%>'></asp:HyperLink>
                                                                    <img src="/images/0x0.gif" width="3" border="0">
                                                                    <asp:ImageButton runat="server" ImageUrl="../../../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>'
                                                                        AlternateText="Delete" OnClick="RejectDelete" CommandName='<%# DataBinder.Eval(Container.DataItem,"rejectedreasonid")%>'
                                                                        CausesValidation="False" ID="cmddel2"></asp:ImageButton>
                                                                    <asp:Label runat="server" Visible="False" ID="lblrejectedid" Text='<%#DataBinder.Eval(Container, "DataItem.rejectedreasonid")%>'></asp:Label>
                                                                </td>
                                                                <td width="40%">
                                                                    <asp:Label ID="lblchreason" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.rejectedreason")%>'></asp:Label></td>
                                                                <td width="40%">
                                                                    <asp:Label ID="lblchremarks" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.remarks")%>'></asp:Label></td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </asp:DataList>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </SelectedItemTemplate>
                </asp:DataList>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="10%" colspan="5">
                            &nbsp;</td>
                        <td width="60%">
                            <asp:Label ID="lblpagecount" runat="server" CssClass="normalTextSmaller"></asp:Label>
                        </td>
                        <td width="40%" align="right">
                            <asp:DropDownList runat="server" ID="ddlpages" AutoPostBack="True">
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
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
