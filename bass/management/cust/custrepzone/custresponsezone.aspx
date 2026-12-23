<%@ Reference Control="~/usercontrols/pagecount.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.custresponsezone" MasterPageFile="~/MPBASSMain.master"
    CodeFile="custresponsezone.aspx.vb" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    
              <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Service Customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Service Response Zone</font> 
                								
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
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
                            Customer</td>
                        <td class="smlheading" valign="top" width="20%">
                            ResponseZone</td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:TextBox ID="Txtcustomername" runat="server" CssClass="fr2">
												
                            </asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="Txtresponsezone" runat="server" CssClass="fr2">
												
                            </asp:TextBox>
                        </td>
                        <td valign="top">
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif"
                                AlternateText="Search" AccessKey="S"></asp:ImageButton>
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
                <asp:DataGrid ID="dgresponsearea" DataKeyField="responsezoneid" runat="server" Width="100%"
                    HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="50px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="50px"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" runat="server" NavigateUrl='editcustresponsezone.aspx?flg=1'
                                    Visible='<%#Session("IsAddAllowed")%>' ImageUrl="../../../images/new.gif" AccessKey="A"></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.responsezoneid")%>'></asp:Label>
                                <asp:HyperLink ID="hledit" runat="server" Visible='<%#Session("IsEditAllowed")%>'
                                    ImageUrl="../../../images/icon-pencil.gif" AccessKey="E"></asp:HyperLink>
                                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
                                <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                    Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="delete"
                                    CausesValidation="False" ID="cmddel"></asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="120px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="120px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Lbcustomername" runat="server" Text='Customer' CommandArgument="ibcustomername"
                                    CommandName="customername" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibcustomername" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibcustomername" CommandName="customername" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblcustomername" Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "customername")%>'
                                    runat="server" />
                                <asp:Label ID="hdncustomername" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Lbresponsezone" runat="server" Text='ResponseZone' CommandArgument="ibresponsezone"
                                    CommandName="responsezone" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibresponsezone" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibresponsezone" CommandName="responsezone" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblresponsezone" Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "responsezone")%>'
                                    runat="server" />
                                <asp:Label ID="hdnresponsezone" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.responsezone") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Lbresponsetime2" runat="server" Text='Cust-DT' CommandArgument="ibresponsetime2"
                                    CommandName="responsetime1" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibresponsetime2" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibresponsetime2" CommandName="responsetime1"
                                    CausesValidation="False" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblresponsetime2" Width="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "responsetime1")%>'
                                    runat="server" />
                                <asp:Label ID="hdnresponsetime2" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.responsetime1") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Lbresponsetime1" runat="server" Text='Cust-AT' CommandArgument="ibresponsetime1"
                                    CommandName="responsetime2" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibresponsetime1" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibresponsetime1" CommandName="responsetime2"
                                    CausesValidation="False" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblresponsetime1" Width="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "responsetime2")%>'
                                    runat="server" />
                                <asp:Label ID="hdnresponsetime1" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.responsetime2") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Lbresponsetime3" runat="server" Text='Cust-RT' CommandArgument="ibresponsetime3"
                                    CommandName="responsetime3" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibresponsetime3" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibresponsetime3" CommandName="responsetime3"
                                    CausesValidation="False" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblresponsetime3" Width="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "responsetime3")%>'
                                    runat="server" />
                                <asp:Label ID="hdnresponsetime3" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.responsetime3") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="70px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="70px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbaiplresptime2" runat="server" Text='BA-DT' CommandArgument="ibbaiplresptime2"
                                    CommandName="baiplresptime1" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbaiplresptime2" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibbaiplresptime2" CommandName="baiplresptime1"
                                    CausesValidation="False" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label3" Width="70px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "baiplresptime1")%>'
                                    runat="server" />
                                <asp:Label ID="Label4" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.baiplresptime2") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="70px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="70px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbaiplresptime1" runat="server" Text='BA-AT' CommandArgument="ibbaiplresptime1"
                                    CommandName="baiplresptime2" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbaiplresptime1" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibbaiplresptime1" CommandName="baiplresptime2"
                                    CausesValidation="False" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label1" Width="70px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "baiplresptime2")%>'
                                    runat="server" />
                                <asp:Label ID="Label2" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.baiplresptime2") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="70px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="70px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbaiplresptime3" runat="server" Text='BA-RT' CommandArgument="ibbaiplresptime3"
                                    CommandName="baiplresptime2" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbaiplresptime3" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibbaiplresptime3" CommandName="baiplresptime2"
                                    CausesValidation="False" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label5" Width="70px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "baiplresptime3")%>'
                                    runat="server" />
                                <asp:Label ID="Label6" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.baiplresptime3") %>'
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
        <tr>
            <td valign="top" colspan="2" align="center">
                <!--#Include virtual="../../../includes/hotkeylist.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
