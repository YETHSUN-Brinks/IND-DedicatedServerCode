<%@ Reference Page="~/ErrMessage.aspx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="bass.EditVehicle" CodeFile="editvehicle.aspx.vb" %>
<%@ Register TagPrefix="SI" TagName="alert" src="../UserControls/Alert.ascx" %>
<%--<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>--%>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<HTML>
	<HEAD>
		<title>Edit Vehicle Information</title>
		<meta name="GENERATOR" content="Microsoft Visual Studio.NET 7.0">
		<meta name="CODE_LANGUAGE" content="Visual Basic 7.0">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
		<LINK href="../css/styles.css" type="text/css" rel="stylesheet">
		<!-- #Include virtual="../js/global.js" -->
		<script language="javascript">
<!--
		function Compdate()
		{
			var p = document.getElementById("txtpurchase");			
			var r = document.getElementById("txtregisterdate");
			var pdt = new String(p.value);
			var rdt = new String(r.value);
			var pdate = pdt.split('/');
			var rdate = rdt.split('/'); 
			/*if (p.value == '')
			{
				alert('Please enter the purchase date');
				return false;
			}
			if(r.value == '')
			{
				alert('Please enter the registered date');
				return false;
			}*/
			if(rdate[2] < pdate[2])
			{
				alert('Please enter correct registered date');
				return false;
			}		
			
		}
		
