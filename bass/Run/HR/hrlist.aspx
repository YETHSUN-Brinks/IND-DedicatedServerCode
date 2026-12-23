<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.hrlist" CodeFile="hrlist.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Route Sheet<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Historical Data Entry</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">
function OpenWindow1(flg,did,daid)
{
    window.open("../DR/AtmTransfer.aspx?flg1=2&flg=" + flg + "&did=" + did + "&daid="+ daid  ,'','top=100,left=100,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=850,height=500;');
    return false;
}


function OpenDataEntryWindow(did,br)
{   window.open("../hr/edithrdetail.aspx?flg=2&id=" + did + "&br="+ br  ,'','top=50,left=10,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=1000,height=600;');
    return false;
}

    function GetConfirmClose()
	{    	    
		if (confirm("Do you want to Close Routesheet ?")==true)
			return true;
		else 
	     	return false;
	}
	
    </script>

    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="../../images/0x0.gif" border="0" height="0"></td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="20%">
                            Run Date</td>
                        <td class="smlheading" valign="top" width="10%">
                            Run No</td>
                        <td class="smlheading" valign="top" width="8%">
                            Day
                        </td>
                        <td class="smlheading" valign="top" width="8%">
                            Route
                        </td>
                        <td class="smlheading" valign="top" width="8%">
                            Shift
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Branch</td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:TextBox ID="rundate" Width="75%" runat="server" CssClass="fr2">
                            </asp:TextBox>
                            <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="rundate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="None">
                            </asp:RegularExpressionValidator>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtrunno" Width="75%" runat="server" CssClass="fr2">
                            </asp:TextBox></td>
                        <td valign="top">
                            <asp:TextBox ID="txtday" runat="server" CssClass="fr2" Width="40px"></asp:TextBox></td>
                        <td valign="top">
                            <asp:TextBox ID="txtroute" runat="server" CssClass="fr2" Width="40px"></asp:TextBox></td>
                        <td valign="top">
                            <asp:TextBox ID="txtshift" runat="server" CssClass="fr2" Width="40px"></asp:TextBox></td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../images/search1.gif"
                                AlternateText="Search" AccessKey="s"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
            </td>
            <tr>
                <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                    <img src="../../images/0x0.gif" border="0" height="1"></td>
            </tr>
        <tr>
            <td height="1" colspan="2" bgcolor="#000000" valign="top">
                <img src="../../images/0x0.gif" border="0" height="1"></td>
        </tr>
        <tr>
            <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                <asp:DataGrid ID="dgatm" DataKeyField="dailyrunid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True" PageSize="25">
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="16%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" AccessKey="A" runat="server" Visible='<%#Session("IsAddAllowed")%>'
                                        ImageUrl="../../images/new.gif" Text="Add" NavigateUrl="~/Run/HR/edithr.aspx?flg=1"></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemStyle Width="16%" CssClass="grid-edit-column"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbldailyrunid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.dailyrunid")%>'>
                                </asp:Label>
                                <asp:Label ID="LblIsHistoricalRun" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.isHistoricalrun")%>'>
                                </asp:Label>
                                <asp:HyperLink ID="hlrs" Visible="false" AccessKey="E" runat="server" ImageUrl="../../images/icon-floppy.gif"></asp:HyperLink>
                                <asp:HyperLink ID="hledit" AccessKey="E" runat="server" ImageUrl="../../images/icon-pencil.gif"
                                    Visible='<%# Session("IsEditAllowed")%>'></asp:HyperLink>
                                <asp:HyperLink ID="hlreasign" AccessKey="E" runat="server" ImageUrl="../../images/engineers.GIF"
                                    Visible='<%# Session("IsAssignAtmOffAllowed")%>'></asp:HyperLink>
                                <asp:ImageButton ID="hlplus" CommandName="Addcall" runat="server" ImageUrl="../../images/plus.gif"
                                    Visible='<%# Session("IsEditAllowed") %>'></asp:ImageButton>
                                <asp:ImageButton ID="ibprint" Visible="False" ImageUrl=" ../../Images/barcode.gif"
                                    runat="server"></asp:ImageButton>
                                <asp:ImageButton ID="ibedit" CommandName="Complete" runat="server" AlternateText="Close RouteSheet"
                                    ImageUrl="../../images/doorin1.gif" Visible='<%# Session("IsCloseRouteAllowed")%>'>
                                </asp:ImageButton>
                                <asp:ImageButton ID="ibtransfer" CommandName="Transfer" runat="server" AlternateText="ATM/Stop Transfer"
                                    ImageUrl="~/Images/action_forward.gif" Visible='<%# Session("IsAtmTransfer")%>'>
                                </asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbrd" runat="server" Text='Run Date' CommandArgument="ibrd" CommandName="rundate"
                                    OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibrd" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibrd" CommandName="rundate" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="15%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbvehicle" runat="server" Text='Branch' CommandArgument="ibvehicle"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibvehicle" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibvehicle" CommandName="branchname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblvehicle" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>' Visible="True" />
                                <asp:Label ID="lblBranchid"  Visible = "false" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchid")%>'></asp:Label>
                                <asp:Label ID="lblvehicleid"  runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.vehicleid")%>' Visible="false" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="7%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="7%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbrunno" runat="server" Text='Run No' CommandArgument="ibrunno"
                                    CommandName="runno" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibrunno" runat="server" AlternateText="Sort" ImageUrl="../../Images/up.gif"
                                    Visible="false" CommandArgument="ibrunno" CommandName="runno" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblisclose" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.isclose")%>'
                                    Visible="False" />
                                <asp:Label ID="lblatmoff" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmofficer1empid")%>'
                                    Visible="false" />
                                <asp:Label ID="lblrunno" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.runno")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="8%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbst" runat="server" Text='St Time' CommandArgument="ibst" CommandName="starttime"
                                    OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibst" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibst" CommandName="starttime" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblst" CssClass="normalTextSmaller" runat="server" Text='<%# ConvertFormatTime(DataBinder.Eval(Container, "DataItem.starttime"))%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="8%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbedt" runat="server" Text='Ed Time' CommandArgument="ibedt"
                                    CommandName="endtime" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibedt" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibedt" CommandName="endtime" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbledt" CssClass="normalTextSmaller" runat="server" Text='<%# ConvertFormatTime(DataBinder.Eval(Container, "DataItem.endtime"))%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="18%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="18%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbatmoff1" runat="server" Text='Atm Off1' CommandArgument="ibatmoff1"
                                    CommandName="fname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibatmoff1" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibatmoff1" CommandName="fname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblatmoff1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.fname")%> '
                                    Visible="True" />
                                <asp:Label ID="lblatmoff1_" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.lname")%> '
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="18%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="18%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbatmoff2" runat="server" Text='Atm Off2' CommandArgument="ibatmoff2"
                                    CommandName="atmoff2fname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibatmoff2" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibatmoff2" CommandName="atmoff2fname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblatmoff2" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmoff2fname")%>'
                                    Visible="True" />
                                <asp:Label ID="lblatmoff2_" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmoff2lname")%>'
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
                <asp:ValidationSummary ID="vsmessage" CssClass="normalTextSmaller" runat="server"
                    DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                    ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        
        <tr>
            <td align="left"colspan="2" width="100%">
               <%-- <!--#Include virtual="../../includes/hotkeylist.inc"-->--%>               
               <span class="normalTextSmaller"><font color="red"><b>*</b></font>Search : <b>ALT+S </b></span>&nbsp;      
               
               
            </td>
        </tr>
    </table>
</asp:Content>
