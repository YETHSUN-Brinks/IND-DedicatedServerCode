<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BurialToCustomer.aspx.cs"
    MaintainScrollPositionOnPostback="true" Inherits="BurialAccount_BurialToCustomer" %>

<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asptool" %>
<%@ Register TagPrefix="asp" Namespace="Saplin.Controls" Assembly="DropDownCheckBoxes" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <script src="../jquery/jquery-1.8.0.min.js" type="text/javascript"></script>
    <script src="../jquery/jquery-1.6.min.js" type="text/javascript"></script>
    <script src="../jquery/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../jquery/jquery-1.7.2.min.js" type="text/javascript"></script>
    <title></title>
    <link id="LINK1" href="~/Css/Styles.css" type="text/css" runat="server" rel="stylesheet">
    <script type="text/javascript">
        function Isnumber() {
            $(function () {
                $('[id$=txtBurialamount]').keypress(function (e) {
                    if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                        //   $('#errmsg2').html("Digits Only").show().fadeOut("slow");
                        return false;
                    }

                });
            });
        }
        function Difference() {
            $(function () {
                $('[id$=txtBurialamount]').keyup(function () {

                    if ($('[id$=txtBurialamount]').val() != "") {
                        $('[id$=txtdiff]').val($('[id$=txtBurialamount]').val() - $('[id$=txtpickupdeposlip]').val());  // txtpickupdeposlip
                    }
                });
            });
        }
        $(function () {
            $('[id$=txtdiff]').keypress(function (e) {
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                    //   $('#errmsg2').html("Digits Only").show().fadeOut("slow");
                    return false;
                }

            });
        });
        function check() {

            var IsTrue1 = true;
            $(function () {
                if ($('[id$=txtBurialamount]').val() == "") {
                    alert("Please Enter Burial Amount");
                    IsTrue1 = false;
                }
                else {


                    //alert($('[id$=txtdiff]').val());
                    if ($('[id$=txtdiff]').val() == "0" || $('[id$=txtdiff]').val() == "") {
                        IsTrue1 = true;

                    }
                    else {


                        if ($('[id$=ddlReason]').val() == "0") {
                            alert("Please Select Reason");
                            IsTrue1 = false;
                        }
                        if ($.trim($('[id$=txtRemarks]').val()) == "" && IsTrue1 == true) {
                            alert("Please Enter Remarks!!");
                            IsTrue1 = false;
                        }
                    }
                }
            });


            if (IsTrue1) {
                IsTrue1 = Page_ClientValidate("g2");
            }
            return IsTrue1;
        }
        //         $(document).ready(function () {
        //            var sum = 0;
        //            $("[id$=GridBurialtoCustomer] input[id*='CheckRow']").click(function () {
        //                $('#tr').each(function () {
        //                    if ($(this).find('input:checkbox').attr("checked"))
        //                        window.alert(sum.toString());
        //                        sum += parseInt($("[id$=GridBurialtoCustomer]").find('input[id$=lblphypickupamount]').attr("value"));
        //                   
        //                });
        //               
        //            });
        //        });


        //        $(document).ready(function () {

        //            $("[id$=GridBurialtoCustomer] input[id*='CheckRow']").click(function () {


        //                //   var a = 0;
        //                //    var b = 0;


        //                for (var i = 0; $('#GridBurialtoCustomer  tr').length > i; i = i + 1) {
        //                    if ($("#GridBurialtoCustomer tbody  tr:eq(" + i + ") input[id*='CheckRow']").is(":checked")) {

        //                        //        a = a + parseInt($('td:eq(' + 6 + ')', '#GridBurialtoCustomer tbody tr:eq(' + i + ')').html());
        //                        //        b = b + parseInt($('td:eq(' + 5 + ')', '#GridBurialtoCustomer tbody tr:eq(' + i + ')').html());
        //                    }

        //                }
        //                //alert(a);
        //                //   $('[id$=txtpickupphyamt]').val(a);
        //                //   $('[id$=txtpickupdeposlip]').val(b);
        //            });
        //        });


        function CheckGridBurialToCust() {

            $(document).ready(function () {




                $("[id$=GridBurialtoCustomer] input[id*='CheckAll']").click(function () {

                    // var a = 0;
                    //  var b = 0;

                    for (var i = 0; $('#GridBurialtoCustomer  tr').length > i; i = i + 1) {
                        $("#GridBurialtoCustomer tbody  tr:eq(" + i + ") input[id*='CheckRow']:checkbox").attr("checked", $(this).is(':checked'));
                        //$("#GridBurialtoCustomer input[id*='CheckRow']:checkbox").attr('checked', $(this).is(':checked'));
                        if ($("#GridBurialtoCustomer tbody  tr:eq(" + i + ") input[id*='CheckRow']").is(":checked")) {

                            //     a = a + parseInt($('td:eq(' + 5 + ')', '#GridBurialtoCustomer tbody tr:eq(' + i + ')').html());
                            //     b = b + parseInt($('td:eq(' + 6 + ')', '#GridBurialtoCustomer tbody tr:eq(' + i + ')').html());

                        }



                    }

                    //  $('[id$=txtpickupphyamt]').val(a);
                    //  $('[id$=txtpickupdeposlip]').val(b);


                });


            });
        }

        function CheckGridSelectedBurialToCust() {
            $(document).ready(function () {

                $("[id$=GridSelected] input[id*='CheckAllSelected']").click(function () {

                    for (var i = 0; $('#GridSelected  tr').length > i; i = i + 1) {
                        $("#GridSelected tbody  tr:eq(" + i + ") input[id*='CheckRowSelected']:checkbox").attr("checked", $(this).is(':checked'));

                    }

                });
            });
        }


        function Validate() {

            var isValid = false;

            isValid = Page_ClientValidate("g1");

            //            if (isValid) {

            //                isValid = Page_ClientValidate('g2');

            //            }

            // alert(isValid);
            return isValid;

        }

    </script>
    <style type="text/css">
        .FixedHeader
        {
            position: absolute;
            font-weight: bold;
        }
        
        .modal
        {
            position: fixed;
            z-index: 999;
            height: 100%;
            width: 100%;
            top: 0;
            background-color: Black;
            filter: alpha(opacity=60);
            opacity: 0.6;
            -moz-opacity: 0.8;
        }
        
        .center
        {
            z-index: 1000;
            margin: 300px auto;
            padding: 10px;
            width: 84px;
            background-color: White;
            border-radius: 10px;
            filter: alpha(opacity=100);
            opacity: 1;
            -moz-opacity: 1;
        }
    </style>