//-->
</script>		
	</HEAD>
	<body bottomMargin="0" leftMargin="0" topMargin="0" rightMargin="0">
        <%--<ig:WebScriptManager ID="WebScriptManager1" runat="server">
    </ig:WebScriptManager>    --%>
                    
		<!--#Include Virtual="../includes/menu.inc"-->
		<form id="Form1" method="post" runat="server">
			<TABLE cellSpacing="0" cellPadding="0" width="100%" bgColor="#ffffff" border="0">
				<tr>
					<td vAlign="middle" align="left" width="100%" background="../images/top1bg.gif" colSpan="2"
						height="58"><!--#Include Virtual="../includes/top.inc"--></td>
				</tr>
				<tr>
					<td bgColor="#0066cc" colSpan="2" height="1"><IMG height="1" src="../images/0x0.gif" border="0"></td>
				</tr>
				<tr>
					<td vAlign="top" width="100%" bgColor="#8caee1" colSpan="2" height="1">
						<table cellSpacing="0" cellPadding="0" width="100%" border="0">
							<tr>
								<TD valign="top" height="1" width="32%"><font face="arial" size="1"><a href="../default.aspx" title="Masters">Masters</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../default.aspx" title="VehicleMasters">VehicleMasters</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../default.aspx" title="VehicleInfo">VehicleInfo</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="vehicleinfo.aspx" title="VehicleDetail">VehicleDetail</a></font></TD>								
								<td width="46%" valign="middle" class="normaltextsmaller"><font color="red" size="4"><SI:Alert id="al" runat=server></SI:Alert></font></td>								
								<td align="right" width="22%"><font face="arial" color="#000000" size="2">&nbsp;<%=FormatDateTime(Today, DateFormat.LongDate)%></font></td>
							</tr>
						</table>
					</td>
				</tr>
				<tr>
					<td bgColor="#0066cc" colSpan="2" height="1"><IMG height="1" src="../images/0x0.gif" border="0"></td>
				</tr>
				<tr>
					<td vAlign="top" width="20%" bgColor="#eeeeee"><!--#Include Virtual="../includes/left.inc"--></td>
					<TD vAlign="top" width="80%">
						<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2" style="HEIGHT: 10px"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%" style="HEIGHT: 20px"><span class="normalTextSmallerBold">Company
										<font color="red"><b>*</b></font></span></td>
								<td valign="top" style="HEIGHT: 20px">
									<asp:DropDownList ID="ddlcompany" Runat="server" CssClass="fr2" DataTextField="companyname" DataValueField="companyid"></asp:DropDownList>
									<asp:RequiredFieldValidator ID="rfvcompany" CssClass="normalTextSmallerBold" Runat="server" ControlToValidate="ddlcompany"
										ErrorMessage="Please Select Company Name" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator><asp:RangeValidator ID="Rangevalidator1" Runat="server" CssClass="normalTextSmallerBold" MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlcompany" ErrorMessage="Please Select company" Type="Integer" EnableClientScript="True" Display="Dynamic"></asp:RangeValidator>   
								</td>
							</tr>						
							
								<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Branch<font color="red"><b>*</b></font></span></td>
								<td valign="top"  bgColor="#eeeeee">
									<asp:DropDownList ID="ddlbranch" Runat="server" CssClass="fr2" 
                                        DataValueField="branchid" DataTextField="branchname" ></asp:DropDownList>&nbsp;&nbsp;<a href="editbranch.aspx?flg=1&pg=editvehicle.aspx"><img id="img1" runat="server" src="../images/new.gif" alt="Add New Branch" border="0"></a>								
									<asp:RequiredFieldValidator ID="RequiredFieldValidator1" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="ddlbranch" ErrorMessage="Please Select Branch Name"  EnableClientScript="True" Display="Dynamic"></asp:RequiredFieldValidator>
									<asp:RangeValidator ID="RangeValidator2" Runat="server" CssClass="normalTextSmallerBold" MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlbranch" ErrorMessage="Please Select Branch" Type="Integer" EnableClientScript="True"></asp:RangeValidator>       	    	
								</td>
							</tr>
                            <%--	<tr >
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Vendor<font color="red"><b>*</b></font></span></td>
								<td valign="top" bgColor="#eeeeee">
									<asp:DropDownList ID="ddlvendor" Runat="server" CssClass="fr2" DataValueField="vendorid" DataTextField="vendorname"></asp:DropDownList>&nbsp;&nbsp;
               					    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="ddlvendor" ErrorMessage="Please Select vendor" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
									<asp:RangeValidator ID="RangeValidator3" Runat="server" CssClass="normalTextSmallerBold" MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlvendor" ErrorMessage="Please Select vendor" Type=Integer EnableClientScript="True"></asp:RangeValidator>
								</td>
							</tr>--%>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Vehicle Category<font color="red"><b>*</b></font></span></td>
								<td valign="top" >
									<asp:DropDownList ID="ddlvcategory" Runat="server" CssClass="fr2" DataValueField="vehicleoptionid" DataTextField="vehicleoption"></asp:DropDownList>&nbsp;&nbsp;
               					    <asp:RequiredFieldValidator ID="rfvvcategory" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="ddlvcategory" ErrorMessage="Please Select Vehicle Category" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
									<asp:RangeValidator ID="rvvcategory" Runat="server" CssClass="normalTextSmallerBold" MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlvcategory" ErrorMessage="Please Select Vehicle Category" Type=Integer EnableClientScript="True"></asp:RangeValidator>
								</td>
							</tr>
						
							<tr>
								<td vAlign="top" align="left" width="25%" style="HEIGHT: 20px"><span class="normalTextSmallerBold">Vehicle Model<font color="red"><b>*</b></font></span></td>
								<td valign="top" bgColor="#eeeeee" style="HEIGHT: 20px">
									<asp:DropDownList ID="ddlvehicletype" Runat="server" CssClass="fr2" DataTextField="TypeName" DataValueField="TypeId"></asp:DropDownList>&nbsp;&nbsp;<a href="#"><img id="imgnew1" runat="server" src="../images/new.gif" alt="Add New Vehicle Type" border="0"></a>									
									<asp:RequiredFieldValidator ID="rfvvehicletype" CssClass="normalTextSmallerBold" Runat="server" ControlToValidate="ddlvehicletype" ErrorMessage="Please Select Vehicle Type" EnableClientScript="True"  Display="Dynamic"></asp:RequiredFieldValidator>
									<asp:RangeValidator ID="rvvehicletype" Runat="server" CssClass="normalTextSmallerBold" MinimumValue="1" MaximumValue="9999999" ControlToValidate="ddlvehicletype" ErrorMessage="Please Select Vehicle Type" Type="Integer" EnableClientScript="True"></asp:RangeValidator>      	
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Vehicle 
										No<font color="red"> <b>*</b></font></span></td>
								<td vAlign="top" >
									<asp:TextBox ID="txtvehicleno" Runat="server" CssClass="fr2"></asp:TextBox>
									<asp:RequiredFieldValidator ID="rfvvehicleno" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="txtvehicleno"
										ErrorMessage="Please Enter Vehice Number" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
									
									       	
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Registration 
										No<font color="red"><b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox ID="txtregistration" Runat="server" CssClass="fr2"></asp:TextBox>
									<asp:RequiredFieldValidator ID="rfvregistratio" Runat="server" ControlToValidate="txtregistration" EnableClientScript="True"
										ErrorMessage="Please Enter Registration Number" CssClass="normalTextSmallerBold" Display="Dynamic"></asp:RequiredFieldValidator>
								</td>
							</tr>
							<tr>	
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Fuel Type<font color="red"><b>*</b></font></span></td>			
								<td valign="top">								
								<asp:dropdownlist ID="ddlfuel"  DataTextField="fuelname" DataValueField="fuelid" Runat="server" CssClass="fr2"></asp:dropdownlist>&nbsp;								
								<asp:RangeValidator id="rvfuel" Runat="server" CssClass="normalTextSmallerBold" ErrorMessage="Please select fuel type" MinimumValue="1" MaximumValue="9999999" Runat="server" ControlToValidate="ddlfuel" EnableClientScript="True" Display="Dynamic"></asp:RangeValidator>
								
								</td>
							</tr>				
							<tr >
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Purchase Date/Hire Date <font color="red"><b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox ID="txtpurchase" Runat="server" CssClass="fr2"></asp:TextBox><b class="normalTextSmallerBold">(dd/mm/yyyy)</b><asp:RequiredFieldValidator ID="rfvpurchase" Runat="server" ControlToValidate="txtpurchase" EnableClientScript="True"
										ErrorMessage="Please Enter Purchase Date" CssClass="normalTextSmallerBold" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator ID=revdate Runat=server CssClass="normalTextSmallerBold" ControlToValidate="txtpurchase" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))" ErrorMessage="Please enter proper vehicle date Ex. 01/02/2005" EnableClientScript="True" Display="Dynamic"></asp:RegularExpressionValidator>
									
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Registered Date<font color="red"><b>*</b></font></span></td>
								<td vAlign="top" >
									<asp:TextBox ID="txtregisterdate" Runat="server" CssClass="fr2" MaxLength="15"></asp:TextBox><b class="normalTextSmallerBold">(dd/mm/yyyy)</b><asp:RequiredFieldValidator ID="rfvmonthlycharge" Runat="server" ControlToValidate="txtregisterdate" EnableClientScript="True"
										ErrorMessage="Please Enter Registration Date" CssClass="normalTextSmallerBold" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="revrdate" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="txtregisterdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))" ErrorMessage="Please enter proper vehicle date Ex. 01/02/2005" EnableClientScript="True" Display="Dynamic"></asp:RegularExpressionValidator>
									
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><asp:label ID="lblins" Runat="server" Visible="True"><span class="normalTextSmallerBold">Insurance Due Date<font color="red"><b>*</b></font></span></asp:label></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox ID="txtins" Runat="server" CssClass="fr2" MaxLength="15" Visible="True"></asp:TextBox><asp:Label ID="lbld1" Runat="server" Visible="true"><b class="normalTextSmallerBold">(dd/mm/yyyy)</b></asp:Label><asp:RequiredFieldValidator ID="rfvins" Runat="server" ControlToValidate="txtins" EnableClientScript="True"
										ErrorMessage="Please Enter Insurance Date" CssClass="normalTextSmallerBold" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="Regularexpressionvalidator1" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="txtins" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))" ErrorMessage="Please enter proper vehicle date Ex. 01/02/2005" EnableClientScript="True" Display="Dynamic"></asp:RegularExpressionValidator>
									
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><asp:Label ID="lblrto" Runat="server" Visible="True"><span class="normalTextSmallerBold">R.T.O Due Tax<font color="red"><b>*</b></font></span></asp:Label></td>
								<td vAlign="top" >
									<asp:TextBox ID="txtrto" Runat="server" CssClass="fr2" MaxLength="15" Visible="True"></asp:TextBox><asp:Label ID="lbld2" Runat="server" Visible="True"><b class="normalTextSmallerBold">(dd/mm/yyyy)</b></asp:Label><asp:RequiredFieldValidator ID="rfvrto" Runat="server" ControlToValidate="txtrto" EnableClientScript="True"
										ErrorMessage="Please Enter R.T.O Date" CssClass="normalTextSmallerBold" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="Regularexpressionvalidator2" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="txtrto" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))" ErrorMessage="Please enter proper vehicle date Ex. 01/02/2005" EnableClientScript="True" Display="Dynamic"></asp:RegularExpressionValidator>
									
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><asp:Label ID="lblpuc" Runat="server" Visible="True"><span class="normalTextSmallerBold">P.U.C Due Date<font color="red"><b>*</b></font></span></asp:Label></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox ID="txtpuc" Runat="server" CssClass="fr2" MaxLength="15" Visible="True"></asp:TextBox><asp:Label ID="lbld3" Runat="server" Visible="True"><b class="normalTextSmallerBold">(dd/mm/yyyy)</b></asp:label><asp:RequiredFieldValidator ID="rfvpuc" Runat="server" ControlToValidate="txtpuc" EnableClientScript="True"
										ErrorMessage="Please Enter P.U.C Date" CssClass="normalTextSmallerBold" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="Regularexpressionvalidator3" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="txtpuc" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))" ErrorMessage="Please enter proper vehicle date Ex. 01/02/2005" EnableClientScript="True" Display="Dynamic"></asp:RegularExpressionValidator>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><asp:Label ID="lblmaint" Runat="server" Visible="True"><span class="normalTextSmallerBold">Maintenance Due Date<font color="red"><b>*</b></font></span></asp:Label></td>
								<td vAlign="top" >
									<asp:TextBox ID="txtmaint" Runat="server" CssClass="fr2" MaxLength="15" Visible="True"></asp:TextBox><asp:Label ID="lbld4" Runat="server" Visible="True"><b class="normalTextSmallerBold">(dd/mm/yyyy)</b></asp:Label><asp:RequiredFieldValidator ID="rfvmaint" Runat="server" ControlToValidate="txtmaint" EnableClientScript="True"
										ErrorMessage="Please Enter Maintenance Date" CssClass="normalTextSmallerBold" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="Regularexpressionvalidator4" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="txtmaint" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))" ErrorMessage="Please enter proper vehicle date Ex. 01/02/2005" EnableClientScript="True" Display="Dynamic"></asp:RegularExpressionValidator>
									
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Engine No<font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox ID="txtengine" MaxLength="30" CssClass="fr2" Runat="server"></asp:TextBox><asp:RequiredFieldValidator ID="rfvengine" Runat="server" ControlToValidate="txtengine" EnableClientScript="True" CssClass="normalTextSmallerBold" ErrorMessage="Please Enter Engine Number" Display="Dynamic"></asp:RequiredFieldValidator>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Chasis No<font color="red"><b>*</b></font></span></td>
								<td vAlign="top" >
									<asp:TextBox ID="txtchasisno" MaxLength="30" CssClass="fr2" Runat="server"></asp:TextBox><asp:RequiredFieldValidator ID="rfvchasis" CssClass="normalTextSmallerBold" Runat="server" ControlToValidate="txtchasisno" EnableClientScript="True" ErrorMessage="Please Enter Chasis Number" Display="Dynamic"></asp:RequiredFieldValidator>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Battery 
										No<font color="red"><b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox ID="txtbatteryno" MaxLength="30" CssClass="fr2" Runat="server"></asp:TextBox><asp:RequiredFieldValidator ID="rfvbattery" Runat="server" ControlToValidate="txtbatteryno" EnableClientScript="True" ErrorMessage="Please Enter Battery Number" CssClass="normalTextSmallerBold" Display="Dynamic"></asp:RequiredFieldValidator>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Vehicle Account Code</span></td>
								<td valign="top" >
									<asp:TextBox ID="txtaccount" Runat="server"  MaxLength=20 CssClass="fr2"></asp:TextBox>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
								<td valign="top"  bgColor="#eeeeee">
									<asp:TextBox ID="txtremarks" Runat="server" Width="40%" TextMode="MultiLine" CssClass="fr2"></asp:TextBox>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold">
										<asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label></span></td>
								<td vAlign="top" ><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:Label ID="lblmodifiedon" Runat="server"></asp:Label></span></td>
								<td vAlign="top"  bgColor="#eeeeee" ><asp:textbox id="txtmodifiedon" Enabled="False" runat="server" MaxLength="40" CssClass="fr2"></asp:textbox></td>
							</tr>
							<tr>
								<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True"
										DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="true"></asp:validationsummary></td>
							</tr>							
							<tr>
								<td width="100%" colSpan="2">
									<table cellSpacing="2" cellPadding="3" width="100%" border="0">
										<tr>
											<td width="24%">&nbsp;</td>
											<td vAlign="top" align="right" width="10%"><input accesskey="S" id="lbsubmit" type="submit" value="Save" name="lbsubmit" runat="server">
											</td>
											<td valign="top" align="right" width="10%"><input accesskey="E" id="lbexit" type="submit" value="Save And Exit" name="lbexit" runat="server"></td>
											<td vAlign="top" align="left" width="10%"><input  accesskey="C" onclick="cancelme('vehicleinfo.aspx')" type="button" value="Cancel">
											</td>
											<td>&nbsp;</td>
										</tr>
									</table>
								</td>
							</tr>
							<tr>
								<td class="normalTextSmaller" align="center" colSpan="2"><asp:label id="lblmessage" Runat="server" EnableViewState="False"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" colSpan="2"><span class="normalTextSmaller"><font color="red"><b>*</b></font>
										are required fields</span>&nbsp;</td>
							</tr>
							<tr>
								<td vAlign="top" colSpan="2" height="215"><span class="normalTextSmaller"><font color="red"><b>*</b></font>Save : <b>ALT+S ;</b></span>&nbsp;<span class="normalTextsmaller">Save And Exit : <b>ALT+E ;</b></span>&nbsp;<span class="normalTextSmaller">Cancel : <b>ALT+C</b></span></td>
								
							</tr>
						</table>
					</TD>
				</tr>
				<tr>
					<td align="center" width="100%" colSpan="2"><!--#Include virtual="../includes/footer.inc"--></td>
				</tr>
			</TABLE>
		</form>
	</body>
</HTML>
