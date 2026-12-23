<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.atmtransfer" CodeFile="atmtransfer.aspx.vb"   MasterPageFile="~/MPBASSMain.master" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
      <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Stop HandOver/TakeOver<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Transfer History</font> 
                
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
                            From Branch</td>
                         <td class="smlheading" valign=top width =20%>To Branch</td>
                        <td class="smlheading" valign="top" width="20%">
                            ATM ID</td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList></td>
                            <td valign="top">
                            <asp:DropDownList ID="ddltobranch" runat="server" CssClass="fr2" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList></td>
                        <td valign="top">
                            <asp:TextBox ID="txtatmid" runat="server" CssClass="fr2"></asp:TextBox></td>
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
                <asp:DataGrid ID="dgatmtrans" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" DataKeyField="atmtransferid" ShowFooter="true" AutoGenerateColumns="False"
                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="10%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" AccessKey="A" runat="server" NavigateUrl='editatmtransfer.aspx?flg=1'
                                    ImageUrl="../../../images/new.gif" Visible='<%#Session("IsAddAllowed")%>'></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.oldatmid")%>'></asp:Label>
                                <asp:HyperLink ID="hlview" runat="server" ImageUrl="../../../Images/icon_detail.gif"></asp:HyperLink>
                                <asp:Label ID="hdntobid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.tobranchid")%>'></asp:Label>
                                <asp:Label ID="hdnnewano" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.newatmnumber")%>'></asp:Label>
                                <asp:Label ID="hdnoaid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.oldatmid")%>'></asp:Label>
                                <asp:HyperLink ID="hledit" AccessKey="p" runat="server" Visible='<%#CheckApprove(DataBinder.Eval(Container, "DataItem.isrejected"),DataBinder.Eval(Container, "DataItem.isapproved"))%>'
                                    ImageUrl="../../../images/approve.GIF"></asp:HyperLink>
                               <%-- <asp:HyperLink ID="hlereject" AccessKey="p" runat="server" Visible='<%#CheckReject(DataBinder.Eval(Container, "DataItem.isrejected"))%>'
                                    ImageUrl="../../../Images/icon-pencil-x.Gif"></asp:HyperLink>--%>
                                <asp:HyperLink ID="hltakeover" AccessKey="E" runat="server" Visible='<%#getTakeoverImg(DataBinder.Eval(Container, "DataItem.isrejected"),DataBinder.Eval(Container, "DataItem.isapproved")) %>'
                                    ImageUrl="../../../images/approve2.gif"></asp:HyperLink>
                                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
                                <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                    Visible='<%#getDeleteImg(DataBinder.Eval(Container, "DataItem.isrejected"),DataBinder.Eval(Container, "DataItem.isapproved"))%>' AlternateText="Delete" CommandName="Delete"
                                    CausesValidation="False" ID="cmddel"></asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbranch" runat="server" Text='From Branch' CommandArgument="ibbranch"
                                    CommandName="frombranchname" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibbranch" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibbranch" CausesValidation="False" CommandName="frombranchname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbranch" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.frombranchname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbtobranchname" runat="server" Text='To Branch' CommandArgument="ibtobranchname"
                                    CommandName="tobranchname" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibtobranchname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibtobranchname" CausesValidation="False" CommandName="tobranchname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                            <asp:Label ID="isreject" runat =server Visible =false Text='<%#DataBinder.Eval(Container, "DataItem.isrejected") %>'></asp:Label>
                                <asp:Label ID="lbltobranchname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.tobranchname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lboldatmnumber" runat="server" Text='Old ATM ID' CommandArgument="iboldatmnumber"
                                    CommandName="oldatmnumber" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="iboldatmnumber" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="iboldatmnumber" CausesValidation="False" CommandName="oldatmnumber"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbloldatmnumber" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.oldatmnumber")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbnewatmnumber" runat="server" Text='New ATM ID' CommandArgument="ibnewatmnumber"
                                    CommandName="newatmnumber" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibnewatmnumber" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibnewatmnumber" CausesValidation="False" CommandName="newatmnumber"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblnewatmnumber" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.newatmnumber")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="18%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="18%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbtransdt" runat="server" Text='Transfer Date' CommandArgument="ibtransdt"
                                    CommandName="transferdate" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibtransdt" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibtransdt" CausesValidation="False" CommandName="transferdate"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbltransdt" CssClass="normalTextSmaller" runat="server" Text='<%# getDate(DataBinder.Eval(Container, "DataItem.transferdate"))%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="18%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="18%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbtransreason" runat="server" Text='Transfer Reason' CommandArgument="ibtransreason"
                                    CommandName="reason" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibtransreason" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibtransreason" CausesValidation="False" CommandName="reason"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbltransre" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.reason")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
            </td>
        </tr>
        <tr>
            <td align="left" colspan="2">
                <img alt="" src="../../../Images/combo.GIF">
                <span class="normalTextSmallerBold">Atm is Rejected </span>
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
            <td valign="top" colspan="2" align="left">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label></td>
        </tr>
    </table>
</asp:Content>
