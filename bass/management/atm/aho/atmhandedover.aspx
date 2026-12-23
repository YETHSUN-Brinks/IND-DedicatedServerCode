<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.atmHandednover" CodeFile="atmHandedOver.aspx.vb" MasterPageFile="~/MPBASSMain.master" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="Content2" runat="server"> 
     <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Stop HandOver/TakeOver<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Handed Over Approval</font> 
                
                
                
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
                            Hand Over Date</td>
                        <td class="smlheading" valign="top" width="20%" align="left">
                            Branch</td>
                        <td class="smlheading" valign="top" width="15%" align="left">
                            Customer</td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top" width="15%">
                            <asp:TextBox ID="txtatmid" runat="server" CssClass="fr4"></asp:TextBox>
                        </td>
                        <td valign="top" width="20%">
                            <asp:TextBox ID="txtHandedoverDate" runat="server" CssClass="fr4"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="rgtxthandedoverdate" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txtHandedoverDate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage="Please enter proper ATM Handed Over date Ex. 01/02/2005" Display="Dynamic">*</asp:RegularExpressionValidator>
                        </td>
                        <td valign="top" width="15%">
                           <asp:DropDownList ID="ddlbranch" AutoPostBack="true" runat="server" CssClass="fr4" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td valign="top" width="15%">
                         <asp:DropDownList ID="ddlbank" DataTextField="customername" DataValueField="customerid"
                                runat="server" CssClass="fr4">
                            </asp:DropDownList>&nbsp;
                        </td>
                        <td width="20%">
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
                            <HeaderStyle HorizontalAlign="Center" Width="14%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="14%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" AccessKey="A" runat="server" NavigateUrl='editatmhandedover.aspx?flg=1'
                                    ImageUrl="../../../images/new.gif" Visible='<%#Session("IsAddAllowed")%>'></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.atmid")%>'></asp:Label>
                                <asp:HyperLink ID="hlview" runat="server" ImageUrl="../../../Images/icon_detail.gif"></asp:HyperLink>
                                <asp:HyperLink ID="hledit" AccessKey="p" runat="server" Visible='<%#CheckApprove(DataBinder.Eval(Container, "DataItem.isrejected"))%>'
                                    ImageUrl="../../../images/approve.GIF"></asp:HyperLink>
                                <%--<asp:HyperLink ID="hlereject" AccessKey="p" runat="server" Visible='<%#CheckReject(DataBinder.Eval(Container, "DataItem.isrejected"))%>'
                                    ImageUrl="../../../Images/icon-pencil-x.Gif"></asp:HyperLink>--%>
                                <asp:HyperLink ID="hlreject" Visible='<%#VisibleReject(DataBinder.Eval(Container, "DataItem.isrejected"))%>'
                                    runat="server" ImageUrl="../../../Images/b_redo.gif"></asp:HyperLink>
                                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
                                <asp:ImageButton runat="server" AccessKey="c" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                    Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Cancel" CausesValidation="False"
                                    ID="cmddel" CommandName="Delete"></asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="20.5%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="20.5%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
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
                            <HeaderStyle HorizontalAlign="Center" Width="20.5%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="20.5%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                
                                <asp:LinkButton ID="lbcustomername" runat="server" Text='Customer' CommandArgument="ibcustomername"
                                    CommandName="customername" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibcustomername" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibcustomername" CausesValidation="False" CommandName="customername"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                            <asp:Label ID="isreject" runat =server Visible =false Text='<%#DataBinder.Eval(Container, "DataItem.isrejected") %>'></asp:Label>
                                <asp:Label ID="Label2" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="23.5%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="23.5%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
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
                            <HeaderStyle HorizontalAlign="Center" Width="21.5%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="21.5%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbhandedover" runat="server" Text='Handed Over Date' CommandArgument="ibhandedover"
                                    CommandName="handedoverdate" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibhandedover" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibhandedover" CausesValidation="False" CommandName="handedoverdate"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblhandedoverdate" CssClass="normalTextSmaller" runat="server" Text='<%# getdate(DataBinder.Eval(Container, "DataItem.handedoverdate"))%>'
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
