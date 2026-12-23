<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.CodeFile" CodeFile="EditCash.aspx.vb" %>
<!--#Include virtual="../../usercontrols.inc"-->
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<HTML>
	<HEAD>
		<title>Cash Balance Report </title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="Visual Basic .NET 7.1" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<link rel="stylesheet" type="text/css" href="<%=Application("APPLICATION_PATH")%>/css/styles.css">
		<!--#Include Virtual="../../js/global.js"-->
		<script language="javascript">
<!--


//-->
		</script>
	</HEAD>
	<body leftmargin="0" rightmargin="0" topmargin="0" bottommargin="0">
		<!--#include File="../../Includes/menu.inc"-->
		<form id="Form1" method="post" runat="server">
			<TABLE cellSpacing="0" cellPadding="0" width="100%" bgcolor="#ffffff" border="0">
				<tr>
					<td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif" height="58"><!--#include File="../../Includes/top.inc"--></td>
				</tr>
				<tr>
					<td colspan="2" height="1" bgcolor="#0066cc"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
				</tr>
				<tr>
					<td width="100%" colspan="2" height="1" bgcolor="#8caee1" valign="top">
						<table cellspacing="0" cellpadding="0" border="0" width="100%">
							<tr>
								<TD colSpan="2" valign="top" width="30%">&nbsp;&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Cash&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"></TD>
								<td width="45%"><BA:APPROVEATM id="approveatm1" runat="server" visible="True"></BA:APPROVEATM></td>
								<td align="right" width="10%"><BA:date id="datecon" visible="True" runat="server"></BA:date></td>
							</tr>
						</table>
					</td>
				</tr>
				<tr>
					<td colspan="2" bgcolor="#0066cc" height="1"><img src="/images/0x0.gif" border="0" height="1"></td>
				</tr>
				<tr>
					<td valign="top" width="20%" bgcolor="#eeeeee"><!--#include File="../../Includes/left.inc"--></td>
					<TD vAlign="top" width="80%">
						<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="3"><asp:label id="lbltitle"  text="Your are adding Cash Information" Runat="server"></asp:label></td>
							</tr>
							
							
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Limit of Atm <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" >
									<asp:TextBox id="txt"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Switch Blance in Morning <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox id="Textbox1"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Opening B/L (Pr Days C/l B/l) <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" >
									<asp:TextBox id="Textbox2"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>
								<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Cash Dispensed <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox id="Textbox3"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>
							
								<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Cash In Purge Bin <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" >
									<asp:TextBox id="Textbox4"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
					
							</tr>
								<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Balance Before EOD <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox id="Textbox5"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
						
							</tr>
								<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Cash Replenished  <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" >
									<asp:TextBox id="Textbox6"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
					
							</tr>
								<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Balance After EOD  <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox id="Textbox7"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
					
							</tr>
								<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Cash Swap  <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" >
									<asp:TextBox id="Textbox8"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>

							</tr>
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Cash in the Cassettes (Brought Back)  <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox id="Textbox9"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Physical  Overage <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" >
									<asp:TextBox id="Textbox10"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Physical Shortage <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox id="Textbox11"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>
								<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Admin Overage <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" >
									<asp:TextBox id="Textbox12"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>
								<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Admin Shortage <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox id="Textbox13"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Total Transaction / Withdrawals <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top">
									<asp:TextBox id="Textbox14"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Total Cards Retained <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox id="Textbox15"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Total Cash Envelopes Collected <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" >
									<asp:TextBox id="Textbox16"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Total Cheque Envelopes Collected <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox id="Textbox17"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Nos. of Envelopes from Drop Box <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" >
									<asp:TextBox id="Textbox18"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>
							
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Last transaction No <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox id="Textbox19"  Runat=server  CssClass="fr2"></asp:TextBox>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Last Transaction Time <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" >
									<asp:TextBox id="Textbox20"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Seal Nos of the cassettes replenished <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" bgColor="#eeeeee">
									<asp:TextBox id="Textbox21"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>
								<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Seal Nos of the cassettes Brought Back <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" >
									<asp:TextBox id="Textbox22"  Runat=server  CssClass="fr2"></asp:TextBox>

								</td>
							</tr>			
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerBold">Remarks</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtremarks" Runat="server" CssClass="fr2" MaxLength="250" TextMode="MultiLine"
										Rows="4" Width="320"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top"><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" Enabled="False" MaxLength="40"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="30%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server"></asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedon" runat="server" CssClass="fr2" Enabled="False" MaxLength="40"></asp:textbox></td>
							</tr>
							<tr>
								<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" DisplayMode="BulletList"
										HeaderText="We have found following Errors" ShowSummary="True" EnableClientScript="True"></asp:validationsummary></td>
							</tr>
							<tr>
								<td width="100%" colSpan="2">
									<table cellSpacing="2" cellPadding="3" width="100%" border="0">
										<tr>
											<td width="30%"></td>
											<td vAlign="top" align="left" width="15%"><input id="lbsubmit" accessKey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
											</td>
											<td vAlign="top" align="left" width="10%"><input accessKey="c" type="button" onclick="cancelme('../../default.aspx')" value="Cancel">
											</td>
											<td width="50%"></td>
										</tr>
									</table>
								</td>
							</tr>
							<tr>
								<td class="normalTextSmaller" align="center" colSpan="2"><asp:label id="lblmessage" Runat="server" EnableViewState="False"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" colSpan="2">
									<table>
										<tr>
											<td valign="top" align="left">
												<span class="normalTextSmaller"><font color="red"><b>*</b></font> are required 
													fields</span>&nbsp;
												<asp:label id="lblquery" Runat="server" Visible="False"></asp:label>
												<asp:label id="lblmsg" Runat="server" Font-Bold="True" ForeColor="#ff0033"></asp:label>&nbsp;
												<input id="checkprocess" runat="server" type="hidden" NAME="checkprocess">
											</td>
										</tr>
									</table>
								</td>
							</tr>
						</table>
					</TD>
				</tr>
			</TABLE>
		</form>
	</body>
</HTML>
