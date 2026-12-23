<%@ Control Language="vb" AutoEventWireup="false" Inherits="BASS.AllService" CodeFile="Burial.ascx.vb" %>
<script language="javascript">

function checkdecimal(txt)
    {
       return /^\d*\.?\d*$/.test(txt)
    }
    
function validateForm()
	{
	   
        var startdate=document.getElementById('<%=txtstartdate.ClientID%>');
        var starttime=document.getElementById('<%=txtat.ClientID%>');
        var stopdate=document.getElementById('<%=txtstopdate.ClientID%>');
        var stoptime=document.getElementById('<%=txtdepttime.ClientID%>');
        var txtvalue=document.getElementById('<%=txtvalue.ClientID%>');
        var txtliab=document.getElementById('<%=txtliab.ClientID%>');
    
         var ddlservicetype=document.getElementById('<%=ddluservice.ClientID%>');
         var txtCoupon=document.getElementById('<%=txtCoupon.ClientID%>');
         var txtFuelQty=document.getElementById('<%=txtFuelQty.ClientID%>'); 
         var txtFuelRate=document.getElementById('<%=txtFuelRate.ClientID%>'); 
         var txtFuelAmt=document.getElementById('<%=txtFuelAmt.ClientID%>'); 
         var ddlPaymentMode=document.getElementById('<%=ddlPaymentMode.ClientID%>'); 
         var ddlVendor=document.getElementById('<%=ddlVendor.ClientID%>');

         var HFMinValue=document.getElementById('<%=HFMinValue.ClientID%>');
         var HFMaxValue=document.getElementById('<%=HFMaxValue.ClientID%>');

        

        if (ddlservicetype.value=="0")
	    {
		    ddlservicetype.focus();
		    alert("Please Select Service");
		    return false;
	    }

        if (ddlPaymentMode!=null)
        {
            if (ddlPaymentMode.value=="1")
	        {
		        if (ddlVendor.value=="0")
                {
		            alert("Please Select Vendor For Cash Payment");
		            return false;
                }
	        }
        }
     if (ddlservicetype.value=="35")
     {
             if (<% =VehicleTypeId %> != <% =PublicTransport %> )
	          {   	
	            if (document.all.ctl00_CPH2_Burial_txtkm.value=="" || document.all.ctl00_CPH2_Burial_txtkm.value=="0")
	            {   
		            document.all.ctl00_CPH2_Burial_txtkm.focus();
		            alert("Please Enter K.m.");
		            return false;
	            }
	          }	  
	  
	        if (txtFuelQty.value=="" )
	        {
		        txtFuelQty.focus();
		        alert("Please Enter Qty.");
		        return false;
	        }
	
	        if (document.all.ctl00_CPH2_Burial_txtstartdate.value=="")
		    {
			    document.all.ctl00_CPH2_Burial_txtstartdate.focus();
			    alert("Please Enter Arrival Date");
			    return false;
		    }

            if (document.all.ctl00_CPH2_Burial_txtstopdate.value=="")
		    {
			    document.all.ctl00_CPH2_Burial_txtstopdate.focus();
			    alert("Please Enter Departure Date");
			    return false;
		    }

		    if (CheckDate(startdate,"Please Enter Proper Arrival Date")== false )
			{			
			    return false ;
			}

			if (CheckDate(stopdate,"Please Enter Proper Departure Date")== false )
			{			
			    return false ;
			}	
	
            if (document.all.ctl00_CPH2_Burial_txtat.value=="")
            {
                document.all.ctl00_CPH2_Burial_txtat.focus();
                alert("Please Enter Arrival Time");
                return false;		
            }

            if (document.all.ctl00_CPH2_Burial_txtdepttime.value=="")
            {
	            document.all.ctl00_CPH2_Burial_txtdepttime.focus();
	            alert("Please Enter Departure Time");
	            return false;
            }

            if (txtFuelAmt.value=="")
            {
	            txtFuelAmt.focus();
	            alert("Please Enter Fuel Amount Value");
	            return false;
            }

            if (txtFuelQty.value=="")
            {
	            txtFuelQty.focus();
	            alert("Please Enter Fuel Qty");
	            return false;
            }

            if (txtFuelRate.value=="")
            {
	            txtFuelRate.focus();
	            alert("Please Enter Fuel Rate");
	            return false;
            }

            if (DateTimeBetween1(stopdate,stoptime,"Departure")==false)
            {		 
	            return false ;
            }

            if (DateTimeBetween1(startdate,starttime,"Arrival")==false)
            {		 
                return false ;
            }   
               
            if (KmValidateRun1(document.all.ctl00_CPH2_Burial_txtkm.value,"K.M.") == false)
            {
                return false ;
            }

            if(DateTimeValidation(startdate,starttime,stopdate,stoptime,"Arrival","Departure" ) == false)
            {		
                return false ;
            }

            if (checkdecimal(txtFuelAmt.value) == false)
            {
                alert("Please Enter only numbers in Fuel Amount")
                return false;
            }	

            if (checkdecimal(txtFuelRate.value) == false)
            {
                alert("Please Enter only numbers in Fuel Rate")
                return false;
            }	

            
			if (parseFloat(txtFuelRate.value) < parseFloat(HFMinValue.value))
            {
                alert("Fuel Rate is not Valid Please Change Qty Or Amount!!")
                return false;
            }	
            if (parseFloat(txtFuelRate.value) > parseFloat(HFMaxValue.value))
            {
                alert("Fuel Rate is not Valid Please Change Qty Or Amount!!")
                return false;
            }
			
                //if (ValidateWithPrevKm() == true) { return true; } else { return false; }
        	
		    if (Page_ClientValidate() == true){return true;}else{return false;}


     }
     else
     {
            if (<% =VehicleTypeId %> != <% =PublicTransport %> )
            {   	
                if (document.all.ctl00_CPH2_Burial_txtkm.value=="" || document.all.ctl00_CPH2_Burial_txtkm.value=="0")
                {   
                    document.all.ctl00_CPH2_Burial_txtkm.focus();
                    alert("Please Enter K.m.");
                    return false;
                }
            }
	  
	  
            if (document.all.ctl00_CPH2_Burial_txtqty.value=="" )
            {
                document.all.ctl00_CPH2_Burial_txtqty.focus();
                alert("Please Enter Qty.");
                return false;
            }

            if (document.all.ctl00_CPH2_Burial_ddluservice.value=="0")
            {
                document.all.ctl00_CPH2_Burial_ddluservice.focus();
                alert("Please Select Service");
                return false;
            }

            if (document.all.ctl00_CPH2_Burial_txtstartdate.value=="")
            {
                document.all.ctl00_CPH2_Burial_txtstartdate.focus();
                alert("Please Enter Arrival Date");
                return false;
            }

            if (document.all.ctl00_CPH2_Burial_txtstopdate.value=="")
            {
                document.all.ctl00_CPH2_Burial_txtstopdate.focus();
                alert("Please Enter Departure Date");
                return false;
            }

            if (CheckDate(startdate,"Please Enter Proper Arrival Date")== false )
            {			
                return false ;
            }

            if (CheckDate(stopdate,"Please Enter Proper Departure Date")== false )
            {			
                return false ;
            }
			
            if (document.all.ctl00_CPH2_Burial_txtat.value=="")
            {
                document.all.ctl00_CPH2_Burial_txtat.focus();
                alert("Please Enter Arrival Time");
                return false;		
            }

            if (document.all.ctl00_CPH2_Burial_txtdepttime.value=="")
            {
                document.all.ctl00_CPH2_Burial_txtdepttime.focus();
                alert("Please Enter Departure Time");
                return false;
            }

//            if (document.all.ctl00_CPH2_Burial_txtvalue.value=="")
//            {
//                document.all.ctl00_CPH2_Burial_txtvalue.focus();
//                alert("Please Enter Parcel Value");
//                return false;
//            }

            if (DateTimeBetween1(stopdate,stoptime,"Departure")==false)
            {		 
                return false ;
            }

            if (DateTimeBetween1(startdate,starttime,"Arrival")==false)
            {		 
                return false ;
            } 
                 
            if (KmValidateRun1(document.all.ctl00_CPH2_Burial_txtkm.value,"K.M.") == false)
            {
                return false ;
            }

            if(DateTimeValidation(startdate,starttime,stopdate,stoptime,"Arrival","Departure" ) == false)
            {		
                return false ;
            }

//            if (checkdecimal(document.all.ctl00_CPH2_Burial_txtvalue.value) == false)
//            {
//                alert("Please enter only numbers in Pickup/Delivery amount value")
//                return false;
//            }
            	
            if (checkdecimal(document.all.ctl00_CPH2_Burial_txtliab.value) == false)
            {
                alert("Please enter only numbers in Liability amt")
                return false;
            }		
            //if (ValidateWithPrevKm() == true) { return true; } else { return false; }
        	
            if (Page_ClientValidate() == true){return true;}else{return false;}
        }
	}

    function calculateRate()
    {
        var txtFuelQty=document.getElementById('<%=txtFuelQty.ClientID%>'); 
        var txtFuelRate=document.getElementById('<%=txtFuelRate.ClientID%>'); 
        var txtFuelAmt=document.getElementById('<%=txtFuelAmt.ClientID%>'); 
       
        if(txtFuelQty.value!="" && txtFuelAmt.value !="")
        {       
            var q =     parseFloat(txtFuelAmt.value)/parseFloat(txtFuelQty.value);

            txtFuelRate.value = q.toFixed(2);
        }


    }





    function CheckNumeric(e) {

            if (window.event) // IE 
            {
                if ((e.keyCode < 48 || e.keyCode > 57) & e.keyCode != 8) {
                    event.returnValue = false;
                    return false;

                }
            }
            else { // Fire Fox
                if ((e.which < 48 || e.which > 57) & e.which != 8) {
                    e.preventDefault();
                    return false;

                }
            }
        }

    function ValidateWithPrevKm() {
    
    var routeDt = new Date(document.getElementById("ctl00_CPH2_Burial_lblRouteDp").innerHTML);
    var prevDep = new Date(document.getElementById("ctl00_CPH2_Burial_lblPrevDep").innerHTML);
    var routeKm = document.getElementById("ctl00_CPH2_Burial_lblRouteKm").innerHTML;
    var PrevKm = document.getElementById("ctl00_CPH2_Burial_lblPrevKm").innerHTML;
    
    var finaldt = document.getElementById("ctl00_CPH2_Burial_txtstartdate").value
    var dtArr = new Array(2);
    dtArr = finaldt.split("/");
    var dt = dtArr[1] + "/" + dtArr[0] + "/" + dtArr[2];
    var endDt = new Date(dt + " " + document.getElementById("ctl00_CPH2_Burial_txtat").value);
    var IsNotFirst = document.getElementById("ctl00_CPH2_Burial_lblIsNotFirst").innerHTML;
    var defkm = document.getElementById("ctl00_CPH2_Burial_lblDefKm").innerHTML;
    var thiskm = document.getElementById("ctl00_CPH2_Burial_txtkm").value;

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
              else if (diff ==0) {
                alert("Last departure time and current arrival time can not be same.")
                return false;
            } else {return true;}

    }
    else if (IsNotFirst == "FALSE") {
        var diff = endDt.getTime() - routeDt.getTime();
         if (diff > 0) {
        var mindiff = (diff / 60000);

        if (((thiskm - routeKm) / mindiff) > defkm) {
            alert('You have travelled '+ (thiskm - routeKm) + ' km in ' +mindiff+' minutes. Please verify and input correct KM reading or Arrival Time to complete this entry')
            return false;
        }
        else
        { return true; }
         }
             else if (diff ==0) {
                alert("Last departure time and current arrival time can not be same.")
                return false;
            } else {return true;}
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
            <asp:Label ID="txtbilltocust" runat="server" Width="230" CssClass="normalTextSmallerBold">
            </asp:Label>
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
            <asp:Label ID="lblvehicletypeid" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblservice" runat="server" Visible="True"></asp:Label>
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
            <asp:DropDownList ID="ddluservice" runat="server" DataValueField="servicetypeid"
                DataTextField="servicetype" AutoPostBack="True" CssClass="fr2" CausesValidation="false">
            </asp:DropDownList>
        </td>
    </tr>
    <tr runat="server" id="trPaymentMode">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Payment Mode</span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:DropDownList ID="ddlPaymentMode" runat="server" CssClass="fr2" 
                AutoPostBack="True" DataTextField="paymentname" DataValueField="paymentid">
            </asp:DropDownList>
        </td>
    </tr>
    <tr runat="server" id="trVendor">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Vendor</span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:DropDownList ID="ddlVendor" runat="server" CssClass="fr2" DataTextField="vendorname"
                DataValueField="vendorid" Width="200px">
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Km </span>
        </td>
        <td valign="top" align="left" width="60%" >
            <asp:TextBox ID="txtkm" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%" >
            <span class="normalTextSmallerBold">Arrival Date </span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtstartdate" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RegularExpressionValidator ID="regexpstdate" runat="server" CssClass="normalTextSmaller"
                Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. 31/01/2009" ControlToValidate="txtstartdate"
                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Arival Time</span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtat" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Departure Date </span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtstopdate" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RegularExpressionValidator ID="regexpdeptdate" runat="server" CssClass="normalTextSmaller"
                Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. 31/01/2009" ControlToValidate="txtstopdate"
                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Departure Time</span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtdepttime" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
    </tr>
    <tr runat="server" id="trComodity">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Comodity </span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:DropDownList ID="ddlcomodity" runat="server" DataValueField="comodityid" DataTextField="comodity"
                CssClass="fr2">
            </asp:DropDownList>
        </td>
    </tr>
    <tr runat="server" id="trLiabilityAmt">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Liability Amt </span>
        </td>
        <td valign="top" align="left" width="60%" >
            <asp:TextBox ID="txtliab" MaxLength="10" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
    </tr>
    <tr runat="server" id="trQty">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Qty </span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtqty" MaxLength="10" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
    </tr>
    <tr runat="server" id="trParcelValue">
        <td valign="top" align="left" width="40%">
           <%-- <span class="normalTextSmallerBold">Parcel Value </span>--%>
            <asp:Label ID="lblPickupdelivery" Font-Size="XX-Small" Font-Bold="true"  runat="server" Text="Label"></asp:Label>
        </td>
        <td valign="top" align="left" width="60%" >
            <asp:TextBox ID="txtvalue" MaxLength="10" runat="server" CssClass="fr2" onkeypress="CheckNumeric(event);"></asp:TextBox>
            <asp:RequiredFieldValidator ID="reqid" runat="server" ControlToValidate="txtvalue"
                Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter Parcel Value"></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="rangid" runat="server" ControlToValidate="txtvalue" MinimumValue="1"
                MaximumValue="999999999999" Type="Double" Display="Dynamic" CssClass="normalTextSmallerBold"
                ></asp:RangeValidator>
        </td>
    </tr>
    <tr runat="server" id="trCoupon">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Coupon No</span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtCoupon" MaxLength="20" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RFVCoupon" runat="server" ControlToValidate="txtCoupon"
                CssClass="normalTextSmallerBold" ErrorMessage="Please Enter Coupon No" SetFocusOnError="True"
                Display="Dynamic"></asp:RequiredFieldValidator>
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
            <asp:TextBox ID="txtFuelQty" MaxLength="10" runat="server" Width="70px" CssClass="fr2"
                onkeyup="calculateRate();"></asp:TextBox>
            &nbsp;
            <asp:DropDownList ID="ddlFuelUnit" runat="server" CssClass="fr2" DataTextField="unitcode"
                DataValueField="unitid">
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="RFVFuelQty" runat="server" ControlToValidate="txtFuelQty"
                ErrorMessage="Please Enter Fuel Qty" Display="Dynamic" CssClass="normalTextSmallerBold"></asp:RequiredFieldValidator>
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
           <asp:TextBox ID="txtFuelAmt" MaxLength="10" runat="server"  Width="70px" CssClass="fr2" onkeyup="calculateRate();"></asp:TextBox>
            &nbsp; &nbsp;
         <span class="normalTextSmallerBold"> Fuel Rate</span>   <asp:TextBox ID="txtFuelRate" MaxLength="10"  Width="70px" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RFVFuelAmount" runat="server" ControlToValidate="txtFuelAmt"
                ErrorMessage="Please Enter Fuel Amount" Display="Dynamic" CssClass="normalTextSmallerBold"></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="RVFuelAmt" runat="server" ControlToValidate="txtFuelAmt"
                CssClass="normalTextSmallerBold" Display="Dynamic" ErrorMessage="Fuel Amt should be greater than 0 "
                MaximumValue="999999999999" MinimumValue="1" Type="Double"></asp:RangeValidator>
               
        </td>
    </tr>
    <%--<tr runat="server" id="trFuelAmt">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold"></span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
         
        </td>
    </tr>--%>
    <tr id="trCounted" runat="server">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Counted </span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:CheckBox ID="cbCompleted" runat="server" CssClass="fr2" Checked="True"></asp:CheckBox>
        </td>
    </tr>
    <tr>
        <td valign="middle" align="left" width="40%">
        </td>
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
