<%@ Control Language="vb" AutoEventWireup="false" Inherits="BASS.AdhocCIT" CodeFile="AdhocCIT.ascx.vb" %>
<script language="javascript">

    function checkdecimal(txt) {
        //return /^\d*\.?\d*$/.test(txt)
        return /^[0-9]\d{0,9}(\.\d{1,3})?%?$/.test(txt)
    }

    function validateForm() {
        
        var startdate = document.getElementById('<%=txtstartdate.ClientID%>');
        var starttime = document.getElementById('<%=txtat.ClientID%>');
        var stopdate = document.getElementById('<%=txtstopdate.ClientID%>');
        var stoptime = document.getElementById('<%=txtdepttime.ClientID%>');
        
        if (document.all.ctl00_CPH2_AdhocCIT_txtkm.value == "" || document.all.ctl00_CPH2_AdhocCIT_txtkm.value == "0") {
            document.all.ctl00_CPH2_AdhocCIT_txtkm.focus();
            alert("Please Enter K.m.");
            return false;
        }

        if (document.all.ctl00_CPH2_AdhocCIT_txtstartdate.value == "") {
            document.all.ctl00_CPH2_AdhocCIT_txtstartdate.focus();
            alert("Please Enter Arrival Date");
            return false;
        }
        if (document.all.ctl00_CPH2_AdhocCIT_txtstopdate.value == "") {
            document.all.ctl00_CPH2_AdhocCIT_txtstopdate.focus();
            alert("Please Enter Departure Date");
            return false;
        }
        if (CheckDate(startdate, "Please Enter Proper Arrival Date") == false) {

            return false;
        }
        if (CheckDate(stopdate, "Please Enter Proper Departure Date") == false) {

            return false;
        }
        if (DateTimeBetween1(stopdate, stoptime, "Departure") == false) {
            return false;
        }
        if (DateTimeBetween1(startdate, starttime, "Arrival") == false) {
            return false;
        }

        if (document.all.ctl00_CPH2_AdhocCIT_txtat.value == "") {
            document.all.ctl00_CPH2_AdhocCIT_txtat.focus();
            alert("Please Enter Arrival Time");
            return false;

        }
        if (document.all.ctl00_CPH2_AdhocCIT_txtdepttime.value == "") {
            document.all.ctl00_CPH2_AdhocCIT_txtdepttime.focus();
            alert("Please Enter Departure Time");
            return false;
        }
        

        if (KmValidateRun1(document.all.ctl00_CPH2_AdhocCIT_txtkm.value, "K.M.") == false) {
            document.all.ctl00_CPH2_AdhocCIT_txtkm.focus();
            return false;
        }
        if (DateTimeValidation(startdate, starttime, stopdate, stoptime, "Arrival", "Departure") == false) {
            return false;
        }
        if (checkdecimal(document.all.ctl00_CPH2_AdhocCIT_txtparcelvalue.value) == false)
            {
                alert("Please enter only numbers upto 2 decimal in Parcel value. e.g 25000.20 ")
                return false;
            }

        if (Page_ClientValidate() == true) { return true; } else { return false; }

    }

    

    function ValidateWithPrevKm() {

        var routeDt = new Date(document.getElementById("ctl00_CPH2_CIT_lblRouteDp").innerHTML);
        var prevDep = new Date(document.getElementById("ctl00_CPH2_CIT_lblPrevDep").innerHTML);
        var routeKm = document.getElementById("ctl00_CPH2_CIT_lblRouteKm").innerHTML;
        var PrevKm = document.getElementById("ctl00_CPH2_CIT_lblPrevKm").innerHTML;
        var finaldt = document.getElementById("ctl00_CPH2_CIT_txtstartdate").value
        var dtArr = new Array(2);
        dtArr = finaldt.split("/");
        var dt = dtArr[1] + "/" + dtArr[0] + "/" + dtArr[2];
        var endDt = new Date(dt + " " + document.getElementById("ctl00_CPH2_CIT_txtat").value);
        var IsNotFirst = document.getElementById("ctl00_CPH2_CIT_lblIsNotFirst").innerHTML;
        var defkm = document.getElementById("ctl00_CPH2_CIT_lblDefKm").innerHTML;
        var thiskm = document.getElementById("ctl00_CPH2_CIT_txtkm").value;

        if (IsNotFirst == "TRUE") {
            var diff = endDt.getTime() - prevDep.getTime();
            if (diff > 0) {
                var mindiff = (diff / 60000);
                if (((thiskm - PrevKm) / mindiff) > defkm) {
                    alert('You have travelled ' + (thiskm - PrevKm) + ' km in ' + mindiff + ' minutes. Please verify and input correct KM reading or Arrival Time to complete this entry')
                    return false;
                }
                else { return true; }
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
                else { return true; }
            }
            else if (diff == 0) {
                alert("Last departure time and current arrival time can not be same.")
                return false;
            } else { return true; }
        }
    }

