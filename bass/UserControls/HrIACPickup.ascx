<%@ Control Language="vb" AutoEventWireup="false" Inherits="BASS.HrIACPickup" CodeFile="HrIACPickup.ascx.vb" %>
<script language="javascript" type="text/javascript">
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

        //alert("hi")
        //alert(Routestartdate.value);
        //alert(Routestarttime.value);
        //alert(Routestopdate.value);
        //alert(Routestoptime.value);




        //alert(startdate.value);
        //alert(starttime.value);
        //alert(stopdate.value);
        //alert(stoptime.value);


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
        //alert(vehicletype.value);

        if (vehicletype.value != "Public Transport")
        //if (vehicletype.value != "Security - Van")
        {
            var RouteKmStart = document.getElementById('<%=HdStartKM.ClientID%>');
            var RouteKmStop = document.getElementById('<%=HdStopKM.ClientID%>');
            var Km = document.getElementById('<%=txtkm.ClientID%>');


            //alert(RouteKmStart.value);
            //alert(RouteKmStop.value);
            //alert(Km.value);

            if (parseInt(Km.value) < parseInt(RouteKmStart.value)) {
                alert("KM Should be Greater then or Equal to " + RouteKmStart.value);
                return false;
            }
            else if (parseInt(Km.value) > parseInt(RouteKmStop.value)) {
                alert("KM Should be less then or Equal to " + RouteKmStop.value);
                return false;
            }

            if (Page_ClientValidate() == true) { return true; } else { return false; }
        }

        //if (ValidateWithPrevKm() == true) { return true; } else { return false; }
    }

    function ValidateWithPrevKm() {

        var routeDt = new Date(document.getElementById("ctl00_CPH2_IACPickup_lblRouteDp").innerHTML);
        var prevDep = new Date(document.getElementById("ctl00_CPH2_IACPickup_lblPrevDep").innerHTML);
        var routeKm = document.getElementById("ctl00_CPH2_IACPickup_lblRouteKm").innerHTML;
        var PrevKm = document.getElementById("ctl00_CPH2_IACPickup_lblPrevKm").innerHTML;
        var finaldt = document.getElementById("ctl00_CPH2_IACPickup_txtstartdate").value
        var dtArr = new Array(2);
        dtArr = finaldt.split("/");
        var dt = dtArr[1] + "/" + dtArr[0] + "/" + dtArr[2];
        var endDt = new Date(dt + " " + document.getElementById("ctl00_CPH2_IACPickup_txtat").value);
        var IsNotFirst = document.getElementById("ctl00_CPH2_IACPickup_lblIsNotFirst").innerHTML;
        var defkm = document.getElementById("ctl00_CPH2_IACPickup_lblDefKm").innerHTML;
        var thiskm = document.getElementById("ctl00_CPH2_IACPickup_txtkm").value;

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
            <asp:Label ID="lbltitle" Text="Enter Information" runat="server"></asp:Label>
            <asp:Label ID="Label1" Text="Enter S &amp; G Atm Information" runat="server"></asp:Label>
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
            <asp:Label ID="txtbilltocust" runat="server" Width="230" CssClass="normalTextSmallerBold">
            </asp:Label>
            <asp:Label ID="lblvehicletypeid" runat="server" Visible="false" />
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Stop Name</span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:Label ID="lblatme" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:TextBox
                ID="lbldratmid" runat="server" Visible="False"></asp:TextBox>
            <asp:Label ID="lblupdate" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblrsid" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblservice" runat="server" Visible="True"></asp:Label>
            <asp:Label ID="lblgrpid" Text="0" runat="server" CssClass="normalTextSmallerBold"
                Visible="False"></asp:Label>
            <asp:Label ID="LblBranchid" runat="server" Visible="false"></asp:Label>
            <asp:TextBox ID="lblatmid" runat="server" Visible="False"></asp:TextBox>
            <asp:HiddenField ID="lblvehicletype" runat="server" />
            <asp:HiddenField ID="HdStartKM" runat="server" />
            <asp:HiddenField ID="HdStopKM" runat="server" />
            <asp:HiddenField ID="Lblrundate" runat="server" />
            <asp:HiddenField ID="lblruntype1id" runat="server" />
            <asp:HiddenField ID="LblStartDate" runat="server" />
            <asp:HiddenField ID="LblStartTime" runat="server" />
            <asp:HiddenField ID="LblStopDate" runat="server" />
            <asp:HiddenField ID="LblStopTime" runat="server" />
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
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Liability Amount </span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtLiabilityamt" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
        <%--<asp:RangeValidator ID="RangeValidator4" runat="server" CssClass="normalTextSmaller" Type="Double"
            MinimumValue="0" MaximumValue="999999999.99" ErrorMessage="Please Enter Proper Liability Amount "
            Display="Dynamic" ControlToValidate="txtLiabilityamt"></asp:RangeValidator>
       
        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtLiabilityamt"
            ErrorMessage="Allow one decimal digit" ValidationExpression="^\d+(?:\.\d{0,1})?$"
            CssClass="normalTextSmaller"></asp:RegularExpressionValidator>--%>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Km </span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtkm" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
        <asp:RangeValidator ID="rvtxtkmout" runat="server" CssClass="normalTextSmaller" Type="Double"
            MinimumValue="0" MaximumValue="999999999.99" ErrorMessage="Please Enter Proper Km "
            Display="Dynamic" ControlToValidate="txtkm"></asp:RangeValidator>
        <asp:RequiredFieldValidator Enabled="true" ID="RequiredFieldValidator3" runat="server"
            Display="Dynamic" ControlToValidate="txtkm" ErrorMessage="Please enter Km Out."
            CssClass="normalTextSmaller">
        </asp:RequiredFieldValidator>
        <asp:RegularExpressionValidator ID="Regkn" runat="server" ControlToValidate="txtkm"
            ErrorMessage="Allow one decimal digit" ValidationExpression="^\d+(?:\.\d{0,1})?$"
            CssClass="normalTextSmaller"></asp:RegularExpressionValidator>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Arrival Date </span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtstartdate" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Arival Time</span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtat" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
        <%--  <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" CssClass="normalTextSmaller"
                                Display="Dynamic" ErrorMessage="Please enter proper Time  Ex. 12:00" ControlToValidate="txtat"
                                ValidationExpression=" ^([0-1][0-9]|[2][0-3]):([0-5][0-9])$"></asp:RegularExpressionValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" CssClass="normalTextSmaller" ErrorMessage="Please Enter Arrival Time" ControlToValidate = "txtat"></asp:RequiredFieldValidator>
        --%>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Departure Date </span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtstopdate" runat="server" CssClass="fr2"></asp:TextBox>
            <%--   <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                                Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. 01/02/2005" ControlToValidate="txtstopdate"
                                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="normalTextSmaller" ErrorMessage="Please Enter From Date" ControlToValidate = "txtstopdate"></asp:RequiredFieldValidator>
            --%>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Departure Time</span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtdepttime" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
        <%--   <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" CssClass="normalTextSmaller"
                                Display="Dynamic" ErrorMessage="Please enter proper Time  Ex. 12:00" ControlToValidate="txtdepttime"
                                ValidationExpression=" ^([0-1][0-9]|[2][0-3]):([0-5][0-9])$"></asp:RegularExpressionValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" CssClass="normalTextSmaller" ErrorMessage="Please Enter Departure Time" ControlToValidate = "txtdepttime"></asp:RequiredFieldValidator>
        --%>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Comodity </span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:DropDownList ID="ddlcomodity" runat="server" DataValueField="comodityid" DataTextField="comodity"
                CssClass="fr2">
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Pieces </span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtpieces" runat="server" CssClass="fr2" MaxLength="10"></asp:TextBox>
        </td>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtpieces"
            Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter number of pieces "></asp:RequiredFieldValidator>
        <asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="txtpieces"
            MinimumValue="1" MaximumValue="999999999999" Type="Double" Display="Dynamic"
            CssClass="normalTextSmallerBold" ErrorMessage="Pieces should be greater than 0 "></asp:RangeValidator>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Qty </span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtqty" runat="server" CssClass="fr2" MaxLength="10"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtqty"
                Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter Quantity "></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="txtqty"
                MinimumValue="1" MaximumValue="999999999999" Type="Double" Display="Dynamic"
                CssClass="normalTextSmallerBold" ErrorMessage="Quantity should be greater than 0 "></asp:RangeValidator>
            <%-- <td valign="top" align="left" width="40%">--%>
            <span class="normalTextSmallerBold">Unit </span>
            <%--  </td>--%>
            <%-- <td valign="top" align="left" width="60%">--%>
            <asp:DropDownList ID="ddlunit" runat="server" DataValueField="Unitid" DataTextField="Unit"
                AutoPostBack="false" CssClass="fr2">
            </asp:DropDownList>
            <%--</td>--%>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Shipment Value </span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtvalue" runat="server" CssClass="fr2" MaxLength="11"></asp:TextBox>
            <asp:RequiredFieldValidator ID="reqid" runat="server" ControlToValidate="txtvalue"
                Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter shipment value"></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="rangid" runat="server" ControlToValidate="txtvalue" MinimumValue="1"
                MaximumValue="999999999999" Type="Double" Display="Dynamic" CssClass="normalTextSmallerBold"
                ErrorMessage="Shipment value should be greater than 0 "></asp:RangeValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Shipment Type</span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:DropDownList ID="ddlshipmenttype" runat="server" DataValueField="shipmenttypeid"
                DataTextField="shipmenttype" AutoPostBack="true" CssClass="fr2">
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Domestic AWB </span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtAWB" runat="server" CssClass="fr2" MaxLength="12"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtAWB"
                Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter Domestic AWB number "></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="txtAWB"
                MinimumValue="100000000" MaximumValue="999999999999" Type="Double" Display="Dynamic"
                CssClass="normalTextSmallerBold" ErrorMessage="Domestic AWB number should be greater than 100000000 and less than 999999999999 "></asp:RangeValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Service Type </span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:DropDownList ID="ddluservice" runat="server" DataValueField="servicetypeid"
                Enabled="false" DataTextField="servicetype" AutoPostBack="true" CssClass="fr2">
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Miscelleneous Type</span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:DropDownList ID="ddlmiscType" runat="server" DataValueField="Miscid" DataTextField="MiscType"
                AutoPostBack="false" CssClass="fr2">
                <%-- <asp:ListItem  Text="HAWB No" Value="1"/>
                <asp:ListItem  Text="Local Challan No" Value="2"/>
                <asp:ListItem  Text="Airlines AWB No" Value="3"/>
                <asp:ListItem  Text="Invoice No " Value="4"/>
                <asp:ListItem  Text="Others challan/Gatepass no" Value="5"/>--%>
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Miscelleneous No</span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtmiscno" runat="server" CssClass="fr2" MaxLength="12">
            </asp:TextBox>
            <asp:RangeValidator ID="validatortxtmiscno" runat="server" ControlToValidate="txtmiscno"
                MinimumValue="1" MaximumValue="999999999999" Type="Double" Display="Dynamic"
                CssClass="normalTextSmallerBold" ErrorMessage="Please select value for Miscelleneous No "></asp:RangeValidator>
        </td>
    </tr>
    <tr>
        <td>
        </td>
    </tr>
    <tr>
        <td valign="middle" align="left" width="40%">
        </td>
        <td valign="middle" align="left" width="60%">
            <asp:Button ID="btnsubmit" runat="server" Text="Submit"></asp:Button>&nbsp;
            <input onclick="window.close()" type="button" value="Cancel" id="Button1" />
            <asp:Label ID="LblCheck" Visible="false" runat="server" Text="True"></asp:Label>
        </td>
    </tr>
    <tr>
        <td colspan="2">
            <asp:Label ID="lblmesg" Font-Size="Small" CssClass="normaltextsmaller" runat="server"></asp:Label>
        </td>
    </tr>
</table>
