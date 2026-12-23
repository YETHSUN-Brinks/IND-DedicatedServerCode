<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.MRemployee" MasterPageFile="~/MPBASSMain.master"
    CodeFile="MRemployee.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Employee Master<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Change Master Run Employee</font></asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">

    <script language="javascript" type="text/javascript">
function getConfirm()
{
   if ((parseInt(document.getElementById("ctl00_CPH2_hdnmrcount").value)) < 0){
                return true;
    }
    else
    {
    alert("No Master Run assigned to this employee.")
    return false;
    }
    
    if (Page_ClientValidate() == true){				
				return true;
			}else{
				return false;
			} 
			return true;
		
 }
    </script>

    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
        </tr>
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <asp:Panel ID="pnlmr" runat="server" Visible="false">
            <tr>
                <td valign="top" colspan="2">
                    <table cellspacing="2" cellpadding="0" border="0" width="100%">
                        <tr>
                            <td class="smlheading" valign="top" width="18%">Branch&nbsp;</td>
                            <td class="smlheading" valign="top" width="60%">Terminated Employee</td>
                            <td><asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                        </tr>
                        <tr>
                            <td valign="top" width="18%">
                                <asp:DropDownList ID="ddlbranch" AutoPostBack="true" runat="server" CssClass="fr2" DataTextField="branchname"
                                    DataValueField="branchid">
                                </asp:DropDownList>&nbsp;
                            </td>
                            <td valign="top" width="60%">
                                <asp:DropDownList ID="ddlterminateemployee" runat="server" CssClass="fr2" DataTextField="fname" DataValueField="employeeid"></asp:DropDownList>
                                <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="ddlterminateemployee"
                                    MinimumValue="1" MaximumValue="99999" Display="Static" ErrorMessage="Please select the terminate employee"
                                    CssClass="normalTextSmaller"></asp:RangeValidator>
                            </td>
                            <td>
                                <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif"
                                    AlternateText="Search" AccessKey="s"></asp:ImageButton>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
             <tr>
                <td height="1" colspan="2" bgcolor="#000000" valign="top">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
            </tr>
        </asp:Panel>
        <asp:Panel ID="pnl1" runat="server" Visible="false">
            <tr height="15px">
                <td width="25%">
                    <span class="normalTextSmallerBold">Old Employee Code</span></td>
                <td>
                    <asp:Label ID="lblempcode" runat="server" CssClass="normalTextSmaller"></asp:Label></td>
            </tr>
            <tr height="15px">
                <td width="25%">
                    <span class="normalTextSmallerBold">Old Employee Name</span></td>
                <td bgcolor="#eeeeee">
                    <asp:Label ID="lblempname" runat="server" CssClass="normalTextSmaller"></asp:Label></td>
            </tr>
            <tr height="15px">
                <td width="25%">
                    <span class="normalTextSmallerBold">Old Emloyee Branch</span></td>
                <td>
                    <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmaller"></asp:Label>
                    <input type="hidden" id="hdnbranchid" runat="server" /></td>
            </tr>
            <tr height="15px">
                <td width="25%">
                    <span class="normalTextSmallerBold">New Employee Name</span></td>
                <td valign="middle" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlnewemployee" runat="server" DataTextField="fname" DataValueField="employeeid">
                    </asp:DropDownList>
                    <asp:RangeValidator ID="range1" runat="server" ControlToValidate="ddlnewemployee"
                        MinimumValue="1" MaximumValue="99999" Display="Static" ErrorMessage="Please select the new employee"
                        CssClass="normalTextSmaller"></asp:RangeValidator></td>
            </tr>
            <tr>
                <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
            </tr>
            <tr>
                <td height="1" colspan="2" bgcolor="#000000" valign="top">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
            </tr>
        </asp:Panel>
        <tr>
            <td align="left" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                <asp:DataGrid ID="dgmr" DataKeyField="masterrunid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label runat="server" ID="lblrunno1" Text="Run No"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblrunno" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "runno")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="20%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="20%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label runat="server" ID="lblposition1" Text="Position"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblposition" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "empposition")%>'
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
                <input type="hidden" id="hdnmrcount" name="hdnmrcount"  runat="server" />
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsmessage" runat="server" DisplayMode="List" EnableClientScript="True"
                    HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td align="center" width="100%" colspan="2">
                <input type="submit" runat="server" id="lbsave" name="Submit" value="Submit" />&nbsp;&nbsp;
                <input type="button" value="Cancel" runat="server" accesskey="c" id="btncancel" name="btncancel">
            </td>
        </tr>
        <tr>
            <td colspan="2" align="center" class="normalTextSmaller">
                <asp:Label ID="lblmessage" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="left">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label></td>
        </tr>
    </table>
</asp:Content>
