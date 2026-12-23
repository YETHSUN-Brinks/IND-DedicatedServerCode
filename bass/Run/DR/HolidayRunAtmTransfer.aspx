<%@ Page Language="VB" AutoEventWireup="false" CodeFile="HolidayRunAtmTransfer.aspx.vb"
    Inherits="Run_DR_HolidayRunAtmTransfer" %>

<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>
<link href="../../Css/Styles.css" rel="stylesheet" type="text/css" />
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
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
    function ValidFunc(id) {
        __doPostBack(id, '');
    }

    function ComparePopup(gridName, val) {
        debugger;
        var myGrid = document.getElementById("<%= dgMagrationatm.ClientID %>");
        var oRows = myGrid.rows;
        var rawDataRows = new Array();
        var items = myGrid.getElementsByTagName("input");
        var index = null;
        var cell;
        var j = 0;
        for (var i = 0; i < oRows.length; i++) {
            var oRow = oRows[i];

            if (myGrid.rows(i).cells(0).children[0] != null && myGrid.rows(i).cells(0).children[0].checked == true) {
                index = myGrid.rows(i).cells(2).children[1].value;

            }
            if (myGrid.rows(i).cells(0).children[0] != null && myGrid.rows(i).cells(0).children[0].checked == false) {
                if (myGrid.rows(i).cells(2).children[1] != null) {
                    index = myGrid.rows(i).cells(2).children[1].value;
                }

                if (index != null) {
                    if (myGrid.rows(i).cells(2).children[1] != null) {
                        if (index == myGrid.rows(i).cells(2).children[1].value) {

                            if (myGrid.rows(i).cells(0).children[0].checked == true) {
                                myGrid.rows(i).cells(0).children[0].checked = false;
                            }
                            else {
                                myGrid.rows(i).cells(0).children[0].checked = true;
                            }

                        }


                    }

                }


            }


        }


    }
        

</script>
<style type="text/css">
    .rounded_corners
    {
        border: 1px solid #A1DCF2;
        -webkit-border-radius: 8px;
        -moz-border-radius: 8px;
        border-radius: 8px;
        overflow: hidden;
    }
    .rounded_corners td, .rounded_corners th
    {
        border: 1px solid #A1DCF2;
        font-family: Arial;
        font-size: 10pt;
        text-align: center;
    }
    .rounded_corners table table td
    {
        border-style: none;
    }
    
    .paraGraphtext
    {
        white-space: pre-wrap;
    }
    .style1
    {
        FONT-WEIGHT: bold;
        FONT-SIZE: 0.7em;
        COLOR: white;
        height: 16px;
    }
