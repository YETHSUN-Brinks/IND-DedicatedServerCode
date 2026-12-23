<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.edittr" CodeFile="edittr.aspx.vb"   MasterPageFile="~/MPBASSMain.master"%>

<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="AjaxControlToolkit"
    Namespace="AjaxControlToolkit"
    TagPrefix="ajax" %>
<asp:Content ContentPlaceHolderID=CPH1 runat=server ID="c1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Daily Run<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Adhoc Run Creation</font> </asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" runat="server" ID="Content1">

<script language =javascript>
    
    

    function getadhocrunno() {
        var ddlroute = document.getElementById('<%=ddlroute.ClientID%>');
        var ddlshift = document.getElementById('<%=ddlshift.ClientID%>').value;
        var txtrunno = document.getElementById('<%=txtrunno.ClientID%>');
        var HdDay = document.getElementById('<%=HdDay.ClientID%>').value;

        var runno = ddlroute.options[ddlroute.selectedIndex].innerHTML;

//        alert(HdDay);
//        alert(ddlroute);
//        alert(ddlshift);
        txtrunno.value = HdDay + '/' + runno + '/' + addzero(ddlshift);        
//        alert(txtrunno);
        
    }
    ///////////////////////////////////////////////////////////////////
    function addzero(run) {
        if (run <= 9) {
            return '0' + run
        }
        else {
            return run
        }
    }
    ///////////////////////////////////////////////////////////////////
    function GetHistoicalRunDate() {
            var mytxtDate=new Date() 
            var txtDate=document.getElementById('<%=txtrundate.ClientID%>').value  
	        var txtValue=txtDate.split('/')											
	        mytxtDate.setFullYear(txtValue[2],(txtValue[1]-1),txtValue[0])	
            myDays = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"]
            var LblDay = document.getElementById('<%=LblDay.ClientID%>')
            var HdField = document.getElementById('<%=HdDay.ClientID%>')
            myDate=new Date(eval('"'+mytxtDate.value+'"'))
            HdField.value = mytxtDate.getDay()
            LblDay.innerText = myDays[HdField.value]
        }    
    ///////////////////////////////////////////////////////////////////
