<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.edithr" CodeFile="edithr.aspx.vb" MasterPageFile="~/MPBASSMain.master"%>

<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<asp:Content ContentPlaceHolderID=CPH1 runat=server ID="c1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Daily Run<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Historical Adhoc Run Creation</font> </asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" runat="server" ID="Content1">
    <script language=javascript>

///////////////////////////////////////////////////////////////////
function getrunstartdate()
	{
        //		var run 
        //		var md =  new Date()
        //		var vno = document.all("ddlshift");
        //		var shiftno = vno.options[vno.selectedIndex].value;
        //		run = document.getElementById("txtrunno");
        //		run.value = document.all.ddlday.value + '/' +  document.all.ddlroute.value  + '/' + addzero(shiftno) ;
                    
	}	
///////////////////////////////////////////////////////////////////
function GetDateValidationSmaller(objName,aMsg)
{       
		var myDate = new Date();
		//myDate.setDate(myDate.getdate() -1);		
		//alert("hi");
		//var currdate = myDate.getDate();
		//alert(currdate);
		var mytxtDate=new Date()		
		//alert(mytxtdate); //System date Object	
		var aDate=myDate.getDate()+"/"+ (myDate.getMonth()+1) +"/"+ myDate.getFullYear()
		//alert(aDate)		
		var txtDate=eval("document.all.ctl00_CPH2_"+objName+".value")  				//Form textbox Value Date
		var txtValue=txtDate.split('/')											
		mytxtDate.setFullYear(txtValue[2],(txtValue[1]-1),txtValue[0])		//Defing date to setFullYear function 
		//alert(myDate + ">" + mytxtDate)
			if (myDate < mytxtDate)
			{
				alert(aMsg + "Date should be Less Then current date");
				eval("document.all.ctl00_CPH2_"+objName+".focus();");
				return false;
			}				
		return true;
}
	
///////////////////////////////////////////////////////////////////
function GetHistoicalRunDate()
{
    var mytxtDate=new Date() 
    var txtDate=document.getElementById('<%=txtrundate.ClientID%>').value  
	var txtValue=txtDate.split('/')											
	mytxtDate.setFullYear(txtValue[2],(txtValue[1]-1),txtValue[0])
	//alert(mytxtDate);
	
	var mytxtDate1=new Date() 
    var txtDate1=document.getElementById('<%=txtrundate1.ClientID%>').value  
	var txtValue1=txtDate1.split('/')											
	mytxtDate1.setFullYear(txtValue1[2],(txtValue1[1]-1),txtValue1[0])
	//alert(mytxtDate1);
	
    //var txtrundateDate=eval("ctl00_CPH2_txtrundate").value;
    //alert(txtrundateDate);
    var txtstartdateDate=document.getElementById('<%=txtstartdate.ClientID%>')
    //alert(txtstartdateDate.value);
    txtstartdateDate.value = txtDate;    
    //alert(txtstartdateDate);    
   // var rundate=document.getElementById('<%=txtrundate.ClientID%>');    
  //  var rundate1=document.getElementById('<%=txtrundate1.ClientID%>');    
 //   alert(rundate1.value);

    if (Date.parse(mytxtDate) > Date.parse(mytxtDate1))
    
          {     var rundate=document.getElementById('<%=txtrundate.ClientID%>')
                alert("Historical Adhoc Date can not be greater then or equal to current date");    
                rundate.focus();
                return false;
          }    
          {     
                //var ddlshiftval  = ddlshift.options[ddlshift.selectedIndex].value;
                //var dw = mytxtDate.getDay()
                //ddlshift.selectedIndex = dw;
                myDays=
                ["Sunday","Monday","Tuesday","Wednesday","Thursday","Friday","Saturday"]
                var LblDay=document.getElementById('<%=LblDay.ClientID%>') 
                var HdField=document.getElementById('<%=HdDay.ClientID%>') 
                //myDate=new Date(eval('"'+mytxtDate.value+'"'))
                HdField.value = mytxtDate.getDay()
                LblDay.innerText= myDays[HdField.value]                
          }
}
///////////////////////////////////////////////////////////////////
function KmValidation (ObjGtKm,ObjSmKm,Message)
{   var km1 = ObjGtKm;
    var km2 = ObjSmKm;
    
    if (parseInt(km1) < parseInt(km2))
        {  alert(Message);                        				        	            
           return false;
		}        
}
///////////////////////////////////////////////////////////////////
 function DateValidate(ObjFirstDt,ObjFirstTm,ObjSecDt,ObjSecTm,Message)
    {   var sysDate=new Date()	  
		//var objDate=ObjFirstDt.value;					
		//var objtime=ObjFirstTm.value;						
		var objDate=ObjFirstDt;					
		var objtime=ObjFirstTm;						
		var objsDate=objDate.split('/');
		var objsTime=objtime.split(':');
		var objmyDate=new Date(objsDate[2],(objsDate[1]-1),objsDate[0])			
		objmyDate.setHours(objsTime[0],objsTime[1]);
		//var txtDate=ObjSecDt.value;
		//var txttime=ObjSecTm.value;
		var txtDate=ObjSecDt;
		var txttime=ObjSecTm;
		var sDate=txtDate.split('/');
		var sTime=txttime.split(':');
		var myDate=new Date(sDate[2],(sDate[1]-1),sDate[0])			
		myDate.setHours(sTime[0],sTime[1]);
		//alert(myDate)
		//alert(objmyDate)
		if (myDate < objmyDate)
		{   alert(Message)
		    return false;
		}
		else
		{ return true;	}						
    }
