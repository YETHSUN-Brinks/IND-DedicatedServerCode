<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.ViewRs" CodeFile="ViewRs.aspx.vb" %>
<%@ Register TagPrefix="farpoint" Namespace="FarPoint.Web.Spread" Assembly="FarPoint.Web.Spread" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html>
<head>
    <title>RouteSheet Information</title>
    <meta name="GENERATOR" content="Microsoft Visual Studio .NET 7.1">
    <meta name="CODE_LANGUAGE" content="Visual Basic .NET 7.1">
    <meta name="vs_defaultClientScript" content="JavaScript">
    <meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
    <link href="../../Css/Styles.css" type="text/css" rel="stylesheet">
     <!-- #Include virtual="../../js/global.js" -->
</head>
   <script language="javascript">
   function ValidSpread(){
 // var spread = FpSpread1.GetSpread(event.srcElement); 
 var rc = FpSpread1.GetRowCount(); 

     var total = 0; 

     for (var i=0; i<rc; i++) { 

       var arrivaldate = FpSpread1.GetValue( i, 4 ); 
       var arrivatime = FpSpread1.GetValue(i,5);
       var departuredate = FpSpread1.GetValue( i, 6); 
       var depaturetime = FpSpread1.GetValue(i,7);
       var km = FpSpread1.GetValue(i,8);
       if(km==""){
       alert("Please Enter KM")
       return false;
          }
          if(KmValidateRun(km,"KM")==false){
          return false;
          }
          
      if(arrivaldate =="" ||arrivatime==""||departuredate=="" ||depaturetime==""){
      alert("Please Enter All the Date and Time");
      return false;
      }
         if (DateTimeBetween(arrivaldate,arrivatime)==false)
		{		FpSpread1.SetActiveCell(i,4);  
			return false ;
		}
		 if (DateTimeBetween(departuredate,depaturetime)==false)
		{		FpSpread1.SetActiveCell(i,6);  
			return false ;
		}
		if (DateTimeValidation(arrivaldate,arrivatime,departuredate,depaturetime,"Start","Stop" ) == false)
			{		
			return false ;
			}
//		if (TimeExist(arrivatime,i,rc)==false)
//			{		
//			return false ;
//			}
     }



    } 
  
//function TimeExist(at,k,rowcount){
//var flag=false;
//  
//  for(var j=k+1; j<rowcount-1; j++){
//        var arrivaltime = FpSpread1.GetValue(j,5);
//        var depaturetime = FpSpread1.GetValue(j,7);
//        alert(arrivaltime.substring(1,2));
//        if(at==arrivaltime){
//        flag=true;
//	    break;
//		return false;
//        }
//        
//    }
//    if(flag==true){
//	 alert("Time Already Exist")
//		return false;
//		}
//   
//   }
//(parseInt(km) < parseInt(inkm.value)) || (parseInt(km) > parseInt(outkm.value))
    function validate(){
  
var startdate=document.getElementById('<%=txtstartdate.ClientID%>');
var starttime=document.getElementById('<%=txtstarttime.ClientID%>');
var stopdate=document.getElementById('<%=txtstopdate.ClientID%>');
var stoptime=document.getElementById('<%=txtstoptime.ClientID%>');

 if (DateTimeValidation(startdate,starttime,stopdate,stoptime,"Start","Stop" ) == false)
			{		
			return false ;
			}
			return true;
			
}
			function TestString(S){
				return /^([1]?[0-9]|[2][0-3])(:)([0-5][0-9])?$/.test(S)
			}
			function TestTime(at){
				if (at.value != ""){
					if (TestString(at.value)==false) {
					alert("Please Enter Proper Time")
					at.focus()
					return false;
					}		
				}
			return true;
			}
		
