<%@ Page Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="AtmLockNotOpen.aspx.vb" Inherits="Run_CASH_AtmLockNotOpen" title="Untitled Page" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Branch&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Lock Not Open</font>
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
                        <td class="smlheading" valign="top" width="15%">
                            From Date</td>
                        <td class="smlheading" valign="top" width="15%">
                            To Date</td>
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
                        <td valign="top">
                            <asp:TextBox ID="txtfromdate" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revsdate" runat="server" CssClass="normalTextSmaller"
                                Display="Dynamic" ErrorMessage="Please enter proper from date Ex. 01/02/2005"
                                ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txttodate" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="Regularexpressionvalidator1" runat="server" CssClass="normalTextSmaller"
                                Display="Dynamic" ErrorMessage="Please enter proper todate date Ex. 01/02/2005"
                                ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../images/search1.gif"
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
                <asp:DataGrid ID="dgatm" runat="server" Width="100%" DataKeyField="locknotopenid"
                    HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="100px"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" runat="server" NavigateUrl="~/Run/ATMNP/editatmlocknotopen.aspx"
                                    ImageUrl="../../images/new.gif" Visible='<%#Session("IsAddAllowed")%>' AccessKey="A"></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.branchid")%>'></asp:Label>
                                <asp:HyperLink ID="hledit" runat="server" Visible='<%#Session("IsEditAllowed")%>'
                                    ImageUrl="../../images/icon-pencil.gif" AccessKey="E"></asp:HyperLink>
                                <img src="/images/0x0.gif" width="3" border="0">
                                <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../images/icon-delete.gif"
                                    Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete"
                                    CausesValidation="False" ID="cmddel"></asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="180px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="180px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbranchname" runat="server" Text='Branch Name' CommandArgument="ibbranchname"
                                    CommandName="branchname" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibbranchname" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibbranchname" CausesValidation="False" CommandName="branchname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbllbbranchname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="25px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbtelephone" runat="server" Text='Atm Id' CommandArgument="ibtelephone"
                                    CommandName="atmnumber" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibtelephone" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibtelephone" CausesValidation="False" CommandName="atmnumber"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label4" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbcityname" runat="server" Text='Route No' CommandArgument="ibcityname"
                                    CommandName="routeno" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibcityname" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibcityname" CausesValidation="False" CommandName="routeno"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label5" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.routeno")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbstatename" runat="server" Text='From Date' CommandArgument="ibstatename"
                                    CommandName="fromdate" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibstatename" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibstatename" CausesValidation="False" CommandName="fromdate"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label6" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.fromdate")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbzonename" runat="server" Text='To Date ' CommandArgument="ibzonename"
                                    CommandName="todate" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibzonename" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibzonename" CausesValidation="False" CommandName="todate"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label3" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.todate")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbcountryname" runat="server" Text='Remarks' CommandArgument="ibcountryname"
                                    CommandName="remarks" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibcountryname" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibcountryname" CausesValidation="False" CommandName="remarks"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.remarks")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" width="100%">
                <ba:pageposition id="PagePosition" visible="True" runat="server" />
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
                <!--#Include virtual="../../includes/hotkeylist.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
