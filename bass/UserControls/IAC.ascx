<%@ Control Language="vb" AutoEventWireup="false" Inherits="BASS.IAC" CodeFile="IAC.ascx.vb" %>

<script language="javascript">
<!--
function validateForm()
	{
		var startdate=document.getElementById('<%=txtstartdate.ClientID%>');
        var starttime=document.getElementById('<%=txtat.ClientID%>');
        var stopdate=document.getElementById('<%=txtstopdate.ClientID%>');
        var stoptime=document.getElementById('<%=txtdepttime.ClientID%>');	
        	
		if (document.all.ctl00_CPH2_IAC_txtkm.value=="" || document.all.ctl00_CPH2_IAC_txtkm.value=="0")
		{
			document.all.ctl00_CPH2_IAC_txtkm.focus();
			alert("Please Enter K.m.");
			return false;
		}
		if (document.all.ctl00_CPH2_IAC_txtqty.value=="" )
		{
			document.all.ctl00_CPH2_IAC_txtqty.focus();
			alert("Please Enter Qty.");
			return false;
		}
		if (document.all.ctl00_CPH2_IAC_ddluservice.value=="0")
		{
			document.all.ctl00_CPH2_IAC_ddluservice.focus();
			alert("Please Select Service");
			return false;
		}
		if (document.all.ctl00_CPH2_IAC_txtstartdate.value=="")
		{
			document.all.ctl00_CPH2_IAC_txtstartdate.focus();
			alert("Please Enter Arrival Date");
			return false;
		}
		 if (document.all.ctl00_CPH2_IAC_txtstopdate.value=="")
		{
			document.all.ctl00_CPH2_IAC_txtstopdate.focus();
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
		if (DateTimeBetween1(stopdate,stoptime,"Departure")==false)
		 	{		 
			return false ;
			}
			if (DateTimeBetween1(startdate,starttime,"Arrival")==false)
		 	{		 
			return false ;
			}   
    		   
		if (document.all.ctl00_CPH2_IAC_txtat.value=="")
		{
			document.all.ctl00_CPH2_IAC_txtat.focus();
			alert("Please Enter Arrival Time");
			return false;
			
		}
		if (document.all.ctl00_CPH2_IAC_txtdepttime.value=="")
		{
			document.all.ctl00_CPH2_IAC_txtdepttime.focus();
			alert("Please Enter Departure Time");
			return false;
		}
		if (document.all.ctl00_CPH2_IAC_txtvalue.value=="")
		{
			document.all.ctl00_CPH2_IAC_txtvalue.focus();
			alert("Please Enter Parcel Value");
			return false;
		}
		
if (KmValidateRun1(document.all.ctl00_CPH2_IAC_txtkm.value,"K.M.") == false)
			{
			document.all.ctl00_CPH2_IAC_txtkm.focus();			
			return false ;			
			}
	if(DateTimeValidation(startdate,starttime,stopdate,stoptime,"Arrival","Departure" ) == false)
			{		
			return false ;
			}
		 
		if (Page_ClientValidate() == true){return true;}else{return false;}

	}
//-->
</script>

<table cellspacing="2" cellpadding="1" width="100%" border="0">
    <tr>
        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
            <asp:Label ID="lbltitle" Text="Enter Information" runat="server"></asp:Label></td>
    </tr>
       <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Bill to Customer</span>
        </td>
        <td valign="top" align="left"  width="70%"  bgcolor="#eeeeee">
            <asp:Label ID="txtbilltocust" runat="server" Width="230" CssClass="normalTextSmallerBold">
            </asp:Label>
            <asp:Label ID="lblvehicletypeid" runat="server"  Visible="false"/>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Stop Name</span></td>
        <td valign="top" align="left" width="60%">
            <asp:Label ID="lblatme" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:TextBox
                ID="lbldratmid" runat="server" Visible="False"></asp:TextBox>
            <asp:Label ID="lblupdate" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblrsid" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblservice" runat="server" Visible="True"></asp:Label>
            <asp:Label ID="lblgrpid" Text="0" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label>
            <asp:Label ID="lblruntypeid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Km </span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtkm" runat="server" CssClass="fr2"></asp:TextBox></td>
              <asp:RangeValidator ID="rvtxtkmout" runat="server" Cssclass="normalTextSmaller"
            Type="Double" MinimumValue="0" MaximumValue="999999999.99" ErrorMessage="Please Enter Proper Km "
            Display="Dynamic" ControlToValidate="txtkm"></asp:RangeValidator>                    
            <asp:RequiredFieldValidator Enabled="true" ID="RequiredFieldValidator3" runat="server" 
            Display="Dynamic" ControlToValidate="txtkm" ErrorMessage="Please enter Km Out." Cssclass="normalTextSmaller">
            </asp:RequiredFieldValidator>
             <asp:RegularExpressionValidator ID="Regkn" runat="server" ControlToValidate="txtkm" 
                         ErrorMessage="Allow one decimal digit" ValidationExpression="^\d+(?:\.\d{0,1})?$"  CssClass="normalTextSmaller"></asp:RegularExpressionValidator>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Arrival Date </span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtstartdate" runat="server" CssClass="fr2"></asp:TextBox>
            <%--  <asp:RegularExpressionValidator ID="revsdate" runat="server" CssClass="normalTextSmaller"
                                Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. 01/02/2005" ControlToValidate="txtstartdate"
                                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller" ErrorMessage="Please Enter From Date" ControlToValidate = "txtstartdate"></asp:RequiredFieldValidator>--%>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Arival Time</span></td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtat" runat="server" CssClass="fr2"></asp:TextBox></td>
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
            <span class="normalTextSmallerBold">Departure Time</span></td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtdepttime" runat="server" CssClass="fr2"></asp:TextBox></td>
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
        <td valign="top" align="left" width="60%"  bgcolor="#eeeeee">
            <asp:TextBox ID="txtpieces" runat="server" CssClass="fr2"></asp:TextBox></td>
             <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtpieces"
                Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter number of pieces "></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="txtpieces" MinimumValue="1"
                MaximumValue="999999999999" Type="Double" Display="Dynamic" CssClass="normalTextSmallerBold"
                ErrorMessage="Pieces should be greater than 0 "></asp:RangeValidator>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Qty </span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtqty" runat="server" CssClass="fr2" MaxLength="10"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtqty"
                Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter Quantity "></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="txtqty" MinimumValue="1"
                MaximumValue="999999999999" Type="Double" Display="Dynamic" CssClass="normalTextSmallerBold"
                ErrorMessage="Quantity should be greater than 0 "></asp:RangeValidator>
           <%-- <td valign="top" align="left" width="40%">--%>
            <span class="normalTextSmallerBold">Unit </span>
      <%--  </td>--%>
       <%-- <td valign="top" align="left" width="60%">--%>
            <asp:DropDownList ID="ddlunit" runat="server" DataValueField="Unitid" DataTextField="Unit"
            AutoPostBack="false"    CssClass="fr2">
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
                DataTextField="shipmenttype" AutoPostBack="false"  CssClass="fr2">
            </asp:DropDownList>
        </td>
    </tr>
      <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Domestic AWB </span>
        </td>
        <td valign="top" align="left" width="60%"  bgcolor="#eeeeee">
            <asp:TextBox ID="txtAWB" runat="server" CssClass="fr2" MaxLength="10"></asp:TextBox>
             <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtAWB"
                Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter Domestic AWB number "></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="txtAWB" MinimumValue="1"
                MaximumValue="999999999999" Type="Double"  Display="Dynamic" CssClass="normalTextSmallerBold"
                ErrorMessage="Domestic AWB number should be greater than 0 and less than 999999999999 "></asp:RangeValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Service Type</span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:DropDownList ID="ddluservice" runat="server" DataValueField="servicetypeid"
                DataTextField="servicetype" AutoPostBack="true"  CssClass="fr2">
            </asp:DropDownList>
        </td>
    </tr>
    <tr id="trpickup" style="display: none" runat="server">
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">PickUp </span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:DropDownList ID="ddlpickup" runat="server" DataValueField="dailyrunstopid"
                DataTextField="stopname" AutoPostBack="false"  CssClass="fr2">
            </asp:DropDownList>
             <%--<asp:RangeValidator ID="validatorddlpickup" runat="server" ControlToValidate="ddlpickup" MinimumValue="1"
                MaximumValue="999999999999" Type="Double"  Display="Dynamic" CssClass="normalTextSmallerBold"
                ErrorMessage="Please select value for delivery "></asp:RangeValidator>--%>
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
            <asp:Button ID="btnsubmit" runat="server" Text="Submit"></asp:Button>&nbsp;<input
                onclick="cancelme('rslist.aspx')" type="button" value="Cancel" id="Button1">
        </td>
    </tr>
    <tr>
        <td colspan="2">
            <asp:Label ID="lblmesg" Font-Size="Small" CssClass="normaltextsmaller" runat="server"></asp:Label></td>
    </tr>
</table>
