<%@ Page Language="VB" AutoEventWireup="false" CodeFile="GADRegistration.aspx.vb" Inherits="BASScsc.GADRegistration" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<HTML>
	<HEAD>
		<title>GAD Registration</title>
		<meta content="Microsoft Visual Studio.NET 7.0" name="GENERATOR">
		<meta content="Visual Basic 7.0" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<LINK href="<%=Application("APPLICATION_PATH")%>/Css/Styles.css" type="text/css" rel="stylesheet">
	</HEAD>
<body leftMargin="0" topMargin="0" rightMargin="0">
		<form id="frmGADReg" method="post" runat="server">
			<TABLE height="447" cellSpacing="0" cellPadding="0" width="100%" border="0">
				<TBODY>					
					<tr>
						<td width="100%" colspan="2" align="left" valign="center" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif" height="58">
						<!--#Include Virtual="../includes/litop.inc" --></td>
					</tr>
					
					<tr>
						<td bgColor="#0066cc" colSpan="2" height="1"><IMG height="1" src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0"></td>
					</tr>
					<tr>
						<td vAlign="top" width="100%" bgColor="#8caee1" colSpan="2" height="1">
							<table cellSpacing="0" cellPadding="0" width="100%" border="0">
								<tr>
									<td vAlign="middle"><font face="arial" size="2"><b>&nbsp;</b></font></td>
									<td align="right"><font face="arial" color="#000000" size="2">&nbsp;<%=FormatDateTime(Today, DateFormat.LongDate)%></font></td>
								</tr>
							</table>
						</td>
					</tr>
					<tr>
						<td bgColor="#0066cc" colSpan="2" height="1"><IMG height="1" src="images/0x0.gif" border="0"></td>
					</tr>
					<TR>
						<TD width="354" colSpan="2"><IMG height="15" alt="" hspace="0" src="images/0x0.gif" width="1" border="0"></TD>
					</TR>
					<TR>
						<TD vAlign="top" align="center" colSpan="2">
							<TABLE cellSpacing="0" cellPadding="1" width="390" bgColor="#eeeeee" border="0">
								<TBODY>
									<TR>
										<TD align="center" bgColor="#8caee1">
											<TABLE height="1" cellSpacing="0" cellPadding="1" width="100%" align="center" border="0">
												<tr>
													<td style="HEIGHT: 17px"><font face="arial" size="2"><b>Register</b></font></td>
												</tr>
												<TR>
													<TD align="center" bgColor="#ffffff">
														<TABLE cellSpacing="0" cellPadding="0" width="356" align="center" border="0">
															<TBODY>
																<tr>
																	<td class="logo" align="center" width="354" colSpan="2"></td>
																</tr>
																<tr>
																	<td class="logo" align="stretch" width="354" colSpan="2">Please Enter your Windows Login Information to register into eRouting Software </td>
																</tr>
																<tr>
																	<td align="center" width="354" colSpan="2">&nbsp;</td>
																</tr>
																<tr>
																	<td class="logo" align="center" width="354" colSpan="2">GAD Registration</td>
																</tr>
																<tr>
																	<td align="center" width="354" colSpan="2">&nbsp;</td>
																</tr>
																<TR>
																	<TD class="liHead" align="center" width="354" colSpan="2"></TD>
																</TR>
																<TR>
																	<TD class="litxt" vAlign="top" noWrap align="right" width="163" style="HEIGHT: 21px"><b>User Name:</b></TD>
																	<TD width="189" style="HEIGHT: 21px"><input class="fr2" id="txtUserid" type="text" maxLength="30" Width="205" Height="24" runat="server"
																			NAME="txtUserid"></ASP:TEXTBOX><asp:RequiredFieldValidator ID="rfvuser" ControlToValidate="txtuserid" CssClass="normalTextSmaller" Display="Dynamic" EnableClientScript="True" Runat="server" ErrorMessage="Please enter the username">*</asp:RequiredFieldValidator>        
																			
																	</TD>
																</TR>
																<TR>
																	<TD width="354" colSpan="2" class="style1"><IMG height="5" alt="" hspace="0" src="images/0x0.gif" width="1" border="0"></TD>
																</TR>
																<tr>
																	<TD class="litxt" vAlign="top" align="right" width="163"><b>Password:</b>
																	</TD>
																	<TD width="189"><input class="fr2" id="txtPassword" type="password" runat="server" NAME="txtPassword"><asp:RequiredFieldValidator ID="rfvpwd" ControlToValidate="txtPassword" CssClass="normalTextSmaller" Display="Dynamic" EnableClientScript="True" Runat="server" ErrorMessage="Please enter the password">*</asp:RequiredFieldValidator>       																	
																	</TD>
																</tr>
																<TR>
																	<TD width="354" colSpan="2"><IMG height="5" alt="" hspace="0" src="images/0x0.gif" width="1" border="0"></TD>
																</TR>
																<TR>
																	<TD width="354" colSpan="2"><IMG height="5" alt="" hspace="0" src="../images/0x0.gif" width="1" border="0"></TD>
																</TR>
																<tr>
																	<td width="163">&nbsp;</td>
																	<td width="189">
																		<input type="submit" id="lblRegister" value="Register" runat="server"  >
																	</td>
																</tr>
																<tr>
																	<td align="center" width="354" colSpan="2"></td>
																</tr>
																<tr>
																	<td align="center" width="354" colSpan="2"></td>
																</tr>
																<tr>
																	<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True"
																		DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="true"></asp:validationsummary></td>
																</tr>	
																<tr>
																	<td align="center" width="100%" colspan="2">
																		<asp:Panel ID="pnlerr" Runat="server">
																			<TABLE cellSpacing="0" cellPadding="0" width="100%" border="0">
																				<TR>
																					<TD vAlign="top" align="left"><FONT face="tahoma" color="#ff3300" size="2">
																							<asp:Label id="lblerrmessage" Runat="server"></asp:Label></FONT></TD>
																				</TR>
																			</TABLE>
																		</asp:Panel>
																	</td>
																</tr>
															</TBODY>
														</TABLE>
													</TD>
												</TR>
											</TABLE>
										</TD>
									</TR>
								</TBODY>
							</TABLE>
						</TD>
					</TR>
					
					<tr height=80><td>&nbsp;</td></tr>
					
					<tr height=80><td>&nbsp;</td></tr>
					
					<tr height=80><td>&nbsp;</td></tr>
										<tr height=56><td>&nbsp;</td></tr>
					<tr valign=bottom ><td colspan=2 align=center><!--#Include virtual="../includes/footer.inc"--></td></tr>
				</TBODY>
			</TABLE>
		</form>
	</body>
</html>