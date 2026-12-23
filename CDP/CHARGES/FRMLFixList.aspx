<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="FRMLFixList.aspx.vb" Inherits="BASS.FRMLFixList" %>
    
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Rule&nbsp;
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
       
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="32%">
                            Billing Customer
                        </td>
                        <td class="smlheading" valign="top" width="30%">
                            Service Customer
                        </td>
                        <td class="smlheading" valign="top" width="18%">
                            Branch
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Stop
                        </td>
                        <td width="10%">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" width="32%">
                            <asp:DropDownList ID="ddlbilltocust" runat="server" Width="100%" DataTextField="billtocustomer"
                                DataValueField="billtocustomerid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top" width="30%">
                            <asp:DropDownList ID="ddlcustname" runat="server" Width="100%" DataTextField="customername"
                                DataValueField="customerid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top" width="18%">
                            <asp:DropDownList ID="ddlbranch" runat="server" Width="100%" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top" width="10%">
                            <asp:TextBox ID="txtstopname" MaxLength="25" runat="server" CssClass="fr2"></asp:TextBox>
                        </td>
                        <td width="10%" align="center">
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../images/search1.gif" AlternateText="Search"
                                AccessKey="s"></asp:ImageButton>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>
                        </td>
                        
                    </tr>
                </table>
            </td>
        </tr>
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
                <asp:DataGrid ID="dgcdp" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True" DataKeyField="stopid" >
                    <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="5%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="5%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" AccessKey="A" runat="server" NavigateUrl="FRMFix.aspx?flg=1"
                                    ImageUrl="../images/new.gif" Visible='<%#Session("IsAddAllowed")%>'></asp:HyperLink>                             
                                
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:HyperLink runat="server" ImageUrl="~/Images/icon-pencil.gif" Visible='<%#Session("IsEditAllowed")%>'
                                    ID="hledit"></asp:HyperLink>
                                <asp:HyperLink runat="server" ID="hldiscrepancy"></asp:HyperLink>
                                <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../images/icon-delete.gif"
                                    Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete"
                                    CausesValidation="False" ID="cmddel"></asp:ImageButton>                                
                                    <asp:HiddenField ID="hdnBillCutId" runat ="server" Value='<%# DataBinder.Eval(Container.DataItem, "billtocustomerid")%>' />
                                    <asp:HiddenField ID="hdnCustId" runat ="server" Value='<%# DataBinder.Eval(Container.DataItem, "customerid")%>'/>
                                    <asp:HiddenField ID="hdnbranchid" runat ="server" Value='<%# DataBinder.Eval(Container.DataItem, "branchid")%>' />
                                    <asp:HiddenField ID="hdnstopid" runat ="server" Value='<%# DataBinder.Eval(Container.DataItem, "stopid")%>'/>
                                    
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="30%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="30%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbilltocustomer" runat="server" Text='Billing Customer' CausesValidation="false"
                                    CommandArgument="ibbilltocustomer" CommandName="billtocustomer" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbilltocustomer" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibbilltocustomer" CommandName="billtocustomer" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbilltocustomer" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "billtocustomer")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="20%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="20%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbcustomername" runat="server" Text='Service Customer' CausesValidation="false"
                                    CommandArgument="ibcustomername" CommandName="customername" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibcustomername" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibcustomername" CommandName="customername" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblcustomername" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "customername")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                         <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="20%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="20%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbranchname" runat="server" Text='Branch Name' CausesValidation="false"
                                    CommandArgument="ibbranchname" CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbranchname" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibbranchname" CommandName="branchname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="25%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="25%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbstopname" runat="server" Text='Stop Name' CausesValidation="false"
                                    CommandArgument="ibstopname" CommandName="stopname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibstopname" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibstopname" CommandName="stopname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblstopname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopname")%>'
                                    runat="server" />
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
                <asp:ValidationSummary ID="vsmessage" CssClass="normalTextSmaller" runat="server"
                    DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                    ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="left">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
</asp:Content>
