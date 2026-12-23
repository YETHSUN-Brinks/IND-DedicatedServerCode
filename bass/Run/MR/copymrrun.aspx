<%@ Reference Page="~/ErrMessage.aspx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.copymrrun" CodeFile="copymrrun.aspx.vb" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<HTML>
  <HEAD>
		<title>Copy Master Run</title> 
		<!--#Include virtual="../../usercontrols.inc"-->
		<meta content="False" name="vs_showGrid">
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="Visual Basic .NET 7.1" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<LINK href="../../css/styles.css" type="text/css" rel="stylesheet">
		<!-- #Include virtual="../../js/global.js" -->
		<script language="javascript">
			function CheckAll(){
			    
				var dayName = new String(document.getElementById("txtdvno").value)				
				
				if (document.Form1.chckselall.checked==true){
					for(i=1; i<=6; i++){
					var objname="lblcheck"+i
					//alert(document.getElementById(objname))				
						if(eval("document.Form1.daycheck"+i)){
							eval("document.Form1.daycheck"+i+".checked=true;")
						}												
						if(document.getElementById(objname)){						
							eval("lblcheck"+i+".innerHTML='"+i+dayName+"'")
						}						
					}
				}
				else{
					for(i=1; i<=6; i++){
					var objname="lblcheck"+i								
						if(eval("document.Form1.daycheck"+i)){
							eval("document.Form1.daycheck"+i+".checked=false;")
						}
						if(document.getElementById(objname)){				
							if(document.getElementById(objname)){						
								eval("lblcheck"+i+".innerHTML=''")
							}	
						}
					}
				}
			}
			function CheckOne(){
			
			var dayName = new String(document.getElementById("txtdvno").value)	
				for(i=1; i<=6; i++){				
					var objname="daycheck"+i
					var objlbl="lblcheck"+i
					if(document.getElementById(objname)){
						if (eval("document.Form1."+objname+".checked==true")){							
							document.getElementById(objlbl).innerHTML=i + dayName
						}
						if (eval("document.Form1."+objname+".checked==false")){							
							document.getElementById(objlbl).innerHTML=''
						}
					}																	
				}		
			}
		</script>
