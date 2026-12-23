<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="frmAnnexure.aspx.vb" Inherits="BASS.frmAnnexure" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">

    <script type="text/javascript" language="javascript">
    function viewAnnexure(id) {
        window.open("AnnexureInfo.aspx?id=" + id, '', 'top=175,left=170,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=no,resizable=no,copyhistory=1,width=650,height=300;')

    }
    function CheckLength(obj, len) {
        //alert(obj.value)
        //var textbox = document.getElementById(obj).value;
        var textbox = obj.value;
        //alert(textbox.length);
        if (textbox.length >= len) {
            //alert('hi');
            return false;
        }
        else {
            //alert('hi1');
            return true;
        }
    }
</script> 
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Stop Feasibility    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="10%">
                           From Date
                        </td>
                         <td class="smlheading" valign="top" width="10%">
                            To Date
                        </td>
                        <td class="smlheading" valign="top" width="20%">
                            Client Name
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            On Call / Beat
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Feasible
                        </td>                      
                        <td class="smlheading" valign="top" width="10%">
                            Status
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                        </td>
                    </tr>
                    <tr>  
                        <td  class="smlheading" valign="top" width="10%">
                            <asp:TextBox ID="txtfromdate" Width="100" runat="server"></asp:TextBox>
                            <asp:RegularExpressionValidator
                        ID="revsdate" runat="server" Display="Dynamic" ErrorMessage="Please enter proper from date Ex. 01/02/2005"
                        ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                        </td>    
                        <td  class="smlheading" valign="top" width="10%">
                            <asp:TextBox ID="txttodate" Width="100" runat="server"></asp:TextBox>
                            <asp:RegularExpressionValidator
                        ID="RegularExpressionValidator1" runat="server"  Display="Dynamic" ErrorMessage="Please enter proper to date Ex. 01/02/2005"
                        ControlToValidate="txttodate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                        </td>                    
                        <td class="smlheading" valign="top" width="20%">
                            <asp:TextBox ID="txtclientname" Width="200" runat="server" onkeypress="return CheckLength(this,100);"></asp:TextBox>
                            
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            <asp:DropDownList ID="ddloncallbeat" runat="server">
                                <asp:ListItem Selected="True" Text="--Select--" Value="0"></asp:ListItem>
                                <asp:ListItem Text="On Call" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Beat" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            <asp:DropDownList ID="ddlfeasible" runat="server">
                                <asp:ListItem Selected="True" Text="--Select--" Value="0"></asp:ListItem>
                                <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                <asp:ListItem Text="No" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                        </td>                        
                        <td class="smlheading" valign="top" width="10%">
                            <asp:DropDownList ID="ddlstatus" runat="server">
                                <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                <asp:ListItem Value="Open" Text="Open" Selected="True"></asp:ListItem>
                                <asp:ListItem Value="Close" Text="Close"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="smlheading" valign="top" width="30%">
                            <asp:ImageButton ID="ibsearch" runat="server" ImageUrl="../Images/search1.gif" ToolTip="Search" AccessKey="s" />
                            <asp:Label ID="lblsearch" runat="server" Visible="false"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        
        <tr>
            <td height="0" colspan="2" bgcolor="#000000" valign="top">                
            </td>
        </tr>
        <tr>
            <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                <asp:DataGrid ID="dgannexure8" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True" DataKeyField="annexure8id">
                    <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="11%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="11%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" Visible="false" AccessKey="A" runat="server" NavigateUrl="frmaddannexure.aspx?flg=1"
                                    ImageUrl="../images/new.gif"></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemTemplate >
                                <asp:HyperLink ID="hlview" runat="server" ImageUrl="../Images/icon_detail.gif"></asp:HyperLink>
                                <asp:HyperLink runat="server" ImageUrl="../Images/icon-pencil.gif" Visible='<%#Session("IsEditAllowed")%>'
                                    ID="hledit"></asp:HyperLink>
                                <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../images/icon-delete.gif"
                                    Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete"
                                    CausesValidation="False" ID="cmddel"></asp:ImageButton>
                                <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../images/approve2.gif"
                                    AlternateText="Close Request" CommandName="Close" CausesValidation="False" ID="cmdclose">
                                </asp:ImageButton>
                                <asp:HiddenField ID="hdnstatusid" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "statusid")%>' />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="20%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="20%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbclientname" runat="server" Text='Client Name' CausesValidation="false"
                                    CommandArgument="ibclientname" CommandName="clientname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibclientname" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibclientname" CommandName="clientname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblclientname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "clientname")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="12%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="12%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lblimit" runat="server" Text='Cash Pickup Limit' CausesValidation="false"
                                    CommandArgument="iblimit" CommandName="limit" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="iblimit" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="iblimit" CommandName="limit" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbllimit" CssClass="normalTextSmaller" Text='&nbsp;<%# String.Format("{0:0.00}",DataBinder.Eval(Container.DataItem, "limit"))%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="11%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="11%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbrequestdate" runat="server" Text='Request Date' CausesValidation="false"
                                    CommandArgument="ibrequestdate" CommandName="requestdate" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibrequestdate" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibrequestdate" CommandName="requestdate" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblrequestdate" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "requestdate")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="8%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbonbeatcall" runat="server" Text='On/Beat' CausesValidation="false"
                                    CommandArgument="ibonbeatcall" CommandName="onbeatcall" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibonbeatcall" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibonbeatcall" CommandName="onbeatcall" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblonbeatcall" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "onbeatcall")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="11%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="11%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbservicetype" runat="server" Text='Service Type' CausesValidation="false"
                                    CommandArgument="ibservicetype" CommandName="servicetype" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibservicetype" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibservicetype" CommandName="servicetype" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblservicetype" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "servicetype")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="8%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbfeasible" runat="server" Text='Feasible' CausesValidation="false"
                                    CommandArgument="ibfeasible" CommandName="feasible" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibfeasible" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibfeasible" CommandName="feasible" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblfeasible" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "feasible")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="7%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbclbcl" runat="server" Text='CL/BCL' CausesValidation="false"
                                    CommandArgument="ibclbcl" CommandName="clbcl" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibclbcl" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibclbcl" CommandName="clbcl" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblclbcl" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "clbcl")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="18%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="18%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbstatusid" runat="server" Text='Status' CausesValidation="false"
                                    CommandArgument="ibstatusid" CommandName="statusid" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibstatusid" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibstatusid" CommandName="statusid" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblstatusid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "statusid")%>'
                                    runat="server" />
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
                <asp:ValidationSummary ID="vsmessage" CssClass="normalTextSmaller" runat="server"
                    DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                    ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="left">
                <!--#Include virtual="../includes/hotkeylist.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