</style>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="updatepanel" runat="server">
            <ContentTemplate>
                <table id="Table1" class="tan-border" cellspacing="1" cellpadding="1" width="100%"
                    border="0" runat="server">
                    <tr>
                        <td class="style1" align="left" bgcolor="#117fc0" colspan="3">
                            <asp:Label ID="lbltitle" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                        </td>
                    </tr>
                    <tr>
                        <td style="font-family: Calibri; font-size: x-small; font-weight: bold" colspan="2">
                            RouteNo:-
                            <asp:Label ID="lblRouteNo" runat="server"></asp:Label>&nbsp;&nbsp; RunNo:-
                            <asp:Label ID="lblRunNo" runat="server"></asp:Label>&nbsp;&nbsp;
                            <br />
                            RunDate:-
                            <asp:Label ID="lblRunDate" runat="server"></asp:Label>&nbsp;&nbsp; VehicleNo:-
                            <asp:Label ID="lblVehicleNo" runat="server"></asp:Label>&nbsp;&nbsp;
                        </td>
                         <td style="font-family: Calibri; font-size: x-small; font-weight: bold" colspan="2">
                            VehicleType:-
                            <asp:Label ID="lblVehicleType" runat="server"></asp:Label>&nbsp;&nbsp; GunMan:-
                            <asp:Label ID="lblGunman" runat="server"></asp:Label>&nbsp;&nbsp;
                             <br />
                             Driver:-
                            <asp:Label ID="lblDriver" runat="server"></asp:Label>&nbsp;&nbsp; VehicleRunKm:-
                            <asp:Label ID="lblKm" runat="server"></asp:Label>&nbsp;&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                        </td>
                    </tr>
                    <tr>
                        <td class="tableHeaderText" valign="top" align="left" bgcolor="#117fc0" colspan="3">
                            <asp:Label ID="Label4" Text="Please Select atleast one ATM/Stop" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" width="25%" colspan="2">
                            <span class="normalTextSmallerBold">ATM / STOPS :</span>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="100%" bgcolor="#ffffff" colspan="3">
                            <div id="dvatm" style="overflow: auto; height: 200px" class="rounded_corners" >
                                <asp:DataGrid ID="dgMagrationatm" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                                    BorderColor="#ffffff" AllowPaging="false" ShowHeader="true" ShowHeaderWhenEmpty="true">
                                    <HeaderStyle Font-Bold="false"></HeaderStyle>
                                    <%--PagerStyle CssClass="smlheading"></PagerStyle>--%>
                                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                                    <Columns>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top"></ItemStyle>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="CheckAll" OnClick="javascript: return SelectAll(this.checked, this.id,'cbatm');"
                                                    runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="cbatm" runat="server" OnCheckedChanged="cbatm_OnCheckedChanged"
                                                    AutoPostBack="true" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="left" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Wrap="true" VerticalAlign="Top"></ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbatmid" runat="server" Text='Atm ID' CommandArgument="ibatmid"
                                                    CommandName="atmnumber"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblatmid" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                                    Visible="True" />
                                                <asp:HiddenField ID="hndAtmid" Value='<%# DataBinder.Eval(Container, "DataItem.atmid")%>'
                                                    runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Wrap="true" VerticalAlign="Top"></ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbatofficer1name" runat="server" Text='ATM Officer' CommandArgument="ibatmid"
                                                    CommandName="atmnumber"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblatofficer1name" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atofficer1name")%>'
                                                    Visible="True" CssClass="paraGraphtext" />
                                                <asp:HiddenField ID="hndatofficer1name" Value='<%# DataBinder.Eval(Container, "DataItem.atofficer1name")%>'
                                                    runat="server" />
                                                <asp:HiddenField ID="hnddailyrunatmid" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.dailyrunatmid") %>' />
                                                <asp:HiddenField ID="hnddailyrunid" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.dailyrunid") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                    </Columns>
                                </asp:DataGrid>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td class="tableHeaderText" valign="top" align="left" bgcolor="#117fc0" colspan="3">
                            <asp:Label ID="Label3" Text="Transfer to" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" colspan="2">
                            <span class="normalTextSmallerBold">Run No :<font color="red"> <b></b></font></span>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlrunno" runat="server" CssClass="fr2" EnableViewState="true"
                                DataTextField="runno" DataValueField="dailyrunid" CausesValidation="false" AutoPostBack="false">
                            </asp:DropDownList>
                            <asp:HiddenField ID="hdnismhlock" runat="server" />
                            <asp:HiddenField ID="hdnissnglock" runat="server" />
                            <asp:HiddenField ID="hdnmanual" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                        </td>
                    </tr>
                    <tr>
                        <td width="25%">
                        </td>
                        <td>
                            <input id="lbsubmit" runat="server" type="submit" value="Submit" />
                            <input id="lbclose" runat="server" type="button" onclick="window.close();" value="Exit" />
                        </td>
                    </tr>
                    <tr>
                        <td class="normalTextSmaller" colspan="2">
                            <asp:Label ID="lblmessage" runat="server" ForeColor="red" EnableViewState="false"></asp:Label>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    </form>
</body>
</html>
