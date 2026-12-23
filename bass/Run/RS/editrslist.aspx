<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editrslist" CodeFile="editrslist.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>

<%@ Register Assembly="AjaxControlToolkit"
    Namespace="AjaxControlToolkit"
    TagPrefix="ajax" %>


<%--<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>--%>
<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Route Sheet<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Edit Route Sheet Data Entry</font>




</asp:Content>



<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">






    <script language="javascript">


        function ArrDepartDateTimeValidation() {
            var selectedvehicleid = document.getElementById('<%=hdnselectedvehicleid.ClientID%>').value;
        var starttime = document.getElementById('<%=txtstarttime.ClientID%>').value;
        if (starttime != "") {
            if (parseInt(selectedvehicleid) != 0) {
                if (KmValid() == true) {

                    var SecurityVan = <% =SecurityVan %>;
                    var PublicTransport = <% =PublicTransport %>;

                    var pendcnt = document.getElementById('<%=hdnpendingcnt.ClientID%>').value;
                    var vehicletypeid = document.getElementById('<%=hdnvehicletypeid.ClientID%>').value;
                    var arrivaldate = document.getElementById('<%=hdnarrivaldate.ClientID%>');
                    var arrivaltime = document.getElementById('<%=hdnarrivaltime.ClientID%>');
                    var stdate = document.getElementById('<%=txtstartdate.ClientID%>');
                    var sttime = document.getElementById('<%=txtstarttime.ClientID%>');

                    var stopdate = document.getElementById('<%=txtstopdate.ClientID%>');
                    var stoptime = document.getElementById('<%=txtstoptime.ClientID%>');
                    var enddate = document.getElementById('<%=LblEndDate.ClientID%>');
                    var endtime = document.getElementById('<%=LblEndTime.ClientID%>');

                    var lastkmin = document.getElementById('<%=LblKmIn.ClientID%>').innerHTML;
                    var kmin = document.getElementById('<%=txtkmin.ClientID%>').value;
                    var kmout = document.getElementById('<%=txtkmout.ClientID%>').value;
                    var oldkmout = document.getElementById('<%=txtkmout1.ClientID%>').value;
                    var fkm = document.getElementById('<%=lblfarrivalkm.ClientID%>').innerHTML;

                    var tkm = document.getElementById('<%=LblKmIn.ClientID%>').innerHTML;


                        if (ValidateWithPrevKm() == true) {

                            if (arrivaldate.value != "01/01/1900" && arrivaltime.value != "00:00") {

                                if (DateValidate(stdate.value, sttime.value, arrivaldate.value, arrivaltime.value, 'Route start date time has to be less than or equal to ' + arrivaldate.value + ' ' + arrivaltime.value) == true) {

                                    if (pendcnt == 0) {
                                        if (DateValidate(stdate.value, sttime.value, stopdate.value, stoptime.value, 'Route stop date & time should be greater than route start date & time.') == true) {
                                            if (DateValidate(enddate.innerHTML, endtime.innerHTML, stopdate.value, stoptime.value, 'Route end date time has to be greater than or equal to ' + enddate.innerHTML + ' ' + endtime.innerHTML) == true) {

                                                if (parseInt(kmin) < parseInt(lastkmin)) {
                                                    alert("KM in should be greater than or equal to " + lastkmin)
                                                    return false;
                                                }
                                                else if (tkm == "0") {
                                                    if (parseInt(kmout) > parseInt(kmin)) {
                                                        alert("KM out should be Greater than " + kmout);
                                                        return false;
                                                    }

                                                }
                                                else if (parseInt(kmout) > parseInt(fkm)) {
                                                    alert("KM out should be between " + oldkmout + " and " + fkm);
                                                    return false;

                                                } else if (date_diff(stdate, sttime, stopdate, stoptime) == true) {
                                                    if (Page_ClientValidate() == true) { return true; } else { return false; }
                                                }
                                                else { return false; }
                                            } else { return false; }
                                        } else { return false; }
                                    }
                                    else if (tkm == "0") {
                                        if (parseInt(kmout) > parseInt(kmin)) {
                                            alert("KM out should be Greater than " + kmout);
                                            return false;
                                        } else { if (Page_ClientValidate() == true) { return true; } else { return false; } }

                                    }
                                    else if (parseInt(kmout) > parseInt(fkm)) {
                                        if (parseInt(fkm) != 0) {
                                            alert("KM out should be between " + oldkmout + " and " + fkm);
                                            return false;
                                        } else { if (Page_ClientValidate() == true) { return true; } else { return false; } }
                                    } else { if (Page_ClientValidate() == true) { return true; } else { return false; } }

                                } else { return false; }
                            } else { if (Page_ClientValidate() == true) { return true; } else { return false; } }

                        }
                        else { return false; }
                    } else { return false; }
                }
                else {
                    alert("Please select vehicle.");
                    return false;
                }
            }
            else {
                alert("Please enter start time");
                return false;
            }


        }


        function km_diff() {   //alert(document.getElementById("txtkmout"))
            var kmout = document.getElementById('<%=txtkmout.ClientID%>').value;
        var kmin = document.getElementById('<%=txtkmin.ClientID%>').value;
            var kmdiff = kmin - kmout;
            alert(kmout)
            alert(kmin)
            alert(kmdiff)
            if (document.getElementById("ctl00$CPH2$hdnvehicletypeid").value != 7)
                if (kmdiff >= 200) {
                    var message = "Vechicle has travelled " + kmdiff + " KM. Do you want to continue? "
                    var flag = confirm(message);
                    if (flag == true) {
                        return true;
                    }
                    else {
                        return false;
                    }

                    //                    var returnVal=0;
                    //                    if(window.showModalDialog)
                    //                    {
                    //                        //returnVal=window.showModalDialog("YesOrNo.htm","name","dialogWidth:455px;dialogHeight:140px");
                    //                        returnVal=window.showModalDialog("YesOrNo.htm","name","dialogWidth:455px;dialogHeight:140px;status:off;");
                    //                    }
                    //                    if(returnVal==1)
                    //                    {
                    //                        return true;
                    //                    }
                    //                    else 
                    //                    {
                    //                        return false;
                    //                    }


                } else {
                    return true;
                }
        }

        function date_diff(startdate, starttime, enddate, endtime) {


            var startdate_split = startdate.value.split("/");

            //alert(startdate_split[1] + '/' + startdate_split[0] + '/' + startdate_split[2] + ' ' + starttime.value)
            var startdatetime = new Date(startdate_split[1] + '/' + startdate_split[0] + '/' + startdate_split[2] + ' ' + starttime.value);

            var enddate_split = enddate.value.split("/");

            var enddatetime = new Date(enddate_split[1] + '/' + enddate_split[0] + '/' + enddate_split[2] + ' ' + endtime.value);

            var datediff = ((enddatetime.getTime() - startdatetime.getTime()) / (60 * 1000))

            if (datediff <= 10080) {
                if (datediff >= 1440 || datediff <= 10080) {
                    var hr = datediff / 60
                    var message = "Your route has taken " + Math.floor(hr) + " hours to complete. Do you want to continue? "


                    var flag = confirm(message);
                    if (flag == true) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
                else {
                    return true;
                }
            }
            else {
                var hr = datediff / 60;
                var message = "Your route has taken more than 7 days. So you cannot completed the route.";
                alert(message);
                return false;
            }

        }

        function DateValidate(ObjFirstDt, ObjFirstTm, ObjSecDt, ObjSecTm, Message) {


            var sysDate = new Date()
            //var objDate=ObjFirstDt.value;					
            //var objtime=ObjFirstTm.value;						
            var objDate = ObjFirstDt;
            var objtime = ObjFirstTm;
            var objsDate = objDate.split('/');
            var objsTime = objtime.split(':');
            var objmyDate = new Date(objsDate[2], (objsDate[1] - 1), objsDate[0])
            objmyDate.setHours(objsTime[0], objsTime[1]);
            //var txtDate=ObjSecDt.value;
            //var txttime=ObjSecTm.value;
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
            else {
                return true;
            }

        }


        function validate() {
            var startdate = document.getElementById('<%=txtstartdate.ClientID%>');
        var starttime = document.getElementById('<%=txtstarttime.ClientID%>');
        var stopdate = document.getElementById('<%=txtstopdate.ClientID%>');
        var stoptime = document.getElementById('<%=txtstoptime.ClientID%>');

            if (DateTimeValidation(startdate, starttime, stopdate, stoptime, "Start", "Stop") == false) {
                return false;
            } else {
                return true;
            }

        }

        function TestString(S) {
            return /^([1]?[0-9]|[2][0-3])(:)([0-5][0-9])?$/.test(S)
        }

        function TestTime(at) {
            if (at.value != "") {
                if (TestString(at.value) == false) {
                    alert("Please Enter Proper Time")
                    at.focus()
                    return false;
                }
            }
            return true;
        }


        /// Changes Made By Santosh R Dube on 17-11-08 (Start)
        function KmValid() {
            var ret = true

            if (validate() == true) {

                var SecurityVan = <% =SecurityVan %>;
           var PublicTransport = <% =PublicTransport %>;

           var vehicletypeid = document.getElementById('<%=hdnvehicletypeid.ClientID %>').value;
           if (vehicletypeid == SecurityVan) {
               var oldKm = document.getElementById("ctl00_CPH2_txtkmout").value;
               var newKm = document.getElementById("ctl00_CPH2_txtkmout1").value;
               var tkm = document.getElementById('<%=LblKmIn.ClientID%>').innerHTML;
                    if (tkm == "0") {
                        ret = true;
                    }

                    if (parseInt(oldKm) < parseInt(newKm)) {
                        ret = false;
                        alert("KM Out Should be Greater then or Equal to " + newKm);
                    }//else{if (Page_ClientValidate() == true){return true;}else{return false;}}
                }//else{if (Page_ClientValidate() == true){return true;}else{return false;}}
            } else { ret = false }//else{if (Page_ClientValidate() == true){return true;}else{return false;}}
            return ret;
        }

        function AtmOfficerValidation(source, args) {
            var atmoff1id = document.getElementById("ctl00_CPH2_hdnatm1id").value;

            //var atmoff2 = document.getElementById("ctl00$CPH2$DDatmoff2");
            var atmoff2 = document.getElementById('<%=DDatmoff2.ClientID %>');
            var atmoff2id = atmoff2[atmoff2.selectedIndex].value;
            if (atmoff1id == atmoff2id) {
                args.IsValid = false;
            } else {
                args.IsValid = true;
            }
        }

        function starttimeValidation(source, args) {
            var starttime = document.getElementById('<%= txtstarttime.ClientID%>').value;
            if (starttime == "00:00") {
                args.IsValid = false;
            }
            else {
                args.IsValid = true;

            }


        }


        function ValidateWithPrevKm() {


            var stopdate = document.getElementById('<%=txtstopdate.ClientID%>').value;
                var stoptime = document.getElementById('<%=txtstoptime.ClientID%>').value;
                var dtArr = new Array(2);
                dtArr = stopdate.split("/");
                var dt = dtArr[1] + "/" + dtArr[0] + "/" + dtArr[2];
                var enddt = new Date(dt + " " + stoptime);

                var startdate = document.getElementById('<%=lblEndDate.ClientID%>').innerText;
                var starttime = document.getElementById('<%=lblEndTime.ClientID%>').innerText;
                var dtArr1 = new Array(2);
                dtArr1 = startdate.split("/");
                var dt1 = dtArr1[1] + "/" + dtArr1[0] + "/" + dtArr1[2];
                var startdt = new Date(dt1 + " " + starttime);

                var oldKm = document.getElementById('<%=lblKmIn.ClientID%>').innerHTML;
                var newKm = document.getElementById('<%=txtKmIn.ClientID%>').value;

                var defkm = document.getElementById('<%=lblDefKm.ClientID%>').innerHTML;


            var diff = enddt.getTime() - startdt.getTime();
            if (diff > 0) {
                var mindiff = (diff / 60000);
                if (((newKm - oldKm) / mindiff) > defkm) {
                    alert('You have travelled ' + (newKm - oldKm) + ' km in ' + mindiff + ' minutes. Please verify and input correct KM reading or Arrival Time to complete this entry')
                    return false;
                }
                else { return true; }
            }
            else if (diff == 0) {
                alert("Last departure time and current arrival time can not be same.")
                return false;
            }
            else { return true; }


        }



        function ShowHideFollowUpVanRow() {

            if (document.getElementById("<%= rdoWithinCity.ClientID %>").checked) {
                document.getElementById("ctl00_CPH2_rowFollowupvan").style.display = "none";
            }

            if (document.getElementById("<%= rdoHighway.ClientID %>").checked) {
                document.getElementById("ctl00_CPH2_rowFollowupvan").style.display = "block";
            }
        }




    </script>





    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server">Edit Route Sheet Header Information</asp:Label>
                <asp:Label ID="lblDefKm" Style="display: none;" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="width: 189px; height: 21px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span>
            </td>
            <td style="height: 21px" valign="top">
                <table cellspacing="1" cellpadding="1" width="100%" border="0">
                    <tr>
                        <td width="50%">
                            <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            <asp:Label ID="lblbranchid" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="LblRunDate" runat="server" Visible="False"></asp:Label>
                        </td>
                        <td width="50%">
                            <asp:Label ID="lblFourWheelerCVLLimit" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                        </td>
                    </tr>
                </table>

            </td>
        </tr>
        <tr>
            <td style="width: 189px; height: 19px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Run No<font color="red"> <b>*</b></font></span>
            </td>
            <td style="height: 19px" valign="top" bgcolor="#eeeeee">
                <asp:Label ID="lblrunno" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                <asp:HiddenField ID="hdnpendingcnt" runat="server" />
                <asp:HiddenField ID="hdnarrivaldate" runat="server" />
                <asp:HiddenField ID="hdnarrivaltime" runat="server" />
                <asp:HiddenField ID="hdnatm1id" runat="server" />
                <asp:HiddenField ID="hdnvehicleid" runat="server" />
                <asp:HiddenField ID="hdnatmofficer1empid" runat="server" />
                <asp:HiddenField ID="hdnatmofficer2empid" runat="server" />
                <asp:HiddenField ID="hdndriver" runat="server" />
                <asp:HiddenField ID="hdngunman1id" runat="server" />
                <asp:HiddenField ID="hdngunman2id" runat="server" />
                <asp:HiddenField ID="hdnloader1id" runat="server" />
                <asp:HiddenField ID="hdnloader2id" runat="server" />
                <asp:HiddenField ID="HdnBranchid" Value="0" runat="server" />
                <asp:HiddenField ID="hdnisDCVRoute" Value="0" runat="server" />
            </td>
        </tr>
        <tr id="Tratmofficer1" runat="server">
            <td style="width: 189px; height: 19px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Atm Officer 1<font color="red"> <b></b></font>
                </span>
            </td>
            <td style="height: 19px" valign="top">
                <asp:Label ID="lblatmoff1" Visible="true" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                <asp:TextBox ID="TxtAtmOff1id" Visible="false" runat="server"></asp:TextBox>
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="25%">
                            <asp:DropDownList ID="ddlatmo1branch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                            <asp:DropDownList ID="ddlatmo1" runat="server" CssClass="fr2" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="True">
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="Tratmofficer2" runat="server">
            <td style="width: 189px; height: 20px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Atm Officer 2<font color="red"> <b></b></font>
                </span>
            </td>
            <td style="height: 20px" valign="top" bgcolor="#eeeeee">
                <asp:Label ID="lblatmoff2" Visible="false" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="25%">
                            <asp:DropDownList ID="ddlatmo2branch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                            <asp:DropDownList ID="DDatmoff2" runat="server" CssClass="fr2" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="True">
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
                <asp:CustomValidator EnableClientScript="true" CssClass="normalTextSmaller" runat="server"
                    ID="cvatmoff" ClientValidationFunction="AtmOfficerValidation" ControlToValidate="DDatmoff2"
                    Display="Dynamic" ErrorMessage="Atm Officer1 & Atm Officer2 cannot be same.">
                </asp:CustomValidator>

            </td>
        </tr>
        <tr>
            <td style="width: 159px; height: 14px;" valign="middle" align="left">
                <span class="normalTextSmallerBold">Vehicle <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="23%">
                            <asp:DropDownList ID="ddlvehiclebranch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                            <asp:RangeValidator ID="reqvehicle" runat="server" CssClass="normalTextSmaller" Type="Integer"
                                MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select branch" Display="Dynamic"
                                ControlToValidate="ddlvehiclebranch"></asp:RangeValidator>
                        </td>
                        <td width="22%">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td width="85%">
                                        <ig:WebDropDown ID="ddlvehicle" runat="server" Width="150px" ValueField="branchvehicleid"
                                            TextField="vehicleno" AutoFilterQueryType="Contains" EnableAutoFiltering="Client"
                                            AutoPostBackFlags-SelectionChanged="On" AutoPostBackFlags-ValueChanged="Off"
                                            AutoSelectOnMatch="false">
                                            <AutoPostBackFlags SelectionChanged="On"></AutoPostBackFlags>
                                            <DropDownItemBinding TextField="vehicleno" ValueField="branchvehicleid"></DropDownItemBinding>
                                        </ig:WebDropDown>

                                    </td>
                                    <td width="15%">
                                        <a href="javascript:GetUrl('../../vehicle/hiredvehicle.aspx?flg=1&amp;su=')">
                                            <img alt="Add New vehicle" src="../../images/new.gif" border="0" /></a>
                                        <asp:HiddenField ID="hdnselectedvehicleid" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td width="21%">
                            <asp:Label ID="lblvehicletype" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
                            <asp:HiddenField runat="server" ID="hdnvehicletypeid" />
                        </td>
                        <td width="26%">
                            <asp:Label ID="lblvendor" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
                            <asp:HiddenField runat="server" ID="hdnvendor" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="width: 159px" valign="middle" align="left">
                <asp:Label ID="Label7" CssClass="normalTextSmallerbold" Text="Vehicle Number" runat="server"
                    Visible="false"></asp:Label><font color="red"><b></b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="TextBox1" Visible="false" runat="server" MaxLength="20"></asp:TextBox>
        </tr>


        <tr>
            <td style="width: 189px" valign="middle" align="left" width="85">
                <asp:Label ID="lblVehicleno" CssClass="normalTextSmallerbold" Text="Vehicle Number"
                    runat="server" Visible="false"></asp:Label><font color="red"><b></b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtVehicleno" Visible="false" runat="server" MaxLength="20"></asp:TextBox>
        </tr>
        <tr>
            <td style="width: 189px; height: 15px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Driver
                    <asp:Label ID="LblDriverStar" Text="*" ForeColor="red" runat="server"></asp:Label>
                    <%--<font color="red"><b>*</b></font>--%>
                </span>
            </td>
            <td style="height: 15px" valign="top" bgcolor="#eeeeee">
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="25%">
                            <asp:DropDownList ID="ddldriverbranch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                            <asp:DropDownList ID="ddldriver" runat="server" CssClass="fr2" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="True">
                            </asp:DropDownList>
                            &nbsp; <a href="../../management/branch/bemp/editbranchemployees.aspx?flg=1">
                                <img alt="Add New Driver" src="../../images/new.gif" border="0">
                            </a>
                            <asp:RangeValidator ID="rgvdriver" runat="server" CssClass="normalTextSmaller" Type="Integer"
                                MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select Driver" Display="Dynamic"
                                ControlToValidate="ddldriver"></asp:RangeValidator>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="width: 189px; height: 20px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Gunman 1
                    <%--<font color="red"><b>*</b></font>--%>
                    <asp:Label ID="LblGunManStar" Text="*" ForeColor="red" runat="server"></asp:Label>
                </span>
            </td>
            <td style="height: 20px" valign="top">
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="25%">
                            <asp:DropDownList ID="ddlgunman1branch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                            <asp:DropDownList ID="ddlgunman1" runat="server" CssClass="fr2" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="True">
                            </asp:DropDownList>
                            &nbsp; <a href="../../management/branch/bemp/editbranchemployees.aspx?flg=1">
                                <img alt="Add New Gunman" src="../../images/new.gif" border="0">
                            </a>
                            <asp:RangeValidator ID="reggunman" runat="server" CssClass="normalTextSmaller" Type="Integer"
                                MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select Gunman1" Display="Dynamic"
                                ControlToValidate="ddlgunman1"></asp:RangeValidator>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="width: 189px; height: 20px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Gunman 2 <font color="red"><b></b></font></span>
            </td>
            <td style="height: 20px" valign="top" bgcolor="#eeeeee">
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="25%">
                            <asp:DropDownList ID="ddlgunman2branch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                            <asp:DropDownList ID="ddlgunman2" runat="server" CssClass="fr5" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="True">
                            </asp:DropDownList>
                            &nbsp; <a href="../../management/branch/bemp/editbranchemployees.aspx?flg=1">
                                <img alt="Add New Gunman" src="../../images/new.gif" border="0">
                            </a>
                            <asp:CompareValidator ID="cvgunman2" runat="server" ControlToValidate="ddlgunman2"
                                ControlToCompare="ddlgunman1" CssClass="normalTextSmaller" Type="Integer" Operator="NotEqual"
                                ErrorMessage="Gunman1 & Gunman2 can't be Same" Display="Dynamic" SetFocusOnError="true">
                            </asp:CompareValidator>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="width: 189px; height: 20px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Loader 1 <font color="red"><b></b></font></span>
            </td>
            <td style="height: 20px" valign="top">
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="25%">
                            <asp:DropDownList ID="ddlloader1branch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                            <asp:DropDownList ID="ddlloader1" runat="server" CssClass="fr2" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="True">
                            </asp:DropDownList>
                            &nbsp;
                            <asp:CompareValidator ID="cvloader1" runat="server" ControlToValidate="ddlloader1"
                                ControlToCompare="ddlloader2" CssClass="normalTextSmaller" Type="Integer" Operator="NotEqual"
                                ErrorMessage="Loader1 & Loader2 can't be Same" Display="Dynamic" SetFocusOnError="true">
                            </asp:CompareValidator>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="width: 189px; height: 20px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Loader 2 <font color="red"><b></b></font></span>
            </td>
            <td style="height: 20px" valign="top" bgcolor="#eeeeee">
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="25%">
                            <asp:DropDownList ID="ddlloader2branch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                            <asp:DropDownList ID="ddlloader2" runat="server" CssClass="fr2" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="True">
                            </asp:DropDownList>
                            &nbsp;
                            <asp:CompareValidator ID="cvloader2" runat="server" ControlToValidate="ddlloader2"
                                ControlToCompare="ddlloader1" CssClass="normalTextSmaller" Type="Integer" Operator="NotEqual"
                                ErrorMessage="Loader1 & Loader2 can't be Same" Display="Dynamic" SetFocusOnError="true">
                            </asp:CompareValidator>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="width: 189px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Start Date <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtstartdate" Enabled="false" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                    ID="RequiredFieldValidator2" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter Start Date" ControlToValidate="txtstartdate"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revsdate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. 01/02/2005" ControlToValidate="txtstartdate"
                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                <asp:Label ID="LblRouteStatus" ForeColor="red" Text="San" class="normalTextSmallerBold"
                    runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="width: 189px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Start Time <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtstarttime" runat="server" CssClass="fr2" MaxLength="50"> </asp:TextBox>
                <asp:Label ID="lblst" Width="25%" runat="server" Text="First Arrival Date & Time"
                    CssClass="normalTextSmallerBold"></asp:Label>
                <asp:Label ID="lblst1" Width="25%" runat="server" Text="" CssClass="normalTextSmallerBold"></asp:Label>
                <asp:Label ID="LblKmIn1" Width="10%" runat="server" Text="" CssClass="normalTextSmallerBold"></asp:Label>
                <asp:RequiredFieldValidator ID="starttimerefv" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter Start Time" ControlToValidate="txtstarttime">
                </asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="rxv" ControlToValidate="txtstarttime" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please Enter Proper Time" ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])"
                    runat="server"></asp:RegularExpressionValidator>
                <asp:CustomValidator CssClass="normalTextSmaller" runat="server" ID="custValidtxtstarttm"
                    ClientValidationFunction="starttimeValidation" ControlToValidate="txtstarttime"
                    Display="Dynamic" ErrorMessage="Start time should be grater than 00:00.">
                </asp:CustomValidator>
            </td>
        </tr>
        <tr>
            <td style="width: 189px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Km Out <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtkmout" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <asp:Label ID="Label5" Width="20%" runat="server" Text="First Arrival Km." CssClass="normalTextSmallerBold"></asp:Label>
                <asp:Label ID="lblfarrivalkm" Width="10%" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                <input id="txtkmout1" runat="server" type="hidden" />
                <asp:RequiredFieldValidator Enabled="true" ID="rfvkmout" runat="server" Display="Dynamic"
                    ControlToValidate="txtkmout" ErrorMessage="Please enter km out." CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                <asp:RangeValidator ID="rvtxtkmout" runat="server" CssClass="normalTextSmaller" Type="Integer"
                    MinimumValue="1" MaximumValue="999999" ErrorMessage="Please Enter Proper Km Out"
                    Display="Dynamic" ControlToValidate="txtkmout"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td style="width: 189px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Stop Date <font color="red"><b>
                    <!--*!-->
                </b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtstopdate" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <asp:Label ID="Label1" Width="20%" runat="server" Text="Last Departure Date" CssClass="normalTextSmallerBold"></asp:Label>
                <asp:Label ID="LblEndDate" Width="10%" runat="server" Text="" CssClass="normalTextSmallerBold"></asp:Label>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper Stop Date Ex. 01/02/2005"
                    ControlToValidate="txtstopdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ID="rfvstopdate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter Stop Date" ControlToValidate="txtstopdate">
                </asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td style="width: 189px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Stop Time <font color="red"><b>
                    <!--*!-->
                </b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtstoptime" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <asp:Label ID="Label2" Width="20%" runat="server" Text="Last Departure Time" CssClass="normalTextSmallerBold"></asp:Label>
                <asp:Label ID="LblEndTime" runat="server" Width="10%" Text="ABC" CssClass="normalTextSmallerBold"></asp:Label>

                <asp:RegularExpressionValidator ID="Regularexpressionvalidator1" ControlToValidate="txtstoptime"
                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Enter Proper Time."
                    ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])" runat="server"></asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ID="rfvstoptime" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter Stop Time" ControlToValidate="txtstoptime">
                </asp:RequiredFieldValidator>
            </td>
            <%--<td valign="top" >
              <asp:Label ID="LblEndTime" runat="server"  Text = "ABC" CssClass="normalTextSmallerBold"></asp:Label>  
            </td>--%>
        </tr>
        <tr>
            <td style="width: 189px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Km In <font color="red"><b>
                    <!--*!-->
                </b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtkmin" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <asp:Label ID="Label3" Width="20%" runat="server" Text="Last Departure Km." CssClass="normalTextSmallerBold"></asp:Label>
                <asp:Label ID="LblKmIn" Width="10%" runat="server" Text="" CssClass="normalTextSmallerBold"></asp:Label>
                <%---<asp:CompareValidator
                    ID="comkminout" runat="server" CssClass="normalTextSmaller" Type="Integer" ErrorMessage="Km in should be Grether than Km Out"
                    Display="Dynamic" ControlToValidate="txtkmin" Operator="GreaterThanEqual" ControlToCompare="txtkmout">
                </asp:CompareValidator>---%>
                <asp:RangeValidator ID="Rangevalidator3" runat="server" CssClass="normalTextSmaller"
                    Type="Integer" MinimumValue="0" MaximumValue="999999" ErrorMessage="Please Enter Proper Km"
                    Display="Dynamic" ControlToValidate="txtkmin"></asp:RangeValidator>
                <asp:RequiredFieldValidator Enabled="false" ID="rfvkmin" runat="server" Display="Dynamic"
                    ControlToValidate="txtkmin" ErrorMessage="Please enter km in." CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr runat="server" id="rwRouteType">
            <td style="width: 189px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Route Type <font color="red"><b>
                    <!--*!-->
                </b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:RadioButton ID="rdoWithinCity" onclick="ShowHideFollowUpVanRow()" CssClass="normalTextSmallerBold" runat="server" GroupName="routetype" Text="WithIn City" />
                <asp:RadioButton ID="rdohighway" onclick="ShowHideFollowUpVanRow()" CssClass="normalTextSmallerBold" runat="server" GroupName="routetype" Text="Highway" />
            </td>
        </tr>
        <tr runat="server" id="rowFollowupvan" style="display: none;">
            <td style="width: 189px" valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">FollowUp Van Used <font color="red"><b>
                    <!--*!-->
                </b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <table border="0" width="100%">
                    <tr>
                        <td width="15%">
                            <asp:RadioButton ID="rdoFVYes" CssClass="normalTextSmallerBold" runat="server" GroupName="FV" Text="YES" />
                            <asp:RadioButton ID="rdoFVNo" CssClass="normalTextSmallerBold" runat="server" GroupName="FV" Text="NO" />
                        </td>
                        <td width="85%" runat="server" id="tdFV">
                            <table border="0" width="100%">
                                <tr>
                                    <td width="20%">
                                        <span class="normalTextSmallerBold">Vehicle Count <font color="red"><b>
                                            <!--*!-->
                                        </b></font></span>
                                        <asp:TextBox runat="server" Width="30" ID="txtFollowupVanVehicleCount" CssClass="fr2"></asp:TextBox>
                                    </td>
                                    <td width="80%">
                                        <span class="normalTextSmallerBold">Exception Taken <font color="red"><b>
                                            <!--*!-->
                                        </b></font></span>
                                        <asp:RadioButton ID="rdoFVExceptionYes" CssClass="normalTextSmallerBold" runat="server" GroupName="FVException" Text="YES" />
                                        <asp:RadioButton ID="rdoFVExceptionNo" CssClass="normalTextSmallerBold" runat="server" GroupName="FVException" Text="NO" />
                                    </td>
                                </tr>
                            </table>



                        </td>
                    </tr>
                </table>

            </td>
        </tr>
        <tr>
            <td style="width: 189px" valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSallermbold">
                    <asp:Label ID="lblmodifiedon" CssClass="normalTextSmallerbold" Text="Modified On"
                        runat="server"></asp:Label>
                    &nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
                <asp:Label ID="LblCount" CssClass="normalTextSmallerBold" Text="" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSallermbold">
                    <asp:Label ID="Label4" CssClass="normalTextSmallerbold" Text="" runat="server"></asp:Label>
                    &nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top">
                <%--<asp:Label ID="Label5" CssClass="normalTextSmallerBold" Text=""    ForeColor="red" runat="server"></asp:Label>--%>
                <asp:Label ID="lblmsg" CssClass="normalTextSmallerBold" Text="" Font-Size="Medium"
                    ForeColor="red" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please select Vendor Name"
                        Visible="False"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                        Visible="False"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0"
                    style="height: 38px">
                    <tr>
                        <td width="25%"></td>
                        <td valign="top" align="left" width="8%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server" onclick="return lbsubmit_onclick()">
                        </td>
                        <td valign="top" align="left" width="15%">
                            <input id="lbSave" accesskey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
                                runat="server">
                        <td valign="top" align="left" width="20%">
                            <input id="btnclose" accesskey="c" type="button" value="Cancel" runat="server" name="btnclose">
                        <td valign="top" align="left" width="10%"></td>
                        <td width="22%"></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" Font-Bold="true" Font-Size="Medium" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>* If vehicle type is public transport
                    then please do not enter km out reading & system will not accept km out reading.</b></font></span>&nbsp;
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>* Gunman 1 is required when route
                    liability exceed or equal to 1,500,000.00.</b></font></span>&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <!--#Include virtual="../../includes/hotkeyedit.inc"-->
            </td>
        </tr>


    </table>


    <asp:HiddenField ID="hiddenpopup" runat="server" />
    <asp:HiddenField ID="hiddenAlert" runat="server" />
    <div id="dialogPanel" title="Alert">
        <ajax:ModalPopupExtender ID="AlertMessagebox" runat="server" TargetControlID="hiddenAlert"
            PopupControlID="pnlindent" CancelControlID="btnClose1">
        </ajax:ModalPopupExtender>

        <asp:Panel ID="pnlindent" runat="server" BackColor="#eeeeee" Height="112px" Width="664px"
            Style="display: none; z-index: 100000">


            <table width="100%" style="background-color: #0066cc">
                <tr align="left">
                    <td align="left">
                        <asp:Label ID="lblvcb" runat="server" ForeColor="White" Font-Bold="true"></asp:Label>
                    </td>
                </tr>
                <tr align="left">
                    <td align="left">
                        <asp:Label ID="lblcbr" runat="server" ForeColor="White" Font-Bold="true"></asp:Label>
                    </td>
                </tr>
            </table>
            <table>
                <tr>
                    <td>
                        <asp:GridView ID="GrdHistoricalPendingEntry" runat="server" AutoGenerateColumns="false" ShowHeaderWhenEmpty="True">
                            <Columns>



                                <asp:TemplateField HeaderText="Employee / Vehicle Name" ItemStyle-Font-Size="Smaller">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCustomeratms1" runat="server" Text='<%#Eval("Employeename")%>' Font-Bold="false"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>



                                <asp:TemplateField HeaderText="Route No" ItemStyle-Font-Size="Smaller">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCustomeratms2" runat="server" Text='<%#Eval("runno")%>' Font-Bold="false"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Role" ItemStyle-Font-Size="Smaller">
                                    <ItemTemplate>
                                        <asp:Label ID="lblatmnumber" runat="server" Text='<%#Eval("Role")%>' Font-Bold="false"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Route Start Time" ItemStyle-Font-Size="Smaller">
                                    <ItemTemplate>
                                        <asp:Label ID="lblatmnumber1" runat="server" Text='<%#Eval("starttime")%>' Font-Bold="false"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Route End Time" ItemStyle-Font-Size="Smaller">
                                    <ItemTemplate>
                                        <asp:Label ID="lblatmnumber2" runat="server" Text='<%#Eval("endtime")%>' Font-Bold="false"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>








                            </Columns>

                        </asp:GridView>

                    </td>
                </tr>
                <tr align="left">
                    <td align="left">
                        <asp:Label ID="lblerrormessge" runat="server" ForeColor="red" Font-Bold="true"></asp:Label>
                    </td>
                </tr>

                <tr align="center">

                    <td align="center">
                        <asp:Button runat="server" ID="btnClose1" Text="Close"
                            CausesValidation="false" />

                    </td>
                </tr>
            </table>



        </asp:Panel>

    </div>









</asp:Content>