///////////////////////////////////////////////////////////////////    
function StopDateValidation()
{   var stopdate = document.getElementById('<%=TxtStopDate.ClientID%>').value;
    var stoptime = document.getElementById('<%=TxtStopTime.ClientID%>').value;
    var stopdatelb = document.getElementById('<%=LblStopDate.ClientID%>').innerText;
    var stoptimelb = document.getElementById('<%=LblStopTime.ClientID%>').innerText;   
       
    if (stopdatelb != "01/01/1900" && stoptimelb != "00:00")
    {  if(DateValidate(stopdate,stoptime,stopdatelb,stoptimelb,'Route Stop date time is to be less than or equal to ' + stopdatelb + ' ' + stoptimelb ) == false)
       { return false;}                
    }          
}
///////////////////////////////////////////////////////////////////    
function StartDateValidation()
{   var stdate = document.getElementById('<%=TxtStartdate.ClientID%>').value;
    var sttime = document.getElementById('<%=TxtStartTime.ClientID%>').value; 
    var stdatelb = document.getElementById('<%=LblStartDate.ClientID%>').innerText;
    var sttimelb = document.getElementById('<%=LblStartTime.ClientID%>').innerText;   
       
    if (stdatelb != "01/01/1900" && sttimelb != "00:00")
    {      if(DateValidate(stdatelb,sttimelb,stdate,sttime,'Route Start date time is to be greater than or equal to ' + stdatelb + ' ' + sttimelb ) == false)
            {return false;}                
    }          
}    
///////////////////////////////////////////////////////////////////
function ValidKm()
{  
    var kmin = document.getElementById('<%=TxtKmIn.ClientID%>').value;
    var kmout = document.getElementById('<%=TxtKmOut.ClientID%>').value;      
    
    if (parseInt(kmin) < parseInt(kmout))
        {  alert( "KM In Should be Greater then or Equal to "+ kmout );                        				        	            
           return false;
		}    
}
///////////////////////////////////////////////////////////////////
function ValidKmIn()
{   var KmIn= document.getElementById('<%=TxtKmIn.ClientID%>').value;    
    var KmInlb= document.getElementById('<%=LblKmIn.ClientID%>').innerText;    
    var vehicletype = document.getElementById('<%=vehicletype.ClientID%>').value;  
    if (vehicletype != "Public Transport")
    {
       if ((KmInlb != "") && (parseInt(KmInlb) >  0))
        {
          { if(KmValidation(KmInlb,KmIn,'Km In should be less then ' + KmInlb) == false)
            { return false;}                
          }          
        }
    }    
}
///////////////////////////////////////////////////////////////////
function ValidKmOut()
{   
    var KmOut= document.getElementById('<%=TxtKmOut.ClientID%>').value;    
    var KmOutlb= document.getElementById('<%=LblKmOut.ClientID%>').innerText;  
    var vehicletype = document.getElementById('<%=vehicletype.ClientID%>').value;  
    if (vehicletype == "Security - Van")
    {
        //alert(vehicletype);
        if ((KmOutlb != "") && (parseInt(KmOutlb) >  0))
        {
           { if(KmValidation(KmOut,KmOutlb,'Km Out should be Greater then ' + KmOutlb) == false)
               { return false;}                
           }          
        }
    }
}
///////////////////////////////////////////////////////////////////
function GunManValidation()
{
    var txtrunamt = document.getElementById('<%=txtrunamt.ClientID%>').value;
    var ddlgunman1 = document.getElementById('<%=ddlgunman1.ClientID%>').value;
    //alert(ddlgunman1);
    //alert(txtrunamt);    
    if (txtrunamt >= 1000000)
    {   
        if (ddlgunman1 < 1 )
            {   
                alert("Select Gunman1 as Run Amount is greater then 10,00,000.00")
                return false;
            }        
    }    
}
///////////////////////////////////////////////////////////////////

