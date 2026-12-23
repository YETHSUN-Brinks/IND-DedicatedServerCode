<%@ Control Language="vb" AutoEventWireup="false" Inherits="BASS.kiosk" CodeFile="kiosk.ascx.vb" %>

<script language="javascript">
<!--
function validateForm()
	{
		var startdate=document.getElementById('<%=txtstartdate.ClientID%>');
        var starttime=document.getElementById('<%=txtat.ClientID%>');
        var stopdate=document.getElementById('<%=txtstopdate.ClientID%>');
        var stoptime=document.getElementById('<%=txtdepttime.ClientID%>');	
        	
		if (document.all.ctl00_CPH2_ATMK_txtkm.value=="" || document.all.ctl00_CPH2_ATMK_txtkm.value=="0")
		{
			document.all.ctl00_CPH2_ATMK_txtkm.focus();
			alert("Please Enter K.m.");
			return false;
		}
		if (document.all.ctl00_CPH2_ATMK_txtqty.value=="" )
		{
			document.all.ctl00_CPH2_ATMK_txtqty.focus();
			alert("Please Enter Qty.");
			return false;
		}
		if (document.all.ctl00_CPH2_ATMK_ddluservice.value=="0")
		{
			document.all.ctl00_CPH2_ATMK_ddluservice.focus();
			alert("Please Select Service");
			return false;
		}
		if (document.all.ctl00_CPH2_ATMK_txtstartdate.value=="")
		{
			document.all.ctl00_CPH2_ATMK_txtstartdate.focus();
			alert("Please Enter Arrival Date");
			return false;
		}
		 if (document.all.ctl00_CPH2_ATMK_txtstopdate.value=="")
		{
			document.all.ctl00_CPH2_ATMK_txtstopdate.focus();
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
    		   
		if (document.all.ctl00_CPH2_ATMK_txtat.value=="")
		{
			document.all.ctl00_CPH2_ATMK_txtat.focus();
			alert("Please Enter Arrival Time");
			return false;
			
		}
		if (document.all.ctl00_CPH2_ATMK_txtdepttime.value=="")
		{
			document.all.ctl00_CPH2_ATMK_txtdepttime.focus();
			alert("Please Enter Departure Time");
			return false;
		}
		if (document.all.ctl00_CPH2_ATMK_txtvalue.value=="")
		{
			document.all.ctl00_CPH2_ATMK_txtvalue.focus();
			alert("Please Enter Parcel Value");
			return false;
		}
		
//		 if (CheckTimeBetween(document.all.ctl00_CPH2_ATMK_txtat.value,document.all.ctl00_CPH2_ATMK_txtdepttime.value,"Arrival Time should  be less then Departure time")==false)
//		 	{
//		 	document.all.ctl00_CPH2_ATMK_txtat.focus();
//			return false ;
////			
//			}
//		 if (TimeValidateRun(document.all.ctl00_CPH2_ATMK_txtat.value,"Arrival")==false)
//		 	{
//		 	document.all.ctl00_CPH2_ATMK_txtat.focus();
//			return false ;
//			//
//			}
//		 if (TimeValidateRun(document.all.ctl00_CPH2_ATMK_txtdepttime.value,"Depature")==false)
//		 	{
//		 	document.all.ctl00_CPH2_ATMK_txtdepttime.focus();
//			return false ;
//			
//			}
if (KmValidateRun1(document.all.ctl00_CPH2_ATMK_txtkm.value,"K.M.") == false)
			{
			document.all.ctl00_CPH2_ATMK_txtkm.focus();			
			return false ;			
			}
//	if(DateTimeValidation1(startdate,starttime,stopdate,stoptime,"Arrival","Departure" ) == false)
//			{		
//			return false ;
//			}
		 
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
       <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Bill to Customer</span>
        </td>
        <td valign="top" align="left"  width="70%"  bgcolor="#eeeeee">
            <asp:Label ID="txtbilltocust" runat="server" Width="230" CssClass="normalTextSmallerBold">
            </asp:Label>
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
            <asp:Label ID="lblAtmStopType" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblgrpid" Text="0" runat="server" CssClass="normalTextSmallerBold"
                Visible="False"></asp:Label>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Km </span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtkm" runat="server" CssClass="fr2"></asp:TextBox></td>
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
            <span class="normalTextSmallerBold">Arival Time</span></td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtat" runat="server" CssClass="fr2"></asp:TextBox></td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Departure Date </span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtstopdate" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Departure Time</span></td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtdepttime" runat="server" CssClass="fr2"></asp:TextBox></td>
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
            <span class="normalTextSmallerBold">Qty </span>
        </td>
        <td valign="top" align="left" width="60%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtqty" runat="server" CssClass="fr2"></asp:TextBox></td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Parcel Value </span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:TextBox ID="txtvalue" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RequiredFieldValidator ID="reqid" runat="server" ControlToValidate="txtvalue"
                Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter Parcel Value"></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="rangid" runat="server" ControlToValidate="txtvalue" MinimumValue="1"
                MaximumValue="999999999999" Type="Double" Display="Dynamic" CssClass="normalTextSmallerBold"
                ErrorMessage="Parcel Value should be greater than 0 "></asp:RangeValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Service</span>
        </td>
        <td valign="top" align="left" bgcolor="#eeeeee" width="60%">
            <asp:DropDownList ID="ddluservice" runat="server" DataValueField="servicetypeid"
                DataTextField="servicetype" AutoPostBack="true"  CssClass="fr2">
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="40%">
            <span class="normalTextSmallerBold">Counted </span>
        </td>
        <td valign="top" align="left" width="60%">
            <asp:CheckBox ID="cbCompleted" runat="server" CssClass="fr2" Checked="True"></asp:CheckBox>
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
