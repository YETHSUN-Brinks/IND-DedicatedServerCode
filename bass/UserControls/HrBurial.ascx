<%@ Control Language="VB" AutoEventWireup="false" CodeFile="HrBurial.ascx.vb" Inherits="BASS.HrStop" %>
<script language="javascript" type="text/javascript">
    function isNumberKey(evt) {


        var charCode = (evt.which) ? evt.which : event.keyCode

        if ((charCode >= 48 && charCode <= 57) || charCode == 46) {
            return true;
        }
        else {
            return false;
        }
    }

    function checkdecimal(txt) {
        return /^\d*\.?\d*$/.test(txt)
    }

    function calculateRate() {
        var txtFuelQty = document.getElementById('<%=txtFuelQty.ClientID%>');
        var txtFuelRate = document.getElementById('<%=txtFuelRate.ClientID%>');
        var txtFuelAmt = document.getElementById('<%=txtFuelAmt.ClientID%>');

        if (txtFuelQty.value != "" && txtFuelAmt.value != "") 
        {
            var q = parseFloat(txtFuelAmt.value) / parseFloat(txtFuelQty.value);
            txtFuelRate.value = q.toFixed(2);
        }


    }

    ///////////////////////////////////////////////////////////////////
    function DateValidate(ObjFirstDt, ObjFirstTm, ObjSecDt, ObjSecTm, Message) {
        var sysDate = new Date()
        var objDate = ObjFirstDt;
        var objtime = ObjFirstTm;
        var objsDate = objDate.split('/');
        var objsTime = objtime.split(':');
        var objmyDate = new Date(objsDate[2], (objsDate[1] - 1), objsDate[0])
        objmyDate.setHours(objsTime[0], objsTime[1]);
        var txtDate = ObjSecDt;
        var txttime = ObjSecTm;
        var sDate = txtDate.split('/');
        var sTime = txttime.split(':');
        var myDate = new Date(sDate[2], (sDate[1] - 1), sDate[0])
        myDate.setHours(sTime[0], sTime[1]);
        //alert(myDate)
        //alert(objmyDate)
        if (myDate < objmyDate) {
            alert(Message)
            return false;
        }
        else
        { return true; }
    }
    ///////////////////////////////////////////////////////////////////    

    function validateForm() {
        var startdate = document.getElementById('<%=txtstartdate.ClientID%>');
        var starttime = document.getElementById('<%=txtat.ClientID%>');
        var stopdate = document.getElementById('<%=txtstopdate.ClientID%>');
        var stoptime = document.getElementById('<%=txtdepttime.ClientID%>');

        var Routestartdate = document.getElementById('<%=LblStartDate.ClientID%>');
        var Routestarttime = document.getElementById('<%=LblStartTime.ClientID%>');
        var Routestopdate = document.getElementById('<%=LblStopDate.ClientID%>');
        var Routestoptime = document.getElementById('<%=LblStopTime.ClientID%>');

        var ddlservicetype = document.getElementById('<%=ddluservice.ClientID%>');
        var txtCoupon = document.getElementById('<%=txtCoupon.ClientID%>');
        var txtFuelQty = document.getElementById('<%=txtFuelQty.ClientID%>');
        var txtFuelRate = document.getElementById('<%=txtFuelRate.ClientID%>');
        var txtFuelAmt = document.getElementById('<%=txtFuelAmt.ClientID%>');
        var ddlPaymentMode = document.getElementById('<%=ddlPaymentMode.ClientID%>');
        var ddlVendor = document.getElementById('<%=ddlVendor.ClientID%>');

        var HFMinValue = document.getElementById('<%=HFMinValue.ClientID%>');
        var HFMaxValue = document.getElementById('<%=HFMaxValue.ClientID%>');



        if (ddlservicetype.value == "0") {
            ddlservicetype.focus();
            alert("Please Select Service");
            return false;
        }
        if (ddlPaymentMode != null) {
            if (ddlPaymentMode.value == "1") {
                if (ddlVendor.value == "0") {
                    alert("Please Select Vendor For Cash Payment");
                    return false;
                }
            }
        }

        if (ddlservicetype.value == "35")
        {
            if (txtFuelAmt.value == "") {
                txtFuelAmt.focus();
                alert("Please Enter Fuel Amount Value");
                return false;
            }

            if (txtFuelQty.value == "") {
                txtFuelQty.focus();
                alert("Please Enter Fuel Qty");
                return false;
            }

            if (txtFuelRate.value == "") {
                txtFuelRate.focus();
                alert("Please Enter Fuel Rate");
                return false;
            }

            if (checkdecimal(txtFuelAmt.value) == false) {
                alert("Please Enter only numbers in Fuel Amount")
                return false;
            }

            if (checkdecimal(txtFuelRate.value) == false) {
                alert("Please Enter only numbers in Fuel Rate")
                return false;
            }

            if (parseFloat(txtFuelRate.value) < parseFloat(HFMinValue.value)) {
                alert("Fuel Rate is not Valid Please Change Qty Or Amount!!")
                return false;
            }
            if (parseFloat(txtFuelRate.value) > parseFloat(HFMaxValue.value)) {
                alert("Fuel Rate is not Valid Please Change Qty Or Amount!!")
                return false;
            }
        }
        //    alert("hi")
        //    alert(Routestartdate.value);
        //    alert(Routestarttime.value);
        //    alert(Routestopdate.value);
        //    alert(Routestoptime.value);




        //    alert(startdate.value);
        //    alert(starttime.value);
        //    alert(stopdate.value);
        //    alert(stoptime.value);


        if (DateValidate(startdate.value, starttime.value, stopdate.value, stoptime.value, "Arrival date and time should be less then Departure date and time ") == false) {
            return false;
        }

        if (DateValidate(Routestartdate.value, Routestarttime.value, startdate.value, starttime.value, "Arrival date and time should be greater then Route start date and time") == false) {
            return false;
        }

        if (DateValidate(stopdate.value, stoptime.value, Routestopdate.value, Routestoptime.value, "Departure date and time should be less then Route stop date and time") == false) {
            return false;
        }

        var vehicletype = document.getElementById('<%=lblvehicletype.ClientID%>');
        // alert(vehicletype.value);

        if (vehicletype.value != "Public Transport")
        //if (vehicletype.value != "Security - Van")
        {
            var RouteKmStart = document.getElementById('<%=HdStartKM.ClientID%>');
            var RouteKmStop = document.getElementById('<%=HdStopKM.ClientID%>');
            var Km = document.getElementById('<%=txtkm.ClientID%>');


            ////	    alert(RouteKmStart.value);
            ////	    alert(RouteKmStop.value);
            ////	    alert(Km.value);

            if (parseInt(Km.value) < parseInt(RouteKmStart.value)) {
                alert("KM Should be Greater then or Equal to " + RouteKmStart.value);
                return false;
            }
            else if (parseInt(Km.value) > parseInt(RouteKmStop.value)) {
                alert("KM Should be less then or Equal to " + RouteKmStop.value);
                return false;
            }
        }
        //if (ValidateWithPrevKm() == true) { return true; } else { return false; }


    }

    function ValidateWithPrevKm() {

        var routeDt = new Date(document.getElementById("ctl00_CPH2_ATMS_lblRouteDp").innerHTML);
        var prevDep = new Date(document.getElementById("ctl00_CPH2_ATMS_lblPrevDep").innerHTML);
        var routeKm = document.getElementById("ctl00_CPH2_ATMS_lblRouteKm").innerHTML;
        var PrevKm = document.getElementById("ctl00_CPH2_ATMS_lblPrevKm").innerHTML;
        var finaldt = document.getElementById("ctl00_CPH2_ATMS_txtstartdate").value
        var dtArr = new Array(2);
        dtArr = finaldt.split("/");
        var dt = dtArr[1] + "/" + dtArr[0] + "/" + dtArr[2];
        var endDt = new Date(dt + " " + document.getElementById("ctl00_CPH2_ATMS_txtat").value);
        var IsNotFirst = document.getElementById("ctl00_CPH2_ATMS_lblIsNotFirst").innerHTML;
        var defkm = document.getElementById("ctl00_CPH2_ATMS_lblDefKm").innerHTML;
        var thiskm = document.getElementById("ctl00_CPH2_ATMS_txtkm").value;

        if (IsNotFirst == "TRUE") {
            var diff = endDt.getTime() - prevDep.getTime();
            if (diff > 0) {
                var mindiff = (diff / 60000);
                if (((thiskm - PrevKm) / mindiff) > defkm) {
                    alert('You have travelled ' + (thiskm - PrevKm) + ' km in ' + mindiff + ' minutes. Please verify and input correct KM reading or Arrival Time to complete this entry')
                    return false;
                }
                else
                { return true; }
            }
            else if (diff == 0) {
                alert("Last departure time and current arrival time can not be same.")
                return false;
            } else { return true; }

        }
        else if (IsNotFirst == "FALSE") {
            var diff = endDt.getTime() - routeDt.getTime();
            if (diff > 0) {
                var mindiff = (diff / 60000);

                if (((thiskm - routeKm) / mindiff) > defkm) {
                    alert('You have travelled ' + (thiskm - routeKm) + ' km in ' + mindiff + ' minutes. Please verify and input correct KM reading or Arrival Time to complete this entry')
                    return false;
                }
                else
                { return true; }
            }
            else if (diff == 0) {
                alert("Last departure time and current arrival time can not be same.")
                return false;
            } else { return true; }
        }
    }

