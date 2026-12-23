<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.Stoptype" MasterPageFile="~/MPBASSMain.master"
    CodeFile="stoptype.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
   <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Machine Stop<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Stop Identity</font> 
                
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
                     <td class="smlheading" valign="top" width="15%"> Stop type</td>
                        
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        
                        
                        <td valign="top">
                            <asp:TextBox runat="server" ID="txtstoptype" CssClass="fr4"></asp:TextBox>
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
                <asp:DataGrid ID="dgstoptype" runat="server" Width="100%" DataKeyField="stoptypeid" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"  BorderWidth="0 px" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana"  AllowSorting="True" BorderColor="#ffffff"
                    AllowPaging="True">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="100px"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" runat="server" NavigateUrl='editstoptype.aspx?flg=1' ImageUrl="../../../images/new.gif"
                                    Visible='<%#Session("IsAddAllowed")%>' AccessKey="A"></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.stoptypeid")%>'></asp:Label>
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
                                <asp:LinkButton ID="lbcustname" runat="server" Text='Stop Type' CommandArgument="ibcustname"
                                    CommandName="stoptypename" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibcustname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibcustname" CausesValidation="False" CommandName="stoptypename"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblstoptype" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stoptypename")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="280px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="280px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbdesc" runat="server" Text='Remarks' CommandArgument="ibdesc"
                                    CommandName="remarks" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibdesc" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibdesc" CausesValidation="False" CommandName="remarks"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblremarks" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.remarks")%>'
                                    Visible="True" />
                                   
                            </ItemTemplate>
                            
                        </asp:TemplateColumn>
                       
                       
                    </Columns>
                </asp:DataGrid>
            </td>
        </tr>
        <tr>
		<td valign=top colspan=2 width="100%"><BA:PagePosition id="PagePosition" visible=True runat=server />
		</td></tr>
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
