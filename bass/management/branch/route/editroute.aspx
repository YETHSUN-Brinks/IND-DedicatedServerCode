<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editroute"  MasterPageFile ="~/MPBASSMain.master" CodeFile="editroute.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Branch<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Route<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Route Nos.</font> 
</asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">
			<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Route <font color="red">
											<b>*</b></font></span>
								</td>
								<td vAlign="top"><asp:textbox id="txtroute" Runat="server" MaxLength="2" CssClass="fr2"></asp:textbox>
									<asp:requiredfieldvalidator id="rfvatmmodel" Runat="server" ControlToValidate="txtroute" ErrorMessage="Please enter Route No "
										cssclass="normalTextSmaller" Display="Dynamic"></asp:requiredfieldvalidator>
									<asp:rangevalidator id="Rngddlbranch" Runat="server" ControlToValidate="txtroute" MinimumValue="1" MaximumValue="99"
										ErrorMessage="Please Enter Route Between 1 to 99" Type="integer" Display="Dynamic" CssClass="normalTextSmaller"></asp:rangevalidator>
								</td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
								<td vAlign="top" bgColor="#eeeeee"><asp:textbox id="txtremarks" Runat="server" MaxLength="500" CssClass="fr2" TextMode="MultiLine"
										Width="320" Rows="4"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Modified By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top"><asp:textbox id="txtmodifiedby" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:textbox></td>
							</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Modified On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
								<td vAlign="top"><asp:textbox id="txtmodifiedon" runat="server" MaxLength="40" CssClass="fr2" Enabled="False"></asp:textbox></td>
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
											<td width="25%">&nbsp;</td>
											<td vAlign="top" align="left" width="8%"><input id="lbsubmit" accessKey="s" type="submit" value="Submit" name="lbsubmit" runat="server"></td>
											<td vAlign="top" align="left" width="15%"><input id="lbSave" accessKey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
													runat="server">
											<td vAlign="top" align="left" width="10%"><input accessKey="c" onclick="cancelme('route.aspx')" type="button" value="Cancel">
											</td>
											<td width="42%">&nbsp;</td>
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
								<td align="center" width="100%" colSpan="2"><!--#Include virtual="../../../includes/hotkeyedit.inc"--></td>
							</tr>
						</table>
					</asp:Content>
