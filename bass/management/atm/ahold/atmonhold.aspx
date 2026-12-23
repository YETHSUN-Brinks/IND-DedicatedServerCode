<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.AtmOnHold" CodeFile="AtmOnHold.aspx.vb" MasterPageFile="~/MPBASSMain.master" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Stop HandOver/TakeOver<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Temp Susp/Hold</font> 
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
                        <td class="smlheading" valign="top" width="20%">
                            On Hold Date</td>
                        <td class="smlheading" valign="top" width="20%">
                            Branch
                        </td>
                        <td class="smlheading" valign="top" width="20%" align="left">
                            Customer</td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top" width="20%">
                            <asp:TextBox ID="Txtatm" runat="server" CssClass="fr4" MaxLength="50"></asp:TextBox>
                        </td>
                        <td valign="top" width="20%">
                            <asp:TextBox ID="txtonholddate" runat="server" CssClass="fr4" MaxLength="50"></asp:TextBox><asp:RegularExpressionValidator
                                ID="revedt" runat="server" CssClass="normalTextSmallerBold" ControlToValidate="txtonholddate"
                                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage="Please enter proper end date Ex. 01/02/2005" Display="Dynamic">*</asp:RegularExpressionValidator>
                        </td>
                        <td valign="top" width="20%">
                            <asp:DropDownList ID="ddlbranch" AutoPostBack="true" runat="server" CssClass="fr4" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        
                        <td valign="top" width="20%">
                        <asp:DropDownList ID="Ddlcustomername" runat="server" CssClass="fr4" DataTextField="customername"
                                DataValueField="customerid">
                            </asp:DropDownList>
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
                <asp:DataGrid ID="dgatm" DataKeyField="atmdetailid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff"
                    AllowPaging="True">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="7%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="7%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" runat="server" NavigateUrl='editatmonhold.aspx?flg=1' ImageUrl="../../../images/new.gif"
                                    Visible='<%#Session("IsAddAllowed")%>' AccessKey="A"></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.atmid")%>'></asp:Label>
                                <asp:HyperLink ID="hlview" runat="server" ImageUrl="../../../Images/icon_detail.gif"></asp:HyperLink>
                                <asp:HyperLink ID="hledit" AccessKey="p" runat="server" Visible='<%#CheckApprove(DataBinder.Eval(Container, "DataItem.isrejected"))%>'
                                    ImageUrl="../../../images/approve.GIF"></asp:HyperLink>
                                    
                               <%-- <asp:HyperLink ID="hlereject" AccessKey="p" runat="server" Visible='<%#CheckReject(DataBinder.Eval(Container, "DataItem.isrejected"))%>'
                                    ImageUrl="../../../Images/icon-pencil-x.Gif"></asp:HyperLink>
                               --%> <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
                               <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                    Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="delete"
                                    CausesValidation="False" ID="cmddel"></asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="23.5%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="23.5%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbranchname" runat="server" Text='Branch' CommandArgument="ibbranchname"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbranchname" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                    Visible="false" CommandArgument="ibbranchname" CommandName="branchname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbranchname" Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                    runat="server" />
                                <asp:Label ID="hdnbranchname" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="23.5%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="23.5%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Lbcustomername" runat="server" Text='Customer' CommandArgument="Ibcustomername"
                                    CommandName="customername" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="Ibcustomername" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                    Visible="false" CommandArgument="Ibcustomername" CommandName="customername" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                             <asp:Label ID="isreject" runat =server Visible =false Text='<%#DataBinder.Eval(Container, "DataItem.isrejected") %>'></asp:Label>
                                <asp:Label ID="Lblcustomername" Width="90px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "customername")%>'
                                    runat="server" />
                                <asp:Label ID="hdncustomername" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="23.5%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="23.5%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Lbatmnumber" runat="server" Text='Atm ID' CommandArgument="ibatmnumber"
                                    CommandName="atmnumber" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="Ibatmnumber" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                    Visible="false" CommandArgument="ibatmnumber" CausesValidation="False" CommandName="atmnumber"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblatmnumber" Width="75px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmnumber")%>'
                                    runat="server" />
                                <asp:Label ID="hdnatmnumber" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="23.5%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="23.5%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbonholddate" runat="server" Text='On Hold Date' CommandArgument="ibonholddate"
                                    CommandName="onholddate" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibonholddate" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                    Visible="false" CommandArgument="ibonholddate" CausesValidation="False" CommandName="onholddate"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblonholddate" Width="75px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "onholddate")%>'
                                    runat="server" Visible="False" />
                                <asp:Label ID="hdnonholddate" CssClass="normalTextSmaller" runat="server" Text='<%# getdate(DataBinder.Eval(Container, "DataItem.onholddate"))%>'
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
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    EnableClientScript="True" ShowSummary="True" HeaderText="We have found following Errors"
                    DisplayMode="BulletList"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2" width="100%">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
</asp:Content>