</script>
<table cellspacing="2" class="tan-borderBlack" cellpadding="1" width="100%" border="0">
    <tr>
        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
            <asp:Label ID="lbltitle" Text="Enter Stop Information" runat="server"></asp:Label>
            <asp:Label ID="lblDailyrunid" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblRouteDp" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblPrevDep" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblArrive" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblIsNotFirst" Style="display: none;" Text="FALSE" runat="server"></asp:Label>
            <asp:Label ID="lblDefKm" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblPrevKm" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblRouteKm" Style="display: none;" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Stop Name</span>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:Label ID="lblatme" Visible="true" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
            <asp:Label ID="Lblsite" Text="Site Name" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
            <asp:Label ID="LblAtmSite" runat="server" Visible="true" CssClass="normalTextSmallerBold"></asp:Label>
            <asp:Label ID="lblgrpid" Text="0" runat="server" CssClass="normalTextSmallerBold"
                Visible="False"></asp:Label>
            <asp:Label ID="LblBranchid" runat="server" Visible="false"></asp:Label>
            <asp:HiddenField ID="lblvehicletype" runat="server" />
            <asp:HiddenField ID="lblvehicleid" runat="server" />
            <asp:HiddenField ID="LblStartDate" runat="server" />
            <asp:HiddenField ID="LblStartTime" runat="server" />
            <asp:HiddenField ID="LblStopDate" runat="server" />
            <asp:HiddenField ID="LblStopTime" runat="server" />
            <asp:HiddenField ID="HdStartKM" runat="server" />
            <asp:HiddenField ID="HdStopKM" runat="server" />
            <asp:Label ID="lblcdptype" runat="server" Visible="False"></asp:Label>
            <asp:TextBox ID="lblatmid" runat="server" Visible="False"></asp:TextBox>
            <asp:Label ID="lblupdate" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lbllocktypeid" Text="0" runat="server" CssClass="normalTextSmallerBold"
                Visible="False"></asp:Label>
            <asp:Label ID="LblStopTypeid" Text="0" runat="server" CssClass="normalTextSmallerBold"
                Visible="False"></asp:Label>
            <asp:Label ID="lbldratmid" runat="server" Visible="false" Text="0" CssClass="normalTextSmallerBold"></asp:Label>
            <asp:Label ID="lblisupdate" runat="server" Visible="false" />
            <%--<asp:Label ID="lblrsid" runat="server" Visible="False"></asp:Label>--%>
        </td>
    </tr>
    <%--<tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Atm Site</span></td>
        <td valign="top" align="left" width="70%">
            <asp:Label ID="LblAtmSite" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
        </td>
    </tr>--%>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Service <font color="red"><b>*</b></font></span>
        </td>
        <td valign="top" align="left" bgcolor="#eeeeee" width="70%">
            <asp:DropDownList ID="ddluservice" runat="server" Width="230" DataValueField="servicetypeid"
                DataTextField="servicetype" CssClass="fr2" AutoPostBack="True">
            </asp:DropDownList>
            <asp:RangeValidator ID="Rangevalidator1" runat="server" CssClass="normalTextSmaller"
                Display="Dynamic" ErrorMessage="Please select Service" ControlToValidate="ddluservice"
                Type="integer" MaximumValue="999999" MinimumValue="1">
            </asp:RangeValidator>
        </td>
    </tr>
      <tr runat="server" id="trPaymentMode">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Payment Mode</span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:DropDownList ID="ddlPaymentMode" runat="server" CssClass="fr2" 
                AutoPostBack="True" DataTextField="Paymentname" DataValueField="paymentid">
            </asp:DropDownList>
        </td>
    </tr>
    <tr runat="server" id="trVendor">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Vendor</span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:DropDownList ID="ddlVendor" runat="server" CssClass="fr2" DataTextField="vendorname"
                DataValueField="vendorid">
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Atm Off 1 <font color="red"><b>*</b></font></span>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:DropDownList ID="ddlatmoff1" runat="server" DataTextField="fname" DataValueField="employeeid"
                CssClass="fr2">
            </asp:DropDownList>
            <asp:RangeValidator ID="Rangevalidator7" runat="server" CssClass="normalTextSmaller"
                Display="Dynamic" ErrorMessage="Please select Atm Officer 1" ControlToValidate="ddlatmoff1"
                Type="integer" MaximumValue="999999" MinimumValue="1">
            </asp:RangeValidator>
            <%-- <asp:Label ID="lblatmoff1" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:Label
                Visible="False" ID="txtstarttime" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
            <asp:Label ID="txtstoptime" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label>--%>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Atm Off 2</span>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:DropDownList ID="ddlatmoff2" runat="server" DataTextField="fname" DataValueField="employeeid"
                CssClass="fr2">
            </asp:DropDownList>
            <asp:CompareValidator ID="CompareValidator1" runat="server" CssClass="normalTextSmaller"
                ControlToValidate="ddlatmoff2" ControlToCompare="ddlatmoff1" Type="Integer" Operator="NotEqual"
                ErrorMessage="ATM Officer can't be Same" Display="Dynamic">
            </asp:CompareValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Km <font color="red"><b>*</b></font></span>
        </td>
        <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtkm" MaxLength="10" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RangeValidator ID="rvtxtkmout" runat="server" CssClass="normalTextSmaller" Type="Integer"
                MinimumValue="0" MaximumValue="999999999" ErrorMessage="Please Enter Proper Km "
                Display="Dynamic" ControlToValidate="txtkm"></asp:RangeValidator>
            <asp:RequiredFieldValidator Enabled="true" ID="RequiredFieldValidator3" runat="server"
                Display="Dynamic" ControlToValidate="txtkm" ErrorMessage="Please enter Km Out."
                CssClass="normalTextSmaller">
            </asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Arrival Date <font color="red"><b>*</b></font></span>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:TextBox ID="txtstartdate" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RequiredFieldValidator ID="Requiredfieldvalidator26" runat="server" Display="Dynamic"
                ErrorMessage="Please enter Arrival Date" ControlToValidate="txtstartdate" CssClass="normalTextSmaller">
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="rgtxtstatusdate" runat="server" CssClass="normalTextSmaller"
                Display="Dynamic" ErrorMessage="Please enter proper Arrival Date Ex. 01/02/2006"
                ControlToValidate="txtstartdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))">
            </asp:RegularExpressionValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Arrival Time <font color="red"><b>*</b></font></span>
        </td>
        <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtat" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RequiredFieldValidator ID="arruvaltimerefv" runat="server" CssClass="normalTextSmaller"
                Display="Dynamic" ErrorMessage="Please enter Arrival Time" ControlToValidate="txtat">
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="rxv" ControlToValidate="txtat" CssClass="normalTextSmaller"
                runat="server" Display="Dynamic" ErrorMessage="Please Enter Proper Time" ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])">
            </asp:RegularExpressionValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Departure Date <font color="red"><b>*</b></font>
            </span>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:TextBox ID="txtstopdate" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" Display="Dynamic"
                ErrorMessage="Please enter Departure Date" ControlToValidate="txtstopdate" CssClass="normalTextSmaller">
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                Display="Dynamic" ErrorMessage="Please enter proper Departure Date Ex. 01/02/2006"
                ControlToValidate="txtstopdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))">
            </asp:RegularExpressionValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="10%">
            <span class="normalTextSmallerBold">Departure Time <font color="red"><b>*</b></font>
            </span>
        </td>
        <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtdepttime" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="normalTextSmaller"
                Display="Dynamic" ErrorMessage="Please enter Departure Time" ControlToValidate="txtdepttime">
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" ControlToValidate="txtdepttime"
                CssClass="normalTextSmaller" runat="server" Display="Dynamic" ErrorMessage="Please Enter Proper Time"
                ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])">
            </asp:RegularExpressionValidator>
        </td>
    </tr>
    <tr runat="server" id="trLiabilityAmt">
        <td valign="top" align="left" width="30%" style="height: 21px">
            <span class="normalTextSmallerBold">Liability Amt</span>
        </td>
        <td valign="top" align="left" width="70%" style="height: 21px">
            <%--<asp:Label id="lbldramt" CssClass="normalTextSmallerBold" Runat="server"></asp:Label>--%>
            <asp:TextBox ID="lbldramt" MaxLength="10" Text="0" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
    </tr>
    <tr runat="server" id="trComodity">
        <td valign="top" align="left" width="30%">
            <span id="LabelSwap" class="normalTextSmallerBold">Comodity Amt</span>
        </td>
        <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
            <%--<asp:TextBox ID="TxtSwapAmt" MaxLength="10" Text="0" runat="server" CssClass="fr2"></asp:TextBox>--%>
            <asp:DropDownList ID="ddlcomodity" runat="server" DataValueField="comodityid" DataTextField="comodity"
                CssClass="fr2">
            </asp:DropDownList>
            <asp:RangeValidator ID="Rangevalidator3" runat="server" CssClass="normalTextSmaller"
                Display="Dynamic" ErrorMessage="Please select Quantity" ControlToValidate="ddlcomodity"
                Type="integer" MaximumValue="999999" MinimumValue="0">
            </asp:RangeValidator>
        </td>
    </tr>
    <tr runat="server" id="trQty">
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Qty</span>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:TextBox ID="TxtQty" MaxLength="9" Text="0" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RequiredFieldValidator ID="reqid" runat="server" ControlToValidate="TxtQty"
                Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter Qty amount "></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="rangid" runat="server" ControlToValidate="TxtQty" MinimumValue="0"
                MaximumValue="999999999999" Type="Double" Display="Dynamic" CssClass="normalTextSmallerBold"
                ErrorMessage="Qty should be greater than 0 "></asp:RangeValidator>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
        </td>
    </tr>
    <tr runat="server" id="trParcelValue">
        <td valign="top" align="left" width="30%">
           <%-- <span class="normalTextSmallerBold">Parcel Value </span>--%>
            <asp:Label ID="lblPickupdelivery" Font-Size="XX-Small" Font-Bold="true"  runat="server" Text="Label"></asp:Label>
        </td>
        <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtvalue" MaxLength="10" Text="0" onkeypress="return isNumberKey(event)"
                runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtvalue"
                Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter Qty amount ">
            </asp:RequiredFieldValidator>
            <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="txtvalue"
                MinimumValue="0" MaximumValue="999999999999" Type="Double" Display="Dynamic"
                CssClass="normalTextSmallerBold" ErrorMessage="Parcel value should be greater than 0 "></asp:RangeValidator>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
        </td>
    </tr>
    <tr runat="server" id="trCoupon">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Coupon No</span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtCoupon" MaxLength="20" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RFVCoupon" runat="server" ControlToValidate="txtCoupon" CssClass="normalTextSmallerBold" 
                ErrorMessage="Please Enter Coupon No" SetFocusOnError="True" Display="Dynamic"></asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr runat="server" id="trFuel">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Fuel</span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:DropDownList ID="ddlFuelType" runat="server" CssClass="fr2" AutoPostBack="True"
                DataTextField="fuelname" DataValueField="fuelid">
            </asp:DropDownList>
            &nbsp;
        </td>
    </tr>
    <tr runat="server" id="trFuelSubType">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Fuel Sub Type</span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:DropDownList ID="ddlFuelSubType" runat="server" CssClass="fr2" DataTextField="fuelname"
                DataValueField="fuelid" AutoPostBack="True">
            </asp:DropDownList>
        </td>
    </tr>
    <tr runat="server" id="trFuelQty">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Fuel Qty</span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtFuelQty" MaxLength="10" runat="server" Width="70px" CssClass="fr2"  onkeyup="calculateRate();"></asp:TextBox>
            &nbsp;
            <asp:DropDownList ID="ddlFuelUnit" runat="server" CssClass="fr2" DataTextField="unitcode"
                DataValueField="unitid">
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="RFVFuelQty" runat="server" ControlToValidate="txtFuelQty"
                ErrorMessage="Please Enter Fuel Qty" Display="Dynamic" CssClass="normalTextSmallerBold" ></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="RVFuelQty" runat="server" ControlToValidate="txtFuelQty"
                CssClass="normalTextSmallerBold" Display="Dynamic" ErrorMessage="Fuel Qty should be greater than 0 "
                MaximumValue="999999999999" MinimumValue="1" Type="Double"></asp:RangeValidator>
        </td>
    </tr>
    <tr runat="server" id="trFuelRate">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Fuel Amt</span>
        </td>
        <td valign="top" align="left" width="60%">
             <asp:TextBox ID="txtFuelAmt" MaxLength="10" Width="70px" runat="server" CssClass="fr2"  onkeyup="calculateRate();"></asp:TextBox> &nbsp;<asp:Label runat="server"  ID="lblioclamt"></asp:Label>
           &nbsp;&nbsp;   <span class="normalTextSmallerBold"> Fuel Rate</span>  <asp:TextBox ID="txtFuelRate" MaxLength="10" Width="70px" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RFVFuelAmount" runat="server" ControlToValidate="txtFuelAmt"
                ErrorMessage="Please Enter Fuel Amount" Display="Dynamic" CssClass="normalTextSmallerBold" ></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="RVFuelAmt" runat="server" ControlToValidate="txtFuelAmt"
                CssClass="normalTextSmallerBold" Display="Dynamic" ErrorMessage="Fuel Amt should be greater than 0 "
                MaximumValue="999999999999" MinimumValue="1" Type="Double"></asp:RangeValidator>
                

        </td>
    </tr>
    <%--<tr runat="server" id="trFuelAmt">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Fuel Amt</span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
          
        </td>
    </tr>--%>
    <tr id="trCounted" runat="server">
        <td valign="top" align="left" width="30%" style="height: 22px">
            <span class="normalTextSmallerBold">Counted </span>
        </td>
        <td valign="top" align="left" width="70%" style="height: 22px">
            <asp:CheckBox ID="cbCompleted" runat="server" CssClass="fr2" Checked="True"></asp:CheckBox>
        </td>
    </tr>
    <tr>
        <td valign="middle" align="left" width="30%">
        </td>
        <td valign="middle" align="left" width="70%">
            <asp:Button ID="btnsubmit" runat="server" Text="Submit"></asp:Button>&nbsp;
            <asp:Label ID="LblCheck" Visible="false" runat="server" Text="True"></asp:Label>
            <input type="button" onclick="window.close()" value="Close">
            <%--<input onclick="cancelme('rslist.aspx')" type="button" value="Cancel">--%>
        </td>
    </tr>
    <tr>
        <td colspan="2">
            <asp:Label ID="lblmesg" Font-Size="Small" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
            <asp:HiddenField ID="HFMinValue" runat="server" />
            <asp:HiddenField ID="HFMaxValue" runat="server" />
        </td>
    </tr>
</table>