</HEAD>
	<body bottomMargin="0" leftMargin="0" topMargin="0" rightMargin="0">
		<!--#include File="../../Includes/menu.inc"-->
		<form id="Form1" runat="server">
			<TABLE cellSpacing="0" cellPadding="0" width="100%" bgColor="#ffffff" border="0">
				<tr>
					<td valign="middle" align="left" width="100%" background="../../images/top1bg.gif" colSpan="2"
						height="58"><!--#include File="../../Includes/top.inc"--></td>
				</tr>
				<tr>
					<td bgColor="#0066cc" colSpan="2" height="1"><IMG height="1" src="../../images/0x0.gif" border="0"></td>
				</tr>
				<tr>
					<td vAlign="top" width="100%" bgColor="#8caee1" colSpan="2" height="1">
						<table cellSpacing="0" cellPadding="0" width="100%" border="0">
							<tr>
								<TD colSpan="2" valign="top" width="30%">&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Master Run&nbsp;<IMG alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Copy M.R.
										</font></font>
								</TD>
								<td width="45%"></td>
								<td align="right" width="20%"></td>
							</tr>
						</table>
					</td>
				</tr>
				<tr>
					<td bgColor="#0066cc" colSpan="2" height="1"><IMG height="1" src="../../images/0x0.gif" border="0"></td>
				</tr>
				<tr>
					<td vAlign="top" width="20%" bgColor="#eeeeee"><!--#include File="../../Includes/left.inc"--></td>
					<TD vAlign="top" width="80%">
						<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td vAlign="top" width="70%">
									<table cellSpacing="1" cellPadding="1" width="100%" border="0">
										<tr>
											<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server" text="Master Run Info"></asp:label></td>
										</tr>
										<tr>
											<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Branch <font color="red">
														<b>*</b></font></span></td>
											<td vAlign="top"><asp:dropdownlist id="ddlbranch"  OnSelectedIndexChanged="change" Runat="server" CssClass="fr2" DataTextField="branchname" AutoPostBack=True DataValueField="branchid"></asp:dropdownlist>&nbsp;&nbsp;
												<asp:RangeValidator id="rgvbranch" MaximumValue=99999 MinimumValue=1 Runat="server" CssClass="normalTextSmaller" Display="Dynamic"
													ErrorMessage="Please select Branch name" ControlToValidate="ddlbranch"></asp:RangeValidator></td>
										</tr>
										<tr>
											<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Copy From 
													Master Run<font color="red"> <b>*</b></font></span></td>
											<td vAlign="top" bgColor="#eeeeee">
											<asp:dropdownlist id="ddlmasterrun" Runat="server" OnSelectedIndexChanged="change" DataTextField=runno DataValueField=masterrunid CssClass="fr2" AutoPostBack="True">
												</asp:dropdownlist>&nbsp;
												<asp:RangeValidator id="rgvmrrun" Runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please select Master Run" MaximumValue=99999 MinimumValue=1 ControlToValidate="ddlmasterrun"></asp:RangeValidator>
											</td>
										</tr>
										<tr>
											<td vAlign="top" align="left" width="30%">
												<asp:Label cssclass="normalTextSmallerBold" Runat=server ID=lbldow > Day of Week</asp:Label></td>
											<td vAlign="top">
												<table width="100%">
													<tr>
														<td vAlign="top" align="left" width="25%">
															<asp:CheckBox ID="chckselall" Text="Select All" onClick="CheckAll()" Visible=False CssClass="normalTextSmallerBold" Runat="server"></asp:CheckBox>
														</td>							
														<td vAlign="top" align="left" width="70%">
															<asp:Label ID="lblselall" Runat="server" Visible=False CssClass="normalTextSmallerBold" text="New Master Run"></asp:Label>
														</td>
													</tr>
													<tr>
														<td  vAlign="top">
															<!--<div id=divlbl></div>-->
															<asp:CheckBox ID=daycheck1 Runat=server onClick="CheckOne()" CssClass="normalTextSmallerBold" Visible=False Text=MON></asp:CheckBox>
														</td>
														<td  vAlign="top">
															<asp:Label CssClass="normalTextSmallerBold" ID=lblcheck1 Runat=server Visible=False ></asp:Label>
														</td>
														<tr>
														<td  vAlign="top">															
															<asp:CheckBox ID="daycheck2" Runat=server onClick="CheckOne()" Visible=False CssClass="normalTextSmallerBold"  Text=TUE></asp:CheckBox>
														</td>
														<td  vAlign="top">
															<asp:Label CssClass="normalTextSmallerBold" ID="lblcheck2" Runat=server Visible=False ></asp:Label>
														</td>
														</tr>
														<tr>
														<td  vAlign="top">															
															<asp:CheckBox ID="daycheck3" Runat=server onClick="CheckOne()" Visible=False CssClass="normalTextSmallerBold"  Text=WED></asp:CheckBox>
														</td>
														<td colspan=2 vAlign="top">
															<asp:Label CssClass="normalTextSmallerBold" ID="lblcheck3" Runat=server Visible=False ></asp:Label>
														</td>
														</tr>
														<tr>
														<td  vAlign="top">															
															<asp:CheckBox ID="daycheck4" Runat=server onClick="CheckOne()" Visible=False CssClass="normalTextSmallerBold"  Text=THU></asp:CheckBox>
														</td>
														<td vAlign="top">
															<asp:Label CssClass="normalTextSmallerBold" ID="lblcheck4" Runat=server Visible=False ></asp:Label>
														</td>
														</tr>
														<tr>
														<td  vAlign="top">															
															<asp:CheckBox ID="daycheck5" Runat=server onClick="CheckOne()" Visible=False CssClass="normalTextSmallerBold"  Text=FRI></asp:CheckBox>
														</td>
														<td  vAlign="top">
															<asp:Label CssClass="normalTextSmallerBold" ID="lblcheck5" Runat=server Visible=False ></asp:Label>
														</td>
														</tr>
														<tr>
														<td  vAlign="top">															
															<asp:CheckBox ID="daycheck6" Runat=server onClick="CheckOne()" Visible=False CssClass="normalTextSmallerBold"  Text=SAT></asp:CheckBox>
														</td>
														<td vAlign="top">
															<asp:Label CssClass="normalTextSmallerBold" ID="lblcheck6" Runat=server Visible=False ></asp:Label>
														</td>
													</tr>													
												</table>
											</td>
										</tr>
										<tr>
											<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Added By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
											<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
										</tr>
										<tr>
											<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Added On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
											<td vAlign="top" ><asp:textbox id="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
										</tr>
										<tr>
											<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True"
													ShowSummary="True" HeaderText="We have found following Errors" DisplayMode="BulletList"></asp:validationsummary></td>
										</tr>
										<tr>
											<td colSpan="2"><font color="red"><asp:label id="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" text="Please select Vendor Name"
														Visible="False"></asp:label></font></td>
										</tr>
										<tr>
											<td colSpan="2"><font color="red"><asp:label id="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" text="Please select Product Name"
														Visible="False"></asp:label></font></td>
										</tr>
									</table>
								</td>
								<td vAlign="top" width="35%" bgColor="#eeeeee" colSpan="" rowSpan="">
									<table cellSpacing="1" cellPadding="1" width="100%" border="0">
										<tr>
											<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lblatminfo" Runat="server" text="Master Run Info"></asp:label>
											<input type=hidden ID=txtdvno Runat=server></td>
										</tr>
										<tr>
											<td vAlign="top" align="left" width="30%"><asp:label id="Label3" Runat="server" CssClass="normalTextBigBold" text="Shift&#9;:"></asp:label></td>
											<td vAlign="top"><asp:label id="txtshift" Runat="server" CssClass="normalTextBigBold"></asp:label>
												<input type=hidden runat=server id=routeid >
											</td>
										</tr>
										<tr>
											<td vAlign="top" align="left" width="30%"><asp:label id="Label6" Runat="server" CssClass="normalTextBigBold" text="Route :"></asp:label></td>
											<td vAlign="top"><asp:label id="txtroute" Runat="server" CssClass="normalTextBigBold"></asp:label>
											<input type=hidden runat=server id="shiftid" >
											</td>
										</tr>
										<tr>
											<td vAlign="top" align="left" width="30%"><asp:label id="lbltimezone" Runat="server" CssClass="normalTextBigBold" text="Time Zone&#9;:"></asp:label></td>
											<td vAlign="top"><asp:label id="txttimezone" Runat="server" CssClass="normalTextBigBold"></asp:label></td>
										</tr>
										<tr>
											<td vAlign="top" align="left" width="25%"><asp:label id="lblstarttime" Runat="server" CssClass="normalTextBigBold" text="Start Time :"></asp:label></td>
											<td vAlign="top"><asp:label id="txtstarttime" Runat="server" CssClass="normalTextBigBold"></asp:label></td>
										</tr>
										<tr>
											<td vAlign="top" align="left" width="25%"><asp:label id="Label2" Runat="server" CssClass="normalTextBigBold" text="Stops Time :"></asp:label></td>
											<td vAlign="top"><asp:label id="txtstoptime" Runat="server" CssClass="normalTextBigBold"></asp:label></td>
										</tr>
										<tr>
											<td vAlign="top" align="left" width="25%"><asp:label id="lblesgrop" Runat="server" CssClass="normalTextBigBold" text="Esscalation :"></asp:label></td>
											<td vAlign="top"><asp:label id="txtesctrop" Runat="server" CssClass="normalTextBigBold"></asp:label></td>
										</tr>
										<tr>
											<td vAlign="top" align="left" width="25%"><asp:label id="lblvehicle" Runat="server" CssClass="normalTextBigBold" text="Vehicle :"></asp:label></td>
											<td vAlign="top"><asp:label id="txtvehicle" Runat="server" CssClass="normalTextBigBold"></asp:label></td>
										</tr>
										<tr>
											<td vAlign="top" align="left" width="25%"><asp:label id="lblatmoff1" Runat="server" CssClass="normalTextBigBold" text="Atm Off 1 :"></asp:label></td>
											<td vAlign="top"><asp:label id="txtatmoff1" Runat="server" CssClass="normalTextBigBold"></asp:label></td>
										</tr>
										<tr>
											<td vAlign="top" align="left" width="25%"><asp:label id="lblatmoff2" Runat="server" CssClass="normalTextBigBold" text="Atm Off 2 : "></asp:label></td>
											<td vAlign="top"><asp:label id="txtatmoff2" Runat="server" CssClass="normalTextBigBold"></asp:label></td>
										</tr>
										
									</table>
								</td>
							</tr>
							<tr>
								<td align="center" width="100%" colSpan="2">
									<table cellSpacing="2" cellPadding="3" width="100%" border="0">
										<tr>
											<td width="20%"></td>
											<td vAlign="top" align="right" width="8%">
												<input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" accesskey=s runat="server">
											</td>
											<td><input id="lbsubex" type="submit" value="Submit & Exit" accesskey=e  runat="server"></td>
											<td vAlign="top" align="left" width="10%"><input id=btnclose runat=server accesskey=c type="button" value="Cancel">
											</td>
											<td width="57%"></td>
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
								<td align="center" colspan="2" width="100%"><!--#Include virtual="../../includes/hotkeyedit.inc"--></td>
							</tr>
						</table>
					</TD>
				</tr>
				<tr>
					<td align="center" width="100%" colSpan="2"><!--#include File="../../Includes/footer.inc"--></td>
				</tr>
			</TABLE>
		</form>
	</body>
</HTML>
