<%@ Page Language="VB" AutoEventWireup="false" CodeFile="BatchGenrateview.aspx.vb"
    Inherits="BASS.StopEntry" MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="STOP" Src="~/UserControls/StopEntry.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Stop Entry&nbsp;</font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">

    <script language="javascript" src="../Ajax/JS/52.js"></script>

    <script language="javascript">
function CheckTodate()
{

var fromdate=document.getElementById('<%=txtfromdate.ClientID%>')
var todate=document.getElementById('<%=txttodate.ClientID%>')
//if(CheckDate(fromdate,"Please Enter Proper from Date")== false)
//{
//return false ;
//}

if(fromdate.value != "" && todate.value=="")
{

alert("Please Enter To date")
todate.focus();
return false;
//if(CheckDate(todate,"Please Enter Proper To Date")== false)
//{
//return false ;
//}
}
if(todate.value != "" && fromdate.value=="")
{

alert("Please Enter From date")
fromdate.focus();
return false;
}
if (Page_ClientValidate() == true){				
			return true;
		}else{
			return false;
		} 
}
    </script>

    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="30%">
                            Branch
                        </td>
                        <td class="smlheading" valign="top" width="30%">
                            Customer
                        </td>
                        <td class="smlheading" valign="top" width="30%">
                            Batch No</td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="30%">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" Width="90%" DataTextField="branchname"
                                DataValueField="branchid" AutoPostBack="true">
                            </asp:DropDownList>
                        </td>
                        <td valign="top" align="left" width="30%">
                            <asp:DropDownList ID="ddlcustname" runat="server" CssClass="fr2" Width="90%" DataTextField="customername"
                                DataValueField="customerid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top" align="left" width="30%">
                            <asp:DropDownList ID="ddlbatchno" runat="server" CssClass="fr2" Width="40%" DataTextField="batchno"
                                DataValueField="batchno">
                                <asp:ListItem Value="0" Text="21"></asp:ListItem>
                                <asp:ListItem Value="1" Text="22"></asp:ListItem>
                                <asp:ListItem Value="2" Text="23"></asp:ListItem>
                                <asp:ListItem Value="3" Text="24"></asp:ListItem>
                                <asp:ListItem Value="4" Text="25"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="20%">
                            From Date</td>
                        <td class="smlheading" valign="top" width="20%">
                            To Date</td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="20%">
                            <asp:TextBox ID="txtfromdate" runat="server" CssClass="fr2" Width="75px" MaxLength="10"
                                Enabled="false"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="Dynamic">                               
                            </asp:RegularExpressionValidator>
                        </td>
                        <td valign="top" align="left" width="20%">
                            <asp:TextBox ID="txttodate" runat="server" CssClass="fr2" Width="75px" MaxLength="10"
                                Enabled="false"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txttodate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="Dynamic">
                            </asp:RegularExpressionValidator>
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" AccessKey="S" ImageUrl="../images/search1.gif"
                                AlternateText="Search"></asp:ImageButton>
                        </td>
                        <td>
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
            <td height="300" valign="top" colspan="2" bgcolor="#ffffff">
                <asp:DataGrid ID="dgcdp" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True">
                    <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="10%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="imgbt" runat="server" ToolTip="Add Pickup" ImageUrl="~/Images/new.gif"
                                    NavigateUrl="~/BATCH/AddPickup.aspx" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:HyperLink runat="server" ID="imgaddpickup" NavigateUrl="Ignorebatch.aspx" ImageUrl="~/Images/not_trusted.gif"
                                    title="Ignore Pick Up" Style="cursor: hand" />
                                <asp:HyperLink runat="server" ID="imgremovepickup" ImageUrl="../Images/icon-delete.gif"
                                    title="Remove Pick Up" Style="cursor: hand" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbranch" CausesValidation="false" runat="server" Text='Customer'
                                    CommandArgument="ibbranch" CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbranch" CausesValidation="false" runat="server" AlternateText="Sort"
                                    ImageUrl="../images/up.gif" Visible="false" CommandArgument="ibbranch" CommandName="branchname"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbranch" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Customer")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lstopid" runat="server" Text='BAIPL Stop ID' CausesValidation="false"
                                    CommandArgument="ibstopid" CommandName="stopid" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibstopid" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibstopid" CommandName="stopid" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblstopid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "BAIPL Stop ID")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lcuststopid" runat="server" Text='Cust Stop ID' CausesValidation="false"
                                    CommandArgument="ibcuststopid" CommandName="customerunid" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibcuststopid" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibcuststopid" CommandName="customerunid" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblcuststopid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Cust Stop ID")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lstopname" runat="server" Text='Hierarchy code' CausesValidation="false"
                                    CommandArgument="ibstopname" CommandName="stopdesc" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibstopname" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibstopname" CommandName="stopdesc" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblstopname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Hierarchy code")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lpickupdate" runat="server" Text='Customer code' CausesValidation="false"
                                    CommandArgument="ibpickupdate" CommandName="pickupdate" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibpickupdate" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibpickupdate" CommandName="pickupdate" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblpick" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Customer code")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="right" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="right" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="ldslip" runat="server" Text='Account Number' CausesValidation="false"
                                    CommandArgument="ibdslip" CommandName="TotalAmtDS" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibdslip" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibdslip" CommandName="TotalAmtDS" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbldslip" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "Account Number")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="right" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="right" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lphy" runat="server" Text='Pick up date' CausesValidation="false"
                                    CommandArgument="ibphy" CommandName="TotalAmtPC" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibphy" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibphy" CommandName="TotalAmtPC" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblphy" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Pick up date")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
                <div id="oDiv" style="left: 100px; visibility: hidden; position: absolute; top: 4px;">
                </div>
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
            <td colspan="2">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="100%" valign="bottom">
                            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                <tr>
                                    <td width="100%">
                                        <BA:PagePosition ID="PagePosition" Visible="True" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="4">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td valign="top" align="left" colspan="4">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
