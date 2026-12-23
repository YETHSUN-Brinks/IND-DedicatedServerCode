<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.cpwd" MasterPageFile ="~/MPBASSMain.master" CodeFile="cpwd.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../../../default.aspx" title="Home">Home</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="~/../default.aspx" title="Management">Management</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../userinfo.aspx" title="User">User</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<font face="arial" size="1">&nbsp;<a href="~/../userinfo.aspx" title="User Master">User Master</a></font></font>
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">
    	  <script language="javascript">
<!--
			function checkpwd()
			{
				var opwd = document.getElementById("txtopwd");
				alert(opwd.value);
				var npwd = document.getElementById("txtnpwd");
				alert(npwd.value);
				var cpwd = document.getElementById("txtcpwd");
				alert(cpwd.value)
				if (opwd.value == npwd.value)   
				{
					alert('Please change the passwords,Old Password and New Password cannot be same');
					return false;
				}
				if (npwd.value != cpwd.value)
				{
					alert('Please enter the Confirm Password same as New Password');
					return false;
				}
			}
//-->
</script>
 
 				<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2" style="HEIGHT: 10px"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>							
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">User<font color="red"><b>*</b></font></span></td>
								<td valign="top"><asp:TextBox ID="txtuser" Runat="server" CssClass="fr2"></asp:TextBox><asp:RequiredFieldValidator ID="rfvpwd" Runat="server" EnableClientScript="True" Display="Dynamic" CssClass="normalTextSmallerBold"  ErrorMessage="Please enter the user name" ControlToValidate="txtuser"></asp:RequiredFieldValidator></td>
							</tr>	
							<tr>
								<td valign="top" align="left" width="25%"><span class="normalTextSmallerBold">Old Password<font color="red"><b>*</b></font></span></td>    
								<td valign="top"><asp:TextBox ID="txtopwd" Runat="server" CssClass="fr2" TextMode="Password"></asp:TextBox><asp:RequiredFieldValidator ID="rfvopwd" Runat="server" EnableClientScript="True" Display="Dynamic" CssClass="normalTextSmallerBold"  ErrorMessage="Please enter the old password" ControlToValidate="txtopwd"></asp:RequiredFieldValidator></td>  
							</tr>																				
							<tr>
								<td valign="top" align="left" width="25%"><span class="normalTextSmallerBold">New Password<font color="red"><b>*</b></font></span></td>    
								<td valign="top"><asp:TextBox ID="txtnpwd" Runat="server" CssClass="fr2" TextMode="Password"></asp:TextBox><asp:RequiredFieldValidator ID="Requiredfieldvalidator1" Runat="server" EnableClientScript="True" Display="Dynamic" CssClass="normalTextSmallerBold"  ErrorMessage="Please enter the password" ControlToValidate="txtnpwd"></asp:RequiredFieldValidator></td>  
							</tr>																				
							<tr>
								<td valign="top" align="left" width="25%"><span class="normalTextSmallerBold">Confirm Password<font color="red"><b>*</b></font></span></td>    
								<td valign="top"><asp:TextBox ID="txtcpwd" Runat="server" CssClass="fr2" TextMode="Password"></asp:TextBox><asp:RequiredFieldValidator ID="Requiredfieldvalidator2" Runat="server" EnableClientScript="True" Display="Dynamic" CssClass="normalTextSmallerBold"  ErrorMessage="Please enter the password" ControlToValidate="txtcpwd"></asp:RequiredFieldValidator></td>  
							</tr>																				
							<tr>
								<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True"
										DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"></asp:validationsummary></td>
							</tr>			
							
							<tr>
								<td width="100%" colSpan="2">
									<table cellSpacing="2" cellPadding="3" width="100%" border="0">
										<tr>
											<td width="22%">&nbsp;</td>
											<td vAlign="top" align="right" width="10%"><input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server">
											</td>
											<td vAlign="top" align="left" width="10%"><input onclick="cancelme('userinfo.aspx')" type="button" value="Cancel">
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
								<td vAlign="top" colSpan="2" height="215"><span class="normalTextSmaller"><font color="red"><b>*</b></font>
										are required fields</span>&nbsp;</td>
							</tr>
						</table>
					</asp:content>