function validateform() {

var spread = document.all("FpSpread1"); 

      if (spread!=null) { 
      
        var ddlservice=FpSpread1.GetValue(FpSpread1.ActiveRow, 2); 
         var adate=FpSpread1.GetValue(FpSpread1.ActiveRow, 3); 
         var atime=FpSpread1.GetValue(FpSpread1.ActiveRow, 4); 
         var ddate=FpSpread1.GetValue(FpSpread1.ActiveRow, 5); 
         var dtime=FpSpread1.GetValue(FpSpread1.ActiveRow, 6); 
          var km=FpSpread1.GetValue(FpSpread1.ActiveRow, 7); 
         
    
        if (ddlservice==0)
        {
        alert("Please Select Service Type")
        return false;
        }
         if (adate==""||ddate=="")
        {
        alert("Please Enter a Date")
         FpSpread1.SetActiveCell(FpSpread1.ActiveRow,3); 
        return false;
        }
         if (dtime==""||atime=="")
        {
        alert("Please Enter Time")
        FpSpread1.SetActiveCell(FpSpread1.ActiveRow,4); 
        return false;
        }
        if (km=="" ||km==0)
        {
        alert("Please Enter KM")
        FpSpread1.SetActiveCell(FpSpread1.ActiveRow,7); 
        return false;
        }
        if (DateTimeBetween(adate,atime)==false)
		{	
		FpSpread1.SetActiveCell(FpSpread1.ActiveRow,3); 	 
			return false ;
		}
		 if (DateTimeBetween(ddate,dtime)==false)
		{		FpSpread1.SetActiveCell(FpSpread1.ActiveRow,5);  
			return false ;
		}
		if (KmValidateRun(km,"K.M.") == false)
		{  FpSpread1.SetActiveCell(FpSpread1.ActiveRow,7); 
		return false ;
		}
        
      } 

   } 
function KmValidateRun(km,errmsg){
	         		
			inkm = document.getElementById("txtkmout")
			outkm = document.getElementById("txtkmin")
		
			if ((parseInt(km) < parseInt(inkm.value)) || (parseInt(km) > parseInt(outkm.value)))
			{
				alert(errmsg + " should  be  between " + inkm.value + " and " + outkm.value);
				return false;
			}	
			return true;
	}
function DateTimeBetween(ObjFirstDt,ObjFirstTm){
	if((ObjFirstDt != "") && (ObjFirstTm != "")){
	
	 ObjSecDt = document.getElementById("txtstartdate")	
	 ObjSecTm = document.getElementById("txtstarttime")
	 ObjThrdDt = document.getElementById("txtstopdate")
	 ObjThrdTm = document.getElementById("txtstoptime")
	
	 
	    var objDate=ObjFirstDt;					
		var objtime=ObjFirstTm;	
							
		var objsDate=objDate.split('/');
		var objsTime=objtime.split(':');
		var objmyDate=new Date(objsDate[2],(objsDate[1]-1),objsDate[0])			
		objmyDate.setHours(objsTime[0],objsTime[1]);
		var txtDate=ObjSecDt.value;
		var txttime=ObjSecTm.value;
		var sDate=txtDate.split('/');
		var sTime=txttime.split(':');
		var myDate=new Date(sDate[2],(sDate[1]-1),sDate[0])
					
		myDate.setHours(sTime[0],sTime[1]);
		var txtDate1=ObjThrdDt.value;
		var txttime1=ObjThrdTm.value;
		var sDate1=txtDate1.split('/');
		var sTime1=txttime1.split(':');
		var myDate1=new Date(sDate1[2],(sDate1[1]-1),sDate1[0])			
		myDate1.setHours(sTime1[0],sTime1[1]);
		
//		alert(objmyDate < myDate || objmyDate > myDate1)
		if(objmyDate < myDate || objmyDate > myDate1 )
			{
				
				alert(" Date And Time should between " + ObjSecDt.value+ " " +ObjSecTm.value + " and " + ObjThrdDt.value + " " +ObjThrdTm.value);
				return false;
			}			
		}	
	return true;
	}
	
	function DateTimeValidation(ObjFirstDt,ObjFirstTm,ObjSecDt,ObjSecTm,objMsgOne,objMsg)
{	
	
	if((ObjFirstDt != "") && (ObjFirstTm != "") && (ObjSecDt!= "") && (ObjSecTm != "")){		
	    var sysDate=new Date()
	  
		var objDate=ObjFirstDt;					
		var objtime=ObjFirstTm;						
		var objsDate=objDate.split('/');
		var objsTime=objtime.split(':');
		var objmyDate=new Date(objsDate[2],(objsDate[1]-1),objsDate[0])			
		objmyDate.setHours(objsTime[0],objsTime[1]);
		var txtDate=ObjSecDt;
		var txttime=ObjSecTm;
		var sDate=txtDate.split('/');
		var sTime=txttime.split(':');
		var myDate=new Date(sDate[2],(sDate[1]-1),sDate[0])			
		myDate.setHours(sTime[0],sTime[1]);	
			
				if (myDate < objmyDate)
		{
			alert(objMsgOne +" Date and Time should not be less than " + objMsg + " Date and Time.");
			
			return false;
		}				
	}
	

		return true;
}			
    </script>
