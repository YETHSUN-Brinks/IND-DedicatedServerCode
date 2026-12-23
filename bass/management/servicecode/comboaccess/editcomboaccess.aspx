<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editcomboaccess"  MasterPageFile ="~/MPBASSMain.master"CodeFile="editcomboaccess.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>

<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="~/../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Service 
											Code&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Edit 
												Combo Access </font></font></font>
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">


						<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Combo 
										Access <font color="red"><b>*</b></font></span></td>
								<td vAlign="top"><asp:textbox id="txtcombo" Runat="server" CssClass="fr2" MaxLength="50"></asp:textbox><asp:requiredfieldvalidator id="Requiredfieldvalidator1" Runat="server" Display="Dynamic" ErrorMessage="Please enter comboaccess name"
										ControlToValidate="txtcombo" CssClass="normalTextSmaller"></asp:requiredfieldvalidator></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtremarks" Runat="server" MaxLength="250" CssClass="fr2" TextMode="MultiLine"
	                             rows="4" Width="320" ></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top"><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Modified On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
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
							<tr>
								<td width="100%" colSpan="2">
									<table cellSpacing="2" cellPadding="3" width="100%" border="0">
										<tr>
											<td width="25%"></td>
											<td vAlign="top" align="left" width="8%"><input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server" accesskey="s"></td>
											<td vAlign="top" align="left" width="15%"><input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server"
													Accesskey="e"></td>
											<td vAlign="top" align="left" width="10%"><input onclick="cancelme('comboaaccess.aspx')" type="button" value="Cancel" accesskey="c">
											<td width="42%"></td>
										</tr>
									</table>
								</td>
							</tr>
							<tr>
								<td class="normalTextSmaller" align="center" colSpan="2"><asp:label id="lblmessage" Runat="server" EnableViewState="False"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" colSpan="2" ><span class="normalTextSmaller"><font color="red"><b>*</b></font>
										are required fields</span>&nbsp;</td>
							</tr>
							<tr>
									<td  vAlign="top" colSpan="2" align="center"><!--#Include virtual="../../../includes/hotkeyedit.inc"--></td>
							</tr>

						</table>
					</asp:Content>