function validate() {
    var startdate = document.getElementById('<%=txtstartdate.ClientID%>');
    var starttime = document.getElementById('<%=txtstarttime.ClientID%>');
    var stopdate = document.getElementById('<%=txtstopdate.ClientID%>');
    var stoptime = document.getElementById('<%=txtstoptime.ClientID%>');

    var txtrunamt = document.getElementById('<%=txtrunamt.ClientID%>').value;
    var ddlgunman1 = document.getElementById('<%=ddlgunman1.ClientID%>').value;
    //alert(ddlgunman1);
    //alert(txtrunamt);
    if (txtrunamt >= 1000000)
     {
         if (ddlgunman1 < 1) {
             alert("Select Gunman1 as Run Amount is greater then 10,00,000.00")
             return false;
         }
     }
     else {
         if (DateTimeValidation(startdate, starttime, stopdate, stoptime, "Start", "Stop") == false) 
            {
                return false;
            }
           if (date_diff(startdate, starttime, stopdate, stoptime) == false) {

                return false;
            }

            if (Page_ClientValidate() == true) 
            {
                return true;
            } else 
            {
                return false;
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
                if (datediff >= 720 || datediff <= 10080) {
                    var hr = datediff / 60
                    var message = "Your route is takeing " + Math.floor(hr) + " hours to complete. Do you want to continue? "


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
                var message = "Your route is takeing more than 7 days. So you cannot create the route.";
                alert(message);
                return false;
            }

        } 
        	
}
</script>
<asp:HiddenField ID="hdf1" runat="server" />
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" PopupControlID="popuppanel"
        TargetControlID="hdf1" CancelControlID="btnClose1">
    </ajaxToolkit:ModalPopupExtender>
    <asp:Panel ID="popuppanel" runat="server" CssClass="modalPopup" align="center" Style="display: none">
        <table style="background-color:Gray" border="0">
            <tr>
                <td style="background-color: #659CEF ">
                 
                    <asp:Label ID="Label3" runat="server" Font-Bold="true" ForeColor="White" Text="Close below Pending Adhoc Routes for create new route" />
                </td>
            </tr>
            <tr>
                <td align="center" style="background-color:Gray; ">
                    <asp:GridView ID="gvopenadhoc" GridLines="Vertical" HeaderStyle-BackColor="Gray" HeaderStyle-ForeColor="#fff" runat="server" AutoGenerateColumns="false">
                        <Columns>
                            <asp:BoundField HeaderText="RouteNo" DataField="routeid" />
                            <asp:BoundField HeaderText="Rundate" DataField="rundate" DataFormatString="{0:dd/MM/yyyy}" />
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td style="background-color:Gray;"  align="center">
                    <asp:Button ID="btnClose1" Text="Close" runat="server"  />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlbranch" runat="server" DataTextField="branchname" AutoPostBack="True"
                    DataValueField="branchid" CausesValidation="false"  CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/branch/editbranch.aspx?flg=3&amp;su=')">
                    <img alt="Add New Branch" src="../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="Rngddlbranch" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select branch " ControlToValidate="ddlbranch"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <asp:Label ID="lblstatusdate" runat="server" CssClass="normalTextSmallerBold" Text="Adhoc Run Date"></asp:Label><span
                    class="normalTextSmallerBold"><font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtrundate" runat="server"  Enabled="false" CssClass="fr2" MaxLength="50"></asp:TextBox><span
                    class="normalTextSmallerBold">(dd/mm/yyyy) </span>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator26" runat="server" Display="Dynamic"
                    ErrorMessage="Please enter Run Date" ControlToValidate="txtrundate" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="rgtxtstatusdate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper Run Date Ex. 01/02/2006"
                    ControlToValidate="txtrundate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <asp:Label ID="Label1" runat="server" CssClass="normalTextSmallerBold" Text="Run Amt."></asp:Label><span
                    class="normalTextSmallerBold"><font color="red"><b></b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtrunamt" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><span
                    class="normalTextSmallerBold"> </span>
                <asp:RangeValidator ID="rvd" runat="server" ControlToValidate="txtrunamt" MinimumValue="1"
                    MaximumValue="99999999999999" Type="Currency" Display="Dynamic" CssClass="normalTextSmaller"
                    ErrorMessage="Please enter Proper run amount"></asp:RangeValidator>
            </td>
        </tr>
       
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Day of Week<font color="red"> <b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
            <asp:Label ID="LblDay" Text="" class="normalTextSmallerBold" runat="server"></asp:Label>
            <asp:HiddenField ID="HdDay"  runat="server" />
                <%--<asp:DropDownList onblur="getdrrunno" ID="ddlday" runat="server" CssClass="fr2">
                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                    <asp:ListItem Value="1">MON</asp:ListItem>
                    <asp:ListItem Value="2">TUE</asp:ListItem>
                    <asp:ListItem Value="3">WED</asp:ListItem>
                    <asp:ListItem Value="4">THR</asp:ListItem>
                    <asp:ListItem Value="5">FRI</asp:ListItem>
                    <asp:ListItem Value="6">SAT</asp:ListItem>
                    <asp:ListItem Value="7">SUN</asp:ListItem>
                </asp:DropDownList>--%>&nbsp;
                <%--<asp:RangeValidator ID="Rangevalidator2" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Day" ControlToValidate="ddlday"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>--%></td>
            
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Route No <font color="red"><b>*</b></font></span></td>
            <td valign="top" >
                <asp:DropDownList ID="ddlroute" runat="server" DataTextField="routeno" DataValueField="routeid"
                    CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/broute/editbranchroute.aspx?flg=3&amp;su=')">
                    <img alt="Add New Route" src="../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="Rangevalidator3" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Route" ControlToValidate="ddlroute"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator></td>
        </tr>
          <tr>
        <td valign="top" align="left" width="25%" id=rdidname runat="server" visible=false>
                <span class="normalTextSmallerBold">Is this dedicated Van route </span></td>
         <td valign="top" id=rdid runat="server" visible=false>
         <asp:RadioButtonList ID="RadioBtnlistdcv" runat="server" RepeatDirection="Horizontal" CssClass="normalTextSmaller"><asp:ListItem Text="Yes" Value="1"/> <asp:ListItem Text="No"  Value="2"/> </asp:RadioButtonList>
         </td>
        </tr>
         <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Shift <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlshift" onblur="getdrrunno" runat="server" DataTextField="shiftname"
                    AutoPostBack="True" DataValueField="shiftno" CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/shift/editshift.aspx?flg=3&amp;su=')">
                    <img alt="Add New Shift" src="../../images/new.gif" border="0"/></a>               
                    <asp:RangeValidator ID="RngShift" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Shift" ControlToValidate="ddlshift"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                    
                    </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Temp Run No<font color="red"> <b>*</b></font></span></td>
            <td valign="top" >
                <asp:TextBox ID="txtrunno" runat="server" CssClass="fr2" Enabled="False" MaxLength="50"></asp:TextBox><span
                    class="normalTextSmallerBold"><font color="red">Day No/Route No./Shift</font> </span>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Time Zone <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddltimezone" runat="server" DataTextField="timezone" DataValueField="timezoneid"
                    CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/general/timezone/edittimezone.aspx?flg=3&amp;su=')">
                    <img alt="Add New Timezone" src="../../images/new.gif" border="0"/></a>
                <asp:RangeValidator ID="Rangevalidator4" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Timezone" ControlToValidate="ddltimezone"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td  valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Start Date <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" >
                <asp:TextBox ID="txtstartdate" runat="server" CssClass="fr2" Enabled="false" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter Start Date" ControlToValidate="txtstartdate"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator
                        ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. 01/02/2005"
                        ControlToValidate="txtstartdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                       <asp:CompareValidator ID="CompareValidator2" Runat=server CssClass="normaltextsmallerbold" ControlToValidate ="txtstartdate" ControlToCompare="txtrundate" Type=string Operator=Equal ErrorMessage="Start date has to be same as Adhoc Run Date" Display=Dynamic></asp:CompareValidator>
                </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Start Time<font color="red"> <b>*</b></font> </span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtstarttime"   runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <asp:RequiredFieldValidator ID="starttimerefv" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter Start Time" ControlToValidate="txtstarttime"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="rxv" ControlToValidate="txtstarttime" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please Enter Proper Time" ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])"
                    runat="server"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td  valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Stop Date <font color="red"><b>*</b></font></span></td>
            <td valign="top" >
                <asp:TextBox ID="txtstopdate"  runat="server" CssClass="fr2"
                    MaxLength="50"></asp:TextBox> <asp:RequiredFieldValidator ID="Rvalidator3" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter Stop Date" ControlToValidate="txtstopdate"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator
                        ID="RegulValidator2" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper Date of Birth Ex. 01/02/2005"
                        ControlToValidate="txtstopdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Stop Time <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtstoptime" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter Start Time" ControlToValidate="txtstoptime"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="Regularexpressionvalidator1" ControlToValidate="txtstoptime"
                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Enter Proper Time"
                    ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])" runat="server"></asp:RegularExpressionValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Escalation Group <font color="red"><b></b></font>
                </span>
            </td>
            <td valign="top" >
                <asp:DropDownList ID="ddlescalationgroup" runat="server" DataTextField="escalationno"
                    DataValueField="escalationid" CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/bescalationgrp/editescalationgroup.aspx?flg=3&amp;su=')">
                    <img alt="Add New Escalation Group" src="../../images/new.gif" border="0"></a>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Vehicle <font color="red"><b></b></font></span>
            </td>
             <td valign="top" bgcolor="#eeeeee">
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="25%">
                            <asp:DropDownList ID="ddlvehiclebranch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                              <div style="float:left;padding-top:0px">
                              <div style="float:left">
                               <ig:WebDropDown ID="ddlvehicle" runat="server" Width="150px" ValueField="branchvehicleid"
                                            TextField="vehicleno" AutoFilterQueryType="Contains" EnableAutoFiltering="Client"
                                            AutoPostBackFlags-SelectionChanged="On" AutoPostBackFlags-ValueChanged="Off"   AutoSelectOnMatch="false">
                                            <AutoPostBackFlags SelectionChanged="On"></AutoPostBackFlags>
                                            <DropDownItemBinding TextField="vehicleno" ValueField="branchvehicleid">
                                            </DropDownItemBinding>
                                        </ig:WebDropDown>
                                </div>
   
                                <div style="float:left">&nbsp;&nbsp;<a href="../../vehicle/hiredvehicle.aspx?flg=1&pagename=Adhocrun">
                                <img alt="Add New vehicle" src="../../images/new.gif" border="0"/></a>
                                <asp:HiddenField ID="hdnselectedvehicleid" runat="server" />
                                </div>
                                <div style="float:left;margin-left:5px">
                                 <asp:Label ID="lblvehicletype" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
                                </div>
                                 <div style="float:left;">
                                 <asp:HiddenField ID="hdnvehicletypeid" runat="server"  />    
                                 </div>
                                 <div style="float:left; width:10px">
                                 </div>
                                 <div style="float:right;margin-left:10px" >
                                  <asp:Label ID="lblvendor" CssClass="normalTextSmallerBold" runat="server"></asp:Label>        
                                 </div>
                                 <div style="float:left;">
                                  <asp:HiddenField runat="server" ID="hdnvendor" />
                                 </div>
                                      
                          
                             </div>
                                
                                  
                        
                        </td>
                    </tr>
                </table>
            </td>
           
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">KM Out <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" align="left" width="75%">
                <asp:TextBox ID="txtkmout" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <input id="txtkmout1" runat="server" type="hidden" />
                <asp:RequiredFieldValidator Enabled="true" ID="rfvkmout" runat="server" Display="Dynamic"
                    ControlToValidate="txtkmout" ErrorMessage="Please enter km out." CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                <asp:RangeValidator ID="rvtxtkmout" runat="server" CssClass="normalTextSmaller" Type="Integer"
                    MinimumValue="1" MaximumValue="999999" ErrorMessage="Please Enter Proper Km Out"
                    Display="Dynamic" ControlToValidate="txtkmout"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Atm Officer 1 <font color="red"><b>*</b></font></span></td>

                <td style="height: 20px" valign="top" >
                <asp:Label ID="Label2" Visible="false" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="25%">
                            <asp:DropDownList ID="ddlatmo1branch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                            <asp:DropDownList ID="DDatmoff1" Width="150px" runat="server" CssClass="fr2" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="True">
                            </asp:DropDownList>
                             <asp:RangeValidator ID="Rangevalidator7" runat="server" CssClass="normalTextSmaller"
                              Display="Dynamic" ErrorMessage="Please select Atm Officer 1" ControlToValidate="DDatmoff1"
                              Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                        </td>
                    </tr>
                </table>
                
         
            </td>
           
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Atm Officer 2 <font color="red"><b></b></font></span>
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
                            <asp:DropDownList ID="DDatmoff2" runat="server" CssClass="fr2" Width="150px" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="True">
                            </asp:DropDownList>
                             <asp:CompareValidator EnableClientScript="true" CssClass="normalTextSmaller" runat="server" Type="Integer" Operator="NotEqual"
                                 ID="cvatmoff"   ControlToValidate="DDatmoff2" ControlToCompare="DDatmoff1"
                               Display="Dynamic" ErrorMessage="Atm Officer1 & Atm Officer2 cannot be same.">
                </asp:CompareValidator>
                        </td>
                    </tr>
                </table>
            <%--    <asp:CompareValidator EnableClientScript="true" CssClass="normalTextSmaller" runat="server" Type="Integer" Operator="NotEqual"
                    ID="cvatmoff"   ControlToValidate="DDatmoff2" ControlToCompare="DDatmoff1"
                    Display="Dynamic" ErrorMessage="Atm Officer1 & Atm Officer2 cannot be same.">
                </asp:CompareValidator>--%>
            </td>
            <%--<td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlatmoff2" runat="server" DataTextField="fname" DataValueField="employeeid"
                    CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')">
                    <img alt="Add New Atm Officer" src="../../images/new.gif" border="0"></a>
                     <asp:CompareValidator ID="CompareValidator1" Runat=server CssClass="normaltextsmallerbold" ControlToValidate = "ddlatmoff2" ControlToCompare="ddlatmoff1" Type=Integer  Operator=NotEqual ErrorMessage="ATM Officer can't be Same" Display=Dynamic></asp:CompareValidator>
            </td>--%>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Driver <font color="red"><b></b></font></span>
            </td>
            <td style="height: 15px" valign="top" >
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="25%">
                            <asp:DropDownList ID="ddldriverbranch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                            <asp:DropDownList ID="ddldriver" runat="server" CssClass="fr2" Width="150px" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="True">
                            </asp:DropDownList>
                            &nbsp; <a href="../../management/branch/bemp/editbranchemployees.aspx?flg=1">
                                <img alt="Add New Driver" src="../../images/new.gif" border="0">
                            </a>
                      <%--      <asp:RangeValidator ID="rgvdriver" runat="server" CssClass="normalTextSmaller" Type="Integer"
                                MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select Driver" Display="Dynamic"
                                ControlToValidate="ddldriver"></asp:RangeValidator>--%>
                        </td>
                    </tr>
                </table>
            </td>
           <%-- <td valign="top" >
                <asp:DropDownList ID="ddldriver" runat="server" DataTextField="fname" DataValueField="employeeid"
                    CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')">
                    <img alt="Add New Driver" src="../../images/new.gif" border="0"></a>
            </td>--%>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Gunman 1 <font color="red"><b></b></font></span>
            </td>
            <td style="height: 20px" valign="top" bgcolor="#eeeeee">
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="25%">
                            <asp:DropDownList ID="ddlgunman1branch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                            <asp:DropDownList ID="ddlgunman1" runat="server" Width="150px" CssClass="fr2" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="True">
                            </asp:DropDownList>
                            &nbsp; <a href="../../management/branch/bemp/editbranchemployees.aspx?flg=1">
                                <img alt="Add New Gunman" src="../../images/new.gif" border="0">
                            </a>
                       <%--     <asp:RangeValidator ID="reggunman" runat="server" CssClass="normalTextSmaller" Type="Integer"
                                MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select Gunman1" Display="Dynamic"
                                ControlToValidate="ddlgunman1"></asp:RangeValidator>--%>
                        </td>
                    </tr>
                </table>
            </td>
            <%--<td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlgunman1" runat="server" DataTextField="fname" DataValueField="employeeid"
                    CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')">
                    <img alt="Add New Gunman" src="../../images/new.gif" border="0"></a>
            </td>--%>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Gunman 2 <font color="red"><b></b></font></span>
            </td>
             <td style="height: 20px" valign="top" >
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="25%">
                            <asp:DropDownList ID="ddlgunman2branch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                            <asp:DropDownList ID="ddlgunman2" runat="server" Width="150px" CssClass="fr2" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="True">
                            </asp:DropDownList>
                            &nbsp; <a href="../../management/branch/bemp/editbranchemployees.aspx?flg=1">
                                <img alt="Add New Gunman" src="../../images/new.gif" border="0">
                            </a>
                          <%--  <asp:CompareValidator ID="cvgunman2" runat="server" ControlToValidate="ddlgunman2"
                                ControlToCompare="ddlgunman1" CssClass="normalTextSmaller" Type="Integer" Operator="NotEqual"
                                ErrorMessage="Gunman1 & Gunman2 can't be Same" Display="Dynamic" SetFocusOnError="true">
                            </asp:CompareValidator>--%>
                        </td>
                    </tr>
                </table>
            </td>
           <%-- <td valign="top" >
                <asp:DropDownList ID="ddlgunman2" runat="server" DataTextField="fname" DataValueField="employeeid"
                    CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')">
                    <img alt="Add New Gunman" src="../../images/new.gif" border="0"></a>
            </td>--%>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2" MaxLength="250" TextMode="MultiLine"
                    Rows="4" Width="320"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" Enabled="False" MaxLength="40"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" Enabled="False" MaxLength="40"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    EnableClientScript="True" DisplayMode="BulletList" HeaderText="We have found following Errors"
                    ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Visible="False"
                        Text="Please select Vendor Name"></asp:Label></font></td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Visible="False"
                        Text="Please select Product Name"></asp:Label></font></td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                        </td>
                        <td valign="top" align="left" width="10%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server" onclick ="return validate();">
                        </td>
                        <td valign="top" align="left" width="15%">
                            <input id="lbSave" accesskey="e" type="submit" value="Submit &amp; Exit" name="lbSave"  onclick ="return validate();"
                                runat="server">
                        </td>
                        <td valign="top" align="left" width="10%">
                            <input id="btnclose" accesskey="c" type="button" onclick="cancelme('../../default.aspx')"
                                value="Cancel" runat="server">
                        </td>
                        <td width="40%">
                        </td>
                    </tr>
                </table>
                </TD></TR>
    <tr>
        <td class="normalTextSmaller" align="center" colspan="2">
            <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
    </tr>
    <tr>
        <td valign="top" colspan="2">
            <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
        </td>        
    </tr>
    <tr>
        <td>
        <span class="normalTextSmaller"><font color="red"><b>*</b></font> Submit: <b>ALT+S ;</b></span>&nbsp;
        <span class="normalTextsmaller">Submit And Exit: <b>ALT+E</b></span>&nbsp;        
        </td>
    </tr>
    <tr>
        <td>
        <span class="normalTextSmaller"><font color="red"><b>*</b></font> Cancel: <b>ALT+C ;</b></span>&nbsp;                
        </td>
    </tr>
    </TABLE>   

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
                
                <tr align="left">
                    <td align="left">
                        <asp:Label ID="lblerrormessge" runat="server" ForeColor="red" Font-Bold="true"></asp:Label>
                    </td>
                </tr>

                <tr align="center">

                    <td align="center">
                        <asp:Button runat="server" ID="Button1" Text="Close"
                            CausesValidation="false" />

                    </td>
                </tr>
            </table>



        </asp:Panel>

    </div>
</asp:Content>
