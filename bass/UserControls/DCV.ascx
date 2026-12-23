<%@ Control Language="vb" AutoEventWireup="false" Inherits="BASS.dcv" CodeFile="DCV.ascx.vb" %>
<script language="javascript" type="text/javascript">
    function myDropDownOnchange() {
        Page_BlockSubmit = false;
    }
	
	        ///////////////////////////////////////////////////////////////////    
        
    function validateFormSNG() {
        var startdate = document.getElementById('<%=txtstartdate.ClientID%>');
        var starttime = document.getElementById('<%=txtat.ClientID%>');
        var stopdate = document.getElementById('<%=txtstopdate.ClientID%>');
        var stoptime = document.getElementById('<%=txtdepttime.ClientID%>');

      
        if (document.all.ctl00_CPH2_DCV_txtkm.value == "" || document.all.ctl00_CPH2_DCV_txtkm.value == "0") {
            document.all.ctl00_CPH2_DCV_txtkm.focus();
            alert("Please Enter End K.m.");
            return false;
        }

        if (document.all.ctl00_CPH2_DCV_txtstartkm.value == "" || document.all.ctl00_CPH2_DCV_txtstartkm.value == "0") {
            document.all.ctl00_CPH2_DCV_txtstartkm.focus();
            alert("Please Enter Start K.m.");
            return false;
        }

        if (parseInt(document.all.ctl00_CPH2_DCV_txtkm.value) <= parseInt(document.all.ctl00_CPH2_DCV_txtstartkm.value)) {
            document.all.ctl00_CPH2_DCV_txtkm.focus();
            alert("End KM should be greater than or equal to Start KM.");
            return false;
        }

        

       

        if (document.all.ctl00_CPH2_DCV_txtat.value == "") {
            document.all.ctl00_CPH2_DCV_txtat.focus();
            alert("Please Enter Arrival Time");
            return false;
        }

        if (document.all.ctl00_CPH2_DCV_txtstartdate.value == "") {
            document.all.ctl00_CPH2_DCV_txtstartdate.focus();
            alert("Please Enter Arrival Date");
            return false;
        }

        if (document.all.ctl00_CPH2_DCV_txtstopdate.value == "") {
            document.all.ctl00_CPH2_DCV_txtstopdate.focus();
            alert("Please Enter Departure Date");
            return false;
        }

        if (document.all.ctl00_CPH2_DCV_txtdepttime.value == "") {
            document.all.ctl00_CPH2_DCV_txtdepttime.focus();
            alert("Please Enter Departure Time");
            return false;
        }

        if (CheckTime('<%=txtat.ClientID%>', "Please Enter Proper Arrival Time") == false) {
            return false;
        }

        if (CheckTime('<%=txtdepttime.ClientID%>', "Please Enter Proper Departure time") == false) {
            return false;
        }

        if (DateTimeBetween1(startdate, starttime, "Arrival.") == false) {
            return false;
        }

        if (DateTimeBetween1(stopdate, stoptime, "Departure") == false) {
            return false;
        }


        if (CheckDate(startdate, "Please Enter Proper Arrival Date") == false) {
            return false;
        }

        if (CheckDate(stopdate, "Please Enter Proper Departure Date") == false) {
            return false;
        }

        if (KmValidateRun1(document.all.ctl00_CPH2_DCV_txtstartkm.value, "K.M.") == false) {
            return false;
        }

        if (DateTimeValidation(startdate, starttime, stopdate, stoptime, "Arrival", "Departure") == false) {
            return false;
        } else {
            return true;
        }
        
        
        //if (Page_ClientValidate() == true) { return true; } else { return false; }
    }


    function ValidateWithPrevKm() {
        debugger;
        var routeDt = new Date(document.getElementById("ctl00_CPH2_DCV_lblRouteDp").innerHTML);
        var prevDep = new Date(document.getElementById("ctl00_CPH2_DCV_lblPrevDep").innerHTML);
        var routeKm = document.getElementById("ctl00_CPH2_DCV_lblRouteKm").innerHTML;
        var PrevKm = document.getElementById("ctl00_CPH2_DCV_lblPrevKm").innerHTML;
        var finaldt = document.getElementById("ctl00_CPH2_DCV_txtstartdate").value
        var dtArr = new Array(2);
        dtArr = finaldt.split("/");
        var dt = dtArr[1] + "/" + dtArr[0] + "/" + dtArr[2];
        var endDt = new Date(dt + " " + document.getElementById("ctl00_CPH2_DCV_txtat").value);
        var IsNotFirst = document.getElementById("ctl00_CPH2_DCV_lblIsNotFirst").innerHTML;
        var defkm = document.getElementById("ctl00_CPH2_DCV_lblDefKm").innerHTML;
        var thiskm = document.getElementById("ctl00_CPH2_DCV_txtkm").value;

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
            else if (diff ==0) {
                alert("Last departure time and current arrival time can not be same.")
                return false;
            } else { return true; }
        }
    }

    
             
    
	
