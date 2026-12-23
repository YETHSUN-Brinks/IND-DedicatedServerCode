<%@ Reference Page="~/ErrMessage.aspx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.hiredvehicle" CodeFile="hiredvehicle.aspx.vb" %>

<%@ Register TagPrefix="SI" TagName="alert" Src="../UserControls/Alert.ascx" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html>
<head>
    <title>Edit Other Vehicle Details</title>
    <meta name="GENERATOR" content="Microsoft Visual Studio .NET 7.1">
    <meta name="CODE_LANGUAGE" content="Visual Basic .NET 7.1">
    <meta name="vs_defaultClientScript" content="JavaScript">
    <meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
    <link rel="stylesheet" type="text/css" href="<%=Application("APPLICATION_PATH")%>/css/styles.css">
    <!--#Include virtual="../js/global.js" -->
    <script language="javascript">

        function GetYr(curyear) {
            if (Page_ClientValidate() == true) {

                var dt = document.getElementById("txtdonedt");
                var dt1 = new String(dt.value);
                var dt2 = new String(curyear);
                var evalu = dt1.split('/');
                var cval = dt2.split('/');


                if (parseInt(evalu[2]) > parseInt(cval[2])) //enter year == cur year
                {
                    alert('You can not enter Job Date for coming years. Please enter correct movement date.');

                    return false;
                }

                if (parseInt(evalu[2]) == parseInt(cval[2])) {
                    if ((evalu[1]) > (cval[1])) {
                        if ((evalu[0]) > (cval[0])) {
                            alert('You can not enter Job Date for future day. Please enter correct movement date.');

                            return false;
                        }
                        else {
                            alert('You can not enter Job Date for coming months. Please enter correct movement date.');

                            return false;
                        }
                    }

                    if ((evalu[1]) == (cval[1])) {
                        if ((evalu[0]) > (cval[0])) {
                            alert('You can not enter Job Date greater than current date. Please enter correct movement date.');

                            return false;
                        }
                    }


                }

                var dt = new Date();
                var m = dt.getMonth() + 1;
                var y = dt.getFullYear()
                var mnth = document.all("ddlmonth");
                var yr = document.all("ddlyear");

                if (yr.value > y) {
                    alert('You can not select future year');
                    return false;
                }
                if (yr.value == y) {
                    if (mnth.value > m) {
                        alert('You Can not Select Future Month');
                        return false;
                    }
                }
            }
            return true;
        }



        function openwindow() {
            var branchid = document.getElementById("ddlbranch").Value;
            //            window.open('../vehicle/vendor.aspx?flg=1');
            window.open('../vehicle/vendor.aspx?flg=1', '_blank', 'top=48,left=120,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=550,height=480;');
        }

        function cancelme(pageurl) {
            //		   function getParameterByName(name)
            window.location.href = pageurl;
        }

        function getParameterByName(name) {
            name = name.replace(/[\[]/, "\\[").replace(/[\]]/, "\\]");
            var regex = new RegExp("[\\?&]" + name + "=([^&#]*)"),
                results = regex.exec(location.search);
            return results == null ? "" : decodeURIComponent(results[1].replace(/\+/g, " "));

        }
        function noAlphabets(e) {
            var regex = new RegExp("[a-zA-Z0-9]");
            var key = e.keyCode || e.which;
            key = String.fromCharCode(key);
            if (!regex.test(key)) {
                e.returnValue = false;
                if (e.preventDefault) {
                    e.preventDefault();
                }
            }
        }

        function movetoNext(current, nextFieldID) {

            if (current.value.length >= current.maxLength) {

                document.getElementById(nextFieldID).focus();

            }
            //             else
            //             {
            //                 document.getElementById(current).focus();
            //             }

        }


    </script>
