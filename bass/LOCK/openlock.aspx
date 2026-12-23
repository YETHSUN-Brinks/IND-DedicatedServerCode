<%@ Reference Page="~/ErrMessage.aspx" %>
<%@ Reference Page="~/management/branch/shift/shift.aspx" %>
<%@ Page Language="vb" AutoEventWireup="false"  MasterPageFile ="~/MPBASSMain.master" Inherits="BASS.OpenLock" CodeFile="OpenLock.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
</asp:content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">


  <script language=javascript>
<!--
function validateForm()
{
	var msg;
	msg=document.all.ddlbranch.value
	if (msg=="")
	{
		alert("Please Select Branch");
		return false;
	}
	if (document.all.ddlroute.value=="--Select--")
	{
		alert("Please Select Run No");
		return false;
	}
	if (document.all.ddlatm.value=="")
	{
		alert("Please Select Atm ID");
		return false;
	}
		
}
	
	
	

	
	
//-->
</script>

 
<TABLE cellSpacing="0" cellPadding="0" width="100%" bgcolor="#ffffff" border="0">
				<tr>
					<td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif" height="58"><!--#Include Virtual="../includes/top.inc"--></td>
				</tr>
				<tr>
					<td colspan="2" height="1" bgcolor="#0066cc"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
				</tr>
				<tr>
					<td width="100%" colspan="2" height="1" bgcolor="#8caee1" valign="top">
						<table cellspacing="0" cellpadding="0" border="0" width="100%">
							<tr>
								<TD colSpan="2" valign="top"  width="30%">&nbsp;&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Lock&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"></TD>
								<td width="45%"></td>
								<td align="right" width="20%"><BA:date id="datecon" visible=True runat=server></BA:date></td>
							</tr>
						</table>
					</td>
				</tr>
				<tr>
					<td colspan="2" bgcolor="#0066cc" height="1"><img src="/images/0x0.gif" border="0" height="1"></td>
				</tr>
				<tr>
					<td valign="top" width="20%" bgcolor="#eeeeee"><!--#Include Virtual="../includes/left.inc"--></td>
					<TD vAlign="top" width="80%">
						<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<TBODY>
								<tr>
									<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="3"><asp:label id="lbltitle" Runat="server"></asp:label></td>
								</tr>
								<tr>
									<td vAlign="top" align="left"  height="25" width="15%"><span class="normalTextSmallerBold">Run Date<font color="red"><b>*</b></font></span></td>
									<td vAlign="top" align="left"><asp:label id="lblrundate" Runat="server" CssClass="normalTextSmallerBold"></asp:label></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="15%"><span class="normalTextSmallerBold">Shift <font color="red">
												<b>*</b></font></span></td>
									<td vAlign="top" bgColor="#eeeeee"><asp:checkboxlist id="cblshift" Runat="server" CssClass="normalTextSmallerBold" RepeatColumns="5"
											AutoPostBack="True">
											<asp:ListItem Value="1">01</asp:ListItem>
											<asp:ListItem Value="2">02</asp:ListItem>
										</asp:checkboxlist></td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="15%">
									<asp:Label ID="lblbranch"  CssClass=normalTextSmallerBold  text="Branch"  Runat=server></asp:Label>
									<span class="normalTextSmallerBold"><font color="red"><b>*</b></font></span></td>
									<td vAlign="top" width="65%">
										<asp:DropDownList ID=ddlbranch CssClass=fr2 Runat=server  DataTextField="cashbranchname" DataValueField="branchid" AutoPostBack=True></asp:DropDownList>
							
										
									</td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="15%"><asp:label id="lblrun" Runat="server" CssClass="normalTextSmallerBold" text="Run No" ></asp:label>
									<span class="normalTextSmallerBold"><font color="red"><b>*</b></font></span></td>
									<td vAlign="top" bgColor="#eeeeee">
										<asp:DropDownList ID="ddlroute" CssClass=fr2 Runat=server  DataTextField="runno" DataValueField="routeid"  AutoPostBack=True></asp:DropDownList>
									</td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="15%"><asp:label id="lblatm" Runat="server" CssClass="normalTextSmallerBold" text="Atm ID" ></asp:label>
									<span class="normalTextSmallerBold"><font color="red"><b>*</b></font></span></td>
									<td vAlign="top" >
										<asp:DropDownList ID="ddlatm" CssClass=fr2 Runat=server  DataValueField="atmid"  AutoPostBack=True DataTextField="atmnumber" ></asp:DropDownList>
									</td>
								</tr>
								<tr>
									<td vAlign="top" align="left" width="15%"><asp:label id="lblemp" Runat="server" CssClass="normalTextSmallerBold" text="Upper Emp" ></asp:label>
									<span class="normalTextSmallerBold"><font color="red"><b>*</b></font></span></td>
									<td vAlign="top" bgColor="#eeeeee" >
										<asp:Label ID="lblemptxt" Runat=server CssClass=fr2 Runat=server ></asp:Label>
									</td>
								</tr>
								
																
								<tr>
									<td>&nbsp;</td>
									<td >&nbsp;</td>
								</tr>
								<tr>
									<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" DisplayMode="BulletList"
											HeaderText="We have found following Errors" ShowSummary="True" EnableClientScript="True"></asp:validationsummary></td>
								</tr>
								<tr>
									<td width="100%" colSpan="2">
										<table cellSpacing="2" cellPadding="3" width="100%" border="0">
											<tr>
												<td width="15%"></td>
												<td vAlign="top" align="left" width="20%"><input id="lbsubmit" accessKey="s" type="submit"  onClick="return validateForm()" value="Open Lock No Tk" name="lbsubmit"
														runat="server">
												</td>
												<td vAlign="top" align="left" width="10%"><input accessKey="c" type="button" onclick="cancelme('../../default.aspx')" value="Cancel">
												</td>
												<td width="30%"></td>
												
											</tr>
										</table>
									</td>
								</tr>
								<tr>
									<td class="normalTextSmaller" align="center" colSpan="2"><asp:label id="lblmessage" Runat="server" EnableViewState="False"></asp:label></td>
								</tr>
								<tr>
									<td vAlign="top" colSpan="2" ><span class="normalTextSmaller"><font color="red"><b>*</b></font>
											are required fields
											<asp:label id="lblquery" Runat="server" Visible="False"></asp:label></span>&nbsp;
									</td>
								</tr>
							</TBODY>
						</table>
					</TD>
				</tr>
			</TABLE>
		</asp:Content> 