<%@ Page Language="VB" AutoEventWireup="false" CodeFile="feederbranchname.aspx.vb"
    Inherits="BASS.management_feeder_feederbranchname" MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;E-Masters
            <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Feeder Branch&nbsp;
            <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Feeder Branch </font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
       
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="15%">
                            Feeder Branch
                        </td>
                        <td class="smlheading" valign="top" align="left" width="20%">
                            Bill To Customer
                        </td>
                        <td class="smlheading" valign="top" width="20%">
                            Branch
                        </td>
                        <td class="smlheading" valign="top" width="15%">
                            Customer
                        </td>
                        <td class="smlheading" valign="top" width="15%">
                            Account no
                        </td>
                        <td width="15%">
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <table cellspacing="2" cellpadding="0" border="0" width="100%">
                <tr>
                    <td valign="top">
                        <asp:TextBox ID="txtfeederbranch" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                    </td>
                    <td valign="top">
                        <asp:DropDownList ID="ddlbillingcust" runat="server" CssClass="fr4" DataTextField="billtocustomer"
                            DataValueField="billtocustomerid" AutoPostBack="True" Width="200">
                        </asp:DropDownList>
                    </td>
                    <td valign="top">
                        <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname"
                            DataValueField="branchid" AutoPostBack="True" Width="200">
                        </asp:DropDownList>
                    </td>
                    <td valign="top">
                        <asp:DropDownList ID="ddlcustomer" DataTextField="customername" DataValueField="customerid"
                            runat="server" CssClass="fr4" Width="200">
                            <asp:ListItem>--Select--</asp:ListItem>
                        </asp:DropDownList>
                        &nbsp;
                    </td>
                    <td valign="top">
                        <asp:TextBox ID="txtAccno" runat="server" CssClass="fr2" MaxLength="30"></asp:TextBox>
                    </td>
                    <td valign="top" width="15%">
                        <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="~/Images/search1.gif" AlternateText="Search"
                            AccessKey="s"></asp:ImageButton>
                    </td>
                </tr>
            </table>
    </tr>
        
    <tr>
        <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
            <asp:DataGrid ID="dgfeeder" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                EnableViewState="True" DataKeyField="FeederBranchId" ShowFooter="true" AutoGenerateColumns="False"
                BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                AllowSorting="True" BorderColor="#ffffff" AllowPaging="True" PageSize="10">
                <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                <PagerStyle CssClass="smlheading"></PagerStyle>
                <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                <Columns>
                    <asp:TemplateColumn>
                        <HeaderStyle HorizontalAlign="Center" Width="5%" CssClass="grid-header" VerticalAlign="Middle">
                        </HeaderStyle>
                        <ItemStyle CssClass="grid-edit-column" Width="5%"></ItemStyle>
                        <HeaderTemplate>
                            <asp:HyperLink ID="hladd" AccessKey="a" runat="server" NavigateUrl='editfeederbranchname.aspx?flg=1'
                                ImageUrl="~/Images/new.gif" Visible='true'></asp:HyperLink>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.FeederBranchId")%>'></asp:Label>
                            <asp:HyperLink ID="hledit" AccessKey="E" Visible='true' runat="server" ImageUrl="~/Images/icon-pencil.gif"
                                NavigateUrl='editfeederbranchname.aspx?flg=2'></asp:HyperLink>
                            <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="~/Images/icon-delete.gif"
                                Visible='true' AlternateText="Delete" CommandName="Delete" CausesValidation="False"
                                ID="cmddel"></asp:ImageButton>
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn>
                        <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                        </HeaderStyle>
                        <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
                        </ItemStyle>
                        <HeaderTemplate>
                            <asp:LinkButton ID="lblFeederBranchName" runat="server" Text='Feeder Branch' CommandArgument="ibFeederBranchName"
                                CommandName="FeederBranchName" OnClick="sortme"></asp:LinkButton>
                            <asp:ImageButton ID="ibFeederBranchName" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                Visible="false" CommandArgument="ibFeederBranchName" CausesValidation="False"
                                CommandName="FeederBranchName" OnClick="sortme"></asp:ImageButton>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblFeederBranchName" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.FeederBranchName")%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn>
                        <HeaderStyle HorizontalAlign="left" Width="18%" CssClass="grid-header" VerticalAlign="Middle">
                        </HeaderStyle>
                        <ItemStyle HorizontalAlign="left" Width="18%" VerticalAlign="Top" CssClass="grid-first-item">
                        </ItemStyle>
                        <HeaderTemplate>
                            <asp:LinkButton ID="lbbilltocustomer" runat="server" Text='Bill To Customer' CommandArgument="ibbilltocustomer"
                                CommandName="billtocustomer" OnClick="sortme"></asp:LinkButton>
                            <asp:ImageButton ID="ibbilltocustomer" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                Visible="false" CommandArgument="ibbilltocustomer" CausesValidation="False" CommandName="flmbranchname"
                                OnClick="sortme"></asp:ImageButton>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblbilltocustomer" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.billtocustomer")%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn>
                        <HeaderStyle HorizontalAlign="left" Width="18%" CssClass="grid-header" VerticalAlign="Middle">
                        </HeaderStyle>
                        <ItemStyle HorizontalAlign="left" Width="18%" VerticalAlign="Top" CssClass="grid-first-item">
                        </ItemStyle>
                        <HeaderTemplate>
                            <asp:LinkButton ID="lbcustomername" runat="server" Text='Customer' CommandArgument="ibcustomername"
                                CommandName="customername" OnClick="sortme"></asp:LinkButton>
                            <asp:ImageButton ID="ibcustomername" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                Visible="false" CommandArgument="ibcustomername" CausesValidation="False" CommandName="customername"
                                OnClick="sortme"></asp:ImageButton>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblcustomername" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername")%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn>
                        <HeaderStyle HorizontalAlign="left" Width="18%" CssClass="grid-header" VerticalAlign="Middle">
                        </HeaderStyle>
                        <ItemStyle HorizontalAlign="left" Width="18%" VerticalAlign="Top" CssClass="grid-first-item">
                        </ItemStyle>
                        <HeaderTemplate>
                            <asp:LinkButton ID="lbBranch" runat="server" Text='Branch' CommandArgument="ibbranchname"
                                CommandName="branchname" OnClick="sortme"></asp:LinkButton>
                            <asp:ImageButton ID="ibbranchname" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                Visible="false" CommandArgument="ibbranchname" CausesValidation="False" CommandName="branchname"
                                OnClick="sortme"></asp:ImageButton>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn>
                        <HeaderStyle HorizontalAlign="left" Width="18%" CssClass="grid-header" VerticalAlign="Middle">
                        </HeaderStyle>
                        <ItemStyle HorizontalAlign="left" Width="18%" VerticalAlign="Top" CssClass="grid-first-item">
                        </ItemStyle>
                        <HeaderTemplate>
                            <asp:LinkButton ID="lbaccount_number" runat="server" Text='Account no' CommandArgument="ibaccount_number"
                                CommandName="account_number" OnClick="sortme"></asp:LinkButton>
                            <asp:ImageButton ID="ibaccount_number" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                Visible="false" CommandArgument="ibaccount_number" CausesValidation="False" CommandName="account_number"
                                OnClick="sortme"></asp:ImageButton>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblaccount_number" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.account_number")%>'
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
            <asp:ValidationSummary ID="vsmessage" runat="server" DisplayMode="List" EnableClientScript="True"
                HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary>
        </td>
    </tr>
    </table>
    <table cellspacing="0" cellpadding="0" border="0" width="100%">
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Search : <b>ALT+S ;</b></span>&nbsp;<span
                    class="normalTextSmaller">Add : <b>ALT+A ;</b></span>
            </td>
        </tr>
    </table>
</asp:Content>