function validate(){

if (GunManValidation() == false)
 {    return false; }
 
if (ValidKmOut() == false)
 {    return false; }
 
 if (ValidKmIn() == false)
 {    return false; }
 
if (StartDateValidation() == false)
 {    return false; }
 
 if (StopDateValidation() == false)
 {    return false; }
  
if (ValidKm() == false)
 {    return false; }

	
var rundate=document.getElementById('<%=txtrundate.ClientID%>');
var startdate=document.getElementById('<%=txtstartdate.ClientID%>');
var starttime=document.getElementById('<%=txtstarttime.ClientID%>');
var stopdate=document.getElementById('<%=txtstopdate.ClientID%>');
var stoptime=document.getElementById('<%=txtstoptime.ClientID%>');

var mytxtDate=new Date();
var txtDate=rundate.value;
var txtValue=txtDate.split('/');											
mytxtDate.setFullYear(txtValue[2],(txtValue[1]-1),txtValue[0]);	
var txt=mytxtDate.getDay();

//if(txt==0){
//    if(ddlday!=7){
//    alert("Day of Week not matching With Rundate");
//    return false;
//             }
//       }
//else if(txt!=ddlday){
//alert("Day of Week not matching With Rundate");
//return false;
//}

  if (DateTimeValidation(startdate,starttime,stopdate,stoptime,"Start","Stop" ) == false)
			{					
			return false ;
			}
			
	if (Page_ClientValidate() == true){				
			return true;
		}else{
			return false;
		} 
	return true;		
}
///////////////////////////////////////////////////////////////////
</script>
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Run Type <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="DdlRunType" runat="server"  Enabled="false" DataTextField="runtype" AutoPostBack="False"
                    DataValueField="runtypeid" CssClass="fr2">
                </asp:DropDownList>
                                
                &nbsp; <%--<a href="javascript:GetUrl('../../management/branch/branch/editbranch.aspx?flg=3&amp;su=')">
                    <img alt="Add New Branch" src="../../images/new.gif" border="0"></a>--%>
                <asp:RangeValidator ID="RangeValidator8" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Run Type " ControlToValidate="DdlRunType"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator></td>
        </tr>
        
          <tr>
            <td valign="top" align="left" width="25%">
                <asp:Label ID="lblstatusdate" runat="server" CssClass="normalTextSmallerBold" Text="Run Date"></asp:Label><span
                    class="normalTextSmallerBold"><font color="red"><b>*</b></font></span>
            </td>
            <td valign="top"  bgcolor="#eeeeee">
                <asp:TextBox ID="txtrundate" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <asp:HiddenField ID ="txtrundate1" runat="server" />
                <span class="normalTextSmallerBold">(dd/mm/yyyy) </span>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator26" runat="server" Display="Dynamic"
                    ErrorMessage="Please enter Run Date" ControlToValidate="txtrundate" CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="rgtxtstatusdate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper Run Date Ex. 01/02/2006"
                    ControlToValidate="txtrundate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlbranch" runat="server" DataTextField="branchname" AutoPostBack="True"
                    DataValueField="branchid" CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/branch/editbranch.aspx?flg=3&amp;su=')">
                    <img alt="Add New Branch" src="../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="Rngddlbranch" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select branch " ControlToValidate="ddlbranch"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator></td>
        </tr>
        
      
        <tr>
            <td valign="top" align="left" width="25%">
                <asp:Label ID="Label1" runat="server" CssClass="normalTextSmallerBold" Text="Liability Amt."></asp:Label><span
                    class="normalTextSmallerBold"><font color="red"><b></b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtrunamt"  Text = "0"  MaxLength="10" runat="server" CssClass="fr2" ></asp:TextBox><span
                    class="normalTextSmallerBold"> </span>
                <asp:RangeValidator ID="rvd" runat="server" ControlToValidate="txtrunamt" MinimumValue="0"
                    MaximumValue="999999999" Type="Integer" Display="Dynamic" CssClass="normalTextSmaller"
                    ErrorMessage="Please enter Proper run amount"></asp:RangeValidator>
                <asp:RequiredFieldValidator Enabled="true" ID="Reqvalid" runat="server" Display="Dynamic" ControlToValidate="txtrunamt" 
                ErrorMessage="Please enter Run Amount." Cssclass="normalTextSmaller"></asp:RequiredFieldValidator>
            </td>
        </tr>
       
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Day of Week<font color="red"> <b>*</b></font></span></td>
            <td valign="top" >
            <asp:Label ID="LblDay" Text="" class="normalTextSmallerBold" runat="server"></asp:Label>
            <%--<asp:DropDownList ID="ddlday"  Visible="false" runat="server" Enabled="false">
            <asp:ListItem Value=7 Text="SUN"></asp:ListItem>
            <asp:ListItem Value=1 Text="MON"></asp:ListItem>
            <asp:ListItem Value=2 Text="TUE"></asp:ListItem>
            <asp:ListItem Value=3 Text="WED"></asp:ListItem>
            <asp:ListItem Value=4 Text="THR"></asp:ListItem>
            <asp:ListItem Value=5 Text="FRI"></asp:ListItem>
            <asp:ListItem Value=6 Text="SAT"></asp:ListItem>
            </asp:DropDownList>--%>            
            <asp:HiddenField ID="HdDay"  runat="server" />
                               
                 <%--<asp:DropDownList ID="ddlday" runat="server" CssClass="fr2">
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
            <td valign="top" bgcolor="#eeeeee">
                <%--<asp:DropDownList ID="ddlroute" runat="server" AutoPostBack="true" DataTextField="routeno" DataValueField="routeid"
                    CssClass="fr2">
                </asp:DropDownList>--%>
                <%--<asp:DropDownList ID="ddlroute" runat="server" AutoPostBack="true" DataTextField="routeno" DataValueField="routeid"
                    CssClass="fr2">
                </asp:DropDownList>--%>
                <asp:DropDownList ID="ddlroute" runat="server" AutoPostBack="true" DataTextField="routeno" DataValueField="routeid"
                    CssClass="fr2">
                </asp:DropDownList>
                
                &nbsp; <a href="javascript:GetUrl('../../management/branch/broute/editbranchroute.aspx?flg=3&amp;su=')">
                    <img alt="Add New Route" src="../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="Rangevalidator3" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Route" ControlToValidate="ddlroute"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                    </td>
                    
        </tr>
         <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Shift <font color="red"><b>*</b></font></span></td>
            <td valign="top" >
                <asp:DropDownList ID="ddlshift" onblur="getdrrunno" runat="server" DataTextField="shiftname"
                    AutoPostBack="True" DataValueField="shiftno" CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/shift/editshift.aspx?flg=3&amp;su=')">
                    <img alt="Add New Shift" src="../../images/new.gif" border="0"></a>
                    <asp:RangeValidator ID="RngValidatorShift" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Shift" ControlToValidate="ddlshift"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                    <asp:RequiredFieldValidator Enabled="true" ID="ReqShift" runat="server" Display="Dynamic" ControlToValidate="ddlshift" 
                ErrorMessage="Please select Shift." Cssclass="normalTextSmaller"></asp:RequiredFieldValidator>
                <%--<asp:RangeValidator ID="Rangevalidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Shift " ControlToValidate="ddlshift"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>--%></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Run No<font color="red"> <b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtrunno" runat="server" CssClass="fr2" Enabled="False" MaxLength="50"></asp:TextBox><span
                    class="normalTextSmallerBold"><font color="red">Day No/Route No./Shift</font> </span>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Time Zone <font color="red"><b>*</b></font></span></td>
            <td valign="top" >
                <asp:DropDownList ID="ddltimezone" runat="server" DataTextField="timezone" DataValueField="timezoneid"
                    CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/general/timezone/edittimezone.aspx?flg=3&amp;su=')">
                    <img alt="Add New Timezone" src="../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="Rangevalidator4" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Timezone" ControlToValidate="ddltimezone"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator></td>
        </tr>
        
         <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Vehicle <font color="red"><b>*</b></font></span>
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
                         <div style="float:left;padding-top:0px" >
                                     <div style="float:left">                           
                                     <ig:WebDropDown ID="ddlvehicle" runat="server" Width="150px" ValueField="branchvehicleid"
                                                    TextField="vehicleno" AutoFilterQueryType="Contains" EnableAutoFiltering="Client"
                                                    AutoPostBackFlags-SelectionChanged="On" AutoPostBackFlags-ValueChanged="Off"   AutoSelectOnMatch="false">
                                                    <AutoPostBackFlags SelectionChanged="On"></AutoPostBackFlags>
                                                    <DropDownItemBinding TextField="vehicleno" ValueField="branchvehicleid">
                                                    </DropDownItemBinding>
                                                </ig:WebDropDown>
                                          </div>
                                         <div style="float:left">
                                        &nbsp;&nbsp;<a href="../../vehicle/hiredvehicle.aspx?flg=1&pagename=Adhochisrun">
                                             <img alt="Add New vehicle" src="../../images/new.gif" border="0"/>
                                             </a>
                                             </div>
                                             <div style="float:left;margin-left:5px">
                                             <asp:Label ID="lblvehicletype" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
                                             </div>
                                          <div style="float:left">
                                           <asp:HiddenField ID="vehicletype" runat="server"  />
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
                   <%--         <asp:DropDownList ID="ddlvehicle" Width="150px" CausesValidation="false" runat="server" CssClass="fr2"
                                DataTextField="vehicleno" DataValueField="branchvehicleid" AutoPostBack="true">
                            </asp:DropDownList>
                            &nbsp; <a href="javascript:GetUrl('../../management/branch/vehicle/editvehicle.aspx?flg=3&amp;su=')">
                                <img alt="Add New vehicle" src="../../images/new.gif" border="0"></a> &nbsp;&nbsp;&nbsp;
                            <asp:Label ID="lblvehicletype" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
                            <asp:HiddenField id="vehicletype" runat="server" />
                            <asp:RangeValidator ID="reqvehicle" runat="server" CssClass="normalTextSmaller" Type="Integer"
                                MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select vehicle" Display="Dynamic"
                                ControlToValidate="ddlvehicle"></asp:RangeValidator>--%>
                        </td>
                    </tr>
                </table>
            </td>
         <%--   <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlvehicle"  AutoPostBack="true" runat="server" DataTextField="vehicleno" DataValueField="branchvehicleid"
                    CssClass="fr2">                    
                </asp:DropDownList>&nbsp; 
                <a href="javascript:GetUrl('../../management/branch/vehicle/editvehicle.aspx?flg=3&amp;su=')">
                 <img alt="Add New Escalation Group" src="../../images/new.gif" border="0"></a>            
                 <asp:Label ID="lblvehicletype" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
                 <asp:HiddenField id="vehicletype" runat="server" />
                 <asp:RangeValidator ID="Rangevalidator2" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Vehicle" ControlToValidate="ddlvehicle"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                 </td>  --%>     
            
            
        </tr>
        <tr>
            <td  valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Start Date <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" >
                <asp:TextBox ID="txtstartdate" runat="server" CssClass="fr2" 
                    MaxLength="50"  Enabled="false"></asp:TextBox>
                    <asp:Label ID="LblLabelStartDate" runat="server" text="Last Run Start Date :" CssClass= "normalTextSmallerBold"></asp:Label>
                    <asp:Label ID="LblStartDate" runat="server" text="" Font-Size="Smaller" ></asp:Label>
                    <asp:Label ID="Label2" runat="server" text=" Run No :" CssClass= "normalTextSmallerBold"></asp:Label>
                    <asp:Label ID="LblStRunNo" runat="server" text="" Font-Size="Smaller" ></asp:Label>
                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter Start Date" ControlToValidate="txtstartdate"></asp:RequiredFieldValidator>--%>
                    <%--<asp:RegularExpressionValidator
                        ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. 01/02/2005"
                        ControlToValidate="txtstartdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>--%>
                       <%--<asp:CompareValidator ID="CompareValidator2" Runat=server CssClass="normaltextsmallerbold" ControlToValidate ="txtstartdate" ControlToCompare="txtrundate" Type=string Operator=Equal ErrorMessage="Start date has to be same as Adhoc Run Date" Display=Dynamic></asp:CompareValidator>--%>
                </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Start Time<font color="red"> <b>*</b></font> </span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="TxtStartTime"   runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <asp:Label ID="LblLabelStartTime" runat="server" text="Last Run End Time :" CssClass= "normalTextSmallerBold"></asp:Label>
                <asp:Label ID="LblStartTime" runat="server" text="" Font-Size="Smaller"></asp:Label>
                    
                <asp:RequiredFieldValidator ID="starttimerefv" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter Start Time" ControlToValidate="txtstarttime"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="rxv" ControlToValidate="txtstarttime" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please Enter Proper Time" ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])"
                    runat="server"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td  valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">KM Out <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" >
                <asp:TextBox ID="TxtKmOut" Text="0" runat="server" CssClass="fr2" MaxLength="50" ></asp:TextBox>
                <asp:Label ID="LblLabelKmOut" runat="server" text="Last Run KM :" CssClass= "normalTextSmallerBold"></asp:Label>
                <asp:Label ID="LblKmOut" runat="server" text="" Font-Size="Smaller" ></asp:Label>
                <asp:RangeValidator ID="rvtxtkmout" runat="server" Cssclass="normalTextSmaller"
                    Type="Integer" MinimumValue="0" MaximumValue="999999999" ErrorMessage="Please Enter Proper Km Out"
                    Display="Dynamic" ControlToValidate="TxtKmOut"></asp:RangeValidator>                    
                    <asp:RequiredFieldValidator Enabled="true" ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ControlToValidate="TxtKmOut" ErrorMessage="Please enter Km Out." Cssclass="normalTextSmaller"></asp:RequiredFieldValidator>
                </td>
        </tr>
        <tr>
            <td  valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Stop Date <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="TxtStopDate"  runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox> 
                <asp:Label ID="LblLabelStopDate" runat="server" text="Next Run Start Date :" CssClass= "normalTextSmallerBold"></asp:Label>
                <asp:Label ID="LblStopDate" runat="server" text="" Font-Size="Smaller" ></asp:Label>
                <asp:Label ID="Label3" runat="server" text=" Run No :" CssClass= "normalTextSmallerBold"></asp:Label>
                <asp:Label ID="LblNtRunNo" runat="server" text="" Font-Size="Smaller" ></asp:Label>
                
                    <asp:RequiredFieldValidator ID="Rvalidator3" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter Stop Date" ControlToValidate="txtstopdate"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator
                        ID="RegulValidator2" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper Date Ex. 01/02/2005"
                        ControlToValidate="txtstopdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Stop Time <font color="red"><b>*</b></font></span></td>                
            <td valign="top" >
                <asp:TextBox ID="TxtStopTime" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <asp:Label ID="LblLabelStopTime" runat="server" text="Next Run Out Time :" CssClass= "normalTextSmallerBold"></asp:Label>
                <asp:Label ID="LblStopTime" runat="server" text="" Font-Size="Smaller" ></asp:Label>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter Start Time" ControlToValidate="txtstoptime"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="Regularexpressionvalidator1" ControlToValidate="txtstoptime"
                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Enter Proper Time"
                    ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])" runat="server"></asp:RegularExpressionValidator></td>
        </tr>
        <tr>
            <td  valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">KM In <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="TxtKmIn" Text="0" runat="server" CssClass="fr2" MaxLength="50"  ></asp:TextBox>
                <asp:Label ID="LblLabelKmIn" runat="server" text="Next Run KM :" CssClass= "normalTextSmallerBold"></asp:Label>
                <asp:Label ID="LblKmIn" runat="server" text="" Font-Size="Smaller" ></asp:Label> 
                 <asp:RangeValidator ID="RangeValidator9" runat="server" Cssclass="normalTextSmaller"
                    Type="Integer" MinimumValue="0" MaximumValue="999999999" ErrorMessage="Please Enter Proper Km In"
                    Display="Dynamic" ControlToValidate="TxtKmIn"></asp:RangeValidator> 
                    <asp:RequiredFieldValidator Enabled="true" ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ControlToValidate="TxtKmIn" ErrorMessage="Please enter Km In." Cssclass="normalTextSmaller"></asp:RequiredFieldValidator>
                </td>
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
                <span class="normalTextSmallerBold">Atm Officer 1 <font color="red"><b>*</b></font></span></td>
                <td style="height: 20px" valign="top" >
                <asp:Label ID="Label5" Visible="false" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="25%">
                            <asp:DropDownList ID="ddlatmo1branch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                            <asp:DropDownList ID="DDatmoff1" Width="150px" runat="server" CssClass="fr2" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="false">
                            </asp:DropDownList>
                             <asp:RangeValidator ID="Rangevalidator7" runat="server" CssClass="normalTextSmaller"
                              Display="Dynamic" ErrorMessage="Please select Atm Officer 1" ControlToValidate="DDatmoff1"
                              Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                        </td>
                    </tr>
                </table>
                
         
            </td>
           <%-- <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlatmoff1" runat="server" DataTextField="fname" DataValueField="employeeid"
                    CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')">
                    <img alt="Add New Atm Officer" src="../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="Rangevalidator7" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Atm Officer 1" ControlToValidate="ddlatmoff1"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator></td>--%>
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
                                DataValueField="employeeid" AutoPostBack="false">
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
       <%--     <td valign="top" >
                <asp:DropDownList ID="ddlatmoff2" runat="server" DataTextField="fname" DataValueField="employeeid"
                    CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')">
                    <img alt="Add New Atm Officer" src="../../images/new.gif" border="0"></a>
                     <asp:CompareValidator ID="CompareValidator1" Runat=server CssClass="normalTextSmaller" ControlToValidate = "ddlatmoff2" ControlToCompare="ddlatmoff1" Type=Integer  Operator=NotEqual ErrorMessage="ATM Officer can't be Same" Display=Dynamic></asp:CompareValidator>
            </td>--%>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Driver 
                <asp:Label ID="LblDriverStar"  Text= "*"  ForeColor=red  runat="server"></asp:Label> 
                </span>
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
                                DataValueField="employeeid">
                            </asp:DropDownList>
                            &nbsp; <a href="../../management/branch/bemp/editbranchemployees.aspx?flg=1">
                                <img alt="Add New Driver" src="../../images/new.gif" border="0">
                            </a>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:RangeValidator ID="rgvdriver" runat="server" CssClass="normalTextSmaller" Type="Integer"
                                MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select Driver" Display="Dynamic"
                                ControlToValidate="ddldriver"></asp:RangeValidator>
                        </td>
                    </tr>
                </table>
            </td>
         <%--   <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddldriver" runat="server" DataTextField="fname" DataValueField="employeeid"
                    CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')">
                    <img alt="Add New Driver" src="../../images/new.gif" border="0"></a>
                    <asp:RangeValidator ID="rgvdriver" runat="server" CssClass="normalTextSmaller" Type="Integer"
                    MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select Driver" Display="Dynamic"
                    ControlToValidate="ddldriver"></asp:RangeValidator>
            </td>--%>
            </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Gunman 1 
                <asp:Label ID="LblGunManStar"  Text= "*"  ForeColor="red"  runat="server"></asp:Label> 
                </span>
                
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
                                DataValueField="employeeid">
                            </asp:DropDownList>
                            &nbsp; <a href="../../management/branch/bemp/editbranchemployees.aspx?flg=1">
                                <img alt="Add New Gunman" src="../../images/new.gif" border="0">
                            </a>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:RangeValidator ID="Rangevalidator6" runat="server" CssClass="normalTextSmaller" Type="Integer"
                                MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select Gunman1" Display="Dynamic"
                                ControlToValidate="ddlgunman1"></asp:RangeValidator>
                        </td>
                    </tr>
                </table>
            </td>
            <%--<td valign="top" >
                <asp:DropDownList ID="ddlgunman1" runat="server" DataTextField="fname"  AutoPostBack="false" DataValueField="employeeid"
                    CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')">
                    <img alt="Add New Gunman" src="../../images/new.gif" border="0"></a>
                    <asp:RangeValidator  ID="Rangevalidator6" runat="server" CssClass="normalTextSmaller"
                     Enabled="true" Display="Dynamic" ErrorMessage="Please select Gun Man 1" ControlToValidate="ddlgunman1"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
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
                                DataValueField="employeeid">
                            </asp:DropDownList>
                            &nbsp; <a href="../../management/branch/bemp/editbranchemployees.aspx?flg=1">
                                <img alt="Add New Gunman" src="../../images/new.gif" border="0">
                            </a>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="ddlgunman2"
                                ControlToCompare="ddlgunman1" CssClass="normalTextSmaller" Type="Integer" Operator="NotEqual"
                                ErrorMessage="Gunman1 & Gunman2 can't be Same" Display="Dynamic" SetFocusOnError="true">
                            </asp:CompareValidator>
                        </td>
                    </tr>
                </table>
            </td>
          <%--  <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlgunman2" runat="server" DataTextField="fname" DataValueField="employeeid"
                    CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')">
                    <img alt="Add New Gunman" src="../../images/new.gif" border="0"></a>
                <asp:CompareValidator ID="CompareValidator2" Runat=server CssClass="normalTextSmaller" 
                ControlToValidate = "ddlgunman2"  Enabled="true" ControlToCompare="ddlgunman1" Type=Integer  Operator=NotEqual ErrorMessage="gunman can't be Same" Display=Dynamic></asp:CompareValidator>
            </td>--%>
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
                                DataValueField="employeeid">
                            </asp:DropDownList>
                            &nbsp;
                           <%-- <asp:CompareValidator ID="cvloader1" runat="server" ControlToValidate="ddlloader1"
                                ControlToCompare="ddlloader2" CssClass="normalTextSmaller" Type="Integer" Operator="NotEqual"
                                ErrorMessage="Loader1 & Loader2 can't be Same" Display="Dynamic" SetFocusOnError="true">
                            </asp:CompareValidator>--%>
                        </td>
                    </tr>
                </table>
            </td>
            <%--<td style="height: 20px" valign="top" >
                <asp:DropDownList ID="ddlloader1" runat="server" CssClass="fr2" DataTextField="fname"
                    DataValueField="employeeid">
                </asp:DropDownList>&nbsp;
               <asp:CompareValidator ID="cvloader1" runat="server" ControlToValidate="ddlloader1"
                    ControlToCompare="ddlloader2" CssClass="normalTextSmaller" Type="Integer"  Operator="NotEqual"
                    ErrorMessage="Loader1 & Loader2 can't be Same" Display="Dynamic" SetFocusOnError="true" >
                </asp:CompareValidator>
            </td>--%>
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
                                DataValueField="employeeid">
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
            <%--<td style="height: 20px" valign="top" bgcolor="#eeeeee" >
                <asp:DropDownList ID="ddlloader2" runat="server" CssClass="fr2" DataTextField="fname"
                    DataValueField="employeeid">
                </asp:DropDownList>&nbsp;
                <%--<asp:CompareValidator ID="cvloader2" runat="server" ControlToValidate="ddlloader2"
                    ControlToCompare="ddlloader1" CssClass="normalTextSmaller" Type="Integer" Operator="NotEqual"
                    ErrorMessage="Loader1 & Loader2 can't be Same" Display="Dynamic" SetFocusOnError="true" >
                </asp:CompareValidator>
            </td>--%>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Reason <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" >
            <asp:DropDownList ID="DdlReason" DataTextField="rejectedreason" DataValueField="rejectedreasonid" 
            runat="server" CssClass="fr2" ></asp:DropDownList>       
            &nbsp; <%--<a href="javascript:GetUrl('../../management/branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')">
            <img alt="Add New Atm Officer" src="../../images/new.gif" border="0"></a>--%>
            <asp:RangeValidator ID="Rangevalidator5" runat="server" CssClass="normalTextSmaller"
            Display="Dynamic" ErrorMessage="Please select Reason" ControlToValidate="DdlReason"
            Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
            </td>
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
            <td valign="top"  bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" Enabled="False" MaxLength="40"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSallermbold">
                    <asp:Label ID="Label4" CssClass="normalTextSmallerbold" Text="" runat="server"></asp:Label>
                    &nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" >
                <%--<asp:Label ID="Label5" CssClass="normalTextSmallerBold" Text=""    ForeColor="red" runat="server"></asp:Label>--%>
                <asp:Label ID="lblmsg" CssClass="normalTextSmallerBold" Text="" Font-Size="Medium"
                    ForeColor="red" runat="server"></asp:Label>
            </td>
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
                            <%--<input id="btnclose" accesskey="c" type="button" onclick="cancelme('../../default.aspx')" value="Cancel" runat="server">--%>
                            <input id="btnclose" accesskey="c"  causesvalidation="false" type="button" value="Cancel" onclick="cancelme('../../default.aspx');" runat="server" />
                        </td>
                        <td width="40%">
                        </td>
                    </tr>
                </table>
                </td>
        </tr>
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
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Submit: <b>ALT+S ;</b></span>&nbsp;
                <span class="normalTextsmaller">Submit And Exit: <b>ALT+E</b></span>&nbsp;
                <%--<span class="normalTextsmaller">Add Atm : <b>ALT+A</b></span>&nbsp;&nbsp;--%>
                <%--<span class="normalTextsmaller">Add Adhoc Atm : <b>ALT+O</b></span>&nbsp;<span class="normalTextsmaller">Add STop : <b>ALT+T</b></span>&nbsp;--%>
                <span class="normalTextsmaller">Cancel : <b>ALT+C</b></span></td>
        </tr>
    </TABLE>
</asp:Content>
