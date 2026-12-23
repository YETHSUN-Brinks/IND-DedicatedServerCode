<%@ Control Language="vb" AutoEventWireup="false" Inherits="BASS.atmsng" CodeFile="BNA.ascx.vb" %>
<script language="javascript" type="text/javascript">
    function myDropDownOnchange() {
        Page_BlockSubmit = false;
    }
    ///////////////////////////////////////////////////////////////////    
    function confirmAction() {
        if (confirm('Are You Want to go Add DropBox Cheque')) {
            // window.open("../Rs/FrmAddDropBoxCheque.aspx?DailyRunAtmID=" + '<%=ViewState("Dailyrunatmid")%>');
            window.open("../Rs/FrmAddDropBoxCheque.aspx?DailyRunAtmID=" + '<%=Session("DailyRunAtmIdhr")%>' + "&Dailyrundate= " + '<%=Session("ActiverunDatehr")%>' + "&Dailyatmnumber= " + '<%=Session("AtmNumberhr")%>' + "&Dailybilltocust= " + '<%=Session("billtocustomerhr")%>', "windowName",
                  "width=1200,height=600,scrollbars=no");
            return true;
        }
        else {
            return true;
        }
    }
    function funcheckpicknopick() {
        alert("ff");
    }
    function validateFormSNG() {
        var startdate = document.getElementById('<%=txtstartdate.ClientID%>');
        var starttime = document.getElementById('<%=txtat.ClientID%>');
        var stopdate = document.getElementById('<%=txtstopdate.ClientID%>');
        var stoptime = document.getElementById('<%=txtdepttime.ClientID%>');

        if (document.all.ctl00_CPH2_BNA_txtkm.value == "" || document.all.ctl00_CPH2_BNA_txtkm.value == "0") {
            document.all.ctl00_CPH2_BNA_txtkm.focus();
            alert("Please Enter K.m.");
            return false;
        }

//        if (document.all.ctl00_CPH2_BNA_TxtReplAmt.value == "")//|| document.all.ctl00_CPH2_BNA_TxtReplAmt.value=="0")
//        {
//            document.all.ctl00_CPH2_BNA_TxtReplAmt.focus();
//            alert("Please Enter Replenish Amt.");
//            return false;
//        }

        if (document.all.ctl00_CPH2_BNA_ddluservice.value == "0") {
            document.all.ctl00_CPH2_BNA_ddluservice.focus();
            alert("Please Select Service");
            return false;
        }

        if (document.all.ctl00_CPH2_BNA_txtat.value == "") {
            document.all.ctl00_CPH2_BNA_txtat.focus();
            alert("Please Enter Arrival Time");
            return false;
        }

        if (document.all.ctl00_CPH2_BNA_txtstartdate.value == "") {
            document.all.ctl00_CPH2_BNA_txtstartdate.focus();
            alert("Please Enter Arrival Date");
            return false;
        }

        if (document.all.ctl00_CPH2_BNA_txtstopdate.value == "") {
            document.all.ctl00_CPH2_BNA_txtstopdate.focus();
            alert("Please Enter Departure Date");
            return false;
        }

        if (document.all.ctl00_CPH2_BNA_txtdepttime.value == "") {
            document.all.ctl00_CPH2_BNA_txtdepttime.focus();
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

        if (KmValidateRun1(document.all.ctl00_CPH2_BNA_txtkm.value, "K.M.") == false) {
            return false;
        }

        if (DateTimeValidation(startdate, starttime, stopdate, stoptime, "Arrival", "Departure") == false) {
            return false;
        }
        //if (ValidateWithPrevKm() == true) { return true; } else { return false; }

        if (Page_ClientValidate() == true) { return true; } else { return false; }
    }


    function ValidateWithPrevKm() {
        debugger;
        var routeDt = new Date(document.getElementById("ctl00_CPH2_BNA_lblRouteDp").innerHTML);
        var prevDep = new Date(document.getElementById("ctl00_CPH2_BNA_lblPrevDep").innerHTML);
        var routeKm = document.getElementById("ctl00_CPH2_BNA_lblRouteKm").innerHTML;
        var PrevKm = document.getElementById("ctl00_CPH2_BNA_lblPrevKm").innerHTML;
        var finaldt = document.getElementById("ctl00_CPH2_BNA_txtstartdate").value
        var dtArr = new Array(2);
        dtArr = finaldt.split("/");
        var dt = dtArr[1] + "/" + dtArr[0] + "/" + dtArr[2];
        var endDt = new Date(dt + " " + document.getElementById("ctl00_CPH2_BNA_txtat").value);
        var IsNotFirst = document.getElementById("ctl00_CPH2_BNA_lblIsNotFirst").innerHTML;
        var defkm = document.getElementById("ctl00_CPH2_BNA_lblDefKm").innerHTML;
        var thiskm = document.getElementById("ctl00_CPH2_BNA_txtkm").value;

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

    function SwapAmtValidation() {
        var SwapAmt = document.getElementById("ctl00_CPH2_BNA_TxtSwapAmt");
        var inamt = SwapAmt.value;

        var LibAmt = document.getElementById("ctl00_CPH2_BNA_lbldramt").innerHTML;

        if (parseInt(LibAmt) < parseInt(inamt)) {
            alert("Swap Amount should  be  Less then " + LibAmt);
           // document.all.ctl00_CPH2_BNA_TxtReplAmt.focus();
            return false;
        }
        else {
            return true;
        }
    }
             
    
	
</script>
<table cellspacing="2" cellpadding="1" width="100%" border="0">
    <tr>
        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
            <asp:Label ID="lbltitle" Text="Enter S &amp; G Atm Information" runat="server"></asp:Label>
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
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">Atm Id</span>
            </td>
            <td valign="top" align="left" width="70%">
                <asp:Label ID="lblatme" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:TextBox
                    ID="lbldratmid" runat="server" Visible="False"></asp:TextBox>
                <asp:Label ID="lblcbrtype" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblisamtrequired" runat="server" Visible="false"></asp:Label>
                <asp:Label ID="lblstoptypeid" runat="server" Visible="false"></asp:Label>
                <asp:Label ID="lblupdate" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblrsid" runat="server" Visible="False"></asp:Label>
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
                <span class="normalTextSmallerBold">Atm Off 1</span>
            </td>
            <td valign="top" align="left" width="70%">
                <asp:Label ID="lblatmoff1" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:Label
                    Visible="False" ID="txtstarttime" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                <asp:Label ID="txtstoptime" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label>
                <asp:Label ID="lblgrpid" Text="0" runat="server" CssClass="normalTextSmallerBold"
                    Visible="False"></asp:Label>
                <asp:Label ID="lblvehicletypeid" runat="server" Visible="false"></asp:Label>
                <asp:Label ID="lbllocktypeid" Text="0" runat="server" CssClass="normalTextSmallerBold"
                    Visible="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">Km </span>
            </td>
            <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
                <asp:TextBox ID="txtkm" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">Arrival Date </span>
            </td>
            <td valign="top" align="left" width="70%">
                <asp:TextBox ID="txtstartdate" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">Arrival Time</span>
            </td>
            <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
                <asp:TextBox ID="txtat" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="30%">
                <span class="normalTextSmallerBold">Departure Date </span>
            </td>
            <td valign="top" align="left" width="70%">
                <asp:TextBox ID="txtstopdate" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="10%">
                <span class="normalTextSmallerBold">Departure Time</span>
            </td>
            <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
                <asp:TextBox ID="txtdepttime" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="30%" style="height: 21px">
                <span class="normalTextSmallerBold">Liability Amt</span>
            </td>
            <td valign="top" align="left" width="70%" style="height: 21px">
                <%--<asp:Label id="lbldramt" CssClass="normalTextSmallerBold" Runat="server"></asp:Label>--%>
                <asp:TextBox ID="lbldramt" MaxLength="10" Text="0" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="30%">
                <span id="LabelSwap" class="normalTextSmallerBold">Pickup Amt</span>
            </td>
            <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
                <asp:TextBox ID="TxtSwapAmt" MaxLength="10" Text="0" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="reqid" runat="server" ControlToValidate="TxtSwapAmt"
                    Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter Pickup amount "></asp:RequiredFieldValidator>
                <asp:RangeValidator ID="rangid" runat="server" ControlToValidate="TxtSwapAmt" MinimumValue="1"
                    MaximumValue="999999999999" Type="Double" Display="Dynamic" CssClass="normalTextSmallerBold"
                    ErrorMessage="Pickup amount should be greater than 0 "></asp:RangeValidator>
            </td>
        </tr>
       <%-- <tr>
            <td valign="top" align="left" width="30%" >
                <span class="normalTextSmallerBold">Replenish Amt</span>
            </td>
            <td valign="top" align="left" width="70%">
                <asp:TextBox ID="TxtReplAmt" MaxLength="10" Text="0" runat="server" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="reqid" runat="server" ControlToValidate="TxtReplAmt"
                    Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter replenishment amount "></asp:RequiredFieldValidator>
                <asp:RangeValidator ID="rangid" runat="server" ControlToValidate="TxtReplAmt" MinimumValue="1"
                    MaximumValue="999999999999" Type="Double" Display="Dynamic" CssClass="normalTextSmallerBold"
                    ErrorMessage="Replenishment amount should be greater than 0 "></asp:RangeValidator>
            </td>
            <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            </td>
        </tr>--%>

            <tr id="Trcloseseal" runat="server" >
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Close Seal</span>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:TextBox ID="txtcloseseal" runat="server" CssClass="fr5"   
                 > </asp:TextBox>
                

            <asp:Label ID="lblcloseseal" Text="N/A Lock Not Open" CssClass="normalTextSmallerBold"
                ForeColor="red" runat="server"></asp:Label>
            <asp:RequiredFieldValidator ID="reqfcloseseal" runat="server" ControlToValidate="txtcloseseal"
                ErrorMessage="Please enter Close Seal" Display="Dynamic" CssClass="normalTextSmallerBold"
                ValidationGroup="VALID"></asp:RequiredFieldValidator>

             <%--   <asp:RegularExpressionValidator ID="regexpcloseseal" runat="server" ControlToValidate="txtcloseseal"
                 Display="Dynamic"  
                CssClass="normalTextSmallerBold"   ValidationGroup="VALID"></asp:RegularExpressionValidator>--%>

            <asp:RegularExpressionValidator ID="regexpcloseseal" runat="server" ControlToValidate="txtcloseseal" 
                ErrorMessage="Please enter only two digit positive numbers" Display="Dynamic"
                CssClass="normalTextSmallerBold" ValidationExpression="^\d{2,2}$" ValidationGroup="VALID"></asp:RegularExpressionValidator>

          <asp:RegularExpressionValidator ID="regexpcloseseal2" runat="server" ControlToValidate="txtcloseseal"
                ErrorMessage="Please enter only four digit positive numbers" Display="Dynamic"
                CssClass="normalTextSmallerBold" ValidationExpression="^\d{4,4}$" ValidationGroup="VALID"></asp:RegularExpressionValidator> 


            <input id="lockopen" runat="server" type="hidden" />
        </td>
    </tr>
    <tr  id="TrAuditCount" runat="server"  >
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Audit Count</span>
        </td>
        <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtac" runat="server" CssClass="fr5"></asp:TextBox>
            <asp:Label ID="lblac" Text="N/A Lock Not Open" CssClass="normalTextSmallerBold" ForeColor="red"
                runat="server"></asp:Label>
            <asp:RequiredFieldValidator ID="reqfac" runat="server" ControlToValidate="txtac"
                ErrorMessage="Please enter Audit Count" Display="Dynamic" CssClass="normalTextSmallerBold"
                ValidationGroup="VALID"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="regexpac" Display="Dynamic" runat="server" ControlToValidate="txtac"
                ErrorMessage="Please enter only four digit positive numbers" CssClass="normalTextSmallerBold"
                ValidationExpression="^\d{4,4}$" ValidationGroup="VALID"></asp:RegularExpressionValidator>
        </td>
    </tr>



        <tr>
            <td valign="top" align="left" width="30%" style="height: 22px">
                <span class="normalTextSmallerBold">Counted </span>
            </td>
            <td valign="top" align="left" width="70%" style="height: 22px" >
                <asp:CheckBox ID="cbCompleted" runat="server" CssClass="fr2" Checked="True"></asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="30%">
                <asp:Label ID="lbloprresult" Visible="False" CssClass="normalTextSmallerBold" Text="Operation Result"
                    runat="server"></asp:Label>
            </td>
            <td valign="top" align="left" width="70%">
                <asp:DropDownList ID="ddloprresult" CssClass="fr2" Visible="False" runat="server">
                    <asp:ListItem Value="0">Successful-0</asp:ListItem>
                    <asp:ListItem Value="1">Operation Failed-F</asp:ListItem>
                    <asp:ListItem Value="2">Oper Code Not Attempted-Z</asp:ListItem>
                </asp:DropDownList>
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
