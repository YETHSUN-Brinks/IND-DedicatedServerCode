<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.dsgn" MasterPageFile="~/MPBASSMain.master"
    CodeFile="dsgn.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
   <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Employee Master<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Designation</font>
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
                        <td class="smlheading" valign="top" width="25%">
                            Designation</td>
                        <%--<td class="smlheading" valign="top">
                            Sub Designation
                        </td>--%>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top" width =25%>
                            <asp:DropDownList ID="ddldesg" runat="server" CssClass="fr2" DataTextField="employeetype"
                                DataValueField="employeetypeid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top" >
                            <asp:TextBox ID="txtdesg" runat="server" Visible =false  CssClass="fr2"></asp:TextBox>
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" AccessKey="S" ImageUrl="../../../images/search1.gif"
                                AlternateText="Search"></asp:ImageButton>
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
            <td>
                <asp:DataList ID="dldesg" DataKeyField="employeetypeid" runat="server" Width="100%"
                   CellSpacing="0" CellPadding="2" BorderStyle="None" ShowFooter="true" EnableViewState="True"
                    HeaderStyle-BackColor="#eeeeee" HeaderStyle-ForeColor="#ffffff" 
                    BorderColor="#ffffff">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <HeaderTemplate>
                        <table cellspacing="2" cellpadding="1" width="100%" border="0">
                            <tr>
                                <td width="15%">
                                    <asp:HyperLink ID="hladd" AccessKey="A" runat="server" NavigateUrl='~/management/branch/dsgn/editdsgn.aspx?flg=1'
                                        ImageUrl="../../../images/new.gif" Visible='<%#Session("IsAddAllowed")%>'></asp:HyperLink></td>
                                <td width="40%">
                                    <asp:LinkButton ID="lbldeisgnation" runat="server" Text='Designation' CommandArgument="ibdesignation"
                                        CommandName="employeetype" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibdesignation" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" OnClick="SortMe" CommandArgument="ibdesignation" CausesValidation="False"
                                        CommandName="employeetype"></asp:ImageButton>
                                        
                                </td>
                                <td width ="40%">
                                <asp:LinkButton ID="lblremarks" runat="server" Text='Remarks' CommandArgument="ibremarks"
                                        CommandName="remarks" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibremarks" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" OnClick="SortMe" CommandArgument="ibremarks" CausesValidation="False"
                                        CommandName="remarks"></asp:ImageButton>
                                </td>
                                
                            </tr>
                        </table>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <table cellspacing="2" cellpadding="1" border="0" width="100%">
                            <tr>
                                <td width="15%" >
                                    <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.employeetypeid")%>'></asp:Label>
                                    <asp:HyperLink ID="hledit" AccessKey="E" runat="server" Visible='<%#Session("IsEditAllowed")%>'
                                        ImageUrl="../../../images/icon-pencil.gif"></asp:HyperLink>
                                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
                                    <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                        Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete"
                                        CausesValidation="False" ID="cmddel"></asp:ImageButton>
                                </td>
                                <td width="40%">
                                    <asp:Label ID="Label3" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.employeetype")%>'
                                        Visible="False" />
                                    <asp:LinkButton runat="server" ID="lbemp" Text='<%# DataBinder.Eval(Container, "DataItem.employeetype")%>'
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
                        <table cellspacing="2" cellpadding="1" border="0" width="100%">
                            <tr>
                                <td width="15%">
                                    <asp:Label ID="hdnlbllocid1" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.employeetypeid")%>'></asp:Label>
                                    <asp:HyperLink ID="hledit1" AccessKey="E" runat="server" Visible='<%#Session("IsEditAllowed")%>'
                                        ImageUrl="../../../images/icon-pencil.gif"></asp:HyperLink>
                                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
                                    <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                        Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete"
                                        CausesValidation="False" ID="cmddel1"></asp:ImageButton>
                                </td>
                                <td width="40%" >
                                    <asp:Label ID="lblgandtlid" runat="server" Visible="False" Text='<%# DataBinder.Eval(Container, "DataItem.employeetypeid")%>'></asp:Label>
                                    <span class="normalTextSmaller">
                                        <%# DataBinder.Eval(Container.DataItem,"employeetype")%>
                                    </span>
                                    
                                </td>
                                <td width="40%">
                                    
                                </td>
                                
                            </tr>
                            <tr>
                           <td colspan="6">
                                    <table cellspacing="2" cellpadding="1" border="0" width="100%" bgcolor="#ffffff">
                                        <tr>
                                            <td width="15%">
                                                &nbsp;</td>
                                            <td valign="top" width="100%">
                                                <asp:DataList ID="dlbc1" runat="server" GridLines="Both" OnItemDataBound="dlbc1_ItemDataBound"
                                                    DataSource='<%# BindSubDesignation(DataBinder.Eval(Container.DataItem, "employeetypeid"))%>'
                                                    EnableViewState="True" Width="100%" HeaderStyle-ForeColor="#ffffff" HeaderStyle-BackColor="#eeeeee"
                                                    BorderStyle="none" ShowFooter="True" CellPadding="2" CellSpacing="0" Font-Names="Verdana"
                                                    BorderColor="#ffffff">
                                                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                                    <AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
                                                    <HeaderTemplate>
                                                        <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                            <tr>
                                                                <td width="15%">
                                                                    <asp:HyperLink ID="hladd1" AccessKey="A" runat="server" ImageUrl="~/Images/new.gif"
                                                                        NavigateUrl="<%# navigate%>" Visible='<%#Session("IsAddAllowed")%>'></asp:HyperLink>
                                                                    <asp:Label runat="server" ID="lblid" Visible="True" Text='<%#DataBinder.Eval(Container, "DataItem.employeetypeid")%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="40%" class="normalTextSmaller">
                                                                    Sub Designation
                                                                </td>
                                                                <td valign="top" width="40%" class="normalTextSmaller">
                                                                    Remarks</td>
                                                                    
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                            <tr>
                                                                <td width="15%">
                                                                    <asp:HyperLink ID="hledit2" AccessKey="A" runat="server" NavigateUrl='~/management/branch/dsgn/editdsgn.aspx?flg=1'
                                                                        ImageUrl="../../../images/icon-pencil.gif" Visible='<%#Session("IsAddAllowed")%>'></asp:HyperLink>
                                                                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
                                                                    <asp:ImageButton runat="server" ImageUrl="../../../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>'
                                                                        AlternateText="Delete" OnClick="Deletesubdesignation" CommandName='<%# DataBinder.Eval(Container.DataItem,"employeetypeid")%>'
                                                                        CausesValidation="False" ID="ibdelete1"></asp:ImageButton>
                                                                    <asp:Label runat="server" Visible="False" ID="lblempid" Text='<%#DataBinder.Eval(Container, "DataItem.employeetypeid")%>'></asp:Label>
                                                                </td>
                                                                <td valign="top" width="40%" align="Left">
                                                                    <asp:Label ID="lblran" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"employeetype")%>' />
                                                                </td>
                                                                <td valign="top" width="40%">
                                                                    <span class="normalTextSmaller">
                                                                        <%#DataBinder.Eval(Container.dataItem,"remarks")%>
                                                                    </span>
                                                                </td>
                                                                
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
            <td valign="top" colspan="2" align="center">
                <!--#Include virtual="../../../includes/hotkeylist.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
