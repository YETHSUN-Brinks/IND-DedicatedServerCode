<%@ Reference Page="~/ErrMessage.aspx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="bass.Vendor1" CodeFile="Vendor.aspx.vb" %>
<%@ Register TagPrefix="SI" TagName="alert" src="../UserControls/Alert.ascx" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<HTML>
	<HEAD>
		<title>Edit Vendor Information</title>
		<meta content="Microsoft Visual Studio.NET 7.0" name="GENERATOR">
		<meta content="Visual Basic 7.0" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<link rel="stylesheet" type="text/css" href="<%=Application("APPLICATION_PATH")%>/css/styles.css">
		<!--#Include virtual="../js/global.js" -->
	</HEAD>
    <script language="javascript">
        function refreshparent() {
            var hdnvendorid = document.getElementById("hdnvendorid").Value;
            
            window.opener.document.Form1.hdnhiredvendorid.value = hdnvendorid;
            window.opener.location.reload();
    	    window.close();
		}
    </script>
	<body bottomMargin="0" leftMargin="0" topMargin="0" rightMargin="0">
	
		<form id="Form1" method="post" runat="server">
		
					
						<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2" style="HEIGHT: 10px"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Branch<font color="red"><b>*</b></font></span></td>
								<td valign="top">
									<asp:DropDownList ID="ddlbranch" Runat="server" CssClass="fr2" DataValueField="branchid" DataTextField="branchname"></asp:DropDownList>&nbsp;&nbsp;<a href="editbranch.aspx?flg=1">
									<asp:RequiredFieldValidator ID="rfvbranch" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="ddlbranch" ErrorMessage="Please Select Branch Name" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator><asp:RangeValidator ID="rvbranch" Runat ="server" CssClass="normalTextSmallerBold" MinimumValue="1" MaximumValue="9999" ControlToValidate="ddlbranch" ErrorMessage="Please Select Branch" Type=Integer Display="Dynamic" EnableClientScript="True"></asp:RangeValidator>       	
								</td>
							</tr>
							
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Vendor<font color="red"><b>*</b></font></span></td>
								<td valign="top" bgColor="#eeeeee">
									<asp:TextBox ID="txtvendor" Runat="server" CssClass="fr2"></asp:TextBox><asp:RequiredFieldValidator ID="Requiredfieldvalidator1" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="txtvendor" ErrorMessage="Please Enter Vendor Name" display="Dynamic"></asp:RequiredFieldValidator>
								</td>
							</tr>													
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Address1<font color="red"><b>*</b></font></span></td>
								<td vAlign="top" >
									<asp:TextBox ID="txtaddr1" Runat="server" CssClass="fr2" TextMode=MultiLine MaxLength="250"></asp:TextBox><asp:RequiredFieldValidator ID="Requiredfieldvalidator2" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="txtaddr1" ErrorMessage="Please Enter Address" Display="Dynamic"></asp:RequiredFieldValidator>
		   						</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Address2 </span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox ID="txtaddr2" Runat="server" CssClass="fr2" TextMode=MultiLine MaxLength="250"></asp:TextBox>	       	
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Phone No 1</span></td>
								<td vAlign="top">
									<asp:TextBox ID="txtphone" Runat="server" CssClass="fr2" MaxLength="12"></asp:TextBox>	
                                    	 <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtphone"
 ErrorMessage="Please Enter Only Numbers"   ValidationExpression="^\d+$" ValidationGroup="check"></asp:RegularExpressionValidator>						
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Phone No 2 </span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox ID="txtext" Runat="server" CssClass="fr2"  MaxLength="12"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtext"
 ErrorMessage="Please Enter Only Numbers"   ValidationExpression="^\d+$" ValidationGroup="check"></asp:RegularExpressionValidator>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Mobile </span></td>
								<td vAlign="top" >
									<asp:TextBox ID="txtmobile" Runat="server" CssClass="fr2" MaxLength="10"></asp:TextBox>								
                                    <asp:TextBox ID="TextBox1" Runat="server" CssClass="fr2" MaxLength="12"></asp:TextBox>	
                                    	 <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="txtphone"
 ErrorMessage="Please Enter Only Numbers"   ValidationExpression="^\d+$" ValidationGroup="check"></asp:RegularExpressionValidator>		
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Fax</span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox ID="txtfax" MaxLength="20" CssClass="fr2" Runat="server"></asp:TextBox>								
                                      <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txtfax"
 ErrorMessage="Please Enter Only Numbers"   ValidationExpression="^\d+$" ValidationGroup="check"></asp:RegularExpressionValidator>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Contact Person1</span></td>
								<td vAlign="top" >
									<asp:TextBox ID="txtcperson1" MaxLength="20" CssClass="fr2" Runat="server"></asp:TextBox>									
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Contact Person2</span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox ID="txtcperson2" MaxLength="20" CssClass="fr2" Runat="server"></asp:TextBox>								
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Account Code</span></td>
								<td vAlign="top">
									<asp:TextBox ID="txtaccount" MaxLength="20" CssClass="fr2" Runat="server"></asp:TextBox>								
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
								<td valign="top" bgColor="#eeeeee" >
									<asp:TextBox ID="txtremarks" Runat="server" Width="40%" CssClass="fr2" TextMode="MultiLine" MaxLength="500"></asp:TextBox>
								</td>
                                  <asp:HiddenField runat="server" ID="hdnvendorname" />
                                    <asp:HiddenField runat="server" ID="hdnvendorid" />
							</tr>
							
							
							<tr>
								<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True"
										DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"></asp:validationsummary></td>
							</tr>
							<tr>
								<td width="100%" colSpan="2">
									<table cellSpacing="2" cellPadding="3" width="100%" border="0">
										<tr>
											<td width="24%">&nbsp;</td>
											<td vAlign="top" align="right" width="10%"><input id="lbsubmit" accesskey="S" type="submit" value="Save" name="lbsubmit" runat="server">
											</td>
											<td valign="top" align="right" width="10%"><input id="lbexit" accesskey="E" type="submit" value="Save And Exit" name="lbexit" runat="server" ></td>
											<td vAlign="top" align="left" width="10%"><input accesskey="C" onclick="refreshparent();" type="button" value="Close">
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
				
		</form>
	</body>
</HTML>