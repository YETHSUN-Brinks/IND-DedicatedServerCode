<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editescalation" MasterPageFile ="~/MPBASSMain.master"  CodeFile="editescalation.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="~/../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Branch&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;EditEscalation
												</font></font></font>
									
	 </asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">

<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
								<TBODY>
									<tr>
										<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
									</tr>
									<tr>
										<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Branch ID <font color="red">
													<b>*</b></font></span></td>
										<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtbranchid" Runat="server" MaxLength="50" CssClass="fr2"></asp:textbox><asp:requiredfieldvalidator id="Rfvbranchid" Runat="server" ControlToValidate="txtbranchid" ErrorMessage="Please enter branchid code"
												Display="Dynamic">*</asp:requiredfieldvalidator></td>
									</tr>
									<tr>
										<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Escalation 
												No. <font color="red"><b>*</b></font></span>
										</td>
										<td vAlign="top"><asp:textbox id="txtescalationo" Runat="server" MaxLength="50" CssClass="fr2"></asp:textbox><asp:requiredfieldvalidator id="rfvtxtescalationo" Runat="server" ControlToValidate="txtescalationo" ErrorMessage="Please enter escalation number"
												Display="Dynamic">*</asp:requiredfieldvalidator></td>
									</tr>
									<tr>
										<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
										<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtremarks" Runat="server" MaxLength="500" CssClass="fr2"></asp:textbox></td>
									</tr>
									<tr>
										<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
										<td vAlign="top"><asp:textbox id="txtmodifiedby" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:textbox></td>
									</tr>
									<tr>
										<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server" Width="64px"></asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
										<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtmodifiedon" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:textbox></td>
									</tr>
									<tr>
										<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" DisplayMode="BulletList"
												HeaderText="We have found following Errors" ShowSummary="True" EnableClientScript="True"></asp:validationsummary></td>
									</tr>
									<tr>
										<td colSpan="2"><font color="red"><asp:label id="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Visible="False"
													text="Please select Vendor Name"></asp:label></font></td>
									</tr>
									<tr>
										<td colSpan="2"><font color="red"><asp:label id="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Visible="False"
													text="Please select Product Name"></asp:label></font></td>
									</tr>
									<tr>
										<td width="100%" colSpan="2">
											<table cellSpacing="2" cellPadding="3" width="100%" border="0">
												<tr>
													<td width="23%">&nbsp;</td>
													<td vAlign="top" align="right" width="10%"><input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server" Accesskey="s">
													</td>
													<td vAlign="top" align="left" width="10%"><input onclick="cancelme('escalation.aspx')" type="button" value="Cancel" Accesskey="c">
													</td>
													<td vAlign="top" align="right" width="10%"><input id="lbSave" type="submit" value="Save &amp; Exit" name="lbSave" runat="server" Accesskey="e">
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
								</TBODY>
							</table>
</asp:Content>