</head>
<body bottommargin="0" leftmargin="0" topmargin="0" rightmargin="0">
    <!-- #Include  virtual="/admin/includes/menu.inc" -->
    <form id="Form1" method="post" runat="server">
        <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
            <tr>
                <td width="100%" colspan="2" align="left" valign="center" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
                    height="58">
                    <!--#Include Virtual="../includes/top.inc"-->
                </td>
                </td>
            </tr>
            <%-- <tr>
            <td colspan="2" height="1" bgcolor="#0066cc">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">
            </td>
        </tr>--%>
            <tr>
                <td width="100%" colspan="2" height="1" bgcolor="#8caee1" valign="top">
                    <table cellspacing="0" cellpadding="0" border="0" width="100%">
                        <tr>
                            <td valign="top" height="1" width="32%">&nbsp;<font face="arial" size="1">&nbsp;<a href="../default.aspx" title="Vehicle Expences">Vehicle
                                Expences<font face="arial" size="1">&nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                                    border="0"><font face="arial" size="1"><a href="hiredvehiclelist.aspx" title="Miscellaneous Entries">&nbsp;Miscellaneous
                                        Entries</a></font>
                            </td>
                            <td width="46%" valign="middle" class="normaltextsmaller">
                                <SI:alert ID="al" runat="server"></SI:alert>
                            </td>
                            <td align="right" width="22%">
                                <font face="arial" size="2" color="#000000">&nbsp;<%=FormatDateTime(Today, DateFormat.LongDate)%></font>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <%-- <tr>
            <td bgcolor="#0066cc" colspan="2" height="1">
                <img height="1" src="../images/0x0.gif" border="0">
            </td>
        </tr>--%>
            <tr>
                <td valign="top" width="20%" bgcolor="#eeeeee">
                    <!--#Include Virtual="../includes/left.inc"-->
                </td>
                <td valign="top" width="80%">
                    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
                        <tr>
                            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2" style="height: 10px">
                                <asp:Label ID="lbltitle" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Branch<font color="red"><b>*</b></font></span>
                            </td>
                            <td valign="top" bgcolor="#eeeeee" style="height: 20px">
                                <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname"
                                    DataValueField="branchid" AutoPostBack="True">
                                </asp:DropDownList>
                                &nbsp;&nbsp;<a href="editbranch.aspx?flg=1">
                                    <%-- <IMG id="imgnew" runat="server" alt="Add New Branch" src="../images/new.gif" border="0"></A>&nbsp;&nbsp;--%>
                                    <asp:RequiredFieldValidator ID="rfvbranch" runat="server" CssClass="normalTextSmallerBold"
                                        ControlToValidate="ddlbranch" EnableClientScript="True" ErrorMessage="Please Select Branch Name"
                                        Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator ID="rvbranch"
                                            runat="server" CssClass="normalTextSmallerBold" ControlToValidate="ddlbranch"
                                            MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please Select Branch Name"
                                            EnableClientScript="True" Display="Dynamic" Type="Integer"></asp:RangeValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Vendor Name<font color="red"><b>*</b></font></span>
                            </td>
                            <td valign="top">
                                <asp:DropDownList ID="ddlvendor" AutoPostBack="false" runat="server" CssClass="fr2"
                                    DataTextField="vendorname" DataValueField="vendorid">
                                </asp:DropDownList>
                                &nbsp;&nbsp;<a href="editvehicle.aspx?flg=1"> &nbsp;
                                <asp:ImageButton runat="server" OnClientClick="openwindow();" CausesValidation="false"
                                    ImageUrl="~/Images/new.gif" ID="ibvendoradd" />
                                    <%-- <img alt="Add New vendor" src="../../images/new.gif" border="0"></a> &nbsp;&nbsp;&nbsp;--%>
                                    <asp:RequiredFieldValidator ID="rfvvehicleno" runat="server" CssClass="normalTextSmallerBold"
                                        ControlToValidate="ddlvendor" ErrorMessage="Please Select Vendor " Display="Dynamic"
                                        EnableClientScript="True"></asp:RequiredFieldValidator><asp:RangeValidator EnableClientScript="True"
                                            ID="rvvehicleno" runat="server" CssClass="normalTextSmallerBold" ControlToValidate="ddlvendor"
                                            MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please Select Vendor" Display="Dynamic"
                                            Type="Integer"></asp:RangeValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Vehicle Option<font color="red"><b>*</b></font></span>
                            </td>
                            <td valign="top" bgcolor="#eeeeee">
                                <asp:DropDownList ID="ddlvehicleoption" AutoPostBack="true" runat="server" CssClass="fr2"
                                    DataTextField="vehicleoption" DataValueField="vehicleoptionid">
                                </asp:DropDownList>
                                &nbsp;&nbsp;<a href="editvehicle.aspx?flg=1"></a>&nbsp;&nbsp;
                            <%--<asp:CheckBox ID="cbcheck" AutoPostBack="True" Runat="server" CssClass="normalTextSmallerBold"
										Text="Is The Vehicle Transfered"></asp:CheckBox>--%>
                                <asp:RequiredFieldValidator ID="Requiredfieldvalidator4" runat="server" CssClass="normalTextSmallerBold"
                                    ControlToValidate="ddlvehicleoption" ErrorMessage="Please Select Vehicle Type "
                                    Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator><asp:RangeValidator
                                        EnableClientScript="True" ID="RangeValidator1" runat="server" CssClass="normalTextSmallerBold"
                                        ControlToValidate="ddlvehicleoption" MinimumValue="1" MaximumValue="9999999"
                                        ErrorMessage="Please Select Vehicle Type" Display="Dynamic" Type="Integer"></asp:RangeValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Vehicle Number<font color="red"><b>*</b></b></font></span>
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txtvehicleno" CssClass="fr2" MaxLength="2" Width="30" runat="server"
                                    onkeypress="return noAlphabets(event);" onkeyup="movetoNext(this, 'txtvehicleno1')"
                                    Style="text-transform: uppercase"></asp:TextBox>
                                <%-- return noAlphabets(event);--%> <%--onkeypress="return noAlphabets(event);"--%><%--onkeyup="movetoNext(this, 'txtvehicleno1')"--%><%-- onkeypress="return noAlphabets(event);"--%>
                                <asp:TextBox ID="txtvehicleno1" CssClass="fr2"
                                    MaxLength="2" Width="30" runat="server" onkeypress="return noAlphabets(event);" onkeyup="movetoNext(this, 'txtvehicleno2')"
                                    Style="text-transform: uppercase"></asp:TextBox>
                                <asp:TextBox ID="txtvehicleno2" CssClass="fr2" MaxLength="2" Width="30" runat="server"
                                    onkeypress="return noAlphabets(event);" onkeyup="movetoNext(this, 'txtvehicleno4')" Style="text-transform: uppercase"></asp:TextBox>
                                <asp:TextBox ID="txtvehicleno4" CssClass="fr2" MinLength="4" MaxLength="4" Width="50"
                                    runat="server" onkeypress="return noAlphabets(event);"></asp:TextBox>
                                <font color="red"><small>Eg :-[MH-01-AB-7757]</small></font>
                                <asp:RequiredFieldValidator ID="Requiredtxtvehicleno4" runat="server" CssClass="normalTextSmallerBold"
                                    ControlToValidate="txtvehicleno4" ErrorMessage="Please Enter Character" Display="Dynamic"
                                    EnableClientScript="True"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="Regulartxtvehicleno4" runat="server" CssClass="normalTextSmallerBold"
                                    ControlToValidate="txtvehicleno4" ErrorMessage="Enter only numeric values." ValidationExpression="^[0-9]*$"> </asp:RegularExpressionValidator>
                                <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txtvehicleno4" ID="RegularExprtxtvehicleno4" CssClass="normalTextSmallerBold"
                                    ValidationExpression="^[\s\S]{4,}$" runat="server" ErrorMessage="Minimum 4 characters required."></asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="Requiredtxtvehicleno" runat="server" CssClass="normalTextSmallerBold"
                                    ControlToValidate="txtvehicleno" ErrorMessage="Please Enter Character" Display="Dynamic"
                                    EnableClientScript="True"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txtvehicleno" ID="Regularexptxtvehno" CssClass="normalTextSmallerBold"
                                    ValidationExpression="^[\s\S]{2,}$" runat="server" ErrorMessage="Minimum 2 characters required."></asp:RegularExpressionValidator>
                                <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txtvehicleno" ID="RegExptxtvehno" CssClass="normalTextSmallerBold"
                                    ValidationExpression="[a-zA-Z ]*$" runat="server" ErrorMessage="Enter only Alphabetical."></asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="Requiredtxtvehicleno1" runat="server" CssClass="normalTextSmallerBold"
                                    ControlToValidate="txtvehicleno1" ErrorMessage="Please Enter Character" Display="Dynamic"
                                    EnableClientScript="True"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txtvehicleno1" ID="RegularExptxtvehicleno1" CssClass="normalTextSmallerBold"
                                    ValidationExpression="^[\s\S]{2,}$" runat="server" ErrorMessage="Minimum 2 characters required."></asp:RegularExpressionValidator>
                                <asp:RegularExpressionValidator ID="Regulexpvehno1" runat="server" CssClass="normalTextSmallerBold"
                                    ControlToValidate="txtvehicleno1" ErrorMessage="Enter only numeric values." ValidationExpression="^[0-9]*$"> </asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="Requiredtxtvehicleno2" runat="server" CssClass="normalTextSmallerBold"
                                    ControlToValidate="txtvehicleno2" ErrorMessage="Please Enter Character" Display="Dynamic"
                                    EnableClientScript="True"></asp:RequiredFieldValidator>
                                <%--<asp:RegularExpressionValidator Display = "Dynamic" ControlToValidate = "txtvehicleno2" ID="RegularExptxtvehicleno2" CssClass="normalTextSmallerBold"
                             ValidationExpression = "^[\s\S]{2,}$" runat="server" ErrorMessage="Minimum 2 characters required."></asp:RegularExpressionValidator> --%>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Hire Date</span>
                            </td>
                            <td valign="top" bgcolor="#eeeeee">
                                <asp:TextBox ID="txthiredate" runat="server" CssClass="fr2" MaxLength="500"></asp:TextBox><b
                                    class="normalTextSmallerBold">(dd/mm/yyyy)</b><asp:RegularExpressionValidator ID="RegularExpressionValidator1"
                                        runat="server" EnableClientScript="True" CssClass="normalTextSmallerBold" ControlToValidate="txthiredate"
                                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                        ErrorMessage="Please enter proper vehicle hire date Ex. 01/02/2005" Display="Dynamic"></asp:RegularExpressionValidator>
                                <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator1" Runat="server" ControlToValidate="txthiredate" EnableClientScript="True"
										ErrorMessage="Please Enter Hire Date" CssClass="normalTextSmallerBold" Display="Dynamic"></asp:RequiredFieldValidator></td>--%>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Hired From Date</span>
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txthiredfromdt" runat="server" CssClass="fr2" MaxLength="500"></asp:TextBox><b
                                    class="normalTextSmallerBold">(dd/mm/yyyy)</b><asp:RegularExpressionValidator ID="revdate"
                                        runat="server" EnableClientScript="True" CssClass="normalTextSmallerBold" ControlToValidate="txthiredfromdt"
                                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                        ErrorMessage="Please enter proper vehicle hired from date Ex. 01/02/2005" Display="Dynamic"></asp:RegularExpressionValidator>
                                <%-- <asp:RequiredFieldValidator ID="rfvdonedt" Runat="server" ControlToValidate="txthiredfromdt" EnableClientScript="True"
										ErrorMessage="Please enter hired from date" CssClass="normalTextSmallerBold" Display="Dynamic"></asp:RequiredFieldValidator></td>--%>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Hired To Date</span>
                            </td>
                            <td valign="top" bgcolor="#eeeeee">
                                <asp:TextBox ID="txthiredtodt" runat="server" CssClass="fr2" MaxLength="500"></asp:TextBox><b
                                    class="normalTextSmallerBold">(dd/mm/yyyy)</b><asp:RegularExpressionValidator ID="RegularExpressionValidator2"
                                        runat="server" EnableClientScript="True" CssClass="normalTextSmallerBold" ControlToValidate="txthiredtodt"
                                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                        ErrorMessage="Please enter proper vehicle hired to date Ex. 01/02/2005" Display="Dynamic"></asp:RegularExpressionValidator>
                                <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" Runat="server" ControlToValidate="txthiredtodt" EnableClientScript="True"
										ErrorMessage="Please Enter hire to Date" CssClass="normalTextSmallerBold" Display="Dynamic"></asp:RequiredFieldValidator></td>--%>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Vehicle Model</span><span id="spanVehicleModelRedStar" class="normalTextSmallerBold" runat="server"><font color="red"><b>*</b></font></span>
                            </td>
                            <td valign="top">
                                <asp:DropDownList ID="ddlvehiclemodel" runat="server" CssClass="fr2" AutoPostBack="false"
                                    DataTextField="Typename" DataValueField="TypeId">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="normalTextSmallerBold"
                                    ControlToValidate="ddlvehiclemodel" ErrorMessage="Please Select Vehicle Model " Display="Dynamic"
                                    EnableClientScript="True"></asp:RequiredFieldValidator><asp:RangeValidator EnableClientScript="True"
                                        ID="RangeValidator2" runat="server" CssClass="normalTextSmallerBold" ControlToValidate="ddlvehiclemodel"
                                        MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please Select Vehicle Model" Display="Dynamic"
                                        Type="Integer"></asp:RangeValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Fuel Type </span> <span id="spanFuelTypeRedStar" class="normalTextSmallerBold" runat="server"><font color="red"><b>*</b></font></span>
                            </td>
                            <td valign="top" bgcolor="#eeeeee">
                                <asp:DropDownList ID="ddlfuel" runat="server" CssClass="fr2" AutoPostBack="false"
                                    DataTextField="fuelname" DataValueField="fuelid">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" CssClass="normalTextSmallerBold"
                                    ControlToValidate="ddlfuel" ErrorMessage="Please Select Fuel Type " Display="Dynamic"
                                    EnableClientScript="True"></asp:RequiredFieldValidator><asp:RangeValidator EnableClientScript="True"
                                        ID="RangeValidator3" runat="server" CssClass="normalTextSmallerBold" ControlToValidate="ddlfuel"
                                        MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please Select Fuel Type" Display="Dynamic"
                                        Type="Integer"></asp:RangeValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Vehicle Registration Date </span> <span id="spanVehicleRegistrationRedStar" class="normalTextSmallerBold" runat="server"><font color="red"><b>*</b></font></span>
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txtvehicleregistration" runat="server" CssClass="fr2" MaxLength="500"></asp:TextBox><b
                                    class="normalTextSmallerBold">(dd/mm/yyyy)</b>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator3"
                                    runat="server" EnableClientScript="True" CssClass="normalTextSmallerBold" ControlToValidate="txtvehicleregistration"
                                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                    ErrorMessage="Please enter proper vehicle registration date Ex. 01/02/2005" Display="Dynamic"></asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmallerBold"
                                    ControlToValidate="txtvehicleregistration" ErrorMessage="Please Enter Vehicle Registration Date" Display="Dynamic"
                                    EnableClientScript="True"></asp:RequiredFieldValidator>

                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Vehicle Type </span> <span id="spanVehicleTypeRedStar" class="normalTextSmallerBold" runat="server"><font color="red"><b>*</b></font></span>
                            <td valign="top" bgcolor="#eeeeee">
                                <asp:DropDownList ID="ddlvehicletype" runat="server" CssClass="fr2" AutoPostBack="false">
                                    <asp:ListItem Text="--Select--" Selected="True" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="MHA Compliant" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Non-MHA Compliant" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Fabricated" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="Only Wire Mesh" Value="4"></asp:ListItem>
                                    <asp:ListItem Text="Plain" Value="5"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" CssClass="normalTextSmallerBold"
                                    ControlToValidate="ddlvehicletype" ErrorMessage="Please Select Vehicle Type " Display="Dynamic"
                                    EnableClientScript="True"></asp:RequiredFieldValidator><asp:RangeValidator EnableClientScript="True"
                                        ID="RangeValidator4" runat="server" CssClass="normalTextSmallerBold" ControlToValidate="ddlvehicletype"
                                        MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please Select Vehicle Type" Display="Dynamic"
                                        Type="Integer"></asp:RangeValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Remarks</span>
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2" Width="40%" TextMode="MultiLine"></asp:TextBox>
                            </td>
                            <asp:HiddenField runat="server" ID="hdnhiredvehicleid" />
                            <asp:HiddenField runat="server" ID="hdnhiredvendorid" />
                            <asp:HiddenField runat="server" ID="hdnhiredvehicleno" />
                            <asp:HiddenField runat="server" ID="hdnhiredvendorname" />
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                                    EnableClientScript="True" DisplayMode="BulletList" HeaderText="We have found following Errors"
                                    ShowSummary="True"></asp:ValidationSummary>
                            </td>
                        </tr>
                        <tr>
                            <td width="100%" colspan="2">
                                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                                    <tr>
                                        <td width="23%">&nbsp;
                                        </td>
                                        <td valign="top" align="right" width="10%">
                                            <input id="lbsubmit" accesskey="S" type="submit" value="Save" name="lbsubmit" runat="server" />
                                        </td>
                                        <td valign="top" align="right" width="10%">
                                            <input id="lbexit" accesskey="E" type="submit" value="Save And Exit" name="lbexit"
                                                runat="server" />
                                        </td>
                                        <td valign="top" align="left" width="10%">
                                            <%--<input accesskey="C"  type="button" onclick="cancelme('../Run/RS/editrslist.aspx?flg=2&id='+getParameterByName('id'))" value="Cancel" name="lbcancel" runat="server" />--%>
                                            <asp:Button ID="btncan" CausesValidation="false" runat="server" Text="Cancel" />
                                        </td>
                                        <td>&nbsp;
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td class="normalTextSmaller" align="center" colspan="2">
                                <font color="red">
                                    <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></font>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" colspan="2">
                                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" colspan="2" height="215">
                                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Save : <b>ALT+S ;</b></span>&nbsp;<span
                                    class="normalTextsmaller">Save And Exit : <b>ALT+E ;</b></span>&nbsp;<span class="normalTextSmaller">Cancel
                                    : <b>ALT+C</b></span>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="center" width="100%" colspan="2">
                    <!--#Include virtual="../includes/footer.inc"-->
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