<body bottommargin="0" leftmargin="0" topmargin="0" rightmargin="0">
    <form id="Form1" method="post" runat="server">
        <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
            <tr>
                <td class="tableHeaderText" bgcolor="#117fc0" colspan="2">
                    <asp:Label ID="lbltitle" Text="You are adding Routesheet Info" runat="server"></asp:Label></td>
            </tr>
            <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="20%">
                            Run Date</td>
                                              
                          
                        <td class="smlheading" valign="top" width="10%">
                            Branch</td>
                            <td class="smlheading" valign="top" width="10%">
                            Run No</td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:TextBox ID="rundate" Width="75%" runat="server" CssClass="fr2">
                            </asp:TextBox>
                            <asp:RequiredFieldValidator
                                    ID="RequiredFieldValidator56" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please enter Run Date" ControlToValidate="rundate"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="rundate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display=Dynamic >
                            </asp:RegularExpressionValidator>
                        </td>
                                      
                          
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname" AutoPostBack =true 
                                DataValueField="branchid">
                            </asp:DropDownList>
                            <asp:RangeValidator
                        ID="Rangevalidator167" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                        ErrorMessage="Please select branch" ControlToValidate="ddlbranch" Type="Integer"
                        MinimumValue="1" MaximumValue="9999999" EnableClientScript="false" ></asp:RangeValidator>
                        </td>
                         <td valign="top">
                           <asp:DropDownList ID="ddlroute" runat="server" DataTextField="runno" DataValueField="runno"
                    CssClass="fr2">
                </asp:DropDownList><asp:RequiredFieldValidator  CssClass="normalTextSmaller" Display="Dynamic" ID="rvdd" runat =server ControlToValidate ="ddlroute" ErrorMessage ="Please Select Runno" ></asp:RequiredFieldValidator>
                 <%--<asp:RangeValidator ID="rvroute" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please select run no" ControlToValidate="ddlroute" Type=String  
                     EnableClientScript="True"></asp:RangeValidator>--%>
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../images/search1.gif"
                                AlternateText="Search" AccessKey="s"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
            </td>
            </tr> 
                <tr>
            <td bgcolor="#0066cc" colspan="2" height="0">
                <img height="0" src="../../images/0x0.gif" border="0"></td>
        </tr>
            <tr>
                <td valign="top" width="80%">
                    <table border="0" cellspacing="1" cellpadding="1" width="100%">
                        <tr>
                            <td valign="top" align="left" width="18%">
                                <span class="normalTextSmallerBold">Branch<font color="red"> <b>*</b></font></span></td>
                            <td valign="top" width="20%">
                                <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                                <asp:Label ID="lblbranchid" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lbldailyrunid" runat="server" Visible="False"></asp:Label>
                            </td>
                            <td valign="top" align="left" width="12%">
                                <span class="normalTextSmallerBold">Run No<font color="red"> <b>*</b></font></span></td>
                            <td valign="top" width="10%">
                                <asp:Label ID="lblrunno" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            </td>
                            <td valign="top" align="left" width="18%">
                                <span class="normalTextSmallerBold">Atm Officer1<font color="red"><b>*</b></font></span>
                            </td>
                            <td valign="top" width="12%">
                                <asp:Label ID="lblatmoff1" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            </td>
                            
                            
                        </tr>
                        <tr>
                         <td valign="top" align="left" width="10%">
                                <span class="normalTextSmallerBold">Atm Officer2<font color="red"> <b>*</b></font></span>
                            </td>
                            <td valign="top" width="10%">
                                <asp:Label ID="lblatmoff2" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            </td>
                            <td valign="top" align="left" width="20%">
                                <span class="normalTextSmallerBold">Start Date <font color="red"><b>*</b></font></span>
                            </td>
                            <td valign="top" width="20%">
                                <asp:TextBox ID="txtstartdate" Enabled="false" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                                    ID="RequiredFieldValidator2" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please enter Start Date" ControlToValidate="txtstartdate"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revsdate" runat="server" CssClass="normalTextSmaller"
                                    Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. 01/02/2005" ControlToValidate="txtstartdate"
                                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                            </td>
                            <td valign="top" align="left" width="20%">
                                <span class="normalTextSmallerBold">Start Time <font color="red"><b>*</b></font></span>
                            </td>
                            <td valign="top" width="20%">
                                <asp:TextBox ID="txtstarttime" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                                    ID="starttimerefv" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please enter Start Time" ControlToValidate="txtstarttime"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="rxv" ControlToValidate="txtstarttime" CssClass="normalTextSmaller"
                                    Display="Dynamic" ErrorMessage="Please Enter Proper Time" ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])"
                                    runat="server"></asp:RegularExpressionValidator>
                            </td>
                            
                           
                        </tr>
                        <tr>
                            
                            <td valign="top" align="left" width="20%">
                                <span class="normalTextSmallerBold">Stop Date <font color="red"><b>*</b></font></span>
                            </td>
                            <td valign="top" width="20%">
                                <asp:TextBox ID="txtstopdate" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="Rvalidator3" runat="server" CssClass="normalTextSmaller"
                                    Display="Dynamic" ErrorMessage="Please enter Stop Date" ControlToValidate="txtstopdate"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" CssClass="normalTextSmaller"
                                    Display="Dynamic" ErrorMessage="Please enter proper Date of Birth Ex. 01/02/2005"
                                    ControlToValidate="txtstopdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                            </td>
                             <td valign="top" align="left" width="20%">
                                <span class="normalTextSmallerBold">Stop Time <font color="red"><b>*</b></font></span>
                            </td>
                            <td valign="top" width="20%">
                                <asp:TextBox ID="txtstoptime" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" CssClass="normalTextSmaller"
                                    Display="Dynamic" ErrorMessage="Please enter Stop Time" ControlToValidate="txtstoptime"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="Regularexpressionvalidator1" ControlToValidate="txtstoptime"
                                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Enter Proper Time"
                                    ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])" runat="server"></asp:RegularExpressionValidator>
                            </td>
                            <td valign="top" align="left" width="18%">
                                <span class="normalTextSmallerBold">Vehicle <font color="red"><b>*</b></font></span></td>
                            <td valign="top" width="20%">
                                <asp:DropDownList ID="ddlvehicle" runat="server" CssClass="fr2" DataTextField="vehicleno"
                                    DataValueField="branchvehicleid">
                                </asp:DropDownList>
                                <asp:RangeValidator ID="reqvehicle" runat="server" CssClass="normalTextSmaller" Type="Integer"
                                    MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select vehicle" Display="Dynamic"
                                    ControlToValidate="ddlvehicle"></asp:RangeValidator>
                            </td>
                           
                           
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="12%">
                                <span class="normalTextSmallerBold">Driver <font color="red"><b>*</b></font></span>
                            </td>
                            <td valign="top" width="10%">
                                <asp:DropDownList ID="ddldriver" runat="server" CssClass="fr2" DataTextField="fname"
                                    DataValueField="employeeid">
                                </asp:DropDownList>&nbsp;
                                <asp:RangeValidator ID="rgvdriver" runat="server" CssClass="normalTextSmaller" Type="Integer"
                                    MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select Driver" Display="Dynamic"
                                    ControlToValidate="ddldriver"></asp:RangeValidator>
                            </td>
                             
                            <td valign="top" align="left" width="18%">
                                <span class="normalTextSmallerBold">Gunman 1 <font color="red"><b>*</b></font></span>
                            </td>
                            <td valign="top" width="12%">
                                <asp:DropDownList ID="ddlgunman1" runat="server" CssClass="fr2" DataTextField="fname"
                                    DataValueField="employeeid">
                                </asp:DropDownList>
                                <asp:RangeValidator ID="reggunman" runat="server" CssClass="normalTextSmaller" Type="Integer"
                                    MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select Gunman1" Display="Dynamic"
                                    ControlToValidate="ddlgunman1"></asp:RangeValidator>
                            </td>
                            <td valign="top" align="left" width="10%">
                                <span class="normalTextSmallerBold">Gunman 2 <font color="red"><b></b></font></span>
                            </td>
                            <td valign="top" width="10%">
                                <asp:DropDownList ID="ddlgunman2" runat="server" CssClass="fr2" DataTextField="fname"
                                    DataValueField="employeeid">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                           <td valign="top" align="left" width="18%">
                                <span class="normalTextSmallerBold">Loader 1 <font color="red"><b>*</b></font></span>
                            </td>
                            <td valign="top" width="20%">
                                <asp:DropDownList ID="ddlloader1" runat="server" CssClass="fr2" DataTextField="fname"
                                    DataValueField="employeeid">
                                </asp:DropDownList>
                                <asp:RangeValidator ID="Rangevalidator1" runat="server" CssClass="normalTextSmaller"
                                    Type="Integer" MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select Gunman2"
                                    Display="Dynamic" ControlToValidate="ddlloader1"></asp:RangeValidator>
                            </td>
                            <td>
                            <span class="normalTextSmallerBold">Loader 2 <font color="red"><b></b></font></span>
                            </td>
                            <td>
                             <asp:DropDownList ID="ddlloader2" runat="server" CssClass="fr2" DataTextField="fname"
                                    DataValueField="employeeid">
                                </asp:DropDownList>
                            </td>
                            <td valign="top" align="left" width="20%">
                                <span class="normalTextSmallerBold">Km Out <font color="red"><b>*</b></font></span>
                            </td>
                            <td valign="top" width="20%">
                                <asp:TextBox ID="txtkmout" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                                <asp:RangeValidator ID="Rangevalidator2" runat="server" CssClass="normalTextSmaller"
                                    Type="Integer" MinimumValue="1" MaximumValue="999999" ErrorMessage="Please Enter Proper Km"
                                    Display="Dynamic" ControlToValidate="txtkmout"></asp:RangeValidator>
                            </td>
                            
                            
                            
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="12%">
                            </td>
                            <td valign="top" align="left" width="20%">
                            </td>
                             <td valign="top" align="left" width="12%">
                                <span class="normalTextSmallerBold">Km In <font color="red"><b>*</b></font></span>
                            </td>
                            <td valign="top" width="10%">
                                <asp:TextBox ID="txtkmin" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:CompareValidator
                                    ID="comkminout" runat="server" CssClass="normalTextSmaller" Type="Integer" ErrorMessage="Km in should be Grether than Km Out"
                                    Display="Dynamic" ControlToValidate="txtkmin" Operator="GreaterThanEqual" ControlToCompare="txtkmout"></asp:CompareValidator>
                                <asp:RangeValidator ID="Rangevalidator3" runat="server" CssClass="normalTextSmaller"
                                    Type="Integer" MinimumValue="1" MaximumValue="999999" ErrorMessage="Please Enter Proper Km"
                                    Display="Dynamic" ControlToValidate="txtkmin"></asp:RangeValidator>
                            </td>
                            
                            <td valign="top" align="left" width="18%">
                               <asp:Button ID="btnheader" runat=server  Text ="Save Header"/> 
                            </td>
                            <td valign="top" width="10%">
                               
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                <farpoint:fpspread id="FpSpread1" runat="server" BorderStyle="Solid"     BorderColor="Black" 
				Height="292px" Width="99%">
				
				<Sheets>
					<farpoint:SheetView AllowSort="True"    DesignString="&lt;?xml version=&quot;1.0&quot; encoding=&quot;utf-8&quot;?&gt;&lt;Sheet&gt;&lt;Data&gt;&lt;RowHeader class=&quot;FarPoint.Web.Spread.Model.DefaultSheetDataModel&quot; rows=&quot;3&quot; columns=&quot;1&quot;&gt;&lt;AutoCalculation&gt;True&lt;/AutoCalculation&gt;&lt;AutoGenerateColumns&gt;False&lt;/AutoGenerateColumns&gt;&lt;ReferenceStyle&gt;A1&lt;/ReferenceStyle&gt;&lt;Iteration&gt;False&lt;/Iteration&gt;&lt;MaximumIterations&gt;1&lt;/MaximumIterations&gt;&lt;MaximumChange&gt;0.001&lt;/MaximumChange&gt;&lt;/RowHeader&gt;&lt;ColumnHeader class=&quot;FarPoint.Web.Spread.Model.DefaultSheetDataModel&quot; rows=&quot;1&quot; columns=&quot;4&quot;&gt;&lt;AutoCalculation&gt;True&lt;/AutoCalculation&gt;&lt;AutoGenerateColumns&gt;True&lt;/AutoGenerateColumns&gt;&lt;ReferenceStyle&gt;A1&lt;/ReferenceStyle&gt;&lt;Iteration&gt;False&lt;/Iteration&gt;&lt;MaximumIterations&gt;1&lt;/MaximumIterations&gt;&lt;MaximumChange&gt;0.001&lt;/MaximumChange&gt;&lt;/ColumnHeader&gt;&lt;DataArea class=&quot;FarPoint.Web.Spread.Model.DefaultSheetDataModel&quot; rows=&quot;3&quot; columns=&quot;4&quot;&gt;&lt;AutoCalculation&gt;True&lt;/AutoCalculation&gt;&lt;AutoGenerateColumns&gt;True&lt;/AutoGenerateColumns&gt;&lt;ReferenceStyle&gt;A1&lt;/ReferenceStyle&gt;&lt;Iteration&gt;False&lt;/Iteration&gt;&lt;MaximumIterations&gt;1&lt;/MaximumIterations&gt;&lt;MaximumChange&gt;0.001&lt;/MaximumChange&gt;&lt;/DataArea&gt;&lt;/Data&gt;&lt;Presentation&gt;&lt;AxisModels&gt;&lt;Column class=&quot;FarPoint.Web.Spread.Model.DefaultSheetAxisModel&quot; orientation=&quot;Horizontal&quot; count=&quot;4&quot;&gt;&lt;Items&gt;&lt;Item index=&quot;-1&quot;&gt;&lt;SortIndicator&gt;Ascending&lt;/SortIndicator&gt;&lt;/Item&gt;&lt;/Items&gt;&lt;/Column&gt;&lt;RowHeaderColumn class=&quot;FarPoint.Web.Spread.Model.DefaultSheetAxisModel&quot; defaultSize=&quot;40&quot; orientation=&quot;Vertical&quot; count=&quot;1&quot;&gt;&lt;Items&gt;&lt;Item index=&quot;-1&quot;&gt;&lt;Size&gt;40&lt;/Size&gt;&lt;/Item&gt;&lt;/Items&gt;&lt;/RowHeaderColumn&gt;&lt;ColumnHeaderRow class=&quot;FarPoint.Web.Spread.Model.DefaultSheetAxisModel&quot; defaultSize=&quot;22&quot; orientation=&quot;Horizontal&quot; count=&quot;1&quot;&gt;&lt;Items&gt;&lt;Item index=&quot;-1&quot;&gt;&lt;Size&gt;22&lt;/Size&gt;&lt;SortIndicator&gt;Ascending&lt;/SortIndicator&gt;&lt;/Item&gt;&lt;/Items&gt;&lt;/ColumnHeaderRow&gt;&lt;/AxisModels&gt;&lt;StyleModels&gt;&lt;RowHeader class=&quot;FarPoint.Web.Spread.Model.DefaultSheetStyleModel&quot; Rows=&quot;3&quot; Columns=&quot;1&quot;&gt;&lt;AltRowCount&gt;2&lt;/AltRowCount&gt;&lt;DefaultStyle class=&quot;FarPoint.Web.Spread.NamedStyle&quot; Parent=&quot;HeaderDefault&quot; /&gt;&lt;/RowHeader&gt;&lt;ColumnHeader class=&quot;FarPoint.Web.Spread.Model.DefaultSheetStyleModel&quot; Rows=&quot;1&quot; Columns=&quot;4&quot;&gt;&lt;AltRowCount&gt;2&lt;/AltRowCount&gt;&lt;DefaultStyle class=&quot;FarPoint.Web.Spread.NamedStyle&quot; Parent=&quot;HeaderDefault&quot; /&gt;&lt;/ColumnHeader&gt;&lt;DataArea class=&quot;FarPoint.Web.Spread.Model.DefaultSheetStyleModel&quot; Rows=&quot;3&quot; Columns=&quot;4&quot;&gt;&lt;AltRowCount&gt;2&lt;/AltRowCount&gt;&lt;DefaultStyle class=&quot;FarPoint.Web.Spread.NamedStyle&quot; Parent=&quot;DataAreaDefault&quot; /&gt;&lt;/DataArea&gt;&lt;/StyleModels&gt;&lt;MessageRowStyle class=&quot;FarPoint.Web.Spread.Appearance&quot;&gt;&lt;BackColor&gt;LightYellow&lt;/BackColor&gt;&lt;ForeColor&gt;Red&lt;/ForeColor&gt;&lt;/MessageRowStyle&gt;&lt;SheetCornerStyle class=&quot;FarPoint.Web.Spread.NamedStyle&quot; Parent=&quot;HeaderDefault&quot; /&gt;&lt;/Presentation&gt;&lt;/Sheet&gt;" 
						SheetName="Sheet1">
						<RowHeader ></RowHeader>
					     
					</farpoint:SheetView>
					
				</Sheets>
				
			</farpoint:fpspread>
                </td>
            </tr>
            <tr>
			<td colspan="2">
            <asp:Button ID="btnupdate" runat="server" Text="Update Route Sheet Details"></asp:Button>
              <asp:Button ID="btnaddatm" runat="server" Text="Add Atm to DailyRun"></asp:Button>
                                        <asp:Button ID="btnaddstop" runat="server" Text="Add Stop to DailyRun"></asp:Button>
                                        <asp:HyperLink ID="Hyperlink1" runat="server" CssClass="normaltextsmaller" Text="Vehicle Break Down"
                                            ImageUrl="../../images/Car_breaks.gif"></asp:HyperLink>&nbsp;
            </td> </tr>
            <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
			<%--<tr>
		<td valign="middle" align="left" width="40%"><asp:button id="btnupdate" Runat="server" Text="Update"></asp:button></td>
		<td valign="middle" align="left" width="60%"><input onclick="cancelme('rslist.aspx')" type="button" value="Cancel">
		</td>
	</tr>--%>
			 <tr>
            <td align="left" colspan="2">
                <img alt="" src="../../Images/combo.GIF">
                <span class="normalTextSmallerBold">Field is not Applicable </span>
            </td>
        </tr>
        </table>
    </form>
</body>
</html>