</head>
<body topmargin="0" leftmargin="0" id="mybody">
    <form id="form1" runat="server">
    <asptool:ToolkitScriptManager ID="toolkit1" runat="server">
    </asptool:ToolkitScriptManager>
    <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
        <tr>
            <td width="100%" colspan="2" align="left" valign="middle" background="../images/top1bg.gif"
                height="58">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="10%" valign="top">
                            <asp:Image runat="server" ID="imglogo" ImageUrl="~/Images/logo.gif" />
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
                <%-- <img src="../images/0x0.gif" border="0" height="1">--%>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2" height="19px" bgcolor="#8caee1" valign="top">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td colspan="2" align="left" valign="top">
                            <img alt="" hspace="0" src="../Images/arrow1.gif" border="0" /><font face="arial"
                                size="2">&nbsp;<a href="../default.aspx" title="Home">Home</a></font>&nbsp;
                            <img alt="" hspace="0" src="../Images/arrow1.gif" border="0" /><font face="arial"
                                size="2">&nbsp;<a href="../BurialAccount/ListingOfBurialToCustomer.aspx" title="Home">List
                                    of Burial To Customer</a></font>&nbsp;
                            <img alt="" hspace="0" src="../Images/arrow1.gif" border="0" /><font face="arial"
                                size="2">&nbsp;<a href="../BurialAccount/BurialToCustomer.aspx" title="Home">Burial
                                    To Customer</a></font>
                        </td>
                        <td>
                            <%--<BA:approveatm ID="Approveatm1"  Visible ="true" runat="server"/>--%>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="2" height="1" bgcolor="#0066cc">
                <%-- <img src="../images/0x0.gif" border="0" height="1">--%>
            </td>
        </tr>
        <tr>
            <td bgcolor="#ffffff" width="80%" valign="top">
                <table cellpadding="0" cellspacing="0" border="0" width="100%">
                    <tr>
                        <td align="center">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td valign="top" colspan="2">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="20%">
                            BillToCustomer :
                        </td>
                        <td class="smlheading" valign="top" width="20%">
                            Service Customer :
                        </td>
                        <td class="smlheading" valign="top" width="15%">
                            From Pickup Date :
                        </td>
                        <td class="smlheading" valign="top" width="15%">
                            To Pickup Date :
                        </td>
                        <td class="smlheading" valign="top" width="15%">
                            Branch :
                        </td>
                        <td class="smlheading" valign="top" width="15%">
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="20%">
                            <asp:DropDownList ID="ddlBillToCustomer" runat="server" CssClass="fr2" Width="90%"
                                DataTextField="Billtocustomer" AutoPostBack="true"  OnSelectedIndexChanged="ddlBillToCustomer_SelectedIndexChanged" DataValueField="Billtocustomerid">
                            </asp:DropDownList>
                        </td>
                         <td valign="top" align="left" width="20%">
                         <asp:DropDownCheckBoxes ID="ddlCustomer" runat="server" CssClass="fr2" Width="90 px"
                                DataTextField="customername" UseButtons="true" DataValueField="customerid" UseSelectAllNode="true">
                            </asp:DropDownCheckBoxes>
                         
                        </td>
                        <%--mm/dd/yyyy   ValidationExpression="^([0]\d|[1][0-2])\/([0-2]\d|[3][0-1])\/([2][01]|[1][6-9])\d{2}(\s([0-1]\d|[2][0-3])(\:[0-5]\d){1,2})?$"--%>
                        <td valign="top" align="left" width="15%">
                            <asp:TextBox ID="frompickupdate" runat="server" ValidationGroup="g1" CssClass="fr2"
                                Height="15px" Width="75px" MaxLength="10"> </asp:TextBox>
                            <asptool:CalendarExtender ID="CalendarExtender1" runat="server" DaysModeTitleFormat="dd/MM/yyyy"
                                Format="dd/MM/yyyy" PopupButtonID="frompickupdate" TargetControlID="frompickupdate">
                            </asptool:CalendarExtender>
                            <asp:RegularExpressionValidator ID="RegularExpressionfrompickupdate" runat="server"
                                CssClass="normalTextSmaller" ControlToValidate="frompickupdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Format(DD/MM/YYYY)" ValidationGroup="g1" Display="Dynamic"> </asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" Display="Dynamic" ValidationGroup="g1"
                                SetFocusOnError="true" runat="server" CssClass="normalTextSmaller" ControlToValidate="frompickupdate"
                                ErrorMessage="Please Enter From Pickup Date !!"></asp:RequiredFieldValidator>
                        </td>
                        <td valign="top" align="left" width="15%">
                            <asp:TextBox ID="topickupdate" runat="server" ValidationGroup="g1" CssClass="fr2"
                                Height="15px" Width="75px" MaxLength="10"> </asp:TextBox>
                            <asptool:CalendarExtender ID="CalendarExtender2" runat="server" DaysModeTitleFormat="dd/MM/yyyy"
                                Format="dd/MM/yyyy" PopupButtonID="topickupdate" TargetControlID="topickupdate">
                            </asptool:CalendarExtender>
                            <asp:RegularExpressionValidator ID="RegularExpressiontopickupdate" runat="server"
                                CssClass="normalTextSmaller" ControlToValidate="topickupdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Format(DD/MM/YYYY)" ValidationGroup="g1" Display="Dynamic"> </asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" Display="Dynamic" ValidationGroup="g1"
                                SetFocusOnError="true" runat="server" CssClass="normalTextSmaller" ControlToValidate="topickupdate"
                                ErrorMessage="Please Enter To Pickup Date!!"></asp:RequiredFieldValidator>
                        </td>
                        <td valign="top" align="left" width="15%">
                            <%--  <asp:DropDownList ID="ddlbranch" runat="server" Visible="false" CssClass="fr2" Width="90%" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>--%>
                            <asp:DropDownCheckBoxes ID="ddlbranch" runat="server" CssClass="fr2" Width="90 px"
                                DataTextField="branchname" UseButtons="true" DataValueField="branchid" UseSelectAllNode="true">
                            </asp:DropDownCheckBoxes>
                        </td>
                        <td valign="top" align="left" width="15%">
                            <asp:Button ID="btnSearch" runat="server" ValidationGroup="g1" CssClass="fr2" Width="75px"
                                Height="20px" Text="Search" OnClientClick="return Validate()" OnClick="btnSearch_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td align="left" colspan="2">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="48%" bgcolor="8caee1">
                            <asp:Label ID="lblTitleParentGridburialtocustomer" class="smlheading" Style="font-weight: bold;
                                background-color: #8caee1" runat="server" Text="Pending Stops "></asp:Label>
                        </td>
                        <td width="4%">
                            &nbsp;
                        </td>
                        <td width="48%" bgcolor="8caee1">
                            <asp:Label ID="Label8" class="smlheading" Style="font-weight: bold; background-color: #8caee1"
                                runat="server" Text="Selected Stops "></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="2" bgcolor="#000000" valign="top">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td height="300" valign="top" width="45%" bgcolor="#ffffff">
                            <div style="width: 650px; border: 1px solid black; height: 300px; max-height: 300px;
                                overflow: scroll">
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:GridView ID="GridBurialtoCustomer" Width="250%" HeaderStyle-BackColor="#eeeeee"
                                            EnableViewState="True" ShowFooter="true" DataKeyNames="dailyrunstopid" AutoGenerateColumns="False"
                                            BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                                            AllowSorting="True" BorderColor="#ffffff" AllowPaging="false" runat="server"
                                            OnSorting="GridBurialtoCustomer_Sorting" OnSelectedIndexChanging="GridBurialtoCustomer_SelectedIndexChanging"
                                            OnRowDataBound="GridBurialtoCustomer_RowDataBound">
                                            <HeaderStyle Font-Bold="True" Width="80px" BorderColor="Black" CssClass="grid-header" />
                                            <PagerStyle CssClass="smlheading"></PagerStyle>
                                            <AlternatingRowStyle CssClass="grid-alternate-item" />
                                            <Columns>
                                                <asp:TemplateField>
                                                    <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                        Width=".5%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width=".5%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <HeaderTemplate>
                                                        <asp:CheckBox ID="CheckAll" ToolTip="Select All" Text='<%# Eval("dailyrunstopid") %>'
                                                            runat="server" />
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="CheckRow" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Branch" SortExpression="branch">
                                                    <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                        Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblHeaderId" Visible="false" runat="server" Text=''></asp:Label>
                                                        <asp:Label ID="lblActualDepositedAmount" Visible="false" runat="server" Text='<%# Eval("deposit_Slip_Amount") %>'></asp:Label>
                                                        <asp:Label ID="lblbranchid" Visible="false" runat="server" Text='<%# Eval("branchid") %>'></asp:Label>
                                                        <asp:Label ID="lblbranchname" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("branch") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Stop Name" SortExpression="STOP_ID_Pick_Up">
                                                    <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                        Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldailyrunstopid" Visible="false" runat="server" Text='<%# Eval("dailyrunstopid") %>'></asp:Label>
                                                        <asp:Label ID="lblstopname" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("STOP_ID_Pick_Up") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Pickup Date" SortExpression="Pick_Up_Date">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                        Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpickupdate" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("Pick_Up_Date","{0:dd/MM/yyyy}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Stop Desc" HeaderStyle-Wrap="True" SortExpression="pickupstopdesc">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                        Width="3%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="3%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStopDesc" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("pickupstopdesc") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <%--  <asp:TemplateField HeaderText="Dep.Slip Amt" HeaderStyle-Wrap="True" SortExpression="pickup_Slip_Amount">
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                Width="4%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="4%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbldepopickupamount" runat="server" CssClass="normalTextSmaller" Text='<%# DataBinder.GetPropertyValue(Container.DataItem, "pickup_Slip_Amount") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                                                <asp:BoundField HeaderText="Dep.Slip Amt" HeaderStyle-HorizontalAlign="Left" SortExpression="pickupamount_depslip"
                                                    HeaderStyle-Width="1%" HeaderStyle-BorderWidth="1px" ItemStyle-HorizontalAlign="Right"
                                                    ItemStyle-Width="1%" DataField="pickupamount_depslip" />
                                                <%-- <asp:TemplateField HeaderText="Actual Amt" SortExpression="pickup_Slip_Amount" >
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px" 
                                Width="4%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="4%" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                               
                              <asp:Label ID="lblphypickupamount" runat="server" class="amt" CssClass="normalTextSmaller" Text='<%# Eval("pickup_Slip_Amount") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                                                <asp:BoundField HeaderText="Actual Amt" HeaderStyle-HorizontalAlign="Left" SortExpression="pickup_Slip_Amount"
                                                    HeaderStyle-Width="1%" HeaderStyle-BorderWidth="1px" ItemStyle-HorizontalAlign="Right"
                                                    ItemStyle-Width="1%" DataField="pickup_Slip_Amount" />
                                                <asp:TemplateField HeaderText="Brinks Deposit" SortExpression="slip_amount">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                        Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbl_slip_amount" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                            Text='<%# Eval("slip_amount") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Brinks Deposit Date" SortExpression="dep_date">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                        Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbl_dep_date" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                            Text='<%#  Eval("dep_date","{0:dd/MM/yyyy}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" runat="server">
                                            <ProgressTemplate>
                                                <div class="modal">
                                                    <div class="center">
                                                        <asp:Image ID="imgProgress" ImageUrl="~/Images/progress2.gif" runat="server" />
                                                    </div>
                                                </div>
                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </td>
                        <td align="center" valign="middle" width="10%" bgcolor="#ffffff">
                            <table width="100%">
                                <tr>
                                    <td>
                                        <asp:Button ID="cmdRight" Width="50px" ToolTip="Move To Right" runat="server" Text=">>"
                                            OnClick="cmdRight_Click" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Button ID="cmdleft" Width="50px" ToolTip="Move To left" runat="server" Text="<<"
                                            OnClick="cmdleft_Click" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td height="300" width="45%" valign="top" bgcolor="#ffffff">
                            <div style="width: 650px; border: 1px solid black; height: 300px; max-height: 300px;
                                overflow: scroll">
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:GridView ID="GridSelected" Width="250%" HeaderStyle-BackColor="#eeeeee" EnableViewState="True"
                                            ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2"
                                            CellSpacing="0" Font-Names="verdana" DataKeyNames="dailyrunstopid" BorderWidth="0 px"
                                            AllowSorting="True" BorderColor="#ffffff" AllowPaging="false" runat="server"
                                            OnSorting="GridSelected_Sorting" OnRowDataBound="GridSelected_RowDataBound">
                                            <HeaderStyle Font-Bold="True" Width="80px" BorderColor="Black" CssClass="grid-header" />
                                            <PagerStyle CssClass="smlheading"></PagerStyle>
                                            <AlternatingRowStyle CssClass="grid-alternate-item" />
                                            <Columns>
                                                <asp:TemplateField>
                                                    <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                        Width=".5%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width=".5%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <HeaderTemplate>
                                                        <asp:CheckBox ID="CheckAllSelected" ToolTip="Select All" Text='<%# Eval("dailyrunstopid") %>'
                                                            runat="server" />
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="CheckRowSelected" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Branch" SortExpression="branch">
                                                    <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                        Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblHeaderId" Visible="false" runat="server" Text='<%# Eval("headerid") %>'></asp:Label>
                                                        <asp:Label ID="lblActualDepositedAmount" Visible="false" runat="server" Text='<%# Eval("deposit_Slip_Amount") %>'></asp:Label>
                                                        <asp:Label ID="lblbranchid" Visible="false" runat="server" Text='<%# Eval("branchid") %>'></asp:Label>
                                                        <asp:Label ID="lblbranchname" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("branch") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Stop Name" SortExpression="STOP_ID_Pick_Up">
                                                    <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                        Width="2%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldailyrunstopid" Visible="false" runat="server" Text='<%# Eval("dailyrunstopid") %>'></asp:Label>
                                                        <asp:Label ID="lblstopname" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("STOP_ID_Pick_Up") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Pickup Date" SortExpression="Pick_Up_Date">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                        Width="2%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpickupdate" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("Pick_Up_Date","{0:dd/MM/yyyy}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Stop Desc" HeaderStyle-Wrap="True" SortExpression="pickupstopdesc">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                        Width="6%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="6%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStopDesc" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("pickupstopdesc") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Dep.Slip Amt" HeaderStyle-HorizontalAlign="Left" SortExpression="pickupamount_depslip"
                                                    HeaderStyle-Width="2%" HeaderStyle-BorderWidth="1px" ItemStyle-HorizontalAlign="Right"
                                                    ItemStyle-Width="2%" DataField="pickupamount_depslip" />
                                                <asp:BoundField HeaderText="Actual Amt" HeaderStyle-HorizontalAlign="Left" SortExpression="pickup_Slip_Amount"
                                                    HeaderStyle-Width="2%" HeaderStyle-BorderWidth="1px" ItemStyle-HorizontalAlign="Right"
                                                    ItemStyle-Width="2%" DataField="pickup_Slip_Amount" />
                                                <asp:TemplateField HeaderText="Brinks Deposit" SortExpression="slip_amount">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                        Width="2%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbl_slip_amount" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                            Text='<%# Eval("slip_amount") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Brinks Deposit Date" SortExpression="dep_date">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                        Width="2%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="2%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbl_dep_date" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                            Text='<%# Eval("dep_date","{0:dd/MM/yyyy}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="cmdRight" EventName="Click" />
                                        <asp:AsyncPostBackTrigger ControlID="cmdleft" EventName="Click" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                &nbsp;&nbsp;&nbsp;&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left" width="50%">
                <table width="100%">
                    <tr>
                        <td valign="top" align="left">
                            <asp:Label ID="Label1" runat="server" Text="Total Amount as per Deposit Slip:"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" valign="top" align="left">
                            <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtpickupdeposlip" Width="100px" runat="server" Text=""></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left">
                            <asp:Label ID="Label3" runat="server" Text="Actual Pickup Amt:"></asp:Label>
                        </td>
                        <td colspan="2" valign="top" align="left">
                            <asp:Label ID="Label10" runat="server" Text="Actual Deposited Amt:"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left">
                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtpickupphyamt" Width="100px" runat="server" Text=""></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td valign="top" align="left">
                            <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtActualDepositAmount" Width="100px" runat="server" Text=""></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left">
                            <asp:Label ID="Label5" runat="server" Text="Burial Amount:"></asp:Label>
                        </td>
                        <td valign="top" align="left">
                            <asp:Label ID="Label4" runat="server" Text="Overages/Shortages:"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left">
                         <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                <ContentTemplate>
                            <asp:TextBox ID="txtBurialamount" MaxLength="15" runat="server"></asp:TextBox>
                             </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td valign="top" align="left">
                         <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                                <ContentTemplate>
                            <asp:TextBox ID="txtdiff" MaxLength="10" runat="server"></asp:TextBox>
                               </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left">
                            <asp:Label ID="Label2" runat="server" Text="Burial Date:"></asp:Label>
                        </td>
                        <td valign="top" align="left">
                            <asp:Label ID="Label6" runat="server" Text="Reason:"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left">
                            <asp:TextBox ID="txtburialDate" MaxLength="10" ValidationGroup="g2" runat="server"></asp:TextBox>
                            <asptool:CalendarExtender ID="CalendarExtender3" runat="server" DaysModeTitleFormat="dd/MM/yyyy"
                                Format="dd/MM/yyyy" PopupButtonID="txtburialDate" TargetControlID="txtburialDate">
                            </asptool:CalendarExtender>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txtburialDate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Format(DD/MM/YYYY)" ValidationGroup="g2" Display="Dynamic"> </asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" Display="Dynamic" ValidationGroup="g2"
                                SetFocusOnError="true" runat="server" CssClass="normalTextSmaller" ControlToValidate="txtburialDate"
                                ErrorMessage="Please Enter Burial Date!!"></asp:RequiredFieldValidator>
                        </td>
                        <td valign="top" align="left">
                            <asp:DropDownList ID="ddlReason" Width="200px" DataTextField="rejectedreason" DataValueField="rejectedreasonid"
                                runat="server">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left">
                            <asp:Label ID="Label7" runat="server" Text="Remarks:"></asp:Label>
                        </td>
                        <td valign="top" align="left">
                            <asp:Label ID="lblUpload" runat="server" Text="Upload File :"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left">
                            <asp:TextBox ID="txtRemarks" TextMode="MultiLine" Width="200px" Height="50px" runat="server"></asp:TextBox>
                        </td>
                        <td valign="top" align="left">
                            <asp:FileUpload ID="BurialFileUpload" ValidationGroup="g2" runat="server"></asp:FileUpload>
                            <br />
                            <asp:Label ID="Label9" runat="server" Text="(Images,PDF,DOCs,Email)"></asp:Label>
                            <br />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" ValidationGroup="g2"
                                SetFocusOnError="true" Display="Dynamic" ControlToValidate="BurialFileUpload"
                                ValidationExpression= "(.*\.([Xx][Ll][Ss][Xx])|.*\.([Xx][Ll][Ss])|.*\.([Dd][Oo][Cc][Xx])|.*\.([Mm][Ss][Gg])|.*\.([Dd][Oo][Cc])|.*\.([Pp][Dd][Ff])|.*\.([Gg][Ii][Ff])|.*\.([Jj][Pp][Gg])|.*\.([Bb][Mm][Pp])|.*\.([pP][nN][gG])|.*\.([tT][iI][iI][fF])$)"
                                runat="server" ErrorMessage="Invalid File to upload!!"></asp:RegularExpressionValidator>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" colspan="2" align="left">
                            <div style="height: 100px; max-height: 100px; overflow: auto">
                                <asp:GridView Width="100%" HeaderStyle-BackColor="#eeeeee" EnableViewState="True"
                                    ShowFooter="true" DataKeyNames="headerid" AutoGenerateColumns="false" BorderStyle="None"
                                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" BorderColor="#ffffff"
                                    AllowPaging="false" runat="server" ID="GridFile" OnRowCommand="GridFile_RowCommand">
                                    <HeaderStyle Font-Bold="True" Width="80px" BorderColor="Black" CssClass="grid-header" />
                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                    <AlternatingRowStyle CssClass="grid-alternate-item" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Filename">
                                            <ItemTemplate>
                                                <asp:Label ID="lblheaderid" runat="server" Visible="false" Text='<%# Eval("headerid") %>'></asp:Label>
                                                <asp:Label ID="lblFilePath" runat="server" Visible="false" Text='<%# Eval("Filepath") %>'></asp:Label>
                                                <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("OriginalFilename") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:ButtonField HeaderText="Download" ButtonType="Button" Text="Download" CommandName="Download" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </td>
                    </tr>
                </table>
            </td>
            <td align="left" width="50%" valign="top">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <table width="100%">
                            <tr>
                                <td>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                </td>
                                <td style="background-color: #8caee1">
                                    <asp:Label ID="lblPending" class="smlheading" Style="font-weight: bold;" runat="server"
                                        Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                </td>
                                <td>
                                    <div id="Div1" runat="server" style="width: 100%; border: 1px solid black; background: white;
                                        height: 150px; overflow: auto">
                                        <asp:GridView ID="GridPendingBurialTocustomer" Width="250%" HeaderStyle-BackColor="#eeeeee"
                                            EnableViewState="True" ShowFooter="true" DataKeyNames="dailyrunstopid" AutoGenerateColumns="False"
                                            BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                                            AllowSorting="True" BorderColor="#ffffff" AllowPaging="false" runat="server"
                                            OnSorting="GridPendingBurialTocustomer_Sorting">
                                            <HeaderStyle Font-Bold="True" Width="80px" BorderColor="Black" CssClass="grid-header" />
                                            <PagerStyle CssClass="smlheading"></PagerStyle>
                                            <AlternatingRowStyle CssClass="grid-alternate-item" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Branch" SortExpression="branch">
                                                    <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                        Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblHeaderId" Visible="false" runat="server" Text=''></asp:Label>
                                                        <asp:Label ID="lblbranchid" Visible="false" runat="server" Text='<%# Eval("branchid") %>'></asp:Label>
                                                        <asp:Label ID="lblbranchname" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("branch") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Stop Name" SortExpression="STOP_ID_Pick_Up">
                                                    <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                        Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldailyrunstopid" Visible="false" runat="server" Text='<%# Eval("dailyrunstopid") %>'></asp:Label>
                                                        <asp:Label ID="lblstopname" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("STOP_ID_Pick_Up") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Pickup Date" SortExpression="Pick_Up_Date">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                        Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpickupdate" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("Pick_Up_Date","{0:dd/MM/yyyy}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Stop Desc" HeaderStyle-Wrap="True" SortExpression="pickupstopdesc">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                        Width="3%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="3%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStopDesc" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("pickupstopdesc") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Dep.Slip Amt" HeaderStyle-HorizontalAlign="Left" SortExpression="pickupamount_depslip"
                                                    HeaderStyle-Width="1%" HeaderStyle-BorderWidth="1px" ItemStyle-HorizontalAlign="Right"
                                                    ItemStyle-Width="1%" DataField="pickupamount_depslip" />
                                                <asp:BoundField HeaderText="Actual Amt" HeaderStyle-HorizontalAlign="Left" SortExpression="pickup_Slip_Amount"
                                                    HeaderStyle-Width="1%" HeaderStyle-BorderWidth="1px" ItemStyle-HorizontalAlign="Right"
                                                    ItemStyle-Width="1%" DataField="pickup_Slip_Amount" />
                                                <asp:TemplateField HeaderText="Brinks Deposit" SortExpression="slip_amount">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                        Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbl_slip_amount" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                            Text='<%# Eval("slip_amount") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Brinks Deposit Date" SortExpression="dep_date">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                        Width="1%" VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbl_dep_date" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                            Text='<%#  Eval("dep_date","{0:dd/MM/yyyy}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                             <tr>
                                <td>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                </td>
                                <td style="background-color: #8caee1">
                                    <asp:Label ID="Label11" class="smlheading" Style="font-weight: bold;" runat="server"
                                        Text="Shortages/Overages"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                </td>
                                <td>
                                    <div id="Div2" runat="server" style=" border: 1px solid black; background: white;
                                        height: 100px; overflow: auto">
                                        <asp:GridView ID="GridShortages_Overages"  Width="120%"   HeaderStyle-BackColor="#eeeeee"
                                            EnableViewState="True" ShowFooter="true"  AutoGenerateColumns="False"
                                            BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                                             BorderColor="#ffffff" AllowPaging="false" 
                                            runat="server" >
                                            <HeaderStyle Font-Bold="true"  BorderColor="Black" CssClass="grid-header" />
                                            <PagerStyle CssClass="smlheading"></PagerStyle>
                                            <AlternatingRowStyle CssClass="grid-alternate-item" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Burial Date" SortExpression="burialdate">
                                                    <HeaderStyle HorizontalAlign="left" BorderStyle="Solid" BorderWidth="1 px" CssClass="grid-header"
                                                         VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top"  CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBurialdate" runat="server" CssClass="normalTextSmaller" Text='<%# Eval("Burialdate","{0:dd/MM/yyyy}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Shortages" SortExpression="Shortages">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                         VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Top"  CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblShortages" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                            Text='<%# Eval("Shortages") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Overages" SortExpression="Overages">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" BorderStyle="Solid" BorderWidth="1 px"
                                                        VerticalAlign="Middle"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Top"  CssClass="grid-first-item">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbloverages" runat="server" CssClass="normalTextSmaller" Visible="true"
                                                            Text='<%# Eval("Overages") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="FillPendingGrid" EventName="Tick" />
                    </Triggers>
                </asp:UpdatePanel>
                <asp:Timer ID="FillPendingGrid" runat="server" OnTick="FillPendingGrid_Tick">
                </asp:Timer>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="center">
                <asp:Button ID="btnSave" runat="server" ValidationGroup="g2" Text="Save" OnClientClick="return check();"
                    OnClick="btnSave_Click" />
                &nbsp;
                <asp:Button ID="btnUpdate" runat="server" ValidationGroup="g2" Visible="false" OnClientClick="return check();"
                    Text="Update" OnClick="btnUpdate_Click" />
                <asp:Button ID="Button1" runat="server" Text="Cancel" PostBackUrl="~/BurialAccount/ListingOfBurialToCustomer.aspx" />
            </td>
        </tr>
        <tr>
            <td colspan="2" align="center">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblcr" Font-Names="arial" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