</script>
<table cellspacing="2" cellpadding="1" width="100%" border="0">
    <tr>
        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
            <asp:Label ID="lbltitle" Text="Enter Information" runat="server"></asp:Label>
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
            <span class="normalTextSmallerBold">Bill to Customer</span>
        </td>
        <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
            <asp:Label ID="lblbilltocustomer" runat="server" Width="230" CssClass="normalTextSmallerBold">
            </asp:Label>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Customer Name <span id="spanCustomerNameStar" runat="server"><font color="red"><b>*</b></font></span></span>
        </td>
        <td valign="top" align="left" width="70%" >
            <asp:TextBox ID="txtcustomername" runat="server" MaxLength="250" CssClass="fr2"></asp:TextBox>
            <asp:RequiredFieldValidator
                ID="rfvCustomerName" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                ErrorMessage="Please enter Customer Name" ControlToValidate="txtcustomername"></asp:RequiredFieldValidator>
        </td>
    </tr>
        <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Stop Type</span>
        </td>
        <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
            <asp:Label ID="lblsubstoptype" runat="server" Width="230" CssClass="normalTextSmallerBold">
            </asp:Label>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Stop Name</span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:Label ID="lblatme" runat="server" CssClass="normalTextSmallerBold">

            </asp:Label><asp:label
                ID="lbldratmid" runat="server" Visible="false"></asp:label>
            <asp:Label ID="lblupdate" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblrsid" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblvehicletypeid" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblstopid" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblatmofficer1empid" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblatmofficer2empid" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lbladhocActivity" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lbladhoc_pickupdailyrunstopid" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblsubstoptypeid" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblservice" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblaction" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblgrpid" Text="0" runat="server" CssClass="normalTextSmallerBold"
                Visible="False"></asp:Label>
            <asp:Label ID="lblruntypeid" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblbranchid" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblcdptype" runat="server" Visible="False"></asp:Label>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Service</span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:DropDownList ID="ddluservice" runat="server" Width="150" DataValueField="servicetypeid"
                DataTextField="servicetype" AutoPostBack="True" CssClass="fr2" CausesValidation="false">
            </asp:DropDownList>
        </td>
    </tr>
    <tr runat="server" id="trPaymentMode">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold" runat="server" id="spanPickupAddress">Pickup Address </span><span id="spanPickupAddressStar" class="normalTextSmallerBold" runat="server"><font color="red"><b>*</b></font></span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
        <asp:TextBox ID="txtpickupaddress" runat="server" CssClass="fr2" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
            <asp:RequiredFieldValidator
                ID="rfvPickupAddress" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                ErrorMessage="Please enter Pickup Address" ControlToValidate="txtpickupaddress"></asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold" runat="server" id="spanDepositAddress" >Deposit Address </span><span id="spanDepositAddressStar" class="normalTextSmallerBold" runat="server"><font color="red"><b>*</b></font></span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtdepositaddress" runat="server" MaxLength="500" CssClass="fr2" TextMode="MultiLine"></asp:TextBox>
            <asp:RequiredFieldValidator
                ID="rfvDepositAddress" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                ErrorMessage="Please enter Deposit Address" ControlToValidate="txtdepositaddress"></asp:RequiredFieldValidator>            
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Km <span id="spanKmStar" runat="server"><font color="red"><b>*</b></font></span></span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtkm" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Arrival Date <span id="spanArrivalDateStar" runat="server"><font color="red"><b>*</b></font></span> </span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtstartdate" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RegularExpressionValidator ID="regexpstdate" runat="server" CssClass="normalTextSmaller"
                Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. 31/01/2009" ControlToValidate="txtstartdate"
                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Arival Time <span id="spanArrivalTimeStar" runat="server"><font color="red"><b>*</b></font></span></span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtat" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Departure Date <span id="spanDepartureDateStar" runat="server"><font color="red"><b>*</b></font></span></span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtstopdate" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RegularExpressionValidator ID="regexpdeptdate" runat="server" CssClass="normalTextSmaller"
                Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. 31/01/2009" ControlToValidate="txtstopdate"
                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Departure Time <span id="spanDepartureTimeStar" runat="server"><font color="red"><b>*</b></font></span></span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtdepttime" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Commodity <span id="spanCommodityStar" runat="server"><font color="red"><b>*</b></font></span></span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:DropDownList ID="ddlcomodity" runat="server" DataValueField="comodityid" DataTextField="comodity"
                CssClass="fr2">
            </asp:DropDownList>
            <asp:RangeValidator ID="rangeCommodity" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
            ErrorMessage="Please select Commodity" ControlToValidate="ddlcomodity"
            Type="Integer" MinimumValue="1" MaximumValue="999999999" EnableClientScript="True"></asp:RangeValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Parcel Value <span id="spanParcelValueStar" runat="server"><font color="red"><b>*</b></font></span></span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtparcelvalue" runat="server" Width="100" CssClass="fr2" ></asp:TextBox>
            <span class="normalTextSmallerBold">e.g 125.90</span>
            <asp:RangeValidator ID="rangeParcelValue" Visible="false" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
            ErrorMessage="Please enter numeric only" ControlToValidate="txtparcelvalue"
            Type="Integer" MinimumValue="1" MaximumValue="999999999" EnableClientScript="True"></asp:RangeValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">SR Number <span id="spanSRNumberStar" runat="server"><font color="red"><b>*</b></font></span></span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtsrnumber" runat="server" MaxLength="100" CssClass="fr2"></asp:TextBox>
            <asp:RequiredFieldValidator
                ID="rfvSRNumber" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                ErrorMessage="Please enter SR Number." ControlToValidate="txtsrnumber"></asp:RequiredFieldValidator>            
        </td>
    </tr>
    
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">CRN Number <span id="spanCRNNumberStar" runat="server"><font color="red"><b>*</b></font></span></span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtcrnnumber" runat="server" MaxLength="100" CssClass="fr2"></asp:TextBox>   
            <asp:RequiredFieldValidator
                ID="rfvCRNNumber" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                ErrorMessage="Please enter CRN Number." ControlToValidate="txtcrnnumber"></asp:RequiredFieldValidator>            

        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Account Number <span id="spanAccountNumberStar" runat="server"><font color="red"><b>*</b></font></span></span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtaccountnumber" runat="server" MaxLength="100" CssClass="fr2"></asp:TextBox>
            <asp:RequiredFieldValidator
                ID="rfvAccountNumber" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                ErrorMessage="Please enter Account Number." ControlToValidate="txtaccountnumber"></asp:RequiredFieldValidator>            


        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">City Limit <span id="spanCityLimitStar" runat="server"><font color="red"><b>*</b></font></span></span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:DropDownList ID="ddlcitylimit" runat="server" CssClass="fr2" >
                <asp:ListItem Text="--Select--" Value="-1" Selected="True"></asp:ListItem>
                <asp:ListItem Text="Inter City" Value="1"></asp:ListItem>
                <asp:ListItem Text="Intra City" Value="2"></asp:ListItem>

            </asp:DropDownList>
            <asp:RangeValidator ID="rangeCityLimit" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
            ErrorMessage="Please select City Limit" ControlToValidate="ddlcitylimit"
            Type="Integer" MinimumValue="1" MaximumValue="999999999" EnableClientScript="True"></asp:RangeValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Remarks</span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtremarks" runat="server" MaxLength="500" CssClass="fr2" TextMode="MultiLine"></asp:TextBox>
        </td>
    </tr>    
    <tr>
        <td valign="middle" align="left" width="40%"></td>
        <td valign="middle" align="left" width="60%">
            <asp:Button ID="btnsubmit" runat="server" Text="Submit"></asp:Button>&nbsp;<input
                onclick="cancelme('rslist.aspx')" type="button" value="Cancel">
        </td>
    </tr>
    <tr>
        <td colspan="2">
            <asp:Label ID="lblmesg" Font-Size="Small" CssClass="normaltextsmaller" runat="server"></asp:Label>
            <asp:HiddenField ID="HFMinValue" runat="server" />
            <asp:HiddenField ID="HFMaxValue" runat="server" />
        </td>
    </tr>
</table>
