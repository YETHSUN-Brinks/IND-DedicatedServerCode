<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ReassignATMOfficerHoildayRun.aspx.vb"
    Inherits="Run_RS_ReassignATMOfficerHoildayRun" %>

<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>
<link href="../../Css/Styles.css" rel="stylesheet" type="text/css" />
<body topmargin="0" leftmargin="0" id="mybody" runat="server">
    <script language="javascript" type="text/javascript">





        function SelectAll(chkVal, idVal, conName) {

            var conlength = conName.length;
            var frm = document.forms[0];
            if (idVal.indexOf('conName') != -1 && chkVal == true)
                alert(5);
            for (i = 0; i < frm.length; i++) {
                if (idVal.indexOf(idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {
                    if (chkVal == true) {
                        frm.elements[i].checked = true;
                    }
                    else {
                        frm.elements[i].checked = false;
                    }
                }

            }



        }


        function ComparePopup(gridName, value) {

            var myGrid = document.getElementById("<%= dgMagrationatm.ClientID %>");
            var oRows = myGrid.rows;
            var rawDataRows = new Array();
            var inps = myGrid.getElementsByTagName("input");

            var cell;
            var j = 0;
            for (var i = 0; i < oRows.length; i++) {
                var oRow = oRows[i];
                if (myGrid.rows(i).cells(0).children[0] != null && myGrid.rows(i).cells(0).children[0].checked == true) {
                    j = j + 1;
                    var index = myGrid.rows(i).cells(3).children[0].value;
                    var reason = myGrid.rows(i).cells(4).children[0].value;
                    if (index == "--Select--" || reason == "0") {
                        alert("Please Select ATM Officer or Reason");

                        return false;
                    }
                }
            }
            if (j == 0) {
                alert("Please Select Atleast 1 ATM");
                return false;
            }



        }
        

	
    </script>
    <form id="form1" runat="server">
    <div>
        <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
            <tr>
                <td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
                    height="58">
                    <table cellspacing="0" cellpadding="0" border="0" width="100%">
                        <tr>
                            <td width="10%" valign="top">
                                <asp:Image runat="server" ID="imglogo" />
                            </td>
                            <td width="100%">
                                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                    <tr>
                                        <td width="100%" align="center">
                                            <asp:Label ID="lblprjname" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="100%" valign="bottom">
                                            <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                <tr>
                                                    <td width="70%">
                                                        &nbsp;
                                                    </td>
                                                    <td>
                                                        <a href="#" runat="server" id="athelp" title="Help">Help</a>
                                                    </td>
                                                    <td>
                                                        <a href="#" title="Contact" runat="server" id="atcontact">Contact</a>
                                                    </td>
                                                    <td>
                                                        <a href="~/logout.aspx" title="Sign out" runat="server" id="atso">Sign Out</a>
                                                    </td>
                                                    <td class="li">
                                                        <b>Login:<asp:Label runat="server" ID="lblusername"></asp:Label>
                                                        </b>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="2" height="1" bgcolor="#0066cc">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">
                </td>
            </tr>
            <td width="100%" colspan="2" height="1" bgcolor="#8caee1" valign="top">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="50%">
                            <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                                border="0"><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<img
                                    alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                                    border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                                        border="0">&nbsp;Daily Run<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                                            border="0">&nbsp;Daily Run Finalization</font>
                        </td>
                    </tr>
                </table>
            </td>
        </table>
        <table id="Table1" class="tan-border" cellspacing="1" cellpadding="1" width="100%"
            border="0" runat="server">
            <tr>
                <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                    <asp:Label ID="lbltitle" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: x-small; font-weight: bold">
                    Route No:-
                    <asp:Label ID="lblRouteNo" runat="server" ForeColor="Red"></asp:Label>&nbsp;&nbsp;
                    RunNo:-
                    <asp:Label ID="lblRunNo" runat="server" ForeColor="Red"></asp:Label>&nbsp;&nbsp;
                    RunDate:-
                    <asp:Label ID="lblRunDate" runat="server" ForeColor="Red"></asp:Label>&nbsp;&nbsp;
                    Vehicle No:-
                    <asp:Label ID="lblVehicleNo" runat="server" ForeColor="Red"></asp:Label>&nbsp;&nbsp;
                    Vehicle Type:-
                    <asp:Label ID="lblVehicleType" runat="server" ForeColor="Red"></asp:Label>&nbsp;&nbsp;
                    GunMan:-
                    <asp:Label ID="lblGunman" runat="server" ForeColor="Red"></asp:Label>&nbsp;&nbsp;
                    Driver:-
                    <asp:Label ID="lblDriver" runat="server" ForeColor="Red"></asp:Label>&nbsp;&nbsp;
                    Vehicle Started Run Km:-
                    <asp:Label ID="lblKm" runat="server" ForeColor="Red"></asp:Label>&nbsp;&nbsp;
                </td>
            </tr>
            <tr>
                <td>
                </td>
            </tr>
             <tr>
                <td>
                </td>
            </tr>
             <tr>
                <td>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="100%" bgcolor="#ffffff" colspan="2">
                    <div id="dvatm" style="overflow: auto; height: 300px">
                        <asp:DataGrid ID="dgMagrationatm" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                            EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                            CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                            BorderColor="#ffffff" AllowPaging="false" ShowHeader="true" ShowHeaderWhenEmpty="true">
                            <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                            <PagerStyle CssClass="smlheading"></PagerStyle>
                            <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                            <Columns>
                                <asp:TemplateColumn>
                                    <HeaderStyle HorizontalAlign="left" Width="14px" CssClass="grid-header" VerticalAlign="Middle">
                                    </HeaderStyle>
                                    <ItemStyle HorizontalAlign="left" Width="35px" VerticalAlign="Top" CssClass="grid-first-item">
                                    </ItemStyle>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="CheckAll" OnClick="javascript: return SelectAll(this.checked, this.id,'cbatm');"
                                            runat="server" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="cbatm" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateColumn>
                                <asp:TemplateColumn>
                                    <HeaderStyle HorizontalAlign="left" Width="75px" CssClass="grid-header" VerticalAlign="Middle">
                                    </HeaderStyle>
                                    <ItemStyle HorizontalAlign="left" Width="75px" VerticalAlign="Top" CssClass="grid-first-item">
                                    </ItemStyle>
                                    <HeaderTemplate>
                                        <asp:LinkButton ID="lbatmid" runat="server" Text='Atm ID' CommandArgument="ibatmid"
                                            CommandName="atmnumber"></asp:LinkButton>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblatmid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                            Visible="True" />
                                        <asp:HiddenField ID="hndAtmid" Value='<%# DataBinder.Eval(Container, "DataItem.atmid")%>' runat="server" />
                                        <asp:HiddenField ID="hdnstatus" Value='<%# DataBinder.Eval(Container, "DataItem.status")%>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateColumn>
                                <asp:TemplateColumn>
                                    <HeaderStyle HorizontalAlign="left" Width="75px" CssClass="grid-header" VerticalAlign="Middle">
                                    </HeaderStyle>
                                    <ItemStyle HorizontalAlign="left" Width="75px" VerticalAlign="Top" CssClass="grid-first-item">
                                    </ItemStyle>
                                    <HeaderTemplate>
                                        <asp:LinkButton ID="lbatofficer1name" runat="server" Text='Currant ATM Officer' CommandArgument="ibatmid"
                                            CommandName="atmnumber"></asp:LinkButton>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblatofficer1name" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atofficer1name")%>'
                                            Visible="True"  Width="15px"/>
                                        <asp:HiddenField ID="hndatofficer1name" Value='<%# DataBinder.Eval(Container, "DataItem.atofficer1name")%>'
                                            runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateColumn>
                                <asp:TemplateColumn>
                                    <HeaderStyle HorizontalAlign="left" Width="150px" CssClass="grid-header" VerticalAlign="Middle">
                                    </HeaderStyle>
                                    <ItemStyle HorizontalAlign="left" Width="150px" VerticalAlign="Top" CssClass="grid-first-item">
                                    </ItemStyle>
                                    <HeaderTemplate>
                                        <asp:LinkButton ID="lnkAtmOfficer" runat="server" Text='ATM Officer' CommandArgument="lbAtmOfficer"
                                            CommandName="routeno"></asp:LinkButton>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlgrdAtmOfficer" runat="server" CssClass="fr2" DataTextField="employeenamewithlocktype"
                                            DataValueField="employeeid" AutoPostBack="false">
                                        </asp:DropDownList>
                                        <asp:HiddenField ID="hndAtmoffid" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.AtmOffId") %>' />
                                    </ItemTemplate>
                                </asp:TemplateColumn>
                                <asp:TemplateColumn>
                                    <HeaderStyle HorizontalAlign="left" Width="150px" CssClass="grid-header" VerticalAlign="Middle">
                                    </HeaderStyle>
                                    <ItemStyle HorizontalAlign="left" Width="150px" VerticalAlign="Top" CssClass="grid-first-item">
                                    </ItemStyle>
                                    <HeaderTemplate>
                                        <asp:LinkButton ID="lnkReason" runat="server" Text='Reason' CommandArgument="lblReason"
                                            CommandName="routeno"></asp:LinkButton>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlReason" runat="server" DataTextField="rejectedreason" DataValueField="rejectedreasonid"
                                            AutoPostBack="false" CssClass="fr2">
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateColumn>
                                <asp:TemplateColumn>
                                    <HeaderStyle HorizontalAlign="left" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                                    </HeaderStyle>
                                    <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                                    </ItemStyle>
                                    <HeaderTemplate>
                                        <asp:LinkButton ID="lnklocktype" runat="server" Text='Lock Type' CommandArgument="ilocktype"
                                            CommandName="locktype"></asp:LinkButton>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lbllocktype" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.locktypecode")%>'
                                            Visible="True" />
                                        <asp:HiddenField ID="hnddailyrunatmid" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.dailyrunatmid") %>' />
                                        <asp:HiddenField ID="hnddailyrunid" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.dailyrunid") %>' />
                                    </ItemTemplate>
                                </asp:TemplateColumn>
                                <asp:TemplateColumn>
                                    <HeaderStyle HorizontalAlign="left" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                                    </HeaderStyle>
                                    <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                                    </ItemStyle>
                                    <HeaderTemplate>
                                        <asp:LinkButton ID="link" runat="server" Text='' CommandArgument="ilocktype"
                                            CommandName="locktype"></asp:LinkButton>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Button ID="btnUpdate" CssClass="normaltextsmaller" Text='Update' runat="server"
                                            CommandName="Update" OnClientClick="return ComparePopup()"></asp:Button>
                                    </ItemTemplate>
                                </asp:TemplateColumn>
                            </Columns>
                        </asp:DataGrid>
                    </div>
                </td>
            </tr>
            <tr>
                <td width="100%" colspan="2">
                    <table cellspacing="2" cellpadding="3" width="100%" border="0">
                        <tr>
                            <td>
                                <asp:Label id="lblmessage" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Button ID="lbsubmit" runat="server" AccessKey="S" Text="Submit" OnClientClick="return ComparePopup()"
                                    Visible="true"></asp:Button>&nbsp;
                                    <asp:Button ID="btnCancel" runat="server" AccessKey="S" Text="Cancel" 
                                    Visible="true"></asp:Button>&nbsp;&nbsp;
                              <%--  <input id="btnclose" accesskey="c" type="button" onclick="cancelme('rslist.aspx')"
                                    value="Cancel" name="lbSave" runat="server">--%>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                * whereever select box & update button not visible it means that record is in underprocess for open a lock
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