</script>
<table cellspacing="2" cellpadding="1" width="100%" border="0">
    <tr>
        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
            <asp:Label ID="lbltitle" Text="Enter DCV Stop Information" runat="server"></asp:Label>
            <asp:Label ID="lblDailyrunid" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblRouteDp" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblPrevDep" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblArrive" Style="display: none;" runat="server"></asp:Label>            
            <asp:Label ID="lblDefKm" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblPrevKm" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblRouteKm" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblstoptypeid" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblupdate" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblrsid" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblvehicletypeid" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblgrpid" Text="0" runat="server" CssClass="normalTextSmallerBold"
                    Visible="False"></asp:Label>
            <asp:label ID="lbldailyrunstopid" runat="server" Visible="False"></asp:label>
        </td>
    </tr>
        <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">Billing Customer</span>
            </td>
            <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
                <asp:Label ID="txtbilltocust" runat="server" Width="230" CssClass="normalTextSmallerBold">
                </asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">Service Customer</span></td>
            <td valign="top" align="left" width="70%">
                <asp:Label ID="lblservicecustomer" runat="server" Width="230" CssClass="normalTextSmallerBold">
                </asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">Stop Name</span>
            </td>
            <td valign="top" align="left" width="70%">
                <asp:Label ID="lblstopname" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                
               
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">Stop Desc</span>
            </td>
            <td valign="top" align="left" width="70%">
                <asp:Label ID="lblstopdesc" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">Stop Address</span>
            </td>
            <td valign="top" align="left" width="70%">
                <asp:Label ID="lblstopaddress" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">Service</span>
            </td>
            <td valign="top" align="left" bgcolor="#eeeeee" width="70%">
                <asp:DropDownList ID="ddluservice" runat="server" Width="230" DataValueField="servicetypeid"
                    DataTextField="servicetype" CssClass="fr2" AutoPostBack="True">
                </asp:DropDownList>
            </td>
        </tr>
           <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">Start Km <font color="red"><b>*</b></font> </span>
            </td>
            <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
                <asp:TextBox ID="txtstartkm" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">End Km <font color="red"><b>*</b></font> </span>
            </td>
            <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
                <asp:TextBox ID="txtkm" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
        </tr>
        
        <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">Arrival Date <font color="red"><b>*</b></font> </span>
            </td>
            <td valign="top" align="left" width="70%">
                <asp:TextBox ID="txtstartdate" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">Arrival Time <font color="red"><b>*</b></font> </span>
            </td>
            <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
                <asp:TextBox ID="txtat" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">Departure Date <font color="red"><b>*</b></font> </span>
            </td>
            <td valign="top" align="left" width="70%">
                <asp:TextBox ID="txtstopdate" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="10%">
                <span class="normalTextSmallerBold">Departure Time <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
                <asp:TextBox ID="txtdepttime" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
        </tr>
         <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">Remarks</span>
            </td>
            <td valign="top" align="left" width="70%">
                <asp:TextBox ID="txtRemarks" TextMode="MultiLine" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="middle" align="left" width="30%">
            </td>
            <td valign="middle" align="left" width="70%">
                <asp:Button ID="btnsubmit" runat="server" Text="Submit"></asp:Button>&nbsp;
                <input onclick="cancelme('rslist.aspx')" type="button" value="Cancel">
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:Label ID="lblmesg" Font-Size="Small" CssClass="normaltextsmaller" runat="server"></asp:Label>
            </td>
        </tr>
</table>
