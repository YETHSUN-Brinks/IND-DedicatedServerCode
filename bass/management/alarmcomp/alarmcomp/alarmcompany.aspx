<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.alarmCompany" MasterPageFile="~/MPBASSMain.master"
    CodeFile="alarmcompany.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>

<asp:Content ContentPlaceHolderID="CPH1" runat="server" ID="id1">
   <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Machine/Stop
                &nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Alarm Co.&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Alarm Comp. Details</font>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="CPH2" runat="server">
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
                            Code</td>
                        <td class="smlheading" valign="top" width="15%">
                            Name
                        </td>
                        <td class="smlheading" valign="top" width="5%">
                            City</td>
                        <td class="smlheading" valign="top" width="15%">
                            State
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Zone
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Country
                        </td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:TextBox ID="TxtalarmCompanycode" runat="server" CssClass="fr2" MaxLength="10"> 	</asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtalarmCompany" runat="server" CssClass="fr2" MaxLength="50"> 	</asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlcityname" DataTextField="cityname" DataValueField="cityid"
                                runat="server" CssClass="fr2">
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlstatename" AutoPostBack="True" DataTextField="statename"
                                DataValueField="stateid" runat="server" CssClass="fr2">
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlzonename" AutoPostBack="True" DataTextField="zonename" DataValueField="zoneid"
                                runat="server" CssClass="fr2">
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlcountryname" AutoPostBack="True" DataTextField="countryname"
                                DataValueField="countryid" runat="server" CssClass="fr2">
                            </asp:DropDownList>&nbsp;
                        </td>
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
                <asp:DataGrid ID="dgalarmCompany" runat="server" Width="100%" DataKeyField="alarmCompanyid"
                    HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="70px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="70px"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" runat="server" NavigateUrl='editalarmCompany.aspx?flg=1'
                                    ImageUrl="../../../images/new.gif" Visible='<%#Session("IsAddAllowed")%>' AccessKey="A"></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.alarmCompanyid")%>'></asp:Label>
                                <asp:HyperLink ID="hledit" runat="server" Visible='<%#Session("IsEditAllowed")%>'
                                    ImageUrl="../../../images/icon-pencil.gif" AccessKey="E"></asp:HyperLink>
                                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
                                <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                    Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete"
                                    CausesValidation="False" ID="cmddel"></asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbalarmCompanycode" runat="server" Text='Code' CommandArgument="ibalarmCompanycode"
                                    CommandName="alarmCompanycode" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibalarmCompanycode" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibalarmCompanycode" CausesValidation="False"
                                    CommandName="alarmCompanycode" OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label7" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.alarmCompanycode")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="120px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="120px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbalarmCompanyname" runat="server" Text='Name' CommandArgument="ibalarmCompanyname"
                                    CommandName="alarmCompanyname" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibalarmCompanyname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibalarmCompanyname" CausesValidation="False"
                                    CommandName="alarmCompanyname" OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbllbalarmCompanyname" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.alarmCompanyname")%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="120px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="120px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbtelephone" runat="server" Text='Telephone' CommandArgument="ibtelephone"
                                    CommandName="telephone" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibtelephone" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibtelephone" CausesValidation="False" CommandName="telephone"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label4" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.telephone")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbcityname" runat="server" Text='City' CommandArgument="ibcityname"
                                    CommandName="cityname" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibcityname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibcityname" CausesValidation="False" CommandName="cityname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label5" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.cityname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="125px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="125px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbstatename" runat="server" Text='State' CommandArgument="ibstatename"
                                    CommandName="statename" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibstatename" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibstatename" CausesValidation="False" CommandName="statename"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label6" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.statename")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbzonename" runat="server" Text='Zone ' CommandArgument="ibzonename"
                                    CommandName="zonename" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibzonename" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibzonename" CausesValidation="False" CommandName="contactperson"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label3" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.zonename")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbcountryname" runat="server" Text='Country' CommandArgument="ibcountryname"
                                    CommandName="countryname" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibcountryname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibcountryname" CausesValidation="False" CommandName="countryname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.countryname")%>'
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
                <!--#Include virtual="../../../includes/hotkeylist.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